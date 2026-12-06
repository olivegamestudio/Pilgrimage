using static Pilgrimage.Tests.QuestTestFactory;

namespace Pilgrimage.Tests;

public sealed class StartQuestTests
{
    /// <summary>
    /// A quest that isn't registered with the system can't be started.
    /// </summary>
    [Fact]
    public async Task StartQuest_RejectedFor_MissingQuest()
    {
        Player player = PlayerWithSlots(10);
        QuestSystem system = SystemWith();

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.Equal(StartQuestOutcome.UnknownQuest, result.RejectionReason());
    }

    /// <summary>
    /// A player can't start a quest they already have active.
    /// </summary>
    [Fact]
    public async Task StartQuest_AlreadyStarted_ForPlayer()
    {
        Player player = PlayerWithSlots(10);
        player.Quests.Apply(new QuestStarted(new QuestId(1), DateTimeOffset.UtcNow));
        QuestSystem system = SystemWith(QuestWith(new QuestId(1)));

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.Equal(StartQuestOutcome.AlreadyActive, result.RejectionReason());
    }

    /// <summary>
    /// A quest that hands over an item on start is refused if the player has no room for it.
    /// </summary>
    [Fact]
    public async Task StartQuest_FullInventory_ForUpFrontItem()
    {
        Player player = PlayerWithSlots(0);
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), new UpfrontItem(new ItemId(70), 1)));

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.Equal(StartQuestOutcome.InventoryFull, result.RejectionReason());
        Assert.False(player.Quests.IsActive(new QuestId(1)));
        Assert.Equal(0, player.Inventory.CountOf(new ItemId(70)));
    }

    /// <summary>
    /// A valid quest starts, becomes active and hands over its up-front items.
    /// </summary>
    [Fact]
    public async Task StartQuest_ForPlayer()
    {
        Player player = PlayerWithSlots(10);
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), new UpfrontItem(new ItemId(70), 1)));

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        QuestStarted started = Assert.IsType<QuestStarted>(result.Value);
        Assert.Equal(new QuestId(1), started.Quest);
        Assert.True(player.Quests.IsActive(new QuestId(1)));
        Assert.Equal(1, player.Inventory.CountOf(new ItemId(70)));
    }

    /// <summary>
    /// Several up-front items are checked together: one free slot can't take two different items.
    /// </summary>
    [Fact]
    public async Task StartQuest_FullInventory_ForSeveralUpFrontItems()
    {
        Player player = PlayerWithSlots(1);
        QuestSystem system = SystemWith(QuestWith(
            new QuestId(1),
            new UpfrontItem(new ItemId(70), 1),
            new UpfrontItem(new ItemId(71), 1)));

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.Equal(StartQuestOutcome.InventoryFull, result.RejectionReason());
        Assert.Equal(0, player.Inventory.CountOf(new ItemId(70)));
    }

    /// <summary>
    /// A quest that needs an earlier quest can't start until that quest is completed.
    /// </summary>
    [Fact]
    public async Task StartQuest_RequiredQuestNotCompleted_IsRejected()
    {
        Player player = PlayerWithSlots(10);
        QuestSystem system = SystemWith(QuestWith(new QuestId(2), [new QuestPreRequisite(new QuestId(1))]));

        StartQuestResult result = await system.StartQuest(player, new QuestId(2));

        Assert.Equal(StartQuestOutcome.PrerequisitesNotMet, result.RejectionReason());
    }

    /// <summary>
    /// Once the earlier quest is completed, the quest can start.
    /// </summary>
    [Fact]
    public async Task StartQuest_RequiredQuestCompleted_Starts()
    {
        Player player = PlayerWithSlots(10);
        CompletedAt(player, new QuestId(1), DateTimeOffset.UtcNow);
        QuestSystem system = SystemWith(QuestWith(new QuestId(2), [new QuestPreRequisite(new QuestId(1))]));

        StartQuestResult result = await system.StartQuest(player, new QuestId(2));

        Assert.IsType<QuestStarted>(result.Value);
    }

    /// <summary>
    /// A player below the quest's minimum level can't start it.
    /// </summary>
    [Fact]
    public async Task StartQuest_LevelTooLow_IsRejected()
    {
        Player player = PlayerWithSlots(10);
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), [new PlayerLevelPreRequisite(2)]));

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.Equal(StartQuestOutcome.PrerequisitesNotMet, result.RejectionReason());
    }

    /// <summary>
    /// A player at the quest's minimum level can start it.
    /// </summary>
    [Fact]
    public async Task StartQuest_LevelReached_Starts()
    {
        Player player = PlayerWithSlots(10);
        player.GainExperience(100);
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), [new PlayerLevelPreRequisite(2)]));

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.IsType<QuestStarted>(result.Value);
    }

    /// <summary>
    /// A quest that isn't repeatable can't be started again after completion.
    /// </summary>
    [Fact]
    public async Task StartQuest_NotRepeatable_AfterCompletion_IsNotAvailable()
    {
        Player player = PlayerWithSlots(10);
        CompletedAt(player, new QuestId(1), DateTimeOffset.UtcNow);
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), new NotRepeatable()));

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.Equal(StartQuestOutcome.NotAvailable, result.RejectionReason());
    }

    /// <summary>
    /// A quest on a cooldown can't be repeated until the cooldown has passed.
    /// </summary>
    [Fact]
    public async Task StartQuest_CooldownNotElapsed_IsNotAvailable()
    {
        FixedClock clock = new(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));
        Player player = PlayerWithSlots(10);
        CompletedAt(player, new QuestId(1), clock.Now);
        QuestSystem system = SystemWithClock(clock, QuestWith(new QuestId(1), new Cooldown(TimeSpan.FromHours(24))));
        clock.Now = clock.Now.AddHours(23);

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.Equal(StartQuestOutcome.NotAvailable, result.RejectionReason());
    }

    /// <summary>
    /// Once the cooldown has passed, the quest can be repeated.
    /// </summary>
    [Fact]
    public async Task StartQuest_CooldownElapsed_Starts()
    {
        FixedClock clock = new(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));
        Player player = PlayerWithSlots(10);
        CompletedAt(player, new QuestId(1), clock.Now);
        QuestSystem system = SystemWithClock(clock, QuestWith(new QuestId(1), new Cooldown(TimeSpan.FromHours(24))));
        clock.Now = clock.Now.AddHours(24);

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.IsType<QuestStarted>(result.Value);
    }

    /// <summary>
    /// A daily quest can't be repeated before the next reset.
    /// </summary>
    [Fact]
    public async Task StartQuest_DailyReset_BeforeNextReset_IsNotAvailable()
    {
        FixedClock clock = new(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));
        Player player = PlayerWithSlots(10);
        CompletedAt(player, new QuestId(1), clock.Now);
        QuestSystem system = SystemWithClock(
            clock, QuestWith(new QuestId(1), new DailyReset(new TimeOnly(6, 0), "Europe/London")));
        clock.Now = new DateTimeOffset(2026, 12, 2, 5, 59, 0, TimeSpan.Zero);

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.Equal(StartQuestOutcome.NotAvailable, result.RejectionReason());
    }

    /// <summary>
    /// After the next reset, a daily quest can be repeated.
    /// </summary>
    [Fact]
    public async Task StartQuest_DailyReset_AfterNextReset_Starts()
    {
        FixedClock clock = new(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));
        Player player = PlayerWithSlots(10);
        CompletedAt(player, new QuestId(1), clock.Now);
        QuestSystem system = SystemWithClock(
            clock, QuestWith(new QuestId(1), new DailyReset(new TimeOnly(6, 0), "Europe/London")));
        clock.Now = new DateTimeOffset(2026, 12, 2, 6, 0, 0, TimeSpan.Zero);

        StartQuestResult result = await system.StartQuest(player, new QuestId(1));

        Assert.IsType<QuestStarted>(result.Value);
    }

    /// <summary>
    /// The reset time is in the reset's time zone: 06:00 London time is 05:00 UTC in summer.
    /// </summary>
    [Fact]
    public async Task StartQuest_DailyReset_UsesResetTimeZone()
    {
        FixedClock clock = new(new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.Zero));
        Player player = PlayerWithSlots(10);
        CompletedAt(player, new QuestId(1), clock.Now);
        QuestSystem system = SystemWithClock(
            clock, QuestWith(new QuestId(1), new DailyReset(new TimeOnly(6, 0), "Europe/London")));

        clock.Now = new DateTimeOffset(2026, 7, 2, 4, 59, 0, TimeSpan.Zero);
        StartQuestResult beforeReset = await system.StartQuest(player, new QuestId(1));

        clock.Now = new DateTimeOffset(2026, 7, 2, 5, 0, 0, TimeSpan.Zero);
        StartQuestResult afterReset = await system.StartQuest(player, new QuestId(1));

        Assert.Equal(StartQuestOutcome.NotAvailable, beforeReset.RejectionReason());
        Assert.IsType<QuestStarted>(afterReset.Value);
    }
}
