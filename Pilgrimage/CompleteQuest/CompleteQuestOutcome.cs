namespace Pilgrimage;

public enum CompleteQuestOutcome
{
    /// <summary>
    /// The quest was not registered.
    /// </summary>
    UnknownQuest,

    /// <summary>
    /// The player doesn't have this quest active.
    /// </summary>
    NotActive,

    /// <summary>
    /// The player doesn't hold the items the quest requires.
    /// </summary>
    RequirementsNotMet,

    /// <summary>
    /// The player has no room for the quest's listed item rewards.
    /// </summary>
    InventoryFull,
}
