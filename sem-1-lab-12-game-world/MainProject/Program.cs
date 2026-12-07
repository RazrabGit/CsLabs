using System;
using System.Text;
using GameReplay;

namespace lab12;

internal static class Program
{
    private static void Main()
    {
        ReplayScreen.Run(new GameSession("world.txt", "interactions.txt", "game.log"));
    }
}

public sealed class GameSession : IReplaySession
{
    private ReplayFrame curFrame = null;

    private List<ReplayCell> interactions = new List<ReplayCell>();

    private World world = null;

    private StringBuilder log = new StringBuilder();

    private string logFile;

    public ReplayFrame GetFrame()
    {
        return curFrame;
    }

    private int completedSteps = 0;

    public GameSession(string mapFile, string interactionsFile, string logFile)
    {
        string[] lines = File.ReadAllLines(interactionsFile);

        for (int i = 0; i < lines.Length; i++)
        {
            string[] agrs = lines[i].Split('|');

            bool bValidX = int.TryParse(agrs[0], out int x);
            bool bValidY = int.TryParse(agrs[1], out int y);

            if (!bValidX || !bValidY) throw new Exception("Incorrect interactions file format");

            interactions.Add(new ReplayCell(x, y));
        }
        
        world = World.LoadMap(mapFile);

        this.logFile = logFile;

        curFrame = new ReplayFrame(world.GetCurrentWorldString(), world.player.health, completedSteps, interactions.Count, null, "");
    }

    public void Step()
    {
        if (completedSteps < interactions.Count)
        {
            ReplayCell curInteraction = interactions[completedSteps];
            GameObject go = world.GetObject(curInteraction.X, curInteraction.Y);
            string interactionResult;
            if (go != null) interactionResult = go.Interact(world.player);
            else interactionResult = "Объект для взаимодействия отсутствует.";

            completedSteps++;

            log.AppendGameEvent(completedSteps, curInteraction, interactionResult);
            if (completedSteps == interactions.Count)
            {
                log.AppendLine($"Итоговое здоровье: {world.player.health}");
                log.SaveTextToFile(logFile);
            }

            curFrame = new ReplayFrame(world.GetCurrentWorldString(), world.player.health, completedSteps, interactions.Count, interactions[completedSteps - 1], log.ToString());
        }
    }
}