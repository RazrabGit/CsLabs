using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab12;

public sealed class World
{
    public readonly int width;
    public readonly int height;

    private string[] map;
    private GameObject?[,] objects;

    public Player player { get; private set; }

    public static World LoadMap(string file)
    {
        string[] lines = File.ReadAllLines(file);

        string[] args = lines[0].Split('|');

        bool bValidWidth = int.TryParse(args[0], out int width);
        bool bValidHeight = int.TryParse(args[1], out int height);

        if (!bValidWidth || !bValidHeight) throw new Exception("Incorrect world file format");

        string[] map = new string[height];
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            map[i-1] = line;
        }

        return new World(width, height, map);
    }

    public World(int width, int height, string[] map)
    {
        this.width = width;
        this.height = height;
        this.map = map;

        if (map.Length != height) throw new Exception("Incorrect map height");
        if (!CheckMapWidth()) throw new Exception("Incorrect map width");

        bool bFoundPlayer = false;

        objects = new GameObject[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                switch (map[y][x])
                {
                    case 'M':
                        objects[y, x] = new Monster(new Position(x, y));
                        break;
                    case 'P':
                        player = new Player(30);
                        bFoundPlayer = true;
                        break;
                    case 'F':
                        objects[y, x] = new Bonfire(new Position(x, y));
                        break;
                    case 'C':
                        objects[y, x] = new Chest(new Position(x, y));
                        break;
                    case 'T':
                        objects[y, x] = new Trap(new Position(x, y));
                        break;

                }
            }
        }

        if (!bFoundPlayer) throw new Exception("Map does not contain player");
    }

    private bool CheckMapWidth()
    {
        foreach(string line in map)
        {
            if (line.Length != width) return false;
        }
        return true;
    }

    public GameObject? GetObject(int x, int y)
    {
        if (x >= width || y >= height || x < 0 || y < 0) return null;
        return objects[y, x];
    }

    public string[] GetCurrentWorldString()
    {
        string[] lines = new string[height];
        for (int y = 0; y < height;y++)
        {
            var sb = new StringBuilder(map[y]);
            for (int x = 0;x < width;x++)
            {
                GameObject go = objects[y, x];
                if (go == null) continue;
                sb[x] = go.MapSymbol;
            }
            lines[y] = sb.ToString();
        }
        return lines;
    }
}
