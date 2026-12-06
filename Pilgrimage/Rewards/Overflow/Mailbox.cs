namespace Pilgrimage;

/// <summary>
/// Items waiting for the player to collect. Holds any amount.
/// </summary>
public sealed class Mailbox
{
    private readonly List<ItemStack> _items = new();

    public IReadOnlyList<ItemStack> Items => _items;

    public void Deliver(IReadOnlyCollection<ItemStack> items) => _items.AddRange(items);

    /// <summary>
    /// Moves every waiting stack that fits into <paramref name="container"/>, oldest first.
    /// Stacks that don't fit stay in the mailbox. Returns what was moved.
    /// </summary>
    public IReadOnlyList<ItemStack> ClaimInto(IItemContainer container)
    {
        List<ItemStack> claimed = new();

        for (int index = 0; index < _items.Count;)
        {
            ItemStack stack = _items[index];

            if (container.HasRoomFor([stack]))
            {
                container.Add([stack]);
                claimed.Add(stack);
                _items.RemoveAt(index);
            }
            else
            {
                index++;
            }
        }

        return claimed;
    }
}
