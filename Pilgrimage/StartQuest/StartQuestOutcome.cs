namespace Pilgrimage;

public enum StartQuestOutcome
{
    /// <summary>
    /// The quest was not registered.
    /// </summary>
    UnknownQuest,

    /// <summary>
    /// The player already has this quest active.
    /// </summary>
    AlreadyActive,

    /// <summary>
    /// The player doesn't meet the quest's prerequisites (an earlier quest, or a minimum level).
    /// </summary>
    PrerequisitesNotMet,

    /// <summary>
    /// The player has completed the quest and it can't be repeated yet, or at all.
    /// </summary>
    NotAvailable,

    /// <summary>
    /// The player has no room for the items the quest hands over on start.
    /// </summary>
    InventoryFull,
}
