using System.Collections.Concurrent;
using BombIt.Shared.Commands;
using BombIt.Shared.Enums;
using BombIt.Shared.DTOs;
using BombIt.Server.Game.PowerUps.Factories;
using BombIt.Server.Game.Models;
using BombIt.Server.Game.Events.Observers;
using BombIt.Server.Game.Events;
using BombIt.Server.Game.MapFactories;
using BombIt.Server.Game.MapFactories.Products;
using BombIt.Server.Game.Events.Logging;
using BombIt.Server.Game.BombPlacement;
using BombIt.Server.Game.Iterators;
using BombIt.Server.Game.Memento;
using BombIt.Server.Game.States;
using BombIt.Server.Game.Visitors;

namespace BombIt.Server.Game.Services;

public class GameStateManagerService
{
    private IMapFactory? _fixedMapFactory; // null = atsitiktinis kiekviename raunde
    private readonly ConcurrentDictionary<string, Player> _players = new();
    private readonly ConcurrentDictionary<string, PlayerInputCommand> _pendingInputs = new();

    // Singleton Pattern Implementation
    private static readonly GameStateManagerService _instance = new GameStateManagerService();
    public static GameStateManagerService Instance => _instance;
    private readonly GameEventPublisher _events = new(); // Observer Pattern
    private readonly ScoreBoard _scoreBoard = new(); // Observer Pattern
    private readonly GameAnnouncer _announcer = new(); // Observer Pattern

    private GameStateManagerService()
    {
        _powerUps = new PowerUpGrid(_map.Width, _map.Height);
        _entityCollections = new IAggregate<IGameEntity>[] { _bombs, _powerUps, _explosions };

        // Observer Pattern
        _events.Attach(new DetailedGameEventLog(new ConsoleLogSink())); //bridge
        _events.Attach(new HighlightsGameEventLog(new LazyLogSinkProxy(() => new FileLogSink(Path.Combine(AppContext.BaseDirectory, "Logs", "match-history.log")))));
        //_events.Attach(new GameEventLogger());
        _events.Attach(new DeadPlayerCleanup());
        _events.Attach(_scoreBoard);
        _events.Attach(_announcer);
    }

    public GamePhase CurrentPhase => _state.Phase; // State Pattern
    public string HostConnectionId { get; set; } = string.Empty;
    public int CountdownTicks { get; private set; } = 0;
    public int RoundTimeLeftTicks { get; private set; } = 0;
    public int MapVersion { get; private set; } = 0;

    public int TotalRounds { get; private set; } = 3;
    public int CurrentRound { get; private set; } = 0;
    public bool IsTieBreak { get; private set; } = false;
    public bool IsSuddenDeath { get; private set; } = false; // Visitor Pattern - Sudden Death pratęsimas
    public string Announcement => _announcer.CurrentMessage;
    private int _roundTimeSeconds = 220;
    private int _playersAtRoundStart = 0;
    private int _roundId; // Memento Pattern 
    private GameState _state = new LobbyState(); // State Pattern
    private readonly HashSet<string> _matchPlayerIds = new();
    private readonly HashSet<string> _roundPlayerIds = new();

    private IMapFactory _mapFactory = MapFactoryRegistry.Default; // Abstract Factory
    private Map _map = MapFactoryRegistry.Default.CreateMap();
    private MapTheme _theme = MapFactoryRegistry.Default.CreateTheme();

    // Iterator Pattern - 3 skirtingos duomenu strukturos arenos objektams
    private readonly BombList _bombs = new();
    private readonly ExplosionLinkedList _explosions = new();
    private readonly PowerUpGrid _powerUps;
    private readonly IReadOnlyList<IAggregate<IGameEntity>> _entityCollections;

    private readonly PowerUpCreator _powerUpCreator = new PowerUpFactory();
    private readonly BombPlacementHandler _bombPlacementHandler = new GamePhaseHandler(
        new AlivePlayerHandler(
            new BombLimitHandler(
                new FreeCellHandler())));
    private readonly Random _random = new();

