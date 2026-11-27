namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - TerminalExpression: "time <sekundes>"
public sealed class TimeExpression : ICommandExpression
{
    private readonly int _seconds;

    public TimeExpression(int seconds)
    {
        _seconds = seconds;
    }

    public void Interpret(CommandContext context)
    {
        context.Write(context.State.SetRoundTimeLeft(_seconds)
            ? $"Raundo laikas nustatytas: {_seconds} s"
            : "Nepavyko: raundas nevyksta arba netinkamas laikas");
    }
}