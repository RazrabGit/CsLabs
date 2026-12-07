using GameReplay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab12;

public static class LogExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step, ReplayCell target, string message)
    {
        builder.AppendLine($"Ход {step} | ({target.X}, {target.Y}) | {message}");
    }

    public static void SaveTextToFile(this StringBuilder builder, string file)
    {
        string text = builder.ToString();
        File.WriteAllText(file, text);
    }
}


