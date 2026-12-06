namespace Pilgrimage;

public interface IItemCatalog
{
    ItemDefinition Get(ItemId id);
}

public sealed class ItemCatalog(IEnumerable<ItemDefinition> items) : IItemCatalog
{
    private readonly Dictionary<ItemId, ItemDefinition> _items = items.ToDictionary(item => item.Id);

    public ItemDefinition Get(ItemId id) =>
        _items.TryGetValue(id, out ItemDefinition? item) ? item : throw new KeyNotFoundException($"Unknown item {id.Value}.");
}