    private const double MoveSpeed = 3.0;
    private const double TickInterval = 1.0 / 30.0;
    private const double PowerUpSpawnChance = 0.65;
    private const int CountdownDurationTicks = 90;
    private const int RoundEndDisplayTicks = 90;
    private const int MatchEndDisplayTicks = 150;
    private const int SuddenDeathDurationTicks = 30 * 30; // 30 s Sudden Death pratęsimas pasibaigus pagrindiniam laikui

    public Player AddPlayer(string connectionId)
    {
        var player = new Player(connectionId, $"Player-{connectionId[..4]}", 0, 0);

        if (_state.JoinsAsSpectator)
        {
            player.IsAlive = false;
        }

        _players[connectionId] = player;

        if (string.IsNullOrEmpty(HostConnectionId) || !_players.ContainsKey(HostConnectionId))
        {
            HostConnectionId = connectionId;
        }

        return player;
    }

    public void RemovePlayer(string connectionId)
    {
        _players.TryRemove(connectionId, out _);
        _pendingInputs.TryRemove(connectionId, out _);

        if (HostConnectionId == connectionId)
        {
            HostConnectionId = _players.Keys.FirstOrDefault() ?? string.Empty;
            if (string.IsNullOrEmpty(HostConnectionId))
            {
                if (_state is not LobbyState)
                    TransitionTo(new LobbyState()); // State Pattern
            }
        }
    }

    public void SetInput(string connectionId, PlayerInputCommand command)
    {
        if (_state.IsRoundActive) // State Pattern
        {
            _pendingInputs[connectionId] = command;
        }
    }

    public void StartGame(string connectionId, int rounds, int timeSeconds, string mapChoice = "Random", IMapFactory? customFactory = null)
    {
        if (!_state.CanStartMatch || connectionId != HostConnectionId)
            return;

        _fixedMapFactory = customFactory ?? MapFactoryRegistry.FindByName(mapChoice); // Abstract Factory
        TotalRounds = Math.Clamp(rounds, 1, 10);
        _roundTimeSeconds = Math.Clamp(timeSeconds, 60, 300);
        CurrentRound = 0;
        IsTieBreak = false;

        _events.Notify(new MatchStartedEvent(TotalRounds)); // Observer Pattern
        _matchPlayerIds.Clear();
        foreach (var id in _players.Keys)
            _matchPlayerIds.Add(id);

        StartNextRound(GetMatchPlayers());
    }

    private void StartNextRound(List<Player> participants)
    {
        CurrentRound++;
        _roundId++;
        TransitionTo(new CountdownState());
        CountdownTicks = CountdownDurationTicks;
        RoundTimeLeftTicks = _roundTimeSeconds * 30;
        IsSuddenDeath = false;

        _mapFactory = _fixedMapFactory ?? MapFactoryRegistry.All[_random.Next(MapFactoryRegistry.All.Count)];
        _map = _mapFactory.CreateMap();
        _theme = _mapFactory.CreateTheme();
        MapVersion++;

        _bombs.Clear();
        _explosions.Clear();
        _powerUps.ResizeAndClear(_map.Width, _map.Height);
        _pendingInputs.Clear();

        AssignSpawnPoints(participants);
        _roundPlayerIds.Clear();
        foreach (var p in _players.Values.Where(p => p.IsAlive))
            _roundPlayerIds.Add(p.ConnectionId);

        _playersAtRoundStart = _roundPlayerIds.Count;

        _events.Notify(new RoundStartedEvent(CurrentRound, IsTieBreak)); // Observer Pattern  
    }

    private void AssignSpawnPoints(List<Player> participants)
    {
        var corners = _mapFactory.CreateSpawnPoints(_map).GetSpawnPoints();

        foreach (var player in _players.Values)
        {
            player.IsAlive = false;
            player.ResetPowerUps();
        }

        int i = 0;
        foreach (var player in participants)
        {
            if (i >= corners.Length) break;

            player.X = corners[i].Item1;
            player.Y = corners[i].Item2;
            player.IsAlive = true;
            i++;
        }
    }


