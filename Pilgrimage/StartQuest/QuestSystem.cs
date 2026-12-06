namespace Pilgrimage;

/// <param name="overflow">What happens to hidden drops that don't fit: mailbox, ground or lost.</param>
public sealed class QuestSystem(
    IEnumerable<Quest> quests,
    TimeProvider clock,
    IRandomSource random,
    IOverflowHandler overflow)
{
    private readonly Dictionary<QuestId, Quest> _quests = quests.ToDictionary(quest => quest.Id);

    public Task<StartQuestResult> StartQuest(Player player, QuestId questId)
    {
        if (!_quests.TryGetValue(questId, out Quest? quest))
        {
            return Rejected(StartQuestOutcome.UnknownQuest);
        }

        if (player.Quests.IsActive(questId))
        {
            return Rejected(StartQuestOutcome.AlreadyActive);
        }

        if (!PrerequisiteRules.AllMet(quest, player))
        {
            return Rejected(StartQuestOutcome.PrerequisitesNotMet);
        }

        DateTimeOffset now = clock.GetUtcNow();
        if (!RepeatRules.IsAvailable(quest.Repeatable, player.Quests.LastCompleted(questId), now))
        {
            return Rejected(StartQuestOutcome.NotAvailable);
        }

        IReadOnlyList<ItemStack> upfrontItems = quest.UpfrontItems
            .Select(item => new ItemStack(item.Id, item.Count))
            .ToList();

        if (!player.Inventory.HasRoomFor(upfrontItems))
        {
            return Rejected(StartQuestOutcome.InventoryFull);
        }

        QuestStarted started = new(questId, now);

        // No persistence yet: applied directly. When saving is added, save `started` first, then apply.
        player.Quests.Apply(started);
        player.Inventory.Add(upfrontItems);

        return Task.FromResult<StartQuestResult>(started);
    }

    public Task<CompleteQuestResult> CompleteQuest(Player player, QuestId questId)
    {
        if (!_quests.TryGetValue(questId, out Quest? quest))
        {
            return Rejected(CompleteQuestOutcome.UnknownQuest);
        }

        if (!player.Quests.IsActive(questId))
        {
            return Rejected(CompleteQuestOutcome.NotActive);
        }

        IReadOnlyList<ItemStack> handedIn = quest.Requirements
            .OfType<QuestItemRequirement>()
            .GroupBy(requirement => requirement.Item)
            .Select(group => new ItemStack(group.Key, group.Sum(requirement => requirement.Count)))
            .ToList();

        if (handedIn.Any(stack => player.Inventory.CountOf(stack.Item) < stack.Count))
        {
            return Rejected(CompleteQuestOutcome.RequirementsNotMet);
        }

        IReadOnlyList<ItemReward> itemRewards = quest.Rewards.OfType<ItemReward>().ToList();

        // Listed rewards need room up front, before rolling, so a full inventory can't be used to fish for drops.
        IReadOnlyList<ItemStack> listed = itemRewards
            .Where(reward => !reward.Hidden)
            .Select(reward => new ItemStack(reward.Item, reward.Count))
            .ToList();

        if (!player.Inventory.CanExchange(handedIn, listed))
        {
            return Rejected(CompleteQuestOutcome.InventoryFull);
        }

        // Every reward is rolled exactly once. Hidden ones never block completion, so there's nothing to retry for.
        IReadOnlyList<ItemReward> dropped = itemRewards
            .Where(reward => random.Next(100) < reward.DropChance)
            .ToList();

        IReadOnlyList<ItemStack> listedDrops = dropped
            .Where(reward => !reward.Hidden)
            .Select(reward => new ItemStack(reward.Item, reward.Count))
            .ToList();

        IReadOnlyList<ItemStack> hiddenDrops = dropped
            .Where(reward => reward.Hidden)
            .Select(reward => new ItemStack(reward.Item, reward.Count))
            .ToList();

        int experience = quest.Rewards.OfType<ExperienceReward>().Sum(reward => reward.Experience);

        // No persistence yet: applied directly. When saving is added, decide everything first, save, then apply.
        player.Inventory.Exchange(handedIn, listedDrops);

        List<ItemStack> granted = new(listedDrops);
        List<ItemStack> overflowed = new();

        foreach (ItemStack drop in hiddenDrops)
        {
            if (player.Inventory.HasRoomFor([drop]))
            {
                player.Inventory.Add([drop]);
                granted.Add(drop);
            }
            else
            {
                overflowed.Add(drop);
            }
        }

        if (overflowed.Count > 0)
        {
            overflow.Handle(player, overflowed);
        }

        player.GainExperience(experience);

        QuestCompleted completed = new(questId, clock.GetUtcNow(), handedIn, granted, overflowed, experience);
        player.Quests.Apply(completed);

        return Task.FromResult<CompleteQuestResult>(completed);
    }

    private static Task<StartQuestResult> Rejected(StartQuestOutcome reason) =>
        Task.FromResult<StartQuestResult>(new QuestRejected(reason));

    private static Task<CompleteQuestResult> Rejected(CompleteQuestOutcome reason) =>
        Task.FromResult<CompleteQuestResult>(new CompleteRejected(reason));
}
