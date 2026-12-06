namespace Pilgrimage;

/// <summary>
/// What the inventory needs to know about an item: how many fit in one slot.
/// </summary>
public sealed record ItemDefinition(ItemId Id, int MaxStack);
