namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - AbstractExpression
public interface ICommandExpression
{
    void Interpret(CommandContext context);
}