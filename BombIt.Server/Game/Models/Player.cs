using BombIt.Server.Game.Iterators;
using BombIt.Server.Game.Visitors;
using BombIt.Shared.DTOs;
using BombIt.Shared.Enums;

namespace BombIt.Server.Game.Models;

// Visitor Pattern - ConcreteElement (IArenaElement)
public class Player : IArenaElement
{
    public string ConnectionId { get; }
    public string Name { get; }
    public double X { get; set; }
    public double Y { get; set; }
    public bool IsAlive { get; set; } = true;

    // Power-up stats
    public int MaxBombs { get; set; } = 1;
    public int BombRadius { get; set; } = 1;
    public double SpeedMultiplier { get; set; } = 1.0;
    public int InvulnerabilityTicks { get; set; } = 0;

    public Player(string connectionId, string name, double startX, double startY)
    {
        ConnectionId = connectionId;
        Name = name;
        X = startX;
        Y = startY;
    }

    public void ResetPowerUps()
    {
        MaxBombs = 1;
        BombRadius = 1;
        SpeedMultiplier = 1.0;
        InvulnerabilityTicks = 0;
    }

    // Iterator Pattern - skaiciuoja aktyvias zaidejo bombas per iteratoriu
    public int ActiveBombCount(IAggregate<Bomb> bombs)
    {
        ArgumentNullException.ThrowIfNull(bombs);
        int count = 0;
        var iterator = bombs.CreateIterator();
        for (iterator.First(); iterator.HasNext(); )
        {
            if (iterator.Next().OwnerId == ConnectionId)
                count++;
        }
        return count;
    }

    // Visitor Pattern - double dispatch (this = Player)
    public void Accept(IArenaVisitor visitor) => visitor.Visit(this);

    public PlayerStateDto ToDto()
    {
        return new PlayerStateDto
        {
            PlayerId = ConnectionId,
            Name = Name,
            X = X,
            Y = Y,
            IsAlive = IsAlive,
            IsInvulnerable = InvulnerabilityTicks > 0
        };
    }
}