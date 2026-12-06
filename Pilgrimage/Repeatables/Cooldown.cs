namespace Pilgrimage;

public sealed record Cooldown(TimeSpan Interval) : RepeatableRule;
