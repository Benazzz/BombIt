using BombIt.Server.Game.Models;

namespace BombIt.Server.Game.Iterators;

// Iterator Pattern - ConcreteAggregate #1 (dinaminis sarasas List<Bomb>)
public sealed class BombList : IAggregate<Bomb>
{
    private readonly List<Bomb> _bombs = new();

    public int Count => _bombs.Count;

    public void Add(Bomb bomb)
    {
        ArgumentNullException.ThrowIfNull(bomb);
        _bombs.Add(bomb);
    }

    public bool Remove(Bomb bomb) => _bombs.Remove(bomb);

    public void Clear() => _bombs.Clear();

    internal Bomb GetAt(int index) => _bombs[index];

    public IIterator<Bomb> CreateIterator() => new BombListIterator(this);
}
