
using static Pilgrimage.Tests.InventoryTestFactory;

namespace Pilgrimage.Tests;

public sealed class MailboxTests
{
    /// <summary>
    /// Delivered items wait in the mailbox.
    /// </summary>
    [Fact]
    public void Deliver_KeepsItems()
    {
        Mailbox mailbox = new();

        mailbox.Deliver([new ItemStack(new ItemId(1), 1), new ItemStack(new ItemId(2), 3)]);

        Assert.Equal(2, mailbox.Items.Count);
    }

    /// <summary>
    /// Claiming moves everything that fits into the inventory and empties those entries.
    /// </summary>
    [Fact]
    public void ClaimInto_MovesItemsThatFit()
    {
        Mailbox mailbox = new();
        mailbox.Deliver([new ItemStack(new ItemId(1), 1)]);
        Inventory inventory = InventoryWith(10, 1);

        IReadOnlyList<ItemStack> claimed = mailbox.ClaimInto(inventory);

        Assert.Equal(new ItemStack(new ItemId(1), 1), Assert.Single(claimed));
        Assert.Equal(1, inventory.CountOf(new ItemId(1)));
        Assert.Empty(mailbox.Items);
    }

    /// <summary>
    /// Items that don't fit stay in the mailbox for later.
    /// </summary>
    [Fact]
    public void ClaimInto_LeavesItemsThatDoNotFit()
    {
        Mailbox mailbox = new();
        mailbox.Deliver([new ItemStack(new ItemId(1), 1), new ItemStack(new ItemId(2), 1)]);
        Inventory inventory = InventoryWith(10, 1);

        mailbox.ClaimInto(inventory);

        Assert.Equal(new ItemStack(new ItemId(2), 1), Assert.Single(mailbox.Items));
    }
}
