namespace Pilgrimage;

/// <summary>
/// Discards items that don't fit.
/// </summary>
public sealed class LoseOverflow : IOverflowHandler
{
    public void Handle(Player player, IReadOnlyList<ItemStack> items)
    {
    }
}
