using BombIt.Shared.DTOs;

namespace BombIt.Server.Game.Models;

// Iterator Pattern - bendras arenos objektu interfeisas vienodam iteravimui
public interface IGameEntity
{
    int CellX { get; }
    int CellY { get; }
    void Tick();
    void WriteToSnapshot(GameStateDto snapshot);
}
