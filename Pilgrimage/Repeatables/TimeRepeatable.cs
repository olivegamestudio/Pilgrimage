namespace Pilgrimage;

public sealed record DailyReset(TimeOnly ResetTime, string TimeZoneId) : RepeatableRule;