    public IReadOnlyCollection<Player> GetAllPlayers() => _players.Values.ToList();
    public IAggregate<Bomb> Bombs => _bombs;
    public IAggregate<Explosion> Explosions => _explosions;
    public IAggregate<PowerUp> PowerUps => _powerUps;
    public IReadOnlyList<IAggregate<IGameEntity>> GetEntityCollections() => _entityCollections;
    public Map GetMap() => _map;
    public MapTheme GetTheme() => _theme;
    public int GetScore(string playerId) => _scoreBoard.GetScore(playerId);
    public bool IsInMatch(string playerId) => _matchPlayerIds.Contains(playerId);
    public bool IsInRound(string playerId) => _roundPlayerIds.Contains(playerId);

    // Tik mačą pradėję ir vis dar prisijungę žaidėjai
    private List<Player> GetMatchPlayers() =>
        _players.Values.Where(p => _matchPlayerIds.Contains(p.ConnectionId)).ToList();

    public void Tick()
    {
        _state.Tick(this); // State Pattern 
    }

    private void CheckRoundEnd()
    {
        var alive = _players.Values.Where(p => p.IsAlive).ToList();

        // Testuojant vienam (1 dalyvis) raundas baigiasi, kai jis žūva
        bool roundOver = _playersAtRoundStart >= 2
            ? alive.Count <= 1
            : alive.Count == 0;

        if (roundOver)
        {
            EndRound(alive.Count == 1 ? alive[0] : null);
            return;
        }

        if (RoundTimeLeftTicks <= 0)
        {
            // Visitor Pattern - pasibaigus laikui ir likus >=2 gyviems zaidejams prasideda 30 s Sudden Death
            if (!IsSuddenDeath && alive.Count >= 2)
            {
                IsSuddenDeath = true;
                RoundTimeLeftTicks = SuddenDeathDurationTicks;
                ApplyArenaVisitor(new SuddenDeathVisitor(_powerUps));
                return;
            }

            EndRound(null);
        }
    }

    private void EndRound(Player? winner)
    {
        _events.Notify(new RoundEndedEvent(CurrentRound, winner)); // Observer Pattern
        TransitionTo(new RoundEndState()); // State Pattern
        CountdownTicks = RoundEndDisplayTicks;
    }

    // State Pattern 
    internal void TransitionTo(GameState next)
    {
        Console.WriteLine($"[State] {_state.Phase} -> {next.Phase}");
        _state = next;
    }

    // State Pattern 
    internal bool CountdownFinished()
    {
        CountdownTicks--;
        return CountdownTicks <= 0;
    }

    internal void RunRoundTick()
    {
        if (RoundTimeLeftTicks > 0)
            RoundTimeLeftTicks--;

        ProcessInvulnerabilityTimers();
        ProcessInputsAndMovement();
        ProcessPowerUpPickup();

        // Iterator Pattern - vienodas iteravimas per visas 3 skirtingas duomenu strukturas
        foreach (var collection in _entityCollections)
        {
            TickEntities(collection.CreateIterator());
        }

        ProcessDetonatedBombs();
        ProcessExplosions();

        CheckRoundEnd();
    }

    // Iterator + Visitor Pattern - apeina visus arenos elementus ir perduoda lankytoja
    private void ApplyArenaVisitor(IArenaVisitor visitor)
    {
        foreach (var player in _players.Values)
        {
            player.Accept(visitor);
        }

        foreach (var collection in _entityCollections)
        {
            VisitCollection(collection.CreateIterator(), visitor);
        }
    }

    private static void VisitCollection(IIterator<IGameEntity> iterator, IArenaVisitor visitor)
    {
        for (iterator.First(); iterator.HasNext(); )
        {
            IArenaElement element = iterator.Next();
            element.Accept(visitor);
        }
    }

