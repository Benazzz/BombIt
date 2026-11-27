namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - parseris: is teksto sukuria israisku medi (AST)
public class CommandParser
{
    public ICommandExpression Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new FormatException("Tuscia komanda");

        var commands = input
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseCommand)
            .ToList();

        if (commands.Count == 0)
            throw new FormatException("Tuscia komanda");

        return commands.Count == 1
            ? commands[0]
            : new SequenceExpression(commands);
    }

    private static ICommandExpression ParseCommand(string text)
    {
        var tokens = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var keyword = tokens[0].ToLowerInvariant();

        switch (keyword)
        {
            case "players":
                ExpectArgs(tokens, 0);
                return new PlayersExpression();

            case "endround":
                ExpectArgs(tokens, 0);
                return new EndRoundExpression();

            case "kill":
                ExpectArgs(tokens, 1);
                return new KillExpression(tokens[1]);

            case "time":
                ExpectArgs(tokens, 1);
                if (!int.TryParse(tokens[1], out var seconds))
                    throw new FormatException($"'{tokens[1]}' nera skaicius");
                return new TimeExpression(seconds);
            case "save":
                ExpectArgs(tokens, 0);
                return new SaveExpression();

            case "restore":
                ExpectArgs(tokens, 0);
                return new RestoreExpression();
            default:
                throw new FormatException($"Nezinoma komanda '{tokens[0]}'");
        }
    }

    private static void ExpectArgs(string[] tokens, int count)
    {
        if (tokens.Length - 1 != count)
            throw new FormatException($"'{tokens[0]}' reikia {count} argumentu");
    }
}