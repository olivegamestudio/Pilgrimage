namespace Pilgrimage;

public sealed class SystemRandomSource(Random random) : IRandomSource
{
    public int Next(int maxExclusive) => random.Next(maxExclusive);
}
