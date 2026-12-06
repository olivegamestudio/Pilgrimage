namespace Pilgrimage;

/// <summary>
/// Sends items that don't fit to the player's mailbox, to claim later.
/// </summary>
public sealed class MailboxOverflow : IOverflowHandler
{
    public void Handle(Player player, IReadOnlyList<ItemStack> items) => player.Mailbox.Deliver(items);
}
