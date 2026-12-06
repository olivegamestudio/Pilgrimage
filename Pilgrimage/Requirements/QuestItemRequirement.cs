namespace Pilgrimage;

public sealed record QuestItemRequirement(ItemId Item, int Count) : Requirement;
