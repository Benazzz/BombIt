namespace BombIt.Server.Game.Interpreter;

// Interpreter Pattern - TerminalExpression: "save"
// Memento Pattern - paima memento is Originator ir atiduoda Caretaker
public sealed class SaveExpression : ICommandExpression
{
    public void Interpret(CommandContext context)
    {
        var memento = context.State.CreateMemento();
        if (memento is null)
        {
            context.Write("Nepavyko: raundas nevyksta");
            return;
        }

        context.Snapshots.Push(memento);
        context.Write($"Busena issaugota (is viso: {context.Snapshots.Count})");
    }
}