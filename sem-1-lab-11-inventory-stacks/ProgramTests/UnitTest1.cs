using NUnit.Framework;

namespace lab11.Tests;

// ═══════════════════════════════════════════════════════════════
//  ItemStack — операторы и ToString
// ═══════════════════════════════════════════════════════════════
[TestFixture]
public class ItemStackTests
{
    [Test]
    public void OperatorEqual_SameTypeSameQuantity_ReturnsTrue()
    {
        var a = new ItemStack(new Stone(), 5);
        var b = new ItemStack(new Stone(), 5);
        Assert.That(a == b, Is.True);
    }

    [Test]
    public void OperatorEqual_SameTypeDifferentQuantity_ReturnsFalse()
    {
        var a = new ItemStack(new Stone(), 5);
        var b = new ItemStack(new Stone(), 3);
        Assert.That(a == b, Is.False);
    }

    [Test]
    public void OperatorEqual_DifferentTypes_Throws()
    {
        var a = new ItemStack(new Stone(), 5);
        var b = new ItemStack(new Torch(), 5);
        Assert.Throws<ArgumentException>(() => { _ = a == b; });
    }

    [Test]
    public void OperatorNotEqual_SameTypeDifferentQuantity_ReturnsTrue()
    {
        var a = new ItemStack(new Stone(), 5);
        var b = new ItemStack(new Stone(), 3);
        Assert.That(a != b, Is.True);
    }

    [Test]
    public void ToString_ReturnsFormattedString()
    {
        var stack = new ItemStack(new IronIngot(), 7);
        Assert.That(stack.ToString(), Is.EqualTo("Iron Ingot x7"));
    }
}

// ═══════════════════════════════════════════════════════════════
//  Inventory.AddItem
// ═══════════════════════════════════════════════════════════════
[TestFixture]
public class InventoryAddItemTests
{
    private static Inventory Empty() => new Inventory(new List<ItemStack>());

    [Test]
    public void AddItem_NullItem_Throws()
    {
        var inv = Empty();
        Assert.Throws<ArgumentException>(() => inv.AddItem(new ItemStack(null, 5)));
    }

    [Test]
    public void AddItem_ZeroQuantity_Throws()
    {
        var inv = Empty();
        Assert.Throws<ArgumentException>(() => inv.AddItem(new ItemStack(new Stone(), 0)));
    }

    [Test]
    public void AddItem_NegativeQuantity_Throws()
    {
        var inv = Empty();
        Assert.Throws<ArgumentException>(() => inv.AddItem(new ItemStack(new Stone(), -1)));
    }

    [Test]
    public void AddItem_WithinMaxQuantity_AddsSingleStack()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Stone(), 5));
        Assert.That(inv.InventoryToString(), Is.EqualTo("0. Stone x5"));
    }

    [Test]
    public void AddItem_ExactMaxQuantity_AddsSingleStack()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Torch(), 99));
        Assert.That(inv.InventoryToString(), Is.EqualTo("0. Torch x99"));
    }

    [Test]
    public void AddItem_OverMaxQuantity_SplitsIntoTwoStacks()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Stone(), 1000)); // max 999
        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(2));
        Assert.That(lines[0], Is.EqualTo("0. Stone x999"));
        Assert.That(lines[1], Is.EqualTo("1. Stone x1"));
    }

    [Test]
    public void AddItem_MassiveQuantity_SplitsIntoThreeStacks()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Torch(), 250)); // max 99
        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(3));
        Assert.That(lines[0], Is.EqualTo("0. Torch x99"));
        Assert.That(lines[1], Is.EqualTo("1. Torch x99"));
        Assert.That(lines[2], Is.EqualTo("2. Torch x52"));
    }

    [Test]
    public void AddItem_MultipleTimes_PreservesInsertionOrder()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Stone(), 5));
        inv.AddItem(new ItemStack(new Torch(), 3));
        inv.AddItem(new ItemStack(new IronIngot(), 7));

        Assert.That(inv.InventoryToString(),
            Is.EqualTo("0. Stone x5\n1. Torch x3\n2. Iron Ingot x7"));
    }

    [Test]
    public void AddItem_SecondCallAppendsAtEnd_DoesNotMergeAutomatically()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Stone(), 5));
        inv.AddItem(new ItemStack(new Stone(), 5));

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(2));
        Assert.That(lines[0], Is.EqualTo("0. Stone x5"));
        Assert.That(lines[1], Is.EqualTo("1. Stone x5"));
    }

    [Test]
    public void AddItem_ExactlyTwoFullStacks_ProducesTwoStacks()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Stone(), 999 * 2));

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(2));
        Assert.That(lines[0], Is.EqualTo("0. Stone x999"));
        Assert.That(lines[1], Is.EqualTo("1. Stone x999"));
    }

    [Test]
    public void AddItem_TotalQuantityIsConserved()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Torch(), 1000)); // max 99

        int total = 0;
        foreach (var line in inv.InventoryToString().Split('\n'))
            total += int.Parse(line.Split('x')[1]);

        Assert.That(total, Is.EqualTo(1000));
    }

    [Test]
    public void AddItem_EachProducedStackDoesNotExceedMaxQuantity()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Torch(), 500)); // max 99

        foreach (var line in inv.InventoryToString().Split('\n'))
        {
            var qty = int.Parse(line.Split('x')[1]);
            Assert.That(qty, Is.LessThanOrEqualTo(99));
            Assert.That(qty, Is.GreaterThan(0));
        }
    }

    [Test]
    public void AddItem_ThenMerge_ThenSplit_WorksConsistently()
    {
        var inv = Empty();
        inv.AddItem(new ItemStack(new Stone(), 300));
        inv.AddItem(new ItemStack(new Stone(), 400));

        inv.MergeStacks(0, 1);
        Assert.That(inv.InventoryToString(), Is.EqualTo("0. Stone x700"));

        inv.SplitStack(0, 7);
        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(7));
        foreach (var line in lines)
            Assert.That(line, Does.EndWith("x100"));
    }
}

