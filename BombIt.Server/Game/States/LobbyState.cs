using BombIt.Shared.Enums;

namespace BombIt.Server.Game.States;

// State Pattern - laukiama zaideju, Host'as gali pradeti maca
public sealed class LobbyState : GameState
{
    public override GamePhase Phase => GamePhase.Lobby;
    public override bool CanStartMatch => true;
    public override bool JoinsAsSpectator => false;
}