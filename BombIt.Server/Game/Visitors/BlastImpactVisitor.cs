using BombIt.Server.Game.Iterators;
using BombIt.Server.Game.Models;

namespace BombIt.Server.Game.Visitors;

// Visitor Pattern - ConcreteVisitor #1: sprogimo bangos poveikis skirtingiems arenos objektams
public sealed class BlastImpactVisitor : IArenaVisitor
{
    private const int DefaultExplosionRefreshTicks = 19;

    private readonly int _blastX;
    private readonly int _blastY;
    private readonly PowerUpGrid _powerUps;
    private readonly List<Player> _killedPlayers = new();

    public bool HasActiveExplosionOnCell { get; private set; }
    public IReadOnlyList<Player> KilledPlayers => _killedPlayers;

    public BlastImpactVisitor(int blastX, int blastY, PowerUpGrid powerUps)
    {
        ArgumentNullException.ThrowIfNull(powerUps);
        _blastX = blastX;
        _blastY = blastY;
        _powerUps = powerUps;
    }

    public void Visit(Player player)
    {
        if (!player.IsAlive || player.InvulnerabilityTicks > 0)
            return;

        double pLeft = player.X - 0.35;
        double pRight = player.X + 0.35;
        double pTop = player.Y - 0.35;
        double pBottom = player.Y + 0.35;

        double left = _blastX;
        double right = _blastX + 1;
        double top = _blastY;
        double bottom = _blastY + 1;

        if (pLeft < right && pRight > left && pTop < bottom && pBottom > top)
        {
            player.IsAlive = false;
            _killedPlayers.Add(player);
        }
    }

    public void Visit(Bomb bomb)
    {
        if (bomb.CellX == _blastX && bomb.CellY == _blastY && bomb.RemainingTicks > 0)
        {
            bomb.RemainingTicks = 0; // Grandinine reakcija kitame cikle
        }
    }

    public void Visit(PowerUp powerUp)
    {
        if (powerUp.CellX == _blastX && powerUp.CellY == _blastY)
        {
            _powerUps.RemoveAt(powerUp.X, powerUp.Y);
        }
    }

    public void Visit(Explosion explosion)
    {
        if (explosion.CellX == _blastX && explosion.CellY == _blastY && explosion.RemainingTicks > 0)
        {
            explosion.RemainingTicks = DefaultExplosionRefreshTicks;
            HasActiveExplosionOnCell = true;
        }
    }
}