// ═══════════════════════════════════════════════════════════════
//  Inventory.MergeStacks
// ═══════════════════════════════════════════════════════════════
[TestFixture]
public class InventoryMergeStacksTests
{
    [Test]
    public void MergeStacks_NoOverflow_MergesIntoFirstAndRemovesSecond()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 3),
            new ItemStack(new Stone(), 2),
        });
        inv.MergeStacks(0, 1);

        Assert.That(inv.InventoryToString(), Is.EqualTo("0. Stone x5"));
    }

    [Test]
    public void MergeStacks_WithOverflow_LeavesRemainderInSecond()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 600),
            new ItemStack(new Stone(), 600),
        });
        inv.MergeStacks(0, 1);

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines[0], Is.EqualTo("0. Stone x999"));
        Assert.That(lines[1], Is.EqualTo("1. Stone x201"));
    }

    [Test]
    public void MergeStacks_SecondBeforeFirst_KeepsCorrectData()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 3),   // B
            new ItemStack(new Stone(), 5),   // A
        });
        inv.MergeStacks(1, 0);

        Assert.That(inv.InventoryToString(), Is.EqualTo("0. Stone x8"));
    }

    [Test]
    public void MergeStacks_SecondBeforeFirst_WithOverflow_PreservesData()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 600), // B
            new ItemStack(new Stone(), 600), // A
        });
        inv.MergeStacks(1, 0);

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines[0], Is.EqualTo("0. Stone x201"));
        Assert.That(lines[1], Is.EqualTo("1. Stone x999"));
    }

    [Test]
    public void MergeStacks_DifferentTypes_Throws()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 3),
            new ItemStack(new Torch(), 2),
        });
        Assert.Throws<ArgumentException>(() => inv.MergeStacks(0, 1));
    }

    [Test]
    public void MergeStacks_InvalidFirstIndex_Throws()
    {
        var inv = new Inventory(new List<ItemStack> { new ItemStack(new Stone(), 3) });
        Assert.Throws<ArgumentException>(() => inv.MergeStacks(5, 0));
    }

    [Test]
    public void MergeStacks_InvalidSecondIndex_Throws()
    {
        var inv = new Inventory(new List<ItemStack> { new ItemStack(new Stone(), 3) });
        Assert.Throws<ArgumentException>(() => inv.MergeStacks(0, 5));
    }

    [Test]
    public void MergeStacks_ExactFit_FirstBecomesFull_SecondRemoved()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 500),
            new ItemStack(new Stone(), 499),
        });
        inv.MergeStacks(0, 1);

        Assert.That(inv.InventoryToString(), Is.EqualTo("0. Stone x999"));
    }

    [Test]
    public void MergeStacks_FirstAlreadyFull_SecondStaysUnchanged()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 999),
            new ItemStack(new Stone(), 50),
        });
        inv.MergeStacks(0, 1);

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines[0], Is.EqualTo("0. Stone x999"));
        Assert.That(lines[1], Is.EqualTo("1. Stone x50"));
    }

    [Test]
    public void MergeStacks_TotalQuantityIsPreserved()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 700),
            new ItemStack(new Stone(), 800),
        });
        inv.MergeStacks(0, 1);

        int total = 0;
        foreach (var line in inv.InventoryToString().Split('\n'))
            total += int.Parse(line.Split('x')[1]);

        Assert.That(total, Is.EqualTo(1500));
    }

    [Test]
    public void MergeStacks_DoesNotAffectOtherStacks()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 100),
            new ItemStack(new Torch(), 30),
            new ItemStack(new Stone(), 200),
            new ItemStack(new IronIngot(), 50),
        });
        inv.MergeStacks(0, 2);

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(3));
        Assert.That(lines[1], Is.EqualTo("1. Torch x30"));
        Assert.That(lines[2], Is.EqualTo("2. Iron Ingot x50"));
    }
}

