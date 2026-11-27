namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - TerminalExpression: "restore"
// Memento Pattern - paima memento is Caretaker ir grazina Originator
public sealed class RestoreExpression : ICommandExpression
{
    public void Interpret(CommandContext context)
    {
        var memento = context.Snapshots.Pop();
        if (memento is null)
        {
            context.Write("Nepavyko: nera issaugotu busenu");
            return;
        }

        context.Write(context.State.RestoreMemento(memento)
            ? $"Busena atstatyta (liko: {context.Snapshots.Count})"
            : "Nepavyko: busena is kito raundo arba raundas nevyksta");
    }
}