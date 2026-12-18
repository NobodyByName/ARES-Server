using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The calls that show a hit a player took (<see cref="PlayerHitReport"/>): the hit reaction every client showing the
/// character plays, and for the player's own client the damage record, the hit's gameplay cue and the shield's break. A
/// heal of a heal over time (<see cref="HealTick"/>) shows as a hit reaction and damage record of negative damage.
/// </summary>
internal static class PlayerHitMessages
{
    /// <summary>
    /// The hit reaction on the character's health component: the hit's horizontal direction from the attack's origin, what
    /// dealt it, the health it took, whether it hit the head and its damage tag. The client that caused it skips it.
    /// </summary>
    /// <param name="hit">The hit.</param>
    /// <param name="causer">What dealt it, as the receiving client can name it.</param>
    /// <returns>The call.</returns>
    public static HitReactCall HitReact(PlayerHitReport hit, NetObjectReference causer)
    {
        ArgumentNullException.ThrowIfNull(hit);
        PlayerHitSource source = hit.Source;
        Vector3D direction = new(source.ImpactLocation.X - source.AttackOrigin.X, source.ImpactLocation.Y - source.AttackOrigin.Y,
            source.ImpactLocation.Z - source.AttackOrigin.Z);
        return new HitReactCall(HitReactCall.HitNormalOf(direction), causer, hit.Outcome.HealthDealt, hit.Headshot, source.DamageTag, true);
    }

    /// <summary>The damage record on the character's health component, for the player's own client.</summary>
    /// <param name="hit">The hit.</param>
    /// <param name="instigator">The actor that dealt it, as the client can name it.</param>
    /// <param name="causer">What dealt it, as the client can name it.</param>
    /// <returns>The call.</returns>
    public static DamageTakenCall DamageTaken(PlayerHitReport hit, NetObjectReference instigator, NetObjectReference causer)
    {
        ArgumentNullException.ThrowIfNull(hit);
        PlayerHitSource source = hit.Source;
        return new DamageTakenCall(instigator, causer, (float)hit.Outcome.RawDamage, (float)hit.Outcome.HealthDealt, hit.Outcome.DamageType,
            (float)hit.Outcome.CurrentHealth, (float)hit.Outcome.PreviousHealth, source.AttackOrigin, source.ImpactLocation, source.ImpactNormal);
    }

    /// <summary>
    /// The hit reaction a heal of a heal over time plays: no direction, caused by the character itself, the heal as negative
    /// damage (the effect's single-precision magnitude) and the heal's tag.
    /// </summary>
    /// <param name="heal">The heal.</param>
    /// <param name="character">The healed character, as its client names it.</param>
    /// <param name="tag">The heal's tag (<see cref="Ares.Common.GameData.ResolvedGameNames.PoisonDamageTag"/>).</param>
    /// <returns>The call.</returns>
    public static HitReactCall HealReact(HealTick heal, NetObjectReference character, NetGameplayTag tag)
    {
        ArgumentNullException.ThrowIfNull(heal);
        return new HitReactCall(default, character, (float)-heal.Amount, false, tag, true);
    }

    /// <summary>
    /// The damage record of a heal of a heal over time, for the player's own client: dealt by the character itself, the heal
    /// as negative damage of the first damage type, the health before and after, and no attack origin or impact.
    /// </summary>
    /// <param name="heal">The heal.</param>
    /// <param name="character">The healed character, as its client names it.</param>
    /// <returns>The call.</returns>
    public static DamageTakenCall HealTaken(HealTick heal, NetObjectReference character)
    {
        ArgumentNullException.ThrowIfNull(heal);
        return new DamageTakenCall(character, character, (float)-heal.Amount, (float)-heal.Amount, ArcDamageType.Blunt, (float)heal.CurrentHealth,
            (float)heal.PreviousHealth, default, default, default);
    }

    /// <summary>
    /// The hit's gameplay cue on the character's ability system: its damage tag, the health it took as a share of the
    /// character's maximum health, where it hit, who dealt it and the first part.
    /// </summary>
    /// <param name="hit">The hit.</param>
    /// <param name="instigator">The actor that dealt it, as the client can name it.</param>
    /// <param name="maxHealth">The character's maximum health.</param>
    /// <returns>The call.</returns>
    public static GameplayCueExecutedCall Cue(PlayerHitReport hit, NetObjectReference instigator, double maxHealth)
    {
        ArgumentNullException.ThrowIfNull(hit);
        float magnitude = maxHealth > 0 ? (float)(hit.Outcome.HealthDealt / maxHealth) : 0;
        return new GameplayCueExecutedCall(hit.Source.DamageTag,
            new GameplayCueParameters(magnitude, 0, hit.Source.ImpactLocation, default, instigator, [0]));
    }

    /// <summary>Gameplay cues as one content block of the ability system.</summary>
    /// <param name="cues">The cues, in order.</param>
    /// <returns>The block.</returns>
    public static ActorContentBlock CueBlock(IEnumerable<GameplayCueExecutedCall> cues)
    {
        ArgumentNullException.ThrowIfNull(cues);
        BitWriter writer = new();
        foreach (GameplayCueExecutedCall cue in cues)
        {
            cue.ToPayload().Write(writer, GameplayCueExecutedCall.FieldCount);
        }

        return new ActorContentBlock(writer.ToArray(), writer.Length, false);
    }
}
