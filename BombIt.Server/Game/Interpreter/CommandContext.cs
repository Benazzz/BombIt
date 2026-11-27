using BombIt.Server.Game.Services;

namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - Context
public class CommandContext
{
    public GameStateManagerService State { get; }
    public List<string> Output { get; } = new();

    public CommandContext(GameStateManagerService state)
    {
        ArgumentNullException.ThrowIfNull(state);
        State = state;
    }

    public void Write(string line) => Output.Add(line);
}