// ═══════════════════════════════════════════════════════════════
//  Inventory.SplitStack
// ═══════════════════════════════════════════════════════════════
[TestFixture]
public class InventorySplitStackTests
{
    private static Inventory WithOne(Item item, int qty) =>
        new Inventory(new List<ItemStack> { new ItemStack(item, qty) });

    [Test]
    public void SplitStack_TenIntoThree_DistributesRemainderToFirst()
    {
        var inv = WithOne(new Stone(), 10);
        inv.SplitStack(0, 3);

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(3));
        Assert.That(lines[0], Is.EqualTo("0. Stone x4"));
        Assert.That(lines[1], Is.EqualTo("1. Stone x3"));
        Assert.That(lines[2], Is.EqualTo("2. Stone x3"));
    }

    [Test]
    public void SplitStack_TenIntoTwo_SplitsEvenly()
    {
        var inv = WithOne(new Stone(), 10);
        inv.SplitStack(0, 2);

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines[0], Is.EqualTo("0. Stone x5"));
        Assert.That(lines[1], Is.EqualTo("1. Stone x5"));
    }

    [Test]
    public void SplitStack_FiveIntoFive_SplitsIntoOnes()
    {
        var inv = WithOne(new Stone(), 5);
        inv.SplitStack(0, 5);

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(5));
        foreach (var line in lines)
            Assert.That(line, Does.EndWith("x1"));
    }

    [Test]
    public void SplitStack_OriginalStackIsRemoved()
    {
        var inv = WithOne(new Stone(), 10);
        inv.SplitStack(0, 2);
        Assert.That(inv.InventoryToString().Split('\n'), Has.Length.EqualTo(2));
    }

    [Test]
    public void SplitStack_LessThanTwoParts_Throws()
    {
        var inv = WithOne(new Stone(), 10);
        Assert.Throws<ArgumentException>(() => inv.SplitStack(0, 1));
        Assert.Throws<ArgumentException>(() => inv.SplitStack(0, 0));
    }

    [Test]
    public void SplitStack_MorePartsThanQuantity_Throws()
    {
        var inv = WithOne(new Stone(), 3);
        Assert.Throws<ArgumentException>(() => inv.SplitStack(0, 5));
    }

    [Test]
    public void SplitStack_InvalidIndex_Throws()
    {
        var inv = WithOne(new Stone(), 10);
        Assert.Throws<ArgumentException>(() => inv.SplitStack(5, 2));
    }

    [Test]
    public void SplitStack_NoRemainder_AllEqual()
    {
        var inv = WithOne(new Stone(), 12);
        inv.SplitStack(0, 4);

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(4));
        foreach (var line in lines)
            Assert.That(line, Does.EndWith("x3"));
    }

    [Test]
    public void SplitStack_WithRemainder_TotalIsPreserved()
    {
        var inv = WithOne(new Stone(), 17);
        inv.SplitStack(0, 5);

        int total = 0;
        foreach (var line in inv.InventoryToString().Split('\n'))
            total += int.Parse(line.Split('x')[1]);

        Assert.That(total, Is.EqualTo(17));
    }

    [Test]
    public void SplitStack_RemainderGoesOnlyToFirstStack()
    {
        var inv = WithOne(new Stone(), 17);
        inv.SplitStack(0, 5); // 17 = 3*5 + 2 → 5,3,3,3,3

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines[0], Is.EqualTo("0. Stone x5"));
        for (int i = 1; i < lines.Length; i++)
            Assert.That(lines[i], Does.EndWith("x3"));
    }

    [Test]
    public void SplitStack_MiddleOfInventory_DoesNotAffectNeighbours()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Torch(), 10),
            new ItemStack(new Stone(), 12),
            new ItemStack(new IronIngot(), 30),
        });
        inv.SplitStack(1, 3);

        var lines = inv.InventoryToString().Split('\n');
        Assert.That(lines, Has.Length.EqualTo(5));
        Assert.That(lines.Any(l => l.EndsWith("Torch x10")), Is.True);
        Assert.That(lines.Any(l => l.EndsWith("Iron Ingot x30")), Is.True);
        Assert.That(lines.Count(l => l.EndsWith("Stone x4")), Is.EqualTo(3));
    }

    [Test]
    public void SplitStack_ThenCompare_AllPartsAreEqual()
    {
        var inv = WithOne(new Stone(), 10);
        inv.SplitStack(0, 2);
        Assert.That(inv.CompareStacks(0, 1), Is.True);
    }

    [Test]
    public void SplitStack_ThenMergeBack_RestoresOriginalQuantity()
    {
        var inv = WithOne(new Stone(), 17);
        inv.SplitStack(0, 3); // 6,6,5
        inv.MergeStacks(0, 1); // 12,5
        inv.MergeStacks(0, 1); // 17

        Assert.That(inv.InventoryToString(), Is.EqualTo("0. Stone x17"));
    }
}

