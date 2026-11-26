using BombIt.Shared.Enums;

namespace BombIt.Server.Game.BombPlacement;

public sealed class GamePhaseHandler : BombPlacementHandler
{
    public GamePhaseHandler(BombPlacementHandler? next = null) : base(next) { }

    public override bool Handle(BombPlacementRequest request)
    {
        return request.Phase == GamePhase.Playing && base.Handle(request);
    }
}
