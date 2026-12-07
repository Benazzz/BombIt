using BombIt.Server.Game.Models;

namespace BombIt.Server.Game.Iterators;

// Iterator Pattern - ConcreteAggregate #3 (dvipusis susietas sarasas LinkedList<Explosion>)
public sealed class ExplosionLinkedList : IAggregate<Explosion>
{
    private readonly LinkedList<Explosion> _explosions = new();

    public int Count => _explosions.Count;

    internal LinkedListNode<Explosion>? Head => _explosions.First;

    public void Add(Explosion explosion)
    {
        ArgumentNullException.ThrowIfNull(explosion);
        _explosions.AddLast(explosion);
    }

    public bool Remove(Explosion explosion) => _explosions.Remove(explosion);

    public void Clear() => _explosions.Clear();

    public IIterator<Explosion> CreateIterator() => new ExplosionLinkedListIterator(this);
}
