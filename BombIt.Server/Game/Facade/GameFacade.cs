using BombIt.Server.Game.Services;
using BombIt.Shared.Commands;
using BombIt.Shared.DTOs;
using BombIt.Server.Game.MapFactories;
using BombIt.Server.Game.MapFactories.Products;
using BombIt.Server.Game.Interpreter;
using BombIt.Server.Game.Memento;

namespace BombIt.Server.Game.Facade;

// Facade Pattern
public class GameFacade
{
    private readonly object _sync = new();

    private readonly GameStateManagerService _state;
    private readonly ConnectionManager _connections;
    private readonly GameStateSnapshotBuilder _snapshotBuilder;
    private readonly CommandParser _commandParser = new(); // Interpreter Pattern
    private readonly GameSnapshotCaretaker _snapshots = new(); // Memento Pattern

    public GameFacade()
    {
        _state = GameStateManagerService.Instance;
        _connections = new ConnectionManager();
        _snapshotBuilder = new GameStateSnapshotBuilder(_state);
    }

    public bool Connect(string connectionId)
    {
        lock (_sync)
        {
            if (!_connections.TryRegister(connectionId))
                return false;

            _state.AddPlayer(connectionId);
            return true;
        }
    }

    public void Disconnect(string connectionId)
    {
        lock (_sync)
        {
            if (_connections.Unregister(connectionId))
                _state.RemovePlayer(connectionId);
        }
    }

    public void HandleInput(string connectionId, PlayerInputCommand input)
    {
        ArgumentNullException.ThrowIfNull(input);
        lock (_sync)
        {
            if (!_connections.IsRegistered(connectionId)) return;
            _state.SetInput(connectionId, input);
        }
    }

    public void StartMatch(string connectionId, int rounds, int timeSeconds, string mapChoice)
    {
        lock (_sync)
        {
            _state.StartGame(connectionId, rounds, timeSeconds, mapChoice);
        }
    }

    public MapDto GetMap()
    {
        lock (_sync)
        {
            var dto = _state.GetMap().ToDto();
            dto.Theme = _state.GetTheme().ToDto();
            return dto;
        }
    }

    public GameStateDto Update()
    {
        lock (_sync)
        {
            _state.Tick();
            return _snapshotBuilder.Build();
        }
    }

    public void StartCustomMatch(string connectionId, int rounds, int timeSeconds, MapThemeDto theme)
    {
        if (!CustomTheme.TryCreate(theme, out var customTheme)) return; // netinkamas HEX -> ignoruojame

        lock (_sync)
        {
            var factory = new CustomMapFactory(MapFactoryRegistry.Default, customTheme);
            _state.StartGame(connectionId, rounds, timeSeconds, "Custom", factory);
        }
    }

    // Interpreter Pattern - konsoles komandu vykdymas
    public IReadOnlyList<string> ExecuteConsoleCommand(string input)
    {
        ICommandExpression expression;
        try
        {
            expression = _commandParser.Parse(input);
        }
        catch (FormatException ex)
        {
            return new[] { $"Klaida: {ex.Message}" };
        }

        lock (_sync)
        {
            var context = new CommandContext(_state, _snapshots);
            expression.Interpret(context);
            return context.Output;
        }
    }
}