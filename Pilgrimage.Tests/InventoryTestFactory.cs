namespace Pilgrimage.Tests;

/// <summary>
/// Builds inventories for tests.
/// </summary>
internal static class InventoryTestFactory
{
    /// <summary>
    /// Creates an inventory where every item stacks to <paramref name="maxStack"/>,
    /// with one bag per entry in <paramref name="bagSlots"/>.
    /// </summary>
    public static Inventory InventoryWith(int maxStack, params int[] bagSlots) =>
        new(new FixedStackCatalog(maxStack), bagSlots.Select(slots => new Bag(slots)));
}
