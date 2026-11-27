namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - TerminalExpression: "players"
public sealed class PlayersExpression : ICommandExpression
{
    public void Interpret(CommandContext context)
    {
        var players = context.State.GetAllPlayers();
        if (players.Count == 0)
        {
            context.Write("Zaideju nera");
            return;
        }

        foreach (var p in players)
            context.Write($"{p.Name} - {(p.IsAlive ? "gyvas" : "mires")}");
    }
}