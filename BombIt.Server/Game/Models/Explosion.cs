using BombIt.Shared.DTOs;

namespace BombIt.Server.Game.Models;

// Iterator Pattern - arenos objektas (IGameEntity)
public class Explosion : IGameEntity
{
    public double X { get; set; }
    public double Y { get; set; }
    public int RemainingTicks { get; set; }

    public int CellX => (int)Math.Floor(X);
    public int CellY => (int)Math.Floor(Y);

    public Explosion(double x, double y, int remainingTicks)
    {
        X = x;
        Y = y;
        RemainingTicks = remainingTicks;
    }

    public void Tick() => RemainingTicks--;

    public void WriteToSnapshot(GameStateDto snapshot) => snapshot.Explosions.Add(ToDto());

    public ExplosionStateDto ToDto()
    {
        return new ExplosionStateDto
        {
            X = X,
            Y = Y
        };
    }
}
