using BombIt.Server.Game.Models;
using BombIt.Shared.Enums;

namespace BombIt.Server.Game.BombPlacement;

public sealed class BombPlacementRequest
{
    public GamePhase Phase { get; }
    public Player Player { get; }
    public IReadOnlyCollection<Bomb> Bombs { get; }
    public int CellX { get; }
    public int CellY { get; }

    public BombPlacementRequest(GamePhase phase, Player player, IReadOnlyCollection<Bomb> bombs)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(bombs);
        Phase = phase;
        Player = player;
        Bombs = bombs;
        CellX = (int)Math.Floor(player.X);
        CellY = (int)Math.Floor(player.Y);
    }
}
