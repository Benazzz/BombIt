namespace BombIt.Server.Game.BombPlacement;

public sealed class FreeCellHandler : BombPlacementHandler
{
    public FreeCellHandler(BombPlacementHandler? next = null) : base(next) { }

    public override bool Handle(BombPlacementRequest request)
    {
        // Iterator Pattern - tikriname ar langelyje jau yra bomba
        var iterator = request.Bombs.CreateIterator();
        for (iterator.First(); iterator.HasNext(); )
        {
            var bomb = iterator.Next();
            if (bomb.CellX == request.CellX && bomb.CellY == request.CellY)
                return false;
        }

        return base.Handle(request);
    }
}
