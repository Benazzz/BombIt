using BombIt.Server.Game.Services;
using BombIt.Shared.Enums;

namespace BombIt.Server.Game.States;

// State Pattern - rodomas maco laimetojas, po to grizta i Lobby
public sealed class MatchEndState : GameState
{
    public override GamePhase Phase => GamePhase.MatchEnd;

    public override void Tick(GameStateManagerService game)
    {
        if (game.CountdownFinished())
            game.TransitionTo(new LobbyState());
    }
}