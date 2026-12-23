using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The cold a map condition brings to a raid (<see cref="RoundConfiguration.Cold"/>): it follows where each player stands,
/// indoors or outdoors, and hurts those who freeze.
/// </summary>
public sealed class RoundCold
{
    private const string SourceName = "cold";

    // Height above the feet of the point that decides whether a character is indoors: its capsule's centre.
    private const double StandingCentre = 92;
    private const double CrouchedCentre = 60;

    private readonly ColdExposure _exposure;
    private readonly IndoorSpaces _indoors;
    private readonly PlayerDamageLog _damage;
    private readonly ResolvedGameNames _names;

    private RoundCold(ColdExposure exposure, IndoorSpaces indoors, PlayerDamageLog damage, ResolvedGameNames names)
    {
        _exposure = exposure;
        _indoors = indoors;
        _damage = damage;
        _names = names;
    }

    /// <summary>The cold of a round.</summary>
    /// <param name="round">The round configuration.</param>
    /// <param name="gameData">The game data: the map's indoor boxes and the damage tag clients are shown.</param>
    /// <param name="activeDataLayers">The raid's active data layers.</param>
    /// <param name="damage">Where the damage goes.</param>
    /// <returns>The cold, or null when the round has none.</returns>
    public static RoundCold? Of(RoundConfiguration round, RaidGameData gameData, IReadOnlyCollection<string> activeDataLayers, PlayerDamageLog damage)
    {
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(gameData);
        ArgumentNullException.ThrowIfNull(damage);
        return round.Cold is { } exposure
            ? new RoundCold(exposure, new IndoorSpaces(gameData.Map.IndoorVolumes, activeDataLayers), damage, gameData.Data.Names)
            : null;
    }

    /// <summary>The state of a player who joins the raid.</summary>
    /// <param name="vitals">Their character's vitals.</param>
    /// <returns>A warm character's state.</returns>
    public PlayerCold StateOf(PlayerVitals vitals) => new(_exposure, vitals);

    /// <summary>Cools or warms a player still in the raid, and hurts one who freezes.</summary>
    /// <param name="player">The player.</param>
    /// <param name="spawnedAt">World time their character spawned.</param>
    /// <param name="now">World time, in seconds.</param>
    public void Advance(RaidPlayer player, double spawnedAt, double now)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (player.Cold is not { } cold || player.Motion?.Motion is not { } motion)
        {
            return;
        }

        double centre = motion.Character?.MovementStance == CharacterStance.Crouch ? CrouchedCentre : StandingCentre;
        Vector3D body = motion.Position with { Z = motion.Position.Z + centre };
        for (int executions = cold.Advance(_indoors.IsIndoors(body), spawnedAt, now); executions > 0; executions--)
        {
            _ = _damage.Apply(player, new PlayerHit([new PlayerDamagePart(ArcDamageType.ArmorBypass, FreezingEffect.Damage)], null), SourceName,
                new PlayerHitSource(0, null, null, body, body, default, _names.FreezingDamageTag));
        }
    }
}
