namespace BombIt.Server.Game.Memento;

// Memento Pattern 
// Saugo memento istorija, bet nezino ir negali skaityti ju turinio
public class GameSnapshotCaretaker
{
    private readonly Stack<IGameMemento> _history = new();

    public int Count => _history.Count;

    public void Push(IGameMemento memento)
    {
        ArgumentNullException.ThrowIfNull(memento);
        _history.Push(memento);
    }

    public IGameMemento? Pop()
    {
        return _history.Count > 0 ? _history.Pop() : null;
    }
}