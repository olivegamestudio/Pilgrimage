namespace Pilgrimage;

public sealed record UpfrontItem(ItemId Id, int Count) : Item(Id);
