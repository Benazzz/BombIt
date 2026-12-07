namespace BombIt.Server.Game.Visitors;

// Visitor Pattern - Element interfeisas
public interface IArenaElement
{
    void Accept(IArenaVisitor visitor);
}
