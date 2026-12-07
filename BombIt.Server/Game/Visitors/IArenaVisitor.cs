using BombIt.Server.Game.Models;

namespace BombIt.Server.Game.Visitors;

// Visitor Pattern - Visitor interfeisas (4 arenos klasiu tipams)
public interface IArenaVisitor
{
    void Visit(Player player);
    void Visit(Bomb bomb);
    void Visit(PowerUp powerUp);
    void Visit(Explosion explosion);
}
