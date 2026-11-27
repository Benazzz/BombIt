namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - NonterminalExpression: "komanda ; komanda ; ..."
public sealed class SequenceExpression : ICommandExpression
{
    private readonly List<ICommandExpression> _expressions;

    public SequenceExpression(List<ICommandExpression> expressions)
    {
        ArgumentNullException.ThrowIfNull(expressions);
        _expressions = expressions;
    }

    public void Interpret(CommandContext context)
    {
        foreach (var expression in _expressions)
            expression.Interpret(context);
    }
}