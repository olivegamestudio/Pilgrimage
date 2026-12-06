namespace Pilgrimage;

/// <summary>
/// A container with a fixed number of slots. Each slot holds one stack of a single item,
/// up to that item's <see cref="ItemDefinition.MaxStack"/>.
/// </summary>
public sealed class Bag(int slotCount)
{
    private readonly ItemStack?[] _slots = slotCount > 0
        ? new ItemStack?[slotCount]
        : throw new ArgumentOutOfRangeException(nameof(slotCount), slotCount, "A bag needs at least one slot.");

    public IReadOnlyList<ItemStack?> Slots => Array.AsReadOnly(_slots);

    public int EmptySlots => _slots.Count(slot => slot is null);

    public int CountOf(ItemId item) =>
        _slots.Sum(slot => slot is ItemStack stack && stack.Item == item ? stack.Count : 0);

    /// <summary>
    /// Room left in slots that already hold this item.
    /// </summary>
    public int PartialSpaceFor(ItemDefinition item) =>
        _slots.Sum(slot => slot is ItemStack stack && stack.Item == item.Id ? Math.Max(0, item.MaxStack - stack.Count) : 0);

    internal ItemStack?[] Snapshot() => (ItemStack?[])_slots.Clone();

    internal void Restore(ItemStack?[] slots) => slots.CopyTo(_slots, 0);

    /// <summary>
    /// Adds to slots already holding the item. Returns how many didn't fit.
    /// </summary>
    internal int TopUp(ItemDefinition item, int count)
    {
        for (int index = 0; index < _slots.Length && count > 0; index++)
        {
            if (_slots[index] is ItemStack stack && stack.Item == item.Id && stack.Count < item.MaxStack)
            {
                int moved = Math.Min(count, item.MaxStack - stack.Count);
                _slots[index] = stack with { Count = stack.Count + moved };
                count -= moved;
            }
        }

        return count;
    }

    /// <summary>
    /// Puts the item into empty slots. Returns how many didn't fit.
    /// </summary>
    internal int FillEmpty(ItemDefinition item, int count)
    {
        for (int index = 0; index < _slots.Length && count > 0; index++)
        {
            if (_slots[index] is null)
            {
                int moved = Math.Min(count, item.MaxStack);
                _slots[index] = new ItemStack(item.Id, moved);
                count -= moved;
            }
        }

        return count;
    }

    /// <summary>
    /// Takes the item, last slot first, emptying slots that reach zero. Returns how many are still to take.
    /// </summary>
    internal int Take(ItemId item, int count)
    {
        for (int index = _slots.Length - 1; index >= 0 && count > 0; index--)
        {
            if (_slots[index] is ItemStack stack && stack.Item == item)
            {
                int taken = Math.Min(count, stack.Count);
                _slots[index] = taken == stack.Count ? null : stack with { Count = stack.Count - taken };
                count -= taken;
            }
        }

        return count;
    }
}
