using BombIt.Shared.DTOs;

namespace BombIt.Server.Game.Models;

// Iterator Pattern - arenos objektas (IGameEntity)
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

    public BombStateDto ToDto()
    {
        return new BombStateDto
        {
            X = X,
            Y = Y
        };
    }
}
