namespace Pilgrimage;

/// <summary>
/// Somewhere items can be held. Operations take a whole set of stacks, so a set either fits or is refused as one.
/// </summary>
public interface IItemContainer
{
    int CountOf(ItemId item);

    bool HasRoomFor(IReadOnlyCollection<ItemStack> items);

    void Add(IReadOnlyCollection<ItemStack> items);

    void Remove(IReadOnlyCollection<ItemStack> items);

    /// <summary>
    /// Whether <paramref name="remove"/> is held and, once it is taken out, <paramref name="add"/> fits.
    /// Changes nothing.
    /// </summary>
    bool CanExchange(IReadOnlyCollection<ItemStack> remove, IReadOnlyCollection<ItemStack> add);

    /// <summary>
    /// Takes out <paramref name="remove"/> and puts in <paramref name="add"/> as one step.
    /// </summary>
    void Exchange(IReadOnlyCollection<ItemStack> remove, IReadOnlyCollection<ItemStack> add);
}
