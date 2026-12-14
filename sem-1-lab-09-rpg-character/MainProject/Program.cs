using System.Reflection.Emit;
using System.Xml.Linq;

namespace lab09;

public enum ECharacterClasses
{
    Warrior,
    Gunslinger,
    Mage,
    Summoner,
    Rogue
}

public class Character
{
    public readonly string name;
    public readonly ECharacterClasses characterClass;
    public readonly float maxHealth;
    private float health;
    private float experience;
    private int level;
    private int gold;
    public readonly int power;
    public readonly int defense;
    public readonly Inventory inventory = new Inventory();

    public Character(string name, float maxHealth, int level, float experience, int gold, int power, int defense, ECharacterClasses characterClass)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException("Character name cannot be null or empty");
        if (maxHealth <= 0 || !float.IsFinite(maxHealth)) throw new ArgumentOutOfRangeException("Character max health cannot be zero and less");
        if (power < 0 || defense < 0) throw new ArgumentOutOfRangeException("Character properties cannot be less than zero");
        if (level < 0 || experience < 0 || gold < 0) throw new ArgumentOutOfRangeException("Character stats cannot be less than zero");
        if (!float.IsFinite(experience)) throw new ArgumentOutOfRangeException("Invalid character experience");

        this.name = name;
        this.maxHealth = maxHealth;
        health = maxHealth; // ну а хули оно на нуле при создании
        this.level = level;
        this.experience = experience;
        this.gold = gold;
        this.power = power;
        this.defense = defense;
        this.characterClass = characterClass;
    }

    public void TakeDamage(float value)
    {
        if (value < 0 || !float.IsFinite(value)) throw new InvalidOperationException("Character cannot take less than zero damage");
        health = Math.Clamp(health - value, 0, maxHealth);
    }

    public void RegenHealth(float value)
    {
        if (value < 0 || !float.IsFinite(value)) throw new InvalidOperationException("Character cannot regen less than zero health");
        health = Math.Clamp(health + value, 0, maxHealth);
    }

    public void AddExp(float value)
    {
        if (value < 0 || !float.IsFinite(value)) throw new InvalidOperationException("Invalid amount of exp cannot be added");
        double sum = (double)experience + value;
        if (sum > float.MaxValue) experience = float.MaxValue;
        else experience = (float)sum;
    }

    public void AddLvl(int value)
    {
        if (value < 0) throw new InvalidOperationException("Invalid amount of lvls cannot be added");
        long sum = (long)level + value;
        level = sum <= int.MaxValue ? (int)sum : int.MaxValue;
    }

    public void AddGold(int value)
    {
        if (value < 0) throw new InvalidOperationException("Invalid amount of gold cannot be added");
        long sum = (long)gold + value;
        gold = sum <= int.MaxValue ? (int)sum : int.MaxValue;
    }

    public void SpendGold(int value)
    {
        if (value < 0) throw new InvalidOperationException("Invalid amount of gold cannot be spent");

        if (gold < value) throw new InvalidOperationException("Not enough gold to spent");

        gold -= value;
    }

    public float GetHealth()
    {
        return health;
    }

    public float GetExp()
    {
        return experience;
    }

    public int GetLevel()
    {
        return level;
    }

    public int GetGold()
    {
        return gold;
    }
}

public class Inventory
{
    private List<ItemStack> items = new List<ItemStack>();

    public void AddItem(string name, int count)
    {
        if (count <= 0) throw new InvalidOperationException("Item cannot be added with invalid count");

        if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Item cannot be added with invalid name");

        items.Add(new(name, count));
    }

    public void RemoveItem(int id)
    {
        if (id < 0 || id >= items.Count) throw new InvalidOperationException("Item cannot be removed with invalid id");

        items.RemoveAt(id);
    }

    public List<ItemStack> GetItems()
    {
        return items;
    }

}

public struct ItemStack
{
    public string name;
    public int count;
    public ItemStack(string name, int count)
    {
        this.name = name;
        this.count = count;
    }
}

