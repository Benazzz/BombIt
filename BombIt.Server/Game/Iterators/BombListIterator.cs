using BombIt.Server.Game.Models;

namespace BombIt.Server.Game.Iterators;

// Iterator Pattern - ConcreteIterator #1 (indeksinis dinaminis iteratorius)
public sealed class BombListIterator : IIterator<Bomb>
{
    private readonly BombList _aggregate;
    private int _index = -1;

    public BombListIterator(BombList aggregate)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        _aggregate = aggregate;
    }

    public Bomb CurrentItem =>
        _index >= 0 && _index < _aggregate.Count
            ? _aggregate.GetAt(_index)
            : throw new InvalidOperationException("Iteratorius dar nepradetas arba jau pasibaige.");

    public void First() => _index = -1;

    public bool HasNext() => _index + 1 < _aggregate.Count;

    public Bomb Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("Daugiau elementu nera.");

        _index++;
        return _aggregate.GetAt(_index);
    }
}
