namespace BombIt.Server.Game.BombPlacement;

public sealed class AlivePlayerHandler : BombPlacementHandler
{
    public AlivePlayerHandler(BombPlacementHandler? next = null) : base(next) { }

    public override bool Handle(BombPlacementRequest request)
    {
        return request.Player.IsAlive && base.Handle(request);
    }
}