// ═══════════════════════════════════════════════════════════════
//  Inventory.CompareStacks
// ═══════════════════════════════════════════════════════════════
[TestFixture]
public class InventoryCompareStacksTests
{
    [Test]
    public void CompareStacks_EqualQuantity_ReturnsTrue()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 5),
            new ItemStack(new Stone(), 5),
        });
        Assert.That(inv.CompareStacks(0, 1), Is.True);
    }

    [Test]
    public void CompareStacks_DifferentQuantity_ReturnsFalse()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 5),
            new ItemStack(new Stone(), 3),
        });
        Assert.That(inv.CompareStacks(0, 1), Is.False);
    }

    [Test]
    public void CompareStacks_DifferentTypes_Throws()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 5),
            new ItemStack(new Torch(), 5),
        });
        Assert.Throws<ArgumentException>(() => inv.CompareStacks(0, 1));
    }

    [Test]
    public void CompareStacks_InvalidIndex_Throws()
    {
        var inv = new Inventory(new List<ItemStack> { new ItemStack(new Stone(), 5) });
        Assert.Throws<ArgumentException>(() => inv.CompareStacks(5, 0));
    }

    [Test]
    public void CompareStacks_SameIndex_ReturnsTrue()
    {
        var inv = new Inventory(new List<ItemStack> { new ItemStack(new Stone(), 5) });
        Assert.That(inv.CompareStacks(0, 0), Is.True);
    }

    [Test]
    public void CompareStacks_SameTypeSameQuantity_True_EvenIfDifferentInstances()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 4),
            new ItemStack(new Stone(), 4),
        });
        Assert.That(inv.CompareStacks(0, 1), Is.True);
    }
}

// ═══════════════════════════════════════════════════════════════
//  Inventory.InventoryToString
// ═══════════════════════════════════════════════════════════════
[TestFixture]
public class InventoryToStringTests
{
    [Test]
    public void InventoryToString_EmptyInventory_ReturnsEmptyString()
    {
        var inv = new Inventory(new List<ItemStack>());
        Assert.That(inv.InventoryToString(), Is.EqualTo(""));
    }

    [Test]
    public void InventoryToString_SingleStack_ReturnsFormattedLine()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new IronIngot(), 7),
        });
        Assert.That(inv.InventoryToString(), Is.EqualTo("0. Iron Ingot x7"));
    }

    [Test]
    public void InventoryToString_MultipleStacks_ReturnsIndexedLines()
    {
        var inv = new Inventory(new List<ItemStack>
        {
            new ItemStack(new Stone(), 5),
            new ItemStack(new Torch(), 3),
            new ItemStack(new IronIngot(), 10),
        });

        var expected = "0. Stone x5\n1. Torch x3\n2. Iron Ingot x10";
        Assert.That(inv.InventoryToString(), Is.EqualTo(expected));
    }
}