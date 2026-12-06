namespace Pilgrimage;

public class Player(QuestLog quests, IItemContainer inventory, ILevelProgression levels)
{
    public int Experience { get; private set; }

    /// <summary>
    /// Worked out from <see cref="Experience"/>, so changing the level table changes levels too.
    /// </summary>
    public int Level => levels.LevelFor(Experience);

    public QuestLog Quests { get; } = quests;

    public IItemContainer Inventory { get; } = inventory;

    public Mailbox Mailbox { get; } = new();

    public void GainExperience(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Experience += amount;
    }
}
