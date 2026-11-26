namespace BombIt.Server.Game.BombPlacement;

public sealed class FreeCellHandler : BombPlacementHandler
{
    public FreeCellHandler(BombPlacementHandler? next = null) : base(next) { }

    public override bool Handle(BombPlacementRequest request)
    {
        bool cellHasBomb = request.Bombs.Any(b =>
            (int)Math.Floor(b.X) == request.CellX &&
            (int)Math.Floor(b.Y) == request.CellY);

        return !cellHasBomb && base.Handle(request);
    }
}
