namespace BombIt.Client.Mediators;

// Mediator Pattern - vienintelis lobby valdiklių bendravimo taškas
public interface ILobbyMediator
{
    bool CanUndo { get; }
    void Initialize();
    Task NotifyAsync(LobbyAction action);
}

// Veiksmai, apie kuriuos valdikliai praneša tarpininkui
public enum LobbyAction
{
    RoundsDecrease,
    RoundsIncrease,
    TimeDecrease,
    TimeIncrease,
    Undo,
    ResetDefaults,
    MapChoiceChanged,
    EditCustomColors,
    StartGame
}