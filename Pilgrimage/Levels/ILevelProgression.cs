namespace Pilgrimage;

/// <summary>
/// Maps experience to levels.
/// </summary>
public interface ILevelProgression
{
    int MaxLevel { get; }

    /// <summary>
    /// The level reached with this much experience, from 1 up to <see cref="MaxLevel"/>.
    /// </summary>
    int LevelFor(int experience);

    /// <summary>
    /// The total experience needed to reach <paramref name="level"/>.
    /// </summary>
    int ExperienceFor(int level);
}
