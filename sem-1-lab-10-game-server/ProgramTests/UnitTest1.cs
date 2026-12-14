using System.Reflection;
using NUnit.Framework;
using lab10;

namespace sem_1_lab_10_tests;

// ---------- Player: без изменений ----------

[TestFixture]
public class PlayerTests
{
    [Test]
    public void Constructor_ClampsHealthAndLevel()
    {
        var player = new Player("test", 150f, 100, true);
        Assert.That(player.health, Is.EqualTo(100f));
        Assert.That(player.level, Is.EqualTo(50));
    }

    [Test]
    public void Constructor_ClampsNegativeValuesToZero()
    {
        var player = new Player("test", -10f, -5, false);
        Assert.That(player.health, Is.EqualTo(0f));
        Assert.That(player.level, Is.EqualTo(0));
    }

    [Test]
    public void Constructor_KeepsLoginAndOnlineFlag()
    {
        var player = new Player("hero", 42f, 7, true);
        Assert.That(player.login, Is.EqualTo("hero"));
        Assert.That(player.bIsOnline, Is.True);
        Assert.That(player.currentLobby, Is.Null);
    }

    [Test]
    public void AddHealth_StaysWithinBounds()
    {
        var player = new Player("test", 50f, 10, true);
        player.AddHealth(60f);
        Assert.That(player.health, Is.EqualTo(100f));
        player.AddHealth(-150f);
        Assert.That(player.health, Is.EqualTo(0f));
    }

    [Test]
    public void AddLevel_StaysWithinBounds()
    {
        var player = new Player("test", 50f, 10, true);
        player.AddLevel(50);
        Assert.That(player.level, Is.EqualTo(50));
        player.AddLevel(-100);
        Assert.That(player.level, Is.EqualTo(0));
    }
}

// ---------- Server ----------

[TestFixture]
public class ServerTests
{
    private Server _server;
    private Player _player1;

    [SetUp]
    public void SetUp()
    {
        _server = new Server();
        _player1 = new Player("player1", 80f, 20, true);
    }

    private static Dictionary<string, Player> GetLobbyPlayers(Lobby lobby)
    {
        var field = typeof(Lobby).GetField("players", BindingFlags.NonPublic | BindingFlags.Instance);
        return (Dictionary<string, Player>)field!.GetValue(lobby)!;
    }

    [Test]
    public void Constructor_CreatesDefaultLobby()
    {
        Assert.That(_server.GetLobbiesCount(), Is.EqualTo(1));
        Assert.That(_server.GetLobby(0), Is.Not.Null);
    }

    // --- AddPlayer(Player) ---

    [Test]
    public void AddPlayer_AddsToServerAndDefaultLobby()
    {
        _server.AddPlayer(_player1);
        Assert.That(_server.GetPlayersList(), Has.Count.EqualTo(1));
        Assert.That(_server.SearchPlayerFromDictByLogin("player1"), Is.SameAs(_player1));
        Assert.That(_server.SearchPlayerFromListByLogin("player1"), Is.SameAs(_player1));
        Assert.That(_player1.currentLobby, Is.SameAs(_server.GetLobby(0)));
    }

    [Test]
    public void AddPlayer_DuplicateLogin_Throws()
    {
        _server.AddPlayer(_player1);
        var dup = new Player("player1", 100f, 10, false);
        var ex = Assert.Throws<ArgumentException>(() => _server.AddPlayer(dup));
        Assert.That(ex!.ParamName, Is.EqualTo("player"));
    }

