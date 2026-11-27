namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - TerminalExpression: "kill <vardas>"
public sealed class KillExpression : ICommandExpression
{
    private readonly string _playerName;

    public KillExpression(string playerName)
    {
        _playerName = playerName;
    }

    public void Interpret(CommandContext context)
    {
        context.Write(context.State.KillPlayer(_playerName)
            ? $"{_playerName} nuzudytas"
            : $"Nepavyko: {_playerName} nerastas arba raundas nevyksta");
    }
}