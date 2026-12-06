namespace Pilgrimage;

/// <summary>
/// Drops items that don't fit on the ground near the player. The game supplies how.
/// </summary>
public sealed class GroundOverflow(IGroundDrops ground) : IOverflowHandler
{
    public void Handle(Player player, IReadOnlyList<ItemStack> items) => ground.DropNear(player, items);
}

/// <summary>
/// Implemented by the game: places items in the world near a player.
/// </summary>
public interface IGroundDrops
{
    void DropNear(Player player, IReadOnlyList<ItemStack> items);
}
