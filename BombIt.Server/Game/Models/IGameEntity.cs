using BombIt.Server.Game.Visitors;
using BombIt.Shared.DTOs;

namespace BombIt.Server.Game.Models;

// Iterator + Visitor Pattern - bendras arenos objektu interfeisas
public interface IGameEntity : IArenaElement
{
    int CellX { get; }
    int CellY { get; }
    void Tick();
    void WriteToSnapshot(GameStateDto snapshot);
}
