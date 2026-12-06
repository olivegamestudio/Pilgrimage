namespace Pilgrimage.Tests;

/// <summary>
/// An item catalog where every item has the same stack size.
/// </summary>
internal sealed class FixedStackCatalog(int maxStack) : IItemCatalog
{
    public ItemDefinition Get(ItemId id) => new(id, maxStack);
}
