namespace Pilgrimage;

/// <summary>
/// A player's bags. Items top up existing stacks first, then take empty slots, across bags in order.
/// </summary>
public sealed class Inventory(IItemCatalog items, IEnumerable<Bag> bags) : IItemContainer
{
    private readonly List<Bag> _bags = bags.ToList();

    public IReadOnlyList<Bag> Bags => _bags;

    public void AddBag(Bag bag) => _bags.Add(bag);

    public int CountOf(ItemId item) => _bags.Sum(bag => bag.CountOf(item));

    public bool HasRoomFor(IReadOnlyCollection<ItemStack> stacks)
    {
        int slotsNeeded = 0;

        foreach (ItemStack stack in Combine(stacks))
        {
            ItemDefinition definition = items.Get(stack.Item);
            int partialSpace = _bags.Sum(bag => bag.PartialSpaceFor(definition));
            int overflow = Math.Max(0, stack.Count - partialSpace);
            slotsNeeded += (overflow + definition.MaxStack - 1) / definition.MaxStack;
        }

        return slotsNeeded <= _bags.Sum(bag => bag.EmptySlots);
    }

    public void Add(IReadOnlyCollection<ItemStack> stacks)
    {
        if (!HasRoomFor(stacks))
        {
            throw new InvalidOperationException("Not enough room for all of the items.");
        }

        foreach (ItemStack stack in Combine(stacks))
        {
            ItemDefinition definition = items.Get(stack.Item);
            int remaining = stack.Count;

            foreach (Bag bag in _bags)
            {
                remaining = bag.TopUp(definition, remaining);
            }

            foreach (Bag bag in _bags)
            {
                remaining = bag.FillEmpty(definition, remaining);
            }
        }
    }

    public void Remove(IReadOnlyCollection<ItemStack> stacks)
    {
        IReadOnlyList<ItemStack> combined = Combine(stacks);

        foreach (ItemStack stack in combined)
        {
            if (CountOf(stack.Item) < stack.Count)
            {
                throw new InvalidOperationException($"Not enough of item {stack.Item.Value} to remove {stack.Count}.");
            }
        }

        foreach (ItemStack stack in combined)
        {
            int remaining = stack.Count;

            for (int index = _bags.Count - 1; index >= 0 && remaining > 0; index--)
            {
                remaining = _bags[index].Take(stack.Item, remaining);
            }
        }
    }

    public bool CanExchange(IReadOnlyCollection<ItemStack> remove, IReadOnlyCollection<ItemStack> add)
    {
        if (Combine(remove).Any(stack => CountOf(stack.Item) < stack.Count))
        {
            return false;
        }

        List<ItemStack?[]> snapshot = _bags.Select(bag => bag.Snapshot()).ToList();
        Remove(remove);
        bool fits = HasRoomFor(add);

        for (int index = 0; index < _bags.Count; index++)
        {
            _bags[index].Restore(snapshot[index]);
        }

        return fits;
    }

    public void Exchange(IReadOnlyCollection<ItemStack> remove, IReadOnlyCollection<ItemStack> add)
    {
        if (!CanExchange(remove, add))
        {
            throw new InvalidOperationException("The items can't be exchanged.");
        }

        Remove(remove);
        Add(add);
    }

    private static IReadOnlyList<ItemStack> Combine(IReadOnlyCollection<ItemStack> stacks)
    {
        foreach (ItemStack stack in stacks)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stack.Count, nameof(stacks));
        }

        return stacks
            .GroupBy(stack => stack.Item)
            .Select(group => new ItemStack(group.Key, group.Sum(stack => stack.Count)))
            .ToList();
    }
}
