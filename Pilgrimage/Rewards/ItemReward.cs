namespace Pilgrimage;

/// <summary>
/// An item given on completion.
/// </summary>
/// <param name="Hidden">
/// False (the default): listed on the quest, so the player knows about it before handing in. It needs room
/// in the inventory before the quest can be completed, whatever its drop chance.
/// True: a secret. The player only finds out about it if it drops, when it appears in the completion result.
/// It never blocks completion; if it drops and doesn't fit, it goes to the quest system's overflow.
/// </param>
/// <param name="DropChance">Percentage chance from 0 to 100. 100 (the default) always drops.</param>
public sealed record ItemReward(ItemId Item, bool Hidden = false, int DropChance = 100, int Count = 1) : Reward;
