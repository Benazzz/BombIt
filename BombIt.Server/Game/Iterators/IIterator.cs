namespace BombIt.Server.Game.Iterators;

// Iterator Pattern - Iterator interfeisas
public interface IIterator<out T>
{
    void First();
    bool HasNext();
    T Next();
    T CurrentItem { get; }
}
