using BombIt.Server.Game.Iterators;
using BombIt.Server.Game.Models;
using BombIt.Server.Game.Services;
using BombIt.Shared.DTOs;

namespace BombIt.Server.Game.Facade;

// Facade Pattern 
public class GameStateSnapshotBuilder
{
    private const int TicksPerSecond = 30;
    private readonly GameStateManagerService _state;

    public GameStateSnapshotBuilder(GameStateManagerService state)
    {
        ArgumentNullException.ThrowIfNull(state);
        _state = state;
    }

    public GameStateDto Build()
    {
        var snapshot = new GameStateDto
        {
            Phase = _state.CurrentPhase,
            HostConnectionId = _state.HostConnectionId,
            CountdownValue = _state.CountdownTicks,
            RoundTimeLeftSeconds = _state.RoundTimeLeftTicks / TicksPerSecond,
            MapVersion = _state.MapVersion,
            Players = _state.GetAllPlayers().Select(BuildPlayer).ToList(),
            Bombs = new List<BombStateDto>(),
            Explosions = new List<ExplosionStateDto>(),
            PowerUps = new List<PowerUpStateDto>(),
            CurrentRound = _state.CurrentRound,
            TotalRounds = _state.TotalRounds,
            IsTieBreak = _state.IsTieBreak,
            IsSuddenDeath = _state.IsSuddenDeath,
            Announcement = _state.Announcement
        };

        // Iterator Pattern - vienodas iteravimas per visas 3 skirtingas duomenu strukturas
        foreach (var collection in _state.GetEntityCollections())
        {
            PopulateSnapshot(collection.CreateIterator(), snapshot);
        }

        return snapshot;
    }

    private static void PopulateSnapshot(IIterator<IGameEntity> iterator, GameStateDto snapshot)
    {
        for (iterator.First(); iterator.HasNext(); )
        {
            IGameEntity entity = iterator.Next();
            entity.WriteToSnapshot(snapshot);
        }
    }

    private PlayerStateDto BuildPlayer(Player player)
    {
        var dto = player.ToDto();
        dto.Score = _state.GetScore(player.ConnectionId);
        dto.IsInMatch = _state.IsInMatch(player.ConnectionId);
        dto.IsSpectator = !_state.IsInRound(player.ConnectionId);
        return dto;
    }
}