namespace Pilgrimage.Tests;

internal static class StartQuestResultExtensions
{
    /// <summary>
    /// Returns the rejection reason, or null if the quest started.
    /// </summary>
    public static StartQuestOutcome? RejectionReason(this StartQuestResult result) => result switch
    {
        QuestRejected rejected => rejected.Reason,
        QuestStarted => null,
    };
}