    [Test]
    public void AddPlayer_Null_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => _server.AddPlayer(null!));
        Assert.That(ex!.ParamName, Is.EqualTo("player"));
    }

    // --- ConnectPlayer(string) ---

    [Test]
    public void ConnectPlayer_NewLogin_CreatesAndAddsToDefaultLobby()
    {
        _server.ConnectPlayer("newbie");
        var player = _server.SearchPlayerFromDictByLogin("newbie");
        Assert.That(player, Is.Not.Null);
        Assert.That(player!.bIsOnline, Is.True);
        Assert.That(player.currentLobby, Is.SameAs(_server.GetLobby(0)));
        Assert.That(_server.GetPlayersList(), Has.Count.EqualTo(1));
    }

    [Test]
    public void ConnectPlayer_ExistingLogin_MarksOnlineWithoutDuplicate()
    {
        _server.ConnectPlayer("hero");
        var first = _server.SearchPlayerFromDictByLogin("hero")!;
        first.bIsOnline = false;

        _server.ConnectPlayer("hero");
        var second = _server.SearchPlayerFromDictByLogin("hero");

        Assert.That(second, Is.SameAs(first));
        Assert.That(second!.bIsOnline, Is.True);
        Assert.That(_server.GetPlayersList(), Has.Count.EqualTo(1));
    }

    [Test]
    public void ConnectPlayer_NullLogin_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => _server.ConnectPlayer(null!));
        Assert.That(ex!.ParamName, Is.EqualTo("login"));
    }

    [Test]
    public void ConnectPlayer_EmptyLogin_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _server.ConnectPlayer(""));
    }

    // --- GetPlayersList: read-only ---

    [Test]
    public void GetPlayersList_IsReadOnly_CannotBeCastToList()
    {
        _server.AddPlayer(_player1);
        var list = _server.GetPlayersList();
        Assert.Throws<InvalidCastException>(() => { var _ = (List<Player>)list; });
    }

    // --- DisconnectPlayer(string) ---

    [Test]
    public void DisconnectPlayer_MarksRegisteredPlayerOffline()
    {
        _server.AddPlayer(_player1);
        _server.DisconnectPlayer("player1");
        Assert.That(_player1.bIsOnline, Is.False);
    }

    [Test]
    public void DisconnectPlayer_UnknownLogin_Throws()
    {
        Assert.Throws<ArgumentException>(() => _server.DisconnectPlayer("stranger"));
    }

    [Test]
    public void DisconnectPlayer_NullLogin_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => _server.DisconnectPlayer(null!));
        Assert.That(ex!.ParamName, Is.EqualTo("login"));
    }

    // --- Поиск ---

    [Test]
    public void SearchPlayerFromListByLogin_Found()
    {
        _server.AddPlayer(_player1);
        Assert.That(_server.SearchPlayerFromListByLogin("player1"), Is.SameAs(_player1));
    }

    [Test]
    public void SearchPlayerFromListByLogin_Missing_ReturnsNull()
    {
        _server.AddPlayer(_player1);
        Assert.That(_server.SearchPlayerFromListByLogin("missing"), Is.Null);
    }

    [Test]
    public void SearchPlayerFromDictByLogin_Found()
    {
        _server.AddPlayer(_player1);
        Assert.That(_server.SearchPlayerFromDictByLogin("player1"), Is.SameAs(_player1));
    }

    [Test]
    public void SearchPlayerFromDictByLogin_Missing_ReturnsNull()
    {
        _server.AddPlayer(_player1);
        Assert.That(_server.SearchPlayerFromDictByLogin("missing"), Is.Null);
    }

    // --- Lobby / TransferPlayerToLobby(string, Lobby) ---

    [Test]
    public void CreateLobby_IncreasesCount()
    {
        var before = _server.GetLobbiesCount();
        _server.CreateLobby();
        Assert.That(_server.GetLobbiesCount(), Is.EqualTo(before + 1));
    }

    [Test]
    public void TransferPlayerToLobby_MovesBetweenLobbies()
    {
        _server.AddPlayer(_player1);
        _server.CreateLobby();
        var lobby1 = _server.GetLobby(1)!;

        _server.TransferPlayerToLobby("player1", lobby1);

        Assert.That(_player1.currentLobby, Is.SameAs(lobby1));
        Assert.That(GetLobbyPlayers(_server.GetLobby(0)!).ContainsKey("player1"), Is.False);
        Assert.That(GetLobbyPlayers(lobby1).ContainsKey("player1"), Is.True);
    }

    [Test]
    public void TransferPlayerToLobby_UnknownLogin_Throws()
    {
        _server.CreateLobby();
        var lobby1 = _server.GetLobby(1)!;
        Assert.Throws<ArgumentException>(() => _server.TransferPlayerToLobby("stranger", lobby1));
    }

    [Test]
    public void TransferPlayerToLobby_NullLogin_Throws()
    {
        var lobby = _server.GetLobby(0)!;
        var ex = Assert.Throws<ArgumentNullException>(() => _server.TransferPlayerToLobby(null!, lobby));
        Assert.That(ex!.ParamName, Is.EqualTo("login"));
    }

    [Test]
    public void TransferPlayerToLobby_NullLobby_Throws()
    {
        _server.AddPlayer(_player1);
        var ex = Assert.Throws<ArgumentNullException>(() => _server.TransferPlayerToLobby("player1", null!));
        Assert.That(ex!.ParamName, Is.EqualTo("lobby"));
    }

    [Test]
    public void TransferPlayerToLobby_ForeignLobby_Throws()
    {
        _server.AddPlayer(_player1);
        var foreign = new Lobby();
        Assert.Throws<ArgumentException>(() => _server.TransferPlayerToLobby("player1", foreign));
    }

    [Test]
    public void GetLobby_InvalidIndex_ReturnsNull()
    {
        Assert.That(_server.GetLobby(-1), Is.Null);
        Assert.That(_server.GetLobby(999), Is.Null);
    }

    [Test]
    public void GetLobbyIndex_ReturnsIndexOrMinusOne()
    {
        var lobby = _server.GetLobby(0)!;
        Assert.That(_server.GetLobbyIndex(lobby), Is.EqualTo(0));
        Assert.That(_server.GetLobbyIndex(new Lobby()), Is.EqualTo(-1));
    }
}

