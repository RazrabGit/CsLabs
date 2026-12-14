// КОММЕНТАРИИ - МОИ, ОТНОСЯТСЯ К ЗАДАНИЮ "Подготовить краткое описание найденных ошибок и выполненных изменений"

namespace lab07;

public struct Branch
{
    public string name;
    public List<Branch> branches;
    public Branch(string name, List<Branch> branches)
    {
        this.name = name;
        this.branches = branches;
    }
}

public class TreeBuilder
{

    public static void Main()
    {
        if (!File.Exists("tree.txt")) return; // Добавил проверку на наличие файла

        var tree = ParseTree(File.ReadAllLines("tree.txt"), 0);
        PrintTrees(tree);
    }

    // Сделал отдельно парс дерева, исправив его ошибки в виде неправильной бесконечной рекурсии и работы со структурой
    // Теперь не пропускаются каталоги при их переборе
    public static List<Branch> ParseTree(string[] lines, int lineIndex)
    {
        List<Branch> result = new List<Branch>();
        int beginsCount = 0;
        for (int i = lineIndex; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line == "END")
            {
                beginsCount--;
                if (beginsCount < 0) break;
                continue;
            }
            else if (line == "")
            {
                continue;
            }
            else
            {
                string name = line.StartsWith("BEGIN ") ? line.Substring(6) : line;
                if (beginsCount == 0) result.Add(new Branch(name, ParseTree(lines, i + 1)));
                beginsCount++;
            }
        }
        return result;
    }

    // И отдельно отрисовку дерева
    public static void PrintTrees(List<Branch> tree)
    {
        foreach (var root in tree)
        {
            Console.WriteLine(root.name + $" ({root.branches.Count})");
            PrintBranches(root.branches, "");
        }
        Console.ReadLine();
    }

    // c ветвлениями (здесь также есть фикс для символов └─ и │. Второй раньше рисовался не правильно, если в основном каталоге дальше элементов нет,
    // а в дополнительном ещё были, и тогда символ | всё равно рисовался в основном каталоге)
    public static void PrintBranches(List<Branch> tree, string prefix)
    {
        for (int i = 0; i < tree.Count; i++)
        {
            bool bIsLast = i == tree.Count - 1;
            Console.WriteLine(prefix + (bIsLast ? "└─" : "├─") + tree[i].name + $" ({tree[i].branches.Count})");
            if (tree[i].branches.Count > 0)
            {
                string childPrefix = prefix + (bIsLast ? "  " : "│ ");
                PrintBranches(tree[i].branches, childPrefix);
            }
        }  
    }

    // Снёс нахрен GetIndent и глобальные переменные за ненадобностью
    // Код прошлый имел много ошибок, и даже после починки рекурсии и неправильного говна в пределах данного файла
    // программа имела неправильную отрисовку дерева в разных ситуациях, да и рендер прямо при парсе идея такая себе.
    // По факту, поведение не поменял - она всё ещё строит дерево, просто теперь всё делается как надо
}