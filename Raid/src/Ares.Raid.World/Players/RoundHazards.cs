using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>What the raid's map condition or its flash freezes do to its players by where they stand: the cold and the wind.</summary>
public sealed class RoundHazards
{
    private readonly RoundCold? _cold;
    private readonly WindExposure? _windExposure;

    private RoundHazards(RoundCold? cold, WindExposure? windExposure, StormWind? wind)
    {
        _cold = cold;
        _windExposure = windExposure;
        Wind = wind;
    }

    /// <summary>The raid's wind storm, or null without one.</summary>
    public StormWind? Wind { get; }

    /// <summary>The hazards of a round.</summary>
    /// <param name="round">The round configuration.</param>
    /// <param name="gameData">The game data: the map's indoor boxes and the names clients are shown.</param>
    /// <param name="activeDataLayers">The raid's active data layers.</param>
    /// <param name="damage">Where the damage goes.</param>
    /// <param name="sessionSeed">The session seed the clients are sent.</param>
    /// <param name="freezes">The raid's flash freezes, or null without any. A map condition with a cold of its own keeps that one.</param>
    /// <returns>The hazards; a regular raid without flash freezes has none.</returns>
    public static RoundHazards Of(RoundConfiguration round, RaidGameData gameData, IReadOnlyCollection<string> activeDataLayers, PlayerDamageLog damage, int sessionSeed,
        FlashFreezeStates? freezes)
    {
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(gameData);
        if (round is { Cold: null, Wind: null } && freezes is null)
        {
            return new RoundHazards(null, null, null);
        }

        IndoorSpaces indoors = new(gameData.Map.IndoorVolumes, activeDataLayers);
        return new RoundHazards(
            (round.Cold ?? freezes?.Design.Cold) is { } cold
                ? new RoundCold(cold, indoors, damage, gameData.Data.Names, round.Cold is null ? freezes : null)
                : null,
            round.Wind,
            round.Wind is { } wind ? new StormWind(wind, indoors, sessionSeed) : null);
    }

    /// <summary>Gives a player who joins the raid what the hazards keep of them.</summary>
    /// <param name="player">The player.</param>
    public void Join(RaidPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        player.Cold = _cold?.StateOf(player.Vitals);
        player.WindDrain = _windExposure is { ShieldDrain: > 0 } ? new WindShieldDrain(_windExposure) : null;
    }

    /// <summary>Lets the hazards work on a player still in the raid.</summary>
    /// <param name="player">The player.</param>
    /// <param name="spawnedAt">World time their character spawned.</param>
    /// <param name="now">World time, in seconds.</param>
    public void Advance(RaidPlayer player, double spawnedAt, double now)
    {
        ArgumentNullException.ThrowIfNull(player);
        _cold?.Advance(player, spawnedAt, now);
        if (player.WindDrain is { } drain && Wind is not null && player.Motion?.Motion is { } motion)
        {
            drain.Advance(player, Wind.On(motion.Position, motion.Character?.OnCrouchedCapsule ?? false, now).Blows, now);
        }
    }

    /// <summary>The wind on a character that is not simulated yet.</summary>
    /// <param name="feet">Where it stands.</param>
    /// <param name="now">World time, in seconds.</param>
    /// <returns>The wind, or null in a raid without a storm.</returns>
    public CharacterWind? WindOn(Vector3D feet, double now) => Wind?.On(feet, false, now);
}
