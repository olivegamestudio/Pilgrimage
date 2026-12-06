using static Pilgrimage.Tests.QuestTestFactory;

namespace Pilgrimage.Tests;

public sealed class CompleteQuestTests
{
    /// <summary>
    /// A quest that isn't registered with the system can't be completed.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_RejectedFor_MissingQuest()
    {
        Player player = PlayerWithSlots(10);
        QuestSystem system = SystemWith();

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(CompleteQuestOutcome.UnknownQuest, result.RejectionReason());
    }

    /// <summary>
    /// A quest the player hasn't started can't be completed.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_NotStarted_ForPlayer()
    {
        Player player = PlayerWithSlots(10);
        QuestSystem system = SystemWith(QuestWith(new QuestId(1)));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(CompleteQuestOutcome.NotActive, result.RejectionReason());
    }

    /// <summary>
    /// A quest can't be handed in without the required items, and nothing changes.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_NotEnoughItems_ForRequirement()
    {
        Player player = PlayerOnQuest(new QuestId(1), 10, new ItemStack(new ItemId(40), 4));
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), [new QuestItemRequirement(new ItemId(40), 5)], []));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(CompleteQuestOutcome.RequirementsNotMet, result.RejectionReason());
        Assert.True(player.Quests.IsActive(new QuestId(1)));
        Assert.Equal(4, player.Inventory.CountOf(new ItemId(40)));
    }

    /// <summary>
    /// Completing takes the required items and leaves any extra.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_HandsIn_RequiredItems()
    {
        Player player = PlayerOnQuest(new QuestId(1), 10, new ItemStack(new ItemId(40), 7));
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), [new QuestItemRequirement(new ItemId(40), 5)], []));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        QuestCompleted completed = Assert.IsType<QuestCompleted>(result.Value);
        Assert.Equal(new ItemStack(new ItemId(40), 5), Assert.Single(completed.ItemsHandedIn));
        Assert.Equal(2, player.Inventory.CountOf(new ItemId(40)));
    }

    /// <summary>
    /// Completing marks the quest completed in the player's log.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_RecordedIn_QuestLog()
    {
        Player player = PlayerOnQuest(new QuestId(1), 10);
        QuestSystem system = SystemWith(QuestWith(new QuestId(1)));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        QuestCompleted completed = Assert.IsType<QuestCompleted>(result.Value);
        Assert.False(player.Quests.IsActive(new QuestId(1)));
        Assert.Equal(completed.At, player.Quests.LastCompleted(new QuestId(1)));
    }

    /// <summary>
    /// An item reward that drops is added to the player's inventory.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_Grants_ItemReward()
    {
        Player player = PlayerOnQuest(new QuestId(1), 10);
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50))]));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        QuestCompleted completed = Assert.IsType<QuestCompleted>(result.Value);
        Assert.Equal(new ItemStack(new ItemId(50), 1), Assert.Single(completed.ItemsGranted));
        Assert.Equal(1, player.Inventory.CountOf(new ItemId(50)));
    }

    /// <summary>
    /// A hidden drop that succeeds goes into the player's inventory.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_Grants_HiddenDrop()
    {
        Player player = PlayerOnQuest(new QuestId(1), 10);
        QuestSystem system = SystemWithRoll(0, QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50), Hidden: true, DropChance: 50)]));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        QuestCompleted completed = Assert.IsType<QuestCompleted>(result.Value);
        Assert.Equal(new ItemStack(new ItemId(50), 1), Assert.Single(completed.ItemsGranted));
        Assert.Equal(1, player.Inventory.CountOf(new ItemId(50)));
    }

    /// <summary>
    /// A drop succeeds below its drop chance and misses at it.
    /// </summary>
    [Theory]
    [InlineData(49, 1)]
    [InlineData(50, 0)]
    public async Task CompleteQuest_Drop_RollAgainstChance(int roll, int expectedCount)
    {
        Player player = PlayerOnQuest(new QuestId(1), 10);
        QuestSystem system = SystemWithRoll(roll, QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50), Hidden: true, DropChance: 50)]));

        await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(expectedCount, player.Inventory.CountOf(new ItemId(50)));
    }

    /// <summary>
    /// A drop with a 0% chance never drops, even on the lowest roll.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_Drop_ZeroChance_NeverDrops()
    {
        Player player = PlayerOnQuest(new QuestId(1), 10);
        QuestSystem system = SystemWithRoll(0, QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50), Hidden: true, DropChance: 0)]));

        await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(0, player.Inventory.CountOf(new ItemId(50)));
    }

    /// <summary>
    /// A full inventory doesn't block completion for a hidden drop.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_FullInventory_DoesNotBlockHiddenDrop()
    {
        Player player = PlayerOnQuest(new QuestId(1), 1, new ItemStack(new ItemId(60), 1));
        QuestSystem system = SystemWithRoll(0, QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50), Hidden: true, DropChance: 50)]));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        QuestCompleted completed = Assert.IsType<QuestCompleted>(result.Value);
        Assert.Empty(completed.ItemsGranted);
        Assert.Equal(new ItemStack(new ItemId(50), 1), Assert.Single(completed.ItemsOverflowed));
    }

    /// <summary>
    /// With mailbox overflow, a hidden drop that doesn't fit waits in the mailbox.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_HiddenDropOverflow_ToMailbox()
    {
        Player player = PlayerOnQuest(new QuestId(1), 1, new ItemStack(new ItemId(60), 1));
        QuestSystem system = SystemWithOverflow(
            new MailboxOverflow(), 0, QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50), Hidden: true, DropChance: 50)]));

        await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(new ItemStack(new ItemId(50), 1), Assert.Single(player.Mailbox.Items));
        Assert.Equal(0, player.Inventory.CountOf(new ItemId(50)));
    }

    /// <summary>
    /// With ground overflow, a hidden drop that doesn't fit is dropped near the player.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_HiddenDropOverflow_ToGround()
    {
        Player player = PlayerOnQuest(new QuestId(1), 1, new ItemStack(new ItemId(60), 1));
        RecordingGroundDrops ground = new();
        QuestSystem system = SystemWithOverflow(
            new GroundOverflow(ground), 0, QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50), Hidden: true, DropChance: 50)]));

        await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(new ItemStack(new ItemId(50), 1), Assert.Single(ground.Dropped));
        Assert.Empty(player.Mailbox.Items);
    }

    /// <summary>
    /// With lose overflow, a hidden drop that doesn't fit is discarded.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_HiddenDropOverflow_Lost()
    {
        Player player = PlayerOnQuest(new QuestId(1), 1, new ItemStack(new ItemId(60), 1));
        QuestSystem system = SystemWithOverflow(
            new LoseOverflow(), 0, QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50), Hidden: true, DropChance: 50)]));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        Assert.IsType<QuestCompleted>(result.Value);
        Assert.Equal(0, player.Inventory.CountOf(new ItemId(50)));
        Assert.Empty(player.Mailbox.Items);
    }

    /// <summary>
    /// Experience rewards are added up and given to the player.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_Grants_Experience()
    {
        Player player = PlayerOnQuest(new QuestId(1), 10);
        QuestSystem system = SystemWith(QuestWith(
            new QuestId(1), [], [new ExperienceReward(100), new ExperienceReward(150)]));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        QuestCompleted completed = Assert.IsType<QuestCompleted>(result.Value);
        Assert.Equal(250, completed.Experience);
        Assert.Equal(250, player.Experience);
    }

    /// <summary>
    /// Enough experience from a quest raises the player's level.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_Experience_RaisesLevel()
    {
        Player player = PlayerOnQuest(new QuestId(1), 10);
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), [], [new ExperienceReward(300)]));

        await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(3, player.Level);
    }

    /// <summary>
    /// With no room for a listed item reward, the quest can't be handed in, and nothing changes.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_FullInventory_ForItemReward()
    {
        Player player = PlayerOnQuest(new QuestId(1), 1, new ItemStack(new ItemId(60), 1));
        QuestSystem system = SystemWith(QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50))]));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(CompleteQuestOutcome.InventoryFull, result.RejectionReason());
        Assert.True(player.Quests.IsActive(new QuestId(1)));
        Assert.Equal(1, player.Inventory.CountOf(new ItemId(60)));
    }

    /// <summary>
    /// A listed reward needs room even when its roll would miss, so a full inventory can't be used to fish for drops.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_FullInventory_ForListedChanceReward()
    {
        Player player = PlayerOnQuest(new QuestId(1), 1, new ItemStack(new ItemId(60), 1));
        QuestSystem system = SystemWithRoll(
            99, QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50), DropChance: 50)]));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        Assert.Equal(CompleteQuestOutcome.InventoryFull, result.RejectionReason());
    }

    /// <summary>
    /// A listed reward whose roll misses isn't given, but the quest still completes.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_ListedChanceReward_MissedRoll()
    {
        Player player = PlayerOnQuest(new QuestId(1), 10);
        QuestSystem system = SystemWithRoll(
            99, QuestWith(new QuestId(1), [], [new ItemReward(new ItemId(50), DropChance: 50)]));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        QuestCompleted completed = Assert.IsType<QuestCompleted>(result.Value);
        Assert.Empty(completed.ItemsGranted);
        Assert.Equal(0, player.Inventory.CountOf(new ItemId(50)));
    }

    /// <summary>
    /// Handing in items frees their slot, which the reward can then use.
    /// </summary>
    [Fact]
    public async Task CompleteQuest_HandedInItems_FreeRoomForReward()
    {
        Player player = PlayerOnQuest(new QuestId(1), 1, new ItemStack(new ItemId(40), 5));
        QuestSystem system = SystemWith(QuestWith(
            new QuestId(1),
            [new QuestItemRequirement(new ItemId(40), 5)],
            [new ItemReward(new ItemId(50))]));

        CompleteQuestResult result = await system.CompleteQuest(player, new QuestId(1));

        Assert.IsType<QuestCompleted>(result.Value);
        Assert.Equal(0, player.Inventory.CountOf(new ItemId(40)));
        Assert.Equal(1, player.Inventory.CountOf(new ItemId(50)));
    }
}
