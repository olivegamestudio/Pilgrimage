using static Pilgrimage.Tests.InventoryTestFactory;

namespace Pilgrimage.Tests;

public class InventoryTests
{
    /// <summary>
    /// Adding an item merges it into an existing slot of the same item instead of using a new slot.
    /// </summary>
    [Fact]
    public void Add_MergesIntoExistingSlot_OfSameItem()
    {
        Inventory inventory = InventoryWith(10, 2);
        inventory.Add([new ItemStack(new ItemId(1), 4)]);

        inventory.Add([new ItemStack(new ItemId(1), 5)]);

        Assert.Collection(
            inventory.Bags[0].Slots,
            slot => Assert.Equal(new ItemStack(new ItemId(1), 9), slot),
            slot => Assert.Null(slot));
    }

    /// <summary>
    /// When a slot reaches its stack size, the rest goes into a new slot.
    /// </summary>
    [Fact]
    public void Add_MergesUpToStackSize_ThenUsesNewSlot()
    {
        Inventory inventory = InventoryWith(10, 2);
        inventory.Add([new ItemStack(new ItemId(1), 7)]);

        inventory.Add([new ItemStack(new ItemId(1), 5)]);

        Assert.Collection(
            inventory.Bags[0].Slots,
            slot => Assert.Equal(new ItemStack(new ItemId(1), 10), slot),
            slot => Assert.Equal(new ItemStack(new ItemId(1), 2), slot));
    }

    /// <summary>
    /// Different items never share a slot.
    /// </summary>
    [Fact]
    public void Add_DifferentItems_UseSeparateSlots()
    {
        Inventory inventory = InventoryWith(10, 2);

        inventory.Add([new ItemStack(new ItemId(1), 1), new ItemStack(new ItemId(2), 1)]);

        Assert.Equal(0, inventory.Bags[0].EmptySlots);
        Assert.Equal(1, inventory.CountOf(new ItemId(1)));
        Assert.Equal(1, inventory.CountOf(new ItemId(2)));
    }

    /// <summary>
    /// Items spill over into the next bag when the first is full.
    /// </summary>
    [Fact]
    public void Add_SpillsIntoNextBag()
    {
        Inventory inventory = InventoryWith(5, 1, 1);

        inventory.Add([new ItemStack(new ItemId(1), 8)]);

        Assert.Equal(new ItemStack(new ItemId(1), 5), inventory.Bags[0].Slots[0]);
        Assert.Equal(new ItemStack(new ItemId(1), 3), inventory.Bags[1].Slots[0]);
    }

    /// <summary>
    /// Room in an existing stack counts, even when there are no empty slots.
    /// </summary>
    [Fact]
    public void HasRoomFor_PartlyFilledStack_WithNoEmptySlots()
    {
        Inventory inventory = InventoryWith(10, 1);
        inventory.Add([new ItemStack(new ItemId(1), 6)]);

        Assert.True(inventory.HasRoomFor([new ItemStack(new ItemId(1), 4)]));
        Assert.False(inventory.HasRoomFor([new ItemStack(new ItemId(1), 5)]));
    }

    /// <summary>
    /// A set of items is checked as a whole: each may fit alone, but not together.
    /// </summary>
    [Fact]
    public void HasRoomFor_SetThatDoesNotFitTogether_IsFalse()
    {
        Inventory inventory = InventoryWith(10, 1);

        Assert.True(inventory.HasRoomFor([new ItemStack(new ItemId(1), 1)]));
        Assert.True(inventory.HasRoomFor([new ItemStack(new ItemId(2), 1)]));
        Assert.False(inventory.HasRoomFor([new ItemStack(new ItemId(1), 1), new ItemStack(new ItemId(2), 1)]));
    }

    /// <summary>
    /// An inventory with no bags has no room.
    /// </summary>
    [Fact]
    public void HasRoomFor_NoBags_IsFalse()
    {
        Inventory inventory = InventoryWith(10);

        Assert.False(inventory.HasRoomFor([new ItemStack(new ItemId(1), 1)]));
    }

    /// <summary>
    /// Adding more than fits throws and leaves the inventory unchanged.
    /// </summary>
    [Fact]
    public void Add_WithoutRoom_ThrowsAndChangesNothing()
    {
        Inventory inventory = InventoryWith(10, 1);

        Assert.Throws<InvalidOperationException>(() =>
            inventory.Add([new ItemStack(new ItemId(1), 1), new ItemStack(new ItemId(2), 1)]));

        Assert.Equal(1, inventory.Bags[0].EmptySlots);
    }

    /// <summary>
    /// Removing items reduces stacks and frees slots that reach zero.
    /// </summary>
    [Fact]
    public void Remove_EmptiesSlotsThatReachZero()
    {
        Inventory inventory = InventoryWith(5, 2);
        inventory.Add([new ItemStack(new ItemId(1), 7)]);

        inventory.Remove([new ItemStack(new ItemId(1), 2)]);

        Assert.Equal(5, inventory.CountOf(new ItemId(1)));
        Assert.Equal(1, inventory.Bags[0].EmptySlots);
    }

    /// <summary>
    /// Removing more than is held throws and leaves the inventory unchanged.
    /// </summary>
    [Fact]
    public void Remove_MoreThanHeld_ThrowsAndChangesNothing()
    {
        Inventory inventory = InventoryWith(10, 1);
        inventory.Add([new ItemStack(new ItemId(1), 3)]);

        Assert.Throws<InvalidOperationException>(() => inventory.Remove([new ItemStack(new ItemId(1), 4)]));

        Assert.Equal(3, inventory.CountOf(new ItemId(1)));
    }

    /// <summary>
    /// Exchanging takes items out before putting new ones in, so a freed slot can be reused.
    /// </summary>
    [Fact]
    public void Exchange_FreedSlot_TakesNewItem()
    {
        Inventory inventory = InventoryWith(10, 1);
        inventory.Add([new ItemStack(new ItemId(1), 3)]);

        inventory.Exchange([new ItemStack(new ItemId(1), 3)], [new ItemStack(new ItemId(2), 1)]);

        Assert.Equal(0, inventory.CountOf(new ItemId(1)));
        Assert.Equal(1, inventory.CountOf(new ItemId(2)));
    }

    /// <summary>
    /// Checking an exchange never changes the inventory, whatever the answer.
    /// </summary>
    [Fact]
    public void CanExchange_LeavesInventoryUnchanged()
    {
        Inventory inventory = InventoryWith(10, 1);
        inventory.Add([new ItemStack(new ItemId(1), 3)]);

        Assert.True(inventory.CanExchange([new ItemStack(new ItemId(1), 3)], [new ItemStack(new ItemId(2), 1)]));
        Assert.False(inventory.CanExchange([new ItemStack(new ItemId(1), 1)], [new ItemStack(new ItemId(2), 1)]));
        Assert.Equal(new ItemStack(new ItemId(1), 3), inventory.Bags[0].Slots[0]);
    }
}
