namespace Pilgrimage;

/// <summary>Records what has happened to a player's quests. Makes no decisions.</summary>
public class QuestLog
{
    private readonly Dictionary<QuestId, QuestProgress> _entries = new();

    public bool IsActive(QuestId quest) =>
        _entries.TryGetValue(quest, out QuestProgress? progress) && progress.Status == QuestStatus.Active;

    public bool HasCompleted(QuestId quest) => LastCompleted(quest) is not null;

    public DateTimeOffset? LastCompleted(QuestId quest) =>
        _entries.TryGetValue(quest, out QuestProgress? progress) ? progress.LastCompleted : null;

    public void Apply(QuestStarted change) =>
        _entries[change.Quest] = new(QuestStatus.Active, change.At, LastCompleted(change.Quest));

    public void Apply(QuestCompleted change) =>
        _entries[change.Quest] = _entries.TryGetValue(change.Quest, out QuestProgress? progress)
            ? progress with { Status = QuestStatus.Completed, LastCompleted = change.At }
            : new(QuestStatus.Completed, change.At, change.At);
}
