using BombIt.Server.Game.Services;
using BombIt.Shared.Enums;

namespace BombIt.Server.Game.States;

// State Pattern - 3 s atgalinis skaiciavimas pries rounda
public sealed class CountdownState : GameState
{
    public override GamePhase Phase => GamePhase.Countdown;

    public override void Tick(GameStateManagerService game)
    {
        if (game.CountdownFinished())
            game.TransitionTo(new PlayingState());
    }
}