    // Iterator Pattern - atliekami interfeiso IGameEntity veiksmai
    private static void TickEntities(IIterator<IGameEntity> iterator)
    {
        for (iterator.First(); iterator.HasNext(); )
        {
            IGameEntity entity = iterator.Next();
            entity.Tick();
        }
    }
    // Interpreter Pattern - konsolės komandoms
    public bool KillPlayer(string name)
    {
        if (!_state.IsRoundActive) return false;

        var player = _players.Values.FirstOrDefault(p =>
            p.IsAlive && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        if (player is null) return false;

        player.IsAlive = false;
        _events.Notify(new PlayerDiedEvent(player)); // Observer Pattern
        return true;
    }

    // Interpreter Pattern - konsolės komandoms
    public bool SetRoundTimeLeft(int seconds)
    {
        if (!_state.IsRoundActive || seconds < 1) return false;

        RoundTimeLeftTicks = seconds * 30;
        return true;
    }

    // Interpreter Pattern - konsolės komandoms
    public bool ForceEndRound()
    {
        if (!_state.IsRoundActive) return false;

        EndRound(null);
        return true;
    }

    // Memento Pattern - Originator: issaugo raundo busena
    public IGameMemento? CreateMemento()
    {
        if (!_state.IsRoundActive) return null;

        var savedBombs = new List<Bomb>();
        var bombIterator = _bombs.CreateIterator();
        for (bombIterator.First(); bombIterator.HasNext(); )
        {
            var b = bombIterator.Next();
            savedBombs.Add(new Bomb(b.OwnerId, b.X, b.Y, b.RemainingTicks, b.Radius));
        }

        var savedPowerUps = new List<PowerUp>();
        var powerUpIterator = _powerUps.CreateIterator();
        for (powerUpIterator.First(); powerUpIterator.HasNext(); )
        {
            savedPowerUps.Add(powerUpIterator.Next());
        }

        return new GameStateMemento(
            _roundId,
            RoundTimeLeftTicks,
            IsSuddenDeath,
            _map.Clone(), // Prototype Pattern - gili zemelapio kopija
            _players.Values.Select(p => new GameStateMemento.PlayerSnapshot(
                p.ConnectionId, p.X, p.Y, p.IsAlive,
                p.MaxBombs, p.BombRadius, p.SpeedMultiplier, p.InvulnerabilityTicks)).ToList(),
            savedBombs,
            savedPowerUps);
    }

    // Memento Pattern - Originator: atstato raundo busena
    public bool RestoreMemento(IGameMemento memento)
    {
        if (memento is not GameStateMemento saved) return false;
        if (!_state.IsRoundActive || saved.RoundId != _roundId) return false;

        RoundTimeLeftTicks = saved.RoundTimeLeftTicks;
        IsSuddenDeath = saved.IsSuddenDeath;
        _map = saved.Map.Clone();
        MapVersion++; // klientai is naujo parsisiuncia zemelapi

        foreach (var s in saved.Players)
        {
            if (!_players.TryGetValue(s.ConnectionId, out var p)) continue; // atsijunges zaidejas

            p.X = s.X;
            p.Y = s.Y;
            p.IsAlive = s.IsAlive;
            p.MaxBombs = s.MaxBombs;
            p.BombRadius = s.BombRadius;
            p.SpeedMultiplier = s.SpeedMultiplier;
            p.InvulnerabilityTicks = s.InvulnerabilityTicks;
        }

        _bombs.Clear();
        foreach (var b in saved.Bombs)
            _bombs.Add(new Bomb(b.OwnerId, b.X, b.Y, b.RemainingTicks, b.Radius));

        _powerUps.ResizeAndClear(_map.Width, _map.Height);
        foreach (var pu in saved.PowerUps)
            _powerUps.Place(pu);

        _explosions.Clear();
        _pendingInputs.Clear();
        return true;
    }

    // Memento Pattern - Memento
    // private nested klase: jos duomenis mato tik GameStateManagerService
    private sealed class GameStateMemento : IGameMemento
    {
        public int RoundId { get; }
        public int RoundTimeLeftTicks { get; }
        public bool IsSuddenDeath { get; }
        public Map Map { get; }
        public List<PlayerSnapshot> Players { get; }
        public List<Bomb> Bombs { get; }
        public List<PowerUp> PowerUps { get; }

        public GameStateMemento(int roundId, int roundTimeLeftTicks, bool isSuddenDeath, Map map,
            List<PlayerSnapshot> players, List<Bomb> bombs, List<PowerUp> powerUps)
        {
            RoundId = roundId;
            RoundTimeLeftTicks = roundTimeLeftTicks;
            IsSuddenDeath = isSuddenDeath;
            Map = map;
            Players = players;
            Bombs = bombs;
            PowerUps = powerUps;
        }

        public sealed record PlayerSnapshot(
            string ConnectionId, double X, double Y, bool IsAlive,
            int MaxBombs, int BombRadius, double SpeedMultiplier, int InvulnerabilityTicks);
    }

    internal void AdvanceMatch()
    {
        var players = GetMatchPlayers();

        if (CurrentRound < TotalRounds)
        {
            StartNextRound(players);
            return;
        }

        var leaders = _scoreBoard.GetLeaders(players);
        if (leaders.Count > 1)
        {
            IsTieBreak = true;
            StartNextRound(leaders);
            return;
        }

        _events.Notify(new MatchEndedEvent(leaders.FirstOrDefault())); // Observer Pattern
        TransitionTo(new MatchEndState()); // State Pattern
        CountdownTicks = MatchEndDisplayTicks;
    }


    private void ProcessInvulnerabilityTimers()
    {
        foreach (var player in _players.Values)
        {
            if (player.InvulnerabilityTicks > 0)
            {
                player.InvulnerabilityTicks--;
            }
        }
    }

    private void ProcessInputsAndMovement()
    {
        foreach (var (connectionId, player) in _players)
        {
            var input = _pendingInputs.GetValueOrDefault(connectionId, new PlayerInputCommand());

            // 1. Place Bomb (respects MaxBombs)
            if (input.PlaceBomb)
            {
                var request = new BombPlacementRequest(CurrentPhase, player, _bombs);
                if (_bombPlacementHandler.Handle(request))
                {
                    _bombs.Add(new Bomb(connectionId, request.CellX + 0.5,
                        request.CellY + 0.5, 60, player.BombRadius));
                }

                input.PlaceBomb = false;
            }

            if (!player.IsAlive) continue;

            // 2. Movement (respects SpeedMultiplier)
            var distance = MoveSpeed * player.SpeedMultiplier * TickInterval;
            double newX = player.X;
            double newY = player.Y;

            switch (input.Direction)
            {
                case Direction.Up: newY -= distance; break;
                case Direction.Down: newY += distance; break;
                case Direction.Left: newX -= distance; break;
                case Direction.Right: newX += distance; break;
            }

            if (!IsCollision(newX, player.Y))
                player.X = newX;

            if (!IsCollision(player.X, newY))
                player.Y = newY;
        }
    }

    private void ProcessPowerUpPickup()
    {
        var iterator = _powerUps.CreateIterator();
        for (iterator.First(); iterator.HasNext(); )
        {
            var pu = iterator.Next();
            foreach (var player in _players.Values)
            {
                if (!player.IsAlive) continue;

                // Check if player hitbox overlaps the power-up cell
                double pLeft = player.X - 0.35;
                double pRight = player.X + 0.35;
                double pTop = player.Y - 0.35;
                double pBottom = player.Y + 0.35;

                double puLeft = pu.X;
                double puRight = pu.X + 1;
                double puTop = pu.Y;
                double puBottom = pu.Y + 1;

                if (pLeft < puRight && pRight > puLeft && pTop < puBottom && pBottom > puTop)
                {
                    pu.Apply(player);
                    _powerUps.RemoveAt(pu.X, pu.Y);
                    break; // This power-up is consumed
                }
            }
        }
    }

    private bool IsCollision(double x, double y)
    {
        double left = x - 0.35;
        double right = x + 0.35;
        double top = y - 0.35;
        double bottom = y + 0.35;

        int minCol = (int)Math.Floor(left);
        int maxCol = (int)Math.Floor(right);
        int minRow = (int)Math.Floor(top);
        int maxRow = (int)Math.Floor(bottom);

        for (int row = minRow; row <= maxRow; row++)
        {
            for (int col = minCol; col <= maxCol; col++)
            {
                if (row >= 0 && row < _map.Height && col >= 0 && col < _map.Width)
                {
                    if (_map.Tiles[row][col] == TileType.Indestructible || _map.Tiles[row][col] == TileType.Destructible)
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void ProcessDetonatedBombs()
    {
        var detonating = new List<Bomb>();
        var iterator = _bombs.CreateIterator();
        for (iterator.First(); iterator.HasNext(); )
        {
            var bomb = iterator.Next();
            if (bomb.RemainingTicks <= 0)
            {
                detonating.Add(bomb);
            }
        }

        foreach (var bomb in detonating)
        {
            _bombs.Remove(bomb);
            ExplodeBomb(bomb);
        }
    }

    private void ExplodeBomb(Bomb bomb)
    {
        int cellX = bomb.CellX;
        int cellY = bomb.CellY;

        ApplyBlastToCell(cellX, cellY);

        int[][] dirs = new[] { new[] { 0, -1 }, new[] { 0, 1 }, new[] { -1, 0 }, new[] { 1, 0 } };
        foreach (var dir in dirs)
        {
            for (int r = 1; r <= bomb.Radius; r++)
            {
                int nx = cellX + dir[0] * r;
                int ny = cellY + dir[1] * r;

                if (nx < 0 || ny < 0 || nx >= _map.Width || ny >= _map.Height) break;

                if (_map.Tiles[ny][nx] == TileType.Indestructible) break;

                ApplyBlastToCell(nx, ny);

                if (_map.Tiles[ny][nx] == TileType.Destructible)
                {
                    _map.Tiles[ny][nx] = TileType.Empty;
                    MapVersion++;
                    TrySpawnPowerUp(nx, ny);
                    break;
                }
            }
        }
    }

    // Visitor Pattern - pritaikome sprogimo bangos lankytoja langeliui (cellX, cellY)
    private void ApplyBlastToCell(int cellX, int cellY)
    {
        var blastVisitor = new BlastImpactVisitor(cellX, cellY, _powerUps);
        ApplyArenaVisitor(blastVisitor);

        if (!blastVisitor.HasActiveExplosionOnCell)
        {
            CreateExplosion(cellX, cellY);
        }

        NotifyKilledPlayers(blastVisitor.KilledPlayers);
    }

    private void NotifyKilledPlayers(IReadOnlyList<Player> killedPlayers)
    {
        foreach (var player in killedPlayers)
        {
            _events.Notify(new PlayerDiedEvent(player)); // Observer Pattern
        }
    }

    private void TrySpawnPowerUp(int x, int y)
    {
        if (_random.NextDouble() < PowerUpSpawnChance)
        {
            // Equal probability for all 4 types
            var types = Enum.GetValues<PowerUpType>();
            var type = types[_random.Next(types.Length)];
            _powerUps.Place(_powerUpCreator.CreatePowerUp(type, x, y));
        }
    }

    private void CreateExplosion(int cellX, int cellY)
    {
        _explosions.Add(new Explosion(cellX + 0.5, cellY + 0.5, 19)); // ~0.65s
    }

    private void ProcessExplosions()
    {
        var iterator = _explosions.CreateIterator();
        for (iterator.First(); iterator.HasNext(); )
        {
            var exp = iterator.Next();

            // Visitor Pattern - patikriname ar zaidejai neuzlipo ant besitesiancios liepsnos
            var flameVisitor = new BlastImpactVisitor(exp.CellX, exp.CellY, _powerUps);
            foreach (var player in _players.Values)
            {
                player.Accept(flameVisitor);
            }
            NotifyKilledPlayers(flameVisitor.KilledPlayers);

            if (exp.RemainingTicks <= 0)
            {
                _explosions.Remove(exp);
            }
        }
    }
}
