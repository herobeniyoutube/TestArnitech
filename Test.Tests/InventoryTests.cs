using NUnit.Framework;
using Test;

namespace Test.Tests;

public class InventoryTests
{
    [Test]
    public void AddItem_SumsWeight_ForDuplicateNames()
    {
        var inventory = new Inventory();

        inventory.AddItem(new Item("Sword", 10));
        inventory.AddItem(new Item("sword", 5));

        var items = inventory.FindItems("sword").ToList();

        Assert.That(items, Has.Count.EqualTo(1));
        Assert.That(items[0].Weight, Is.EqualTo(15));
    }

    [Test]
    public void AddItem_Throws_WhenMaxWeightExceeded()
    {
        var inventory = new Inventory();

        inventory.AddItem(new Item("Stone", 60));
        inventory.AddItem(new Item("Wood", 40));

        Assert.Throws<ArgumentException>(() => inventory.AddItem(new Item("Gold", 1)));
    }

    [Test]
    public void FindItems_ReturnsMatches_BySubstring()
    {
        var inventory = new Inventory();

        inventory.AddItem(new Item("Health Potion", 1));
        inventory.AddItem(new Item("Mana Potion", 1));
        inventory.AddItem(new Item("Sword", 5));

        var items = inventory.FindItems("potion").ToList();

        Assert.That(items, Has.Count.EqualTo(2));
        Assert.That(items, Has.Exactly(1).Matches<Item>(i => i.Name == "Health Potion"));
        Assert.That(items, Has.Exactly(1).Matches<Item>(i => i.Name == "Mana Potion"));
    }

    [Test]
    public void RemoveItem_RemovesStackedWeights_InOrder()
    {
        var inventory = new Inventory();

        inventory.AddItem(new Item("Arrow", 2));
        inventory.AddItem(new Item("Arrow", 3));

        var removed = inventory.RemoveItem(new Item("Arrow", 0));
        Assert.That(removed, Is.False);
        Assert.That(inventory.FindItems("arrow").Single().Weight, Is.EqualTo(2));

        removed = inventory.RemoveItem(new Item("Arrow", 0));
        Assert.That(removed, Is.True);
        Assert.That(inventory.FindItems("arrow"), Is.Empty);
    }

    [Test]
    public void Items_ReturnsSummedWeights()
    {
        var inventory = new Inventory();

        inventory.AddItem(new Item("Gem", 4));
        inventory.AddItem(new Item("Gem", 6));

        var items = inventory.Items.ToList();
        Assert.That(items, Has.Count.EqualTo(1));
        Assert.That(items[0].Weight, Is.EqualTo(10));
    }

    [Test]
    public void FindItems_Throws_WhenWordIsNull()
    {
        var inventory = new Inventory();

        Assert.Throws<ArgumentNullException>(() => inventory.FindItems(null!));
    }
}
