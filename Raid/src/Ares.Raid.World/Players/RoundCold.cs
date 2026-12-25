using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The cold of a raid: a map condition's, everywhere outdoors (<see cref="RoundConfiguration.Cold"/>), or that of the flash
/// freezes, outdoors in the area there is one over (<see cref="FlashFreezeStates"/>). It follows where each player stands and
/// hurts those who freeze.
/// </summary>
/// <param name="exposure">How the cold works.</param>
/// <param name="indoors">The raid's indoor boxes.</param>
/// <param name="damage">Where the damage goes.</param>
/// <param name="names">The game's names: the damage tag clients are shown.</param>
/// <param name="freezes">The flash freezes the cold comes with; null for a map condition's cold.</param>
public sealed class RoundCold(ColdExposure exposure, IndoorSpaces indoors, PlayerDamageLog damage, ResolvedGameNames names, FlashFreezeStates? freezes = null)
{
    private const string SourceName = "cold";

    private readonly ColdExposure _exposure = exposure ?? throw new ArgumentNullException(nameof(exposure));
    private readonly IndoorSpaces _indoors = indoors ?? throw new ArgumentNullException(nameof(indoors));
    private readonly PlayerDamageLog _damage = damage ?? throw new ArgumentNullException(nameof(damage));
    private readonly ResolvedGameNames _names = names ?? throw new ArgumentNullException(nameof(names));
    private readonly FreezingEffect _effect = freezes is null ? FreezingEffect.MapCondition : FreezingEffect.FlashFreeze;

    /// <summary>The state of a player who joins the raid.</summary>
    /// <param name="vitals">Their character's vitals.</param>
    /// <returns>A warm character's state.</returns>
    public PlayerCold StateOf(PlayerVitals vitals) => new(_exposure, vitals, _effect, indoors: freezes is not null);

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

        Vector3D body = IndoorSpaces.BodyOf(motion.Position, motion.Character?.OnCrouchedCapsule ?? false);
        bool sheltered = freezes?.Over(body) == false || _indoors.IsIndoors(body);
        for (int executions = cold.Advance(sheltered, spawnedAt, now); executions > 0; executions--)
        {
            _ = _damage.Apply(player, new PlayerHit([new PlayerDamagePart(ArcDamageType.ArmorBypass, _effect.Damage)], null), SourceName,
                new PlayerHitSource(0, null, null, body, body, default, _names.FreezingDamageTag));
        }
    }
}
