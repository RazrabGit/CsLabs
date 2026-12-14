using GameReplay;
using lab12;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;

namespace sem_1_lab_12_tests;

[TestFixture]
public class GameObjectTests
{
    private string _tempDir;

    [SetUp]
    public void SetUp()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    private string CreateMapFile(string content)
    {
        string path = Path.Combine(_tempDir, "world.txt");
        File.WriteAllText(path, content);
        return path;
    }

    private string CreateInteractionsFile(string content)
    {
        string path = Path.Combine(_tempDir, "interactions.txt");
        File.WriteAllText(path, content);
        return path;
    }

    [Test]
    public void World_Load_InitializesPlayerWithMaxHealth()
    {
        string mapPath = CreateMapFile("3|3\n###\n#P#\n###");
        World world = World.LoadMap(mapPath);

        Assert.That(world.player, Is.Not.Null);
        Assert.That(world.player.health, Is.EqualTo(30));
    }

    [Test]
    public void Monster_Interact_DealsDamage()
    {
        var player = new Player(30);
        var monster = new Monster(new Position());

        string result = monster.Interact(player);

        Assert.That(player.health, Is.EqualTo(20));
        StringAssert.Contains("10", result);
    }

    [Test]
    public void Bonfire_Interact_HealsPlayer()
    {
        var player = new Player(30);
        player.ApplyDamage(20); // health = 10
        var bonfire = new Bonfire(new Position());

        string result = bonfire.Interact(player);

        Assert.That(player.health, Is.EqualTo(15)); // 10 + 5
        StringAssert.Contains("5", result);
    }

    [Test]
    public void Chest_FirstInteract_OpensAndChangesSymbol()
    {
        var player = new Player(30);
        var chest = new Chest(new Position());

        Assert.That(chest.MapSymbol, Is.EqualTo('C'));
        Assert.That(chest.bIsOpen, Is.False);

        string result = chest.Interact(player);

        Assert.That(chest.bIsOpen, Is.True);
        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        StringAssert.Contains("открыт", result);
    }

    [Test]
    public void Chest_SecondInteract_ReportsAlreadyOpen()
    {
        var player = new Player(30);
        var chest = new Chest(new Position());
        chest.Interact(player); // first

        string result = chest.Interact(player); // second

        StringAssert.Contains("уже открыт", result);
    }

    [Test]
    public void Trap_FirstInteract_DealsDamageAndActivates()
    {
        var player = new Player(30);
        var trap = new Trap(new Position());

        Assert.That(trap.bIsActivated, Is.False);

        string result = trap.Interact(player);

        Assert.That(trap.bIsActivated, Is.True);
        Assert.That(player.health, Is.EqualTo(15)); // 30 - 15
        StringAssert.Contains("15", result);
    }

    [Test]
    public void Trap_SecondInteract_DoesNotDealDamageAgain()
    {
        var player = new Player(30);
        var trap = new Trap(new Position());
        trap.Interact(player); // first, health = 15

        string result = trap.Interact(player); // second

        Assert.That(player.health, Is.EqualTo(15)); // unchanged
        StringAssert.Contains("уже сработала", result);
    }

    [Test]
    public void Player_ApplyDamage_DoesNotGoBelowZero()
    {
        var player = new Player(30);
        player.ApplyDamage(100);

        Assert.That(player.health, Is.EqualTo(0));
    }

    [Test]
    public void Player_RegenHealth_DoesNotExceedMax()
    {
        var player = new Player(30);
        player.ApplyDamage(10); // health = 20
        player.RegenHealth(100);

        Assert.That(player.health, Is.EqualTo(30));
    }

    [Test]
    public void GameSession_Step_ExecutesInteractionsAndUpdatesFrame()
    {
        // Карта: игрок в (1,1), монстр в (2,1), сундук в (3,1)
        string mapPath = CreateMapFile("5|3\n#####\n#PMC#\n#####");
        string interactionsPath = CreateInteractionsFile("2|1\n3|1");
        string logPath = Path.Combine(_tempDir, "game.log");

        var session = new GameSession(mapPath, interactionsPath, logPath);

        // До первого шага
        ReplayFrame frame0 = session.GetFrame();
        Assert.That(frame0.CompletedSteps, Is.EqualTo(0));
        Assert.That(frame0.TotalSteps, Is.EqualTo(2));
        Assert.That(frame0.Health, Is.EqualTo(30));
        Assert.That(frame0.LastTarget, Is.Null);

        // Первый шаг — монстр
        session.Step();
        ReplayFrame frame1 = session.GetFrame();
        Assert.That(frame1.CompletedSteps, Is.EqualTo(1));
        Assert.That(frame1.Health, Is.EqualTo(20));
        Assert.That(frame1.LastTarget, Is.EqualTo(new ReplayCell(2, 1)));
        StringAssert.Contains("Монстр", frame1.LogText);

        // Второй шаг — сундук
        session.Step();
        ReplayFrame frame2 = session.GetFrame();
        Assert.That(frame2.CompletedSteps, Is.EqualTo(2));
        Assert.That(frame2.LastTarget, Is.EqualTo(new ReplayCell(3, 1)));
        StringAssert.Contains("открыт", frame2.LogText);

        // Файл журнала сохранён
        Assert.That(File.Exists(logPath), Is.True);
        string logContent = File.ReadAllText(logPath);
        StringAssert.Contains("Итоговое здоровье: 20", logContent);
    }

    [Test]
    public void GameSession_Step_AfterCompletion_DoesNothing()
    {
        string mapPath = CreateMapFile("3|3\n###\n#P#\n###");
        string interactionsPath = CreateInteractionsFile("0|0"); // пустая клетка
        string logPath = Path.Combine(_tempDir, "game.log");

        var session = new GameSession(mapPath, interactionsPath, logPath);
        session.Step(); // завершает сценарий (1 шаг)

        ReplayFrame frameBefore = session.GetFrame();
        session.Step(); // повторный вызов
        ReplayFrame frameAfter = session.GetFrame();

        Assert.That(frameAfter.CompletedSteps, Is.EqualTo(frameBefore.CompletedSteps));
        Assert.That(frameAfter.LogText, Is.EqualTo(frameBefore.LogText));
    }

    [Test]
    public void GameSession_OutOfBoundsTarget_LogsAbsenceAndContinues()
    {
        string mapPath = CreateMapFile("3|3\n###\n#P#\n###");
        string interactionsPath = CreateInteractionsFile("10|10"); // за пределами
        string logPath = Path.Combine(_tempDir, "game.log");

        var session = new GameSession(mapPath, interactionsPath, logPath);
        session.Step();

        ReplayFrame frame = session.GetFrame();
        Assert.That(frame.CompletedSteps, Is.EqualTo(1));
        StringAssert.Contains("отсутствует", frame.LogText);
    }
}
