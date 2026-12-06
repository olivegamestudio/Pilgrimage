namespace Pilgrimage;

/// <summary>
/// A quantity of one item.
/// </summary>
public readonly record struct ItemStack(ItemId Item, int Count);
