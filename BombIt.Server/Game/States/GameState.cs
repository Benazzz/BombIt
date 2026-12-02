using BombIt.Server.Game.Services;
using BombIt.Shared.Enums;

namespace BombIt.Server.Game.States;

// State Pattern - State: bendra visu zaidimo busenu sasaja
public abstract class GameState
{
    public abstract GamePhase Phase { get; }

    public virtual void Tick(GameStateManagerService game) { }

    public virtual bool CanStartMatch => false;
    public virtual bool IsRoundActive => false;
    public virtual bool JoinsAsSpectator => true;
}