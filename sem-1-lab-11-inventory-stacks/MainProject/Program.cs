
using System.IO;
using System.Runtime.CompilerServices;

namespace lab11;

public abstract class Item
{
    public readonly string name = "Item";
    public readonly int maxQuantity = 1;

    protected Item(string name, int maxQuantity)
    {
        this.name = name;
        this.maxQuantity = maxQuantity;
    }

    public Item Duplicate()
    {
        return (Item)this.MemberwiseClone();
    }
}

public class Stone : Item
{
    public Stone() : base("Stone", 999) { }
    
}

public class Torch : Item
{
    public Torch() : base("Torch", 99) { }
}

public class IronIngot : Item
{
    public IronIngot() : base("Iron Ingot", 999) { }
}

public struct ItemStack
{
    public Item item;
    public int quantity;
    

    public ItemStack(Item item, int quantity)
    {
        this.item = item;
        this.quantity = quantity;
    }

    public override string ToString()
    {
        return $"{item.name} x{quantity}"; ;
    }

    public static bool operator ==(ItemStack a, ItemStack b)
    {
        if (a.item.GetType() != b.item.GetType()) throw new ArgumentException("Items must have identical classes to perform comparison operation");

        return a.quantity == b.quantity;
    }

    public static bool operator !=(ItemStack a, ItemStack b)
    {
        if (a.item.GetType() != b.item.GetType()) throw new ArgumentException("Items must have identical classes to perform comparison operation");

        return a.quantity != b.quantity;
    }

    
}

public class Inventory
{
    private List<ItemStack> items = new List<ItemStack>();

    public Inventory(List<ItemStack> items)
    {
        this.items = items;
    }

    public void AddItem(ItemStack itemStack)
    {
        if (itemStack.item == null) throw new ArgumentException("Cannot add invalid item");

        int overallQuantity = itemStack.quantity;

        if (overallQuantity <= 0) throw new ArgumentException("Cannot add item with invalid quantity");

        while (overallQuantity > 0)
        {
            int quantityForNewStack = Math.Min(overallQuantity, itemStack.item.maxQuantity);
            ItemStack newItemStack = new ItemStack(itemStack.item, quantityForNewStack);
            items.Add(newItemStack);
            overallQuantity -= quantityForNewStack;
        }
    }

    public void MergeStacks(int itemStackAIndex, int itemStackBIndex)
    {
        if (itemStackAIndex >= items.Count) throw new ArgumentException("First stack id is wrong", nameof(itemStackAIndex));
        if (itemStackBIndex >= items.Count) throw new ArgumentException("Second stack id is wrong", nameof(itemStackBIndex));

        ItemStack itemStackA = items[itemStackAIndex];
        ItemStack itemStackB = items[itemStackBIndex];

        if (itemStackA.item.GetType() != itemStackB.item.GetType()) throw new ArgumentException("Items must have identical classes to perform merge operation");
        int overallQuantity = itemStackA.quantity + itemStackB.quantity;
        int quantityForNewStack = Math.Min(overallQuantity, itemStackA.item.maxQuantity);
        itemStackA.quantity = quantityForNewStack;
        itemStackB.quantity = overallQuantity - quantityForNewStack;

        items[itemStackAIndex] = itemStackA;

        if (itemStackB.quantity <= 0) items.RemoveAt(itemStackBIndex);
        else items[itemStackBIndex] = itemStackB;

    }

    public void SplitStack(int itemStackIndex, int numOfStacks)
    {
        if (itemStackIndex >= items.Count) throw new ArgumentException("Stack id is wrong", nameof(itemStackIndex));
        if (numOfStacks <= 1) throw new ArgumentException("Stack must be split into at least two parts", nameof(numOfStacks));

        int total = items[itemStackIndex].quantity;

        if (numOfStacks > total) throw new ArgumentException("Stack cannot be split into amount of parts that are greater than its quantity", nameof(numOfStacks));

        int baseCount = total / numOfStacks;
        int remainder = total % numOfStacks;

        for (int i = 0; i < numOfStacks; i++)
        {
            int count = baseCount + (i == 0 ? remainder : 0);
            Item item = items[itemStackIndex].item.Duplicate();
            items.Add(new ItemStack(item, count));
        }
        items.RemoveAt(itemStackIndex);

    }

    public bool CompareStacks(int itemStackAIndex, int itemStackBIndex)
    {
        if (itemStackAIndex >= items.Count) throw new ArgumentException("First stack id is wrong", nameof(itemStackAIndex));
        if (itemStackBIndex >= items.Count) throw new ArgumentException("Second stack id is wrong", nameof(itemStackBIndex));

        ItemStack itemStackA = items[itemStackAIndex];
        ItemStack itemStackB = items[itemStackBIndex];

        return itemStackA == itemStackB;
    }

    public string InventoryToString()
    {
        string[] lines = new string[items.Count];
        for (int i = 0; i < items.Count; i++)
        {
            ItemStack itemStack = items[i];
            lines[i] = $"{i}. {itemStack.ToString()}";
        }
        return string.Join("\n", lines);
    }
}

class Program
{
    public static void Main()
    {
        List<ItemStack> items = new List<ItemStack>();

        string[] lines = File.ReadAllLines("stacks.txt");
        foreach (string line in lines)
        {
            string[] args = line.Split('|');
            if (args.Length != 2) continue;

            string name = args[0];

            bool bValidName = !string.IsNullOrWhiteSpace(name);
            bool bValidQuantity = int.TryParse(args[1], out int quantity);

            if (!bValidName || !bValidQuantity) continue;

            Item item = null;

            switch (name)
            {
                case "Stone":
                    item = new Stone();
                    break;
                case "Torch":
                    item = new Torch();
                    break;
                case "Iron ingot":
                    item = new IronIngot();
                    break;
            }

            if (item == null) continue;

            ItemStack stack = new ItemStack(item, quantity);
            items.Add(stack);
        }

        Inventory inventory = new Inventory(items);

        Console.WriteLine(inventory.InventoryToString());
    }
}