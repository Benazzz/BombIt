namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - TerminalExpression: "endround"
public sealed class EndRoundExpression : ICommandExpression
{
    public void Interpret(CommandContext context)
    {
        context.Write(context.State.ForceEndRound()
            ? "Raundas baigtas"
            : "Nepavyko: raundas nevyksta");
    }
}