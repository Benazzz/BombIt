namespace BombIt.Server.Game.BombPlacement;

public sealed class BombLimitHandler : BombPlacementHandler
{
    public BombLimitHandler(BombPlacementHandler? next = null) : base(next) { }

    public override bool Handle(BombPlacementRequest request)
    {
        return request.Player.ActiveBombCount(request.Bombs) < request.Player.MaxBombs
            && base.Handle(request);
    }
}
