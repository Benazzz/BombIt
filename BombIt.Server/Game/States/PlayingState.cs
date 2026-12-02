using BombIt.Server.Game.Services;
using BombIt.Shared.Enums;

namespace BombIt.Server.Game.States;

// State Pattern - vyksta roundas
public sealed class PlayingState : GameState
{
    public override GamePhase Phase => GamePhase.Playing;
    public override bool IsRoundActive => true;

    public override void Tick(GameStateManagerService game)
    {
        game.RunRoundTick();
    }
}