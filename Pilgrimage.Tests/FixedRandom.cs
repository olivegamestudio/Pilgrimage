namespace Pilgrimage.Tests;

/// <summary>
/// A random source that always returns the same roll.
/// </summary>
internal sealed class FixedRandom(int roll) : IRandomSource
{
    public int Next(int maxExclusive) => roll;
}
