namespace BombIt.Server.Game.Iterators;

// Iterator Pattern - Aggregate interfeisas
public interface IAggregate<out T>
{
    IIterator<T> CreateIterator();
}
