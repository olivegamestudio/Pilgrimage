namespace Pilgrimage;

/// <summary>
/// A completed quest and what it gave out.
/// </summary>
/// <param name="ItemsGranted">Items that went into the player's inventory, listed and hidden. Hidden items appear here only if they dropped.</param>
/// <param name="ItemsOverflowed">Hidden items that didn't fit and were passed to the overflow handler.</param>
public sealed record QuestCompleted(
    QuestId Quest,
    DateTimeOffset At,
    IReadOnlyList<ItemStack> ItemsHandedIn,
    IReadOnlyList<ItemStack> ItemsGranted,
    IReadOnlyList<ItemStack> ItemsOverflowed,
    int Experience);
