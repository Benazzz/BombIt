using BombIt.Server.Game.Models;

namespace BombIt.Server.Game.Iterators;

// Iterator Pattern - ConcreteIterator #3 (mazgu rodykliu iteratorius)
public sealed class ExplosionLinkedListIterator : IIterator<Explosion>
{
    private readonly ExplosionLinkedList _aggregate;
    private LinkedListNode<Explosion>? _nextNode;
    private Explosion? _current;

    public ExplosionLinkedListIterator(ExplosionLinkedList aggregate)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        _aggregate = aggregate;
        First();
    }

    public Explosion CurrentItem =>
        _current ?? throw new InvalidOperationException("Iteratorius dar nepradetas.");

    public void First()
    {
        _current = null;
        _nextNode = _aggregate.Head;
    }

    public bool HasNext() => _nextNode is not null;

    public Explosion Next()
    {
        if (_nextNode is null)
            throw new InvalidOperationException("Daugiau elementu nera.");

        _current = _nextNode.Value;
        _nextNode = _nextNode.Next;
        return _current;
    }
}
