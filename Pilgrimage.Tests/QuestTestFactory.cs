namespace Pilgrimage.Tests;

/// <summary>
/// Builds the objects quest tests need, so each test only shows what matters to it.
/// </summary>
internal static class QuestTestFactory
{
    /// <summary>
    /// Creates a player with an empty quest log and one bag of <paramref name="slots"/> slots
    /// (no bag when zero). Every item stacks to 99. Uses the default level table.
    /// </summary>
    public static Player PlayerWithSlots(int slots) =>
        new(
            new QuestLog(),
            new Inventory(new FixedStackCatalog(99), slots > 0 ? [new Bag(slots)] : []),
            LevelTable.Default);

    /// <summary>
    /// Creates a quest system that knows only the given quests. Every drop roll is 0, so any drop chance above 0 succeeds.
    /// </summary>
    public static QuestSystem SystemWith(params Quest[] quests) => SystemWithRoll(0, quests);

    /// <summary>
    /// Creates a quest system where every drop roll returns <paramref name="roll"/> (0 to 99).
    /// Hidden drops that don't fit go to the player's mailbox.
    /// </summary>
    public static QuestSystem SystemWithRoll(int roll, params Quest[] quests) =>
        SystemWithOverflow(new MailboxOverflow(), roll, quests);

    /// <summary>
    /// Creates a quest system with the given overflow handling and drop roll.
    /// </summary>
    public static QuestSystem SystemWithOverflow(IOverflowHandler overflow, int roll, params Quest[] quests) =>
        new(quests, TimeProvider.System, new FixedRandom(roll), overflow);

    /// <summary>
    /// Creates a quest system that reads the time from <paramref name="clock"/>.
    /// </summary>
    public static QuestSystem SystemWithClock(TimeProvider clock, params Quest[] quests) =>
        new(quests, clock, new FixedRandom(0), new MailboxOverflow());

    /// <summary>
    /// Creates a minimal quest: no requirements, prerequisites or rewards, not repeatable,
    /// with optional items handed over on start.
    /// </summary>
    public static Quest QuestWith(QuestId id, params UpfrontItem[] upfrontItems) =>
        new(id, [], [], [], upfrontItems, new NotRepeatable(), new Giver(new NpcId(1)), null);

    /// <summary>
    /// Creates a quest with the given prerequisites, and nothing else.
    /// </summary>
    public static Quest QuestWith(QuestId id, PreRequisite[] prerequisites) =>
        new(id, [], prerequisites, [], [], new NotRepeatable(), new Giver(new NpcId(1)), null);

    /// <summary>
    /// Creates a quest with the given repeat rule, and nothing else.
    /// </summary>
    public static Quest QuestWith(QuestId id, RepeatableRule repeatable) =>
        new(id, [], [], [], [], repeatable, new Giver(new NpcId(1)), null);

    /// <summary>
    /// Creates a quest with the given requirements and rewards, and nothing else.
    /// </summary>
    public static Quest QuestWith(QuestId id, Requirement[] requirements, Reward[] rewards) =>
        new(id, requirements, [], rewards, [], new NotRepeatable(), new Giver(new NpcId(1)), null);

    /// <summary>
    /// Records the quest as completed by the player at <paramref name="at"/>.
    /// </summary>
    public static void CompletedAt(Player player, QuestId quest, DateTimeOffset at) =>
        player.Quests.Apply(new QuestCompleted(quest, at, [], [], [], 0));

    /// <summary>
    /// Creates a player who already has the quest active and holds the given items.
    /// </summary>
    public static Player PlayerOnQuest(QuestId quest, int slots, params ItemStack[] items)
    {
        Player player = PlayerWithSlots(slots);
        player.Quests.Apply(new QuestStarted(quest, DateTimeOffset.UtcNow));

        if (items.Length > 0)
        {
            player.Inventory.Add(items);
        }

        return player;
    }
}
