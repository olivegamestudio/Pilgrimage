using static Pilgrimage.Tests.QuestTestFactory;

namespace Pilgrimage.Tests;

public sealed class PlayerTests
{
    /// <summary>
    /// A new player starts with no experience at level 1.
    /// </summary>
    [Fact]
    public void NewPlayer_StartsAtLevelOne()
    {
        Player player = PlayerWithSlots(1);

        Assert.Equal(0, player.Experience);
        Assert.Equal(1, player.Level);
    }

    /// <summary>
    /// Gained experience adds up and can raise several levels at once.
    /// </summary>
    [Fact]
    public void GainExperience_AddsUp_AndRaisesLevels()
    {
        Player player = PlayerWithSlots(1);

        player.GainExperience(250);
        player.GainExperience(400);

        Assert.Equal(650, player.Experience);
        Assert.Equal(4, player.Level);
    }

    /// <summary>
    /// Experience can't be negative.
    /// </summary>
    [Fact]
    public void GainExperience_Negative_Throws()
    {
        Player player = PlayerWithSlots(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => player.GainExperience(-1));
    }
}