class Program
{
    static Character character;
    public static void Main()
    {
        if (File.Exists("character.txt"))
        {
            string line = File.ReadAllText("character.txt");
            
            string[] info = line.Split('|');
            if (info.Length < 8) throw new Exception("Invalid character file format");

            bool bValidClass = Enum.TryParse<ECharacterClasses>(info[1], out ECharacterClasses characterClass);
            if (!bValidClass) throw new Exception("Invalid character class");

            character = new(info[0], float.Parse(info[2]), int.Parse(info[3]), float.Parse(info[4]), int.Parse(info[5]), int.Parse(info[6]), int.Parse(info[7]), characterClass);
           
        }
        else
        {
            throw new FileNotFoundException("File character.txt not found");
        }


        while (true)
        {
            Console.Clear();

            Console.WriteLine("1. Show character info");
            Console.WriteLine("2. Take damage");
            Console.WriteLine("3. Regenerate health");
            Console.WriteLine("4. Take experience");
            Console.WriteLine("5. Increase level");
            Console.WriteLine("6. Take gold");
            Console.WriteLine("7. Spend gold");
            Console.WriteLine("8. Add item");
            Console.WriteLine("9. Remove item");
            Console.WriteLine("0. Exit");

            string input = Console.ReadLine();
            bool bValidInput = int.TryParse(input, out int choice);
            if (!bValidInput || choice < 0 || choice > 9) continue;

            try
            {
                if (choice >= 2 && choice <= 4) PerformOperationsWithFloats(choice);
                if ((choice >= 5 &&  choice <= 7) || choice == 9) PerformOperationsWithNumbers(choice);
                if (choice == 8) PerformAddItem();
            }
            catch (Exception e)
            {
                Console.Clear();
                Console.WriteLine(e.Message);
                EnterAnyKey();
            }
           
            if (choice == 1)
            {
                Console.Clear();
                PrintInfo();
                EnterAnyKey();
            }
            if (choice == 0) return;
        }
    }

    public static string GetNumber()
    {
        Console.Clear();
        Console.WriteLine("Enter a number:");
        return Console.ReadLine();
    }

    public static void PerformOperationsWithFloats(int choice)
    {
        while (true)
        {
            bool bValidInput = float.TryParse(GetNumber(), out float number);
            if (!bValidInput) continue;
            switch (choice)
            {
                case 2:
                    character.TakeDamage(number); 
                    break;
                case 3:
                    character.RegenHealth(number);
                    break;
                case 4:
                    character.AddExp(number);
                    break;
            }
            Console.Clear();
            Console.WriteLine("Operation successful");
            EnterAnyKey();
            return;
        }
    }

    public static void PerformOperationsWithNumbers(int choice)
    {
        while (true)
        {
            bool bValidInput = int.TryParse(GetNumber(), out int number);
            if (!bValidInput) continue;
            switch (choice)
            {
                case 5:
                    character.AddLvl(number);
                    break;
                case 6:
                    character.AddGold(number);
                    break;
                case 7:
                    character.SpendGold(number);
                    break;
                case 9:
                    character.inventory.RemoveItem(number);
                    break;
            }
            Console.Clear();
            Console.WriteLine("Operation successful");
            EnterAnyKey();
            return;
        }
    }

    public static void PerformAddItem()
    {
        string input = "";
        bool bValidInput = false;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Enter item name:");
            input = Console.ReadLine();
            string name = input;

            Console.Clear();
            Console.WriteLine("Enter item count:");
            input = Console.ReadLine();
            bValidInput = int.TryParse(input, out int count);
            if (!bValidInput) continue;

            character.inventory.AddItem(name, count);
            Console.Clear();
            Console.WriteLine("Operation successful");
            EnterAnyKey();
            return;
        }


    }

    public static void PrintInfo()
    {
        Console.WriteLine($"Name: {character.name}");
        Console.WriteLine($"Class: {character.characterClass}");
        Console.WriteLine($"Health: {character.GetHealth()}/{character.maxHealth}");
        Console.WriteLine($"Experience: {character.GetExp()}");
        Console.WriteLine($"Level: {character.GetLevel()}");
        Console.WriteLine($"Gold: {character.GetGold()}G");
        Console.WriteLine($"Power: {character.power}");
        Console.WriteLine($"Defense: {character.defense}");
        Console.WriteLine("Inventory: ");
        PrintInventoryInfo();
    }

    public static void PrintInventoryInfo()
    {
        for (int i = 0; i < character.inventory.GetItems().Count; i++)
        {
            var item = character.inventory.GetItems()[i];
            Console.WriteLine($" {i}. {item.name} x{item.count}");
        }
    }

    public static void EnterAnyKey()
    {
        Console.WriteLine("");
        Console.WriteLine("Enter any key or leave empty to go back");
        Console.ReadLine();
    }
}
