namespace Pilgrimage.Tests;

public sealed class LevelTableTests
{
    /// <summary>
    /// With no experience, a player is level 1.
    /// </summary>
    [Fact]
    public void LevelFor_NoExperience_IsLevelOne()
    {
        Assert.Equal(1, LevelTable.Default.LevelFor(0));
    }

    /// <summary>
    /// A level is reached exactly at its threshold, not one point before.
    /// </summary>
    [Theory]
    [InlineData(99, 1)]
    [InlineData(100, 2)]
    [InlineData(299, 2)]
    [InlineData(300, 3)]
    [InlineData(1000, 5)]
    public void LevelFor_DefaultTable_ReachesLevelAtThreshold(int experience, int expectedLevel)
    {
        Assert.Equal(expectedLevel, LevelTable.Default.LevelFor(experience));
    }

    /// <summary>
    /// Experience beyond the last threshold stays at the maximum level.
    /// </summary>
    [Fact]
    public void LevelFor_BeyondLastThreshold_StaysAtMaxLevel()
    {
        Assert.Equal(20, LevelTable.Default.LevelFor(1_000_000));
    }

    /// <summary>
    /// A custom table replaces the defaults.
    /// </summary>
    [Fact]
    public void LevelFor_CustomTable_UsesItsThresholds()
    {
        LevelTable table = new([0, 10, 20]);

        Assert.Equal(2, table.LevelFor(10));
        Assert.Equal(3, table.MaxLevel);
    }

    /// <summary>
    /// The experience needed for each level comes straight from the table.
    /// </summary>
    [Fact]
    public void ExperienceFor_ReturnsThreshold()
    {
        Assert.Equal(0, LevelTable.Default.ExperienceFor(1));
        Assert.Equal(600, LevelTable.Default.ExperienceFor(4));
    }

    /// <summary>
    /// A table that doesn't start at 0 is rejected.
    /// </summary>
    [Fact]
    public void Constructor_FirstThresholdNotZero_Throws()
    {
        Assert.Throws<ArgumentException>(() => new LevelTable([10, 20]));
    }

    /// <summary>
    /// A table whose thresholds don't increase is rejected.
    /// </summary>
    [Fact]
    public void Constructor_ThresholdsNotIncreasing_Throws()
    {
        Assert.Throws<ArgumentException>(() => new LevelTable([0, 100, 100]));
    }
}
