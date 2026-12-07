using BombIt.Server.Game.Iterators;
using BombIt.Server.Game.Models;

namespace BombIt.Server.Game.Visitors;

// Visitor Pattern - ConcreteVisitor #2: Sudden Death režimo poveikis visiems arenos objektams
public sealed class SuddenDeathVisitor : IArenaVisitor
{
    private readonly PowerUpGrid _powerUps;

    public SuddenDeathVisitor(PowerUpGrid powerUps)
    {
        ArgumentNullException.ThrowIfNull(powerUps);
        _powerUps = powerUps;
    }

    public void Visit(Player player)
    {
        if (!player.IsAlive)
            return;

        player.InvulnerabilityTicks = 0;
        player.MaxBombs = Math.Max(player.MaxBombs, 3);
        player.BombRadius = Math.Max(player.BombRadius, 3);
        player.SpeedMultiplier = Math.Max(player.SpeedMultiplier, 1.4);
    }

    public void Visit(Bomb bomb)
    {
        // Pagreitiname jau padetu bombu sprogima (~1.15 s), bet nekeiciame ju spindulio,
        // kad salia stovintis zaidejas nebutu netiketai nuzudytas is toli
        bomb.RemainingTicks = Math.Min(bomb.RemainingTicks, 35);
    }

    public void Visit(PowerUp powerUp)
    {
        _powerUps.RemoveAt(powerUp.X, powerUp.Y);
    }

    public void Visit(Explosion explosion)
    {
        explosion.RemainingTicks += 15;
    }
}
