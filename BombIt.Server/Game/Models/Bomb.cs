using BombIt.Server.Game.Visitors;
using BombIt.Shared.DTOs;

namespace BombIt.Server.Game.Models;

// Iterator + Visitor Pattern - arenos objektas (IGameEntity, IArenaElement)
public class Bomb : IGameEntity
{
    public string OwnerId { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public int RemainingTicks { get; set; }
    public int Radius { get; set; }

    public int CellX => (int)Math.Floor(X);
    public int CellY => (int)Math.Floor(Y);

    public Bomb(string ownerId, double x, double y, int remainingTicks, int radius)
    {
        OwnerId = ownerId;
        X = x;
        Y = y;
        RemainingTicks = remainingTicks;
        Radius = radius;
    }

    public void Tick() => RemainingTicks--;

    public void WriteToSnapshot(GameStateDto snapshot) => snapshot.Bombs.Add(ToDto());

    // Visitor Pattern - double dispatch (this = Bomb)
    public void Accept(IArenaVisitor visitor) => visitor.Visit(this);

    public BombStateDto ToDto()
    {
        return new BombStateDto
        {
            X = X,
            Y = Y
        };
    }
}
