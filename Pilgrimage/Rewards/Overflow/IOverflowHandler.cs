namespace Pilgrimage;

/// <summary>
/// Decides what happens to reward items that don't fit in the player's inventory.
/// </summary>
public interface IOverflowHandler
{
    void Handle(Player player, IReadOnlyList<ItemStack> items);
}
