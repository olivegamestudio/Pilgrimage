namespace Pilgrimage;

/// <summary>
/// Decides whether a player meets a quest's prerequisites.
/// </summary>
public static class PrerequisiteRules
{
    public static bool AllMet(Quest quest, Player player) =>
        quest.PreRequisites.All(prerequisite => IsMet(prerequisite, player));

    public static bool IsMet(PreRequisite prerequisite, Player player) => prerequisite switch
    {
        QuestPreRequisite required => player.Quests.HasCompleted(required.Quest),
        PlayerLevelPreRequisite minimum => player.Level >= minimum.Level,
        _ => throw new NotSupportedException($"Unknown prerequisite {prerequisite.GetType().Name}."),
    };
}
