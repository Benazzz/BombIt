using BombIt.Server.Game.Visitors;
using BombIt.Shared.DTOs;

namespace BombIt.Server.Game.Models;

// Iterator + Visitor Pattern - arenos objektas (IGameEntity, IArenaElement)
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

    // Visitor Pattern - double dispatch (this = Explosion)
    public void Accept(IArenaVisitor visitor) => visitor.Visit(this);

    public ExplosionStateDto ToDto()
    {
        return new ExplosionStateDto
        {
            X = X,
            Y = Y
        };
    }
}
