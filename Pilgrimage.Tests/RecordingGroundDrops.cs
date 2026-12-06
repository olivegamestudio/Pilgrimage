namespace Pilgrimage.Tests;

/// <summary>
/// Records what was dropped on the ground, instead of placing it in a world.
/// </summary>
internal sealed class RecordingGroundDrops : IGroundDrops
{
    public List<ItemStack> Dropped { get; } = new();

    public void DropNear(Player player, IReadOnlyList<ItemStack> items) => Dropped.AddRange(items);
}
