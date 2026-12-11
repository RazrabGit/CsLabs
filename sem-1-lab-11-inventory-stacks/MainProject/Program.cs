
using System;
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
        return !(a == b);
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
        if (itemStackAIndex >= items.Count || itemStackAIndex < 0) throw new ArgumentException("First stack id is wrong");
        if (itemStackBIndex >= items.Count || itemStackBIndex < 0) throw new ArgumentException("Second stack id is wrong");
        if (itemStackAIndex == itemStackBIndex) throw new ArgumentException("Only two different stacks can be merged");

        ItemStack itemStackA = items[itemStackAIndex];
        ItemStack itemStackB = items[itemStackBIndex];

        if (itemStackA.item.GetType() != itemStackB.item.GetType()) throw new ArgumentException("Items must have identical classes to perform merge operation");
        long overallQuantity = (long)itemStackA.quantity + itemStackB.quantity;
        int quantityForNewStack = (int)Math.Min(overallQuantity, itemStackA.item.maxQuantity);
        itemStackA.quantity = quantityForNewStack;
        itemStackB.quantity = (int)(overallQuantity - quantityForNewStack);

        items[itemStackAIndex] = itemStackA;

        if (itemStackB.quantity <= 0) items.RemoveAt(itemStackBIndex);
        else items[itemStackBIndex] = itemStackB;

    }

    public void SplitStack(int itemStackIndex, int numOfStacks)
    {
        if (itemStackIndex >= items.Count || itemStackIndex < 0) throw new ArgumentException("Stack id is wrong");
        if (numOfStacks <= 1) throw new ArgumentException("Stack must be split into at least two parts");

        int total = items[itemStackIndex].quantity;

        if (numOfStacks > total) throw new ArgumentException("Stack cannot be split into amount of parts that are greater than its quantity");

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
        if (itemStackAIndex >= items.Count || itemStackAIndex < 0) throw new ArgumentException("First stack id is wrong");
        if (itemStackBIndex >= items.Count || itemStackBIndex < 0) throw new ArgumentException("Second stack id is wrong");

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
    private static Inventory inventory;

    public static void Main()
    {
        LoadInventory();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("1. Create stack");
            Console.WriteLine("2. Merge stacks");
            Console.WriteLine("3. Split stack");
            Console.WriteLine("4. Compare stacks");
            Console.WriteLine("5. Show inventory");
            Console.WriteLine("0. Exit");

            string input = Console.ReadLine();
            bool bValidInput = int.TryParse(input, out int choice);
            if (!bValidInput || choice < 0 || choice > 5) continue;

            switch (choice)
            {
                case 0:
                    return;
                case 1:
                    PerformCreateStack();
                    break;
                case 2:
                    PerformMergeStacks();
                    break;
                case 3:
                    PerformSplitStack();
                    break;
                case 4:
                    PerformCompareStacks();
                    break;
                case 5:
                    PerformShowAllStacks();
                    break;
            }
        }
    }

    private static void LoadInventory()
    {
        List<ItemStack> items = new List<ItemStack>();

        if (!File.Exists("stacks.txt"))
        {
            inventory = new Inventory(items);
            return;
        }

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
                case "Камень":
                    item = new Stone();
                    break;
                case "Факел":
                    item = new Torch();
                    break;
                case "Железный слиток":
                    item = new IronIngot();
                    break;
            }

            if (item == null) continue;

            ItemStack stack = new ItemStack(item, quantity);
            items.Add(stack);
        }

        inventory = new Inventory(items);
    }

    private static void PerformCreateStack()
    {
        Item item = null;
        string input = "";
        bool bValidInput;

        while (true)
        {
            if (item == null)
            {
                Console.Clear();
                Console.WriteLine("Choose item:");
                Console.WriteLine("1. Stone");
                Console.WriteLine("2. Torch");
                Console.WriteLine("3. Iron ingot");

                input = Console.ReadLine();
                bValidInput = int.TryParse(input, out int itemChoice);
                if (!bValidInput || itemChoice < 1 || itemChoice > 3) continue;

                switch (itemChoice)
                {
                    case 1: item = new Stone(); break;
                    case 2: item = new Torch(); break;
                    case 3: item = new IronIngot(); break;
                }
            }

            Console.Clear();
            Console.WriteLine("Enter a quantity:");
            input = Console.ReadLine();
            bValidInput = int.TryParse(input, out int quantity);
            if (!bValidInput) continue;

            Console.Clear();
            try
            {
                ItemStack stack = new ItemStack(item, quantity);
                inventory.AddItem(stack);
                Console.WriteLine("Stack added.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            EnterAnyKey();
            return;
        }
    }

    private static void PerformMergeStacks()
    {
        int indexA = -1;

        bool bfirstInputReady = false;
        string input = "";
        bool bValidInput;

        while (true)
        {
            Console.Clear();
            

            if (!bfirstInputReady)
            {
                Console.WriteLine("Enter first stack index:");
                input = Console.ReadLine();
                bValidInput = int.TryParse(input, out indexA);
                if (!bValidInput) continue;
                bfirstInputReady = true;
            }

            Console.Clear();
            Console.WriteLine("Enter second stack index:");
            input = Console.ReadLine();
            bValidInput = int.TryParse(input, out int indexB);
            if (!bValidInput) continue;

            Console.Clear();
            try
            {
                inventory.MergeStacks(indexA, indexB);
                Console.WriteLine("Stacks merged");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            EnterAnyKey();
            return;
        }
    }

    private static void PerformSplitStack()
    {
        int index = -1;

        bool bfirstInputReady = false;
        string input = "";
        bool bValidInput;

        while (true)
        {
            Console.Clear();

            if (!bfirstInputReady)
            {
                Console.WriteLine("Enter stack index:");
                input = Console.ReadLine();
                bValidInput = int.TryParse(input, out index);
                if (!bValidInput) continue;
                bfirstInputReady = true;
            }

            Console.Clear();
            Console.WriteLine("Enter parts number:");
            input = Console.ReadLine();
            bValidInput = int.TryParse(input, out int parts);
            if (!bValidInput) continue;

            Console.Clear();
            try
            {
                inventory.SplitStack(index, parts);
                Console.WriteLine("Stack split");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            EnterAnyKey();
            return;
        }
    }

    private static void PerformCompareStacks()
    {
        int indexA = -1;

        bool bfirstInputReady = false;
        string input = "";
        bool bValidInput;

        while (true)
        {
            Console.Clear();

            if (!bfirstInputReady)
            {
                Console.WriteLine("Enter first stack index:");
                input = Console.ReadLine();
                bValidInput = int.TryParse(input, out indexA);
                if (!bValidInput) continue;
                bfirstInputReady = true;
            }

            Console.Clear();
            Console.WriteLine("Enter second stack index:");
            input = Console.ReadLine();
            bValidInput = int.TryParse(input, out int indexB);
            if (!bValidInput) continue;

            Console.Clear();
            try
            {
                bool equal = inventory.CompareStacks(indexA, indexB);
                Console.WriteLine(equal ? "Stacks equal" : "Stacks not equal");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            EnterAnyKey();
            return;
        }
    }

    private static void PerformShowAllStacks()
    {
        Console.Clear();
        Console.WriteLine(inventory.InventoryToString());
        EnterAnyKey();
    }

    private static void EnterAnyKey()
    {
        Console.WriteLine();
        Console.WriteLine("Enter any key or leave empty to go back");
        Console.ReadLine();
    }
}