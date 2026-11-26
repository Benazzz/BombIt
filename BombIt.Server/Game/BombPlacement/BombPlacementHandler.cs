namespace BombIt.Server.Game.BombPlacement;

public abstract class BombPlacementHandler
{
    private readonly BombPlacementHandler? _next;

    protected BombPlacementHandler(BombPlacementHandler? next = null)
    {
        _next = next;
    }

    public virtual bool Handle(BombPlacementRequest request)
    {
        return _next?.Handle(request) ?? true;
    }
}
