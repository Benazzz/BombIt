using BombIt.Server.Game.Models;
using BombIt.Server.Game.PowerUps.Products;
using BombIt.Server.Game.PowerUps.Strategies;
using BombIt.Shared.Enums;

namespace BombIt.Server.Game.PowerUps.Factories;

public sealed class PowerUpFactory : PowerUpCreator
{
    // Flyweight Pattern - Client: strategijos imamos iš bendro baseino, o ne kuriamos kiekvienam power-up
    private readonly PowerUpStrategyFlyweightFactory _strategies = new();   
    
    public override PowerUp CreatePowerUp(PowerUpType type, int x, int y)
    {
        var strategy = _strategies.GetStrategy(type);
        return type switch
        {
            PowerUpType.BombUp => new BombUp(x, y, strategy),
            PowerUpType.FireUp => new FireUp(x, y, strategy),
            PowerUpType.SpeedUp => new SpeedUp(x, y, strategy),
            PowerUpType.Invulnerability => new InvulnerabilityPowerUp(x, y, strategy),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown power-up type.")
        };
    }
}
