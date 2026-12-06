namespace Pilgrimage;

public sealed record Quest(
    QuestId Id,
    IReadOnlyList<Requirement> Requirements,
    IReadOnlyList<PreRequisite> PreRequisites,
    IReadOnlyList<Reward> Rewards,
    IReadOnlyList<UpfrontItem> UpfrontItems,
    RepeatableRule Repeatable,
    Giver Giver,
    Giver? HandIn)
{
    public bool Equals(Quest? other) => other is not null && Id == other.Id;
    public override int GetHashCode() => Id.GetHashCode();
}