namespace Pilgrimage;

public interface IRandomSource
{
    /// <summary>
    /// Returns a value from 0 up to, but not including, <paramref name="maxExclusive"/>.
    /// </summary>
    int Next(int maxExclusive);
}
