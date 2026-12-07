using BombIt.Server.Game.Models;

namespace BombIt.Server.Game.Iterators;

// Iterator Pattern - ConcreteIterator #2 (dvimacio masyvo filtruojantis iteratorius)
public sealed class PowerUpGridIterator : IIterator<PowerUp>
{
    private readonly PowerUpGrid _aggregate;
    private int _row;
    private int _col;
    private PowerUp? _current;

    public PowerUpGridIterator(PowerUpGrid aggregate)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        _aggregate = aggregate;
        First();
    }

    public PowerUp CurrentItem =>
        _current ?? throw new InvalidOperationException("Iteratorius dar nepradetas.");

    public void First()
    {
        _current = null;
        _row = 0;
        _col = -1;
        MoveCursorToNextItem();
    }

    public bool HasNext()
    {
        if (_row < _aggregate.Height && _aggregate.GetCell(_col, _row) is null)
        {
            MoveCursorToNextItem();
        }

        return _row < _aggregate.Height;
    }

    public PowerUp Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("Daugiau elementu nera.");

        _current = _aggregate.GetCell(_col, _row)!;
        MoveCursorToNextItem();
        return _current;
    }

    private void MoveCursorToNextItem()
    {
        _col++;
        while (_row < _aggregate.Height)
        {
            while (_col < _aggregate.Width)
            {
                if (_aggregate.GetCell(_col, _row) is not null)
                    return;

                _col++;
            }

            _row++;
            _col = 0;
        }
    }
}
