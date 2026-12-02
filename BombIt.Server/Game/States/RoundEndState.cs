using BombIt.Server.Game.Services;
using BombIt.Shared.Enums;

namespace BombIt.Server.Game.States;

// State Pattern - rodomas raundo rezultatas
public sealed class RoundEndState : GameState
{
    public override GamePhase Phase => GamePhase.RoundEnd;

    public override void Tick(GameStateManagerService game)
    {
        if (game.CountdownFinished())
            game.AdvanceMatch();
    }
}