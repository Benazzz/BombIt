using BombIt.Server.Game.Memento;
using BombIt.Server.Game.Services;

namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - Context
public class CommandContext
{
    public GameStateManagerService State { get; }
    public GameSnapshotCaretaker Snapshots { get; } // Memento Pattern
    public List<string> Output { get; } = new();

    public CommandContext(GameStateManagerService state, GameSnapshotCaretaker snapshots)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(snapshots);
        State = state;
        Snapshots = snapshots;
    }

    public void Write(string line) => Output.Add(line);
}