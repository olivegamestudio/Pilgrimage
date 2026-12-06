namespace Pilgrimage;

/// <summary>
/// Decides whether a quest can be started again after it was completed.
/// </summary>
public static class RepeatRules
{
    /// <param name="lastCompleted">When the player last completed the quest, or null if never.</param>
    public static bool IsAvailable(RepeatableRule rule, DateTimeOffset? lastCompleted, DateTimeOffset now)
    {
        if (lastCompleted is not DateTimeOffset last)
        {
            return true;
        }

        return rule switch
        {
            NotRepeatable => false,
            Cooldown cooldown => now - last >= cooldown.Interval,
            DailyReset daily => last < MostRecentReset(daily, now),
            _ => throw new NotSupportedException($"Unknown repeat rule {rule.GetType().Name}."),
        };
    }

    /// <summary>
    /// The latest reset at or before <paramref name="now"/>, in the reset's own time zone.
    /// </summary>
    private static DateTimeOffset MostRecentReset(DailyReset daily, DateTimeOffset now)
    {
        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(daily.TimeZoneId);
        DateTime today = TimeZoneInfo.ConvertTime(now, zone).Date;

        DateTimeOffset todaysReset = ResetOn(today, daily.ResetTime, zone);
        return todaysReset <= now ? todaysReset : ResetOn(today.AddDays(-1), daily.ResetTime, zone);
    }

    private static DateTimeOffset ResetOn(DateTime date, TimeOnly resetTime, TimeZoneInfo zone)
    {
        DateTime local = date.Date + resetTime.ToTimeSpan();
        return new DateTimeOffset(local, zone.GetUtcOffset(local));
    }
}
