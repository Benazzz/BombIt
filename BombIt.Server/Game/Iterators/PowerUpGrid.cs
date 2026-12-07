using BombIt.Server.Game.Models;

namespace BombIt.Server.Game.Iterators;

// Iterator Pattern - ConcreteAggregate #2 (dvimatis masyvas PowerUp?[,])
public sealed class PowerUpGrid : IAggregate<PowerUp>
{
    private PowerUp?[,] _grid;

    public int Width { get; private set; }
    public int Height { get; private set; }

    public PowerUpGrid(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Width = width;
        Height = height;
        _grid = new PowerUp?[height, width];
    }

    public void Place(PowerUp powerUp)
    {
        ArgumentNullException.ThrowIfNull(powerUp);
        if (IsInBounds(powerUp.X, powerUp.Y))
        {
            _grid[powerUp.Y, powerUp.X] = powerUp;
        }
    }

    public void RemoveAt(int x, int y)
    {
        if (IsInBounds(x, y))
        {
            _grid[y, x] = null;
        }
    }

    public void Clear() => Array.Clear(_grid);

    public void ResizeAndClear(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        if (Width == width && Height == height)
        {
            Array.Clear(_grid);
            return;
        }

        Width = width;
        Height = height;
        _grid = new PowerUp?[height, width];
    }

    internal PowerUp? GetCell(int x, int y) => _grid[y, x];

    private bool IsInBounds(int x, int y) =>
        x >= 0 && x < Width && y >= 0 && y < Height;

    public IIterator<PowerUp> CreateIterator() => new PowerUpGridIterator(this);
}
