namespace Pilgrimage;

/// <summary>
/// Levels from a table of total-experience thresholds. Entry 0 is level 1 and must be 0.
/// </summary>
public sealed class LevelTable(IEnumerable<int> thresholds) : ILevelProgression
{
    private readonly int[] _thresholds = Validate(thresholds.ToArray());

    /// <summary>
    /// 20 levels. Each level needs 100 more experience than the last step:
    /// level 2 at 100, level 3 at 300, level 4 at 600, level 5 at 1,000, up to level 20 at 19,000.
    /// </summary>
    public static LevelTable Default { get; } =
        new(Enumerable.Range(1, 20).Select(level => 50 * (level - 1) * level));

    public int MaxLevel => _thresholds.Length;

    public int LevelFor(int experience)
    {
        int level = 1;

        while (level < _thresholds.Length && experience >= _thresholds[level])
        {
            level++;
        }

        return level;
    }

    public int ExperienceFor(int level)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, MaxLevel);

        return _thresholds[level - 1];
    }

    private static int[] Validate(int[] thresholds)
    {
        if (thresholds.Length == 0 || thresholds[0] != 0)
        {
            throw new ArgumentException("The first threshold (level 1) must be 0.", nameof(thresholds));
        }

        for (int index = 1; index < thresholds.Length; index++)
        {
            if (thresholds[index] <= thresholds[index - 1])
            {
                throw new ArgumentException("Thresholds must increase with each level.", nameof(thresholds));
            }
        }

        return thresholds;
    }
}
