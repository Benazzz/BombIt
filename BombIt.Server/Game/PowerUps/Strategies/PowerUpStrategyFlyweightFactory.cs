using System.Collections.Concurrent;
using BombIt.Shared.Enums;

namespace BombIt.Server.Game.PowerUps.Strategies;

// Flyweight Pattern - FlyweightFactory
// Saugo po vieną bendrą (flyweight) strategijos objektą kiekvienam PowerUpType.
// Strategijos neturi būsenos, todėl saugiai dalijamos tarp visų PowerUp objektų.
public sealed class PowerUpStrategyFlyweightFactory
{
    private readonly ConcurrentDictionary<PowerUpType, IPowerUpStrategy> _pool = new();

    // Kiek skirtingų flyweight objektų šiuo metu sukurta (daugiausiai 4)
    public int PoolSize => _pool.Count;

    public IPowerUpStrategy GetStrategy(PowerUpType type) =>
        _pool.GetOrAdd(type, CreateStrategy);

    private static IPowerUpStrategy CreateStrategy(PowerUpType type) =>
        type switch
        {
            PowerUpType.BombUp => new BombUpStrategy(),
            PowerUpType.FireUp => new FireUpStrategy(),
            PowerUpType.SpeedUp => new SpeedUpStrategy(),
            PowerUpType.Invulnerability => new InvulnerabilityStrategy(),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown power-up type.")
        };
}