namespace Pilgrimage.Tests;

internal static class CompleteQuestResultExtensions
{
    /// <summary>
    /// Returns the rejection reason, or null if the quest completed.
    /// </summary>
    public static CompleteQuestOutcome? RejectionReason(this CompleteQuestResult result) => result switch
    {
        CompleteRejected rejected => rejected.Reason,
        QuestCompleted => null,
    };
}