// ---------- Lobby (через рефлексию на private players) ----------

[TestFixture]
public class LobbyTests
{
    private Lobby _lobby;
    private Player _player;

    [SetUp]
    public void SetUp()
    {
        _lobby = new Lobby();
        _player = new Player("lobbyPlayer", 100f, 10, true);
    }

    private static Dictionary<string, Player> GetLobbyPlayers(Lobby lobby)
    {
        var field = typeof(Lobby).GetField("players", BindingFlags.NonPublic | BindingFlags.Instance);
        return (Dictionary<string, Player>)field!.GetValue(lobby)!;
    }

    [Test]
    public void ConnectPlayer_AddsToDictAndSetsCurrentLobby()
    {
        _lobby.ConnectPlayer(_player);
        var players = GetLobbyPlayers(_lobby);
        Assert.That(players, Has.Count.EqualTo(1));
        Assert.That(players["lobbyPlayer"], Is.SameAs(_player));
        Assert.That(_player.currentLobby, Is.SameAs(_lobby));
    }

    [Test]
    public void ConnectPlayer_Null_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => _lobby.ConnectPlayer(null!));
        Assert.That(ex!.ParamName, Is.EqualTo("player"));
    }

    [Test]
    public void ConnectPlayer_SecondObjectSameLogin_UpdatesRegisteredPlayerLobby()
    {
        _lobby.ConnectPlayer(_player);
        _player.currentLobby = null;

        var impostor = new Player("lobbyPlayer", 50f, 5, false);
        _lobby.ConnectPlayer(impostor);

        var players = GetLobbyPlayers(_lobby);
        Assert.That(players["lobbyPlayer"], Is.SameAs(_player));
        Assert.That(_player.currentLobby, Is.SameAs(_lobby));
        Assert.That(impostor.currentLobby, Is.Null);
    }

    [Test]
    public void DisconnectPlayer_RemovesFromDictAndClearsLobby()
    {
        _lobby.ConnectPlayer(_player);
        _lobby.DisconnectPlayer(_player);

        Assert.That(GetLobbyPlayers(_lobby), Is.Empty);
        Assert.That(_player.currentLobby, Is.Null);
    }

    [Test]
    public void DisconnectPlayer_DifferentObjectSameLogin_ClearsRegisteredPlayerLobby()
    {
        _lobby.ConnectPlayer(_player);
        var impostor = new Player("lobbyPlayer", 50f, 5, true);

        _lobby.DisconnectPlayer(impostor);

        Assert.That(GetLobbyPlayers(_lobby), Is.Empty);
        Assert.That(_player.currentLobby, Is.Null);
    }

    [Test]
    public void DisconnectPlayer_Null_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => _lobby.DisconnectPlayer(null!));
        Assert.That(ex!.ParamName, Is.EqualTo("player"));
    }

    [Test]
    public void DisconnectPlayer_Unknown_Throws()
    {
        Assert.Throws<ArgumentException>(() => _lobby.DisconnectPlayer(_player));
    }
}