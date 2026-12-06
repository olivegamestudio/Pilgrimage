namespace Pilgrimage;

public sealed record QuestProgress(QuestStatus Status,
    DateTimeOffset StartTime, DateTimeOffset? LastCompleted);
