using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.GameData;

/// <summary>The explosions of an ARC class: the capabilities of its capability service that blow one of its parts up.</summary>
/// <param name="ArcClass">The ARC's Blueprint class path.</param>
/// <param name="Explosions">Its explosion capabilities, by capability id.</param>
public sealed record ArcExplosionSet(string ArcClass, IReadOnlyList<ArcExplosion> Explosions);

/// <summary>
/// A capability of an ARC that blows it up: its parts, the turret state machine that winds it up, the ability's timer and
/// what the blast does. Times are in seconds.
/// </summary>
/// <param name="CapabilityId">The capability id (see <see cref="ArcWeapon"/>).</param>
/// <param name="Name">The capability's name (<c>OptionalName</c>), for example <c>Explode</c>.</param>
/// <param name="PartIds">The parts the capability belongs to, by part id (see <see cref="ArcDamageModel"/>); the blast starts from them.</param>
/// <param name="RequiredIntactness">Share of <paramref name="PartIds"/> that must be intact for the capability to work (see <see cref="ArcWeapon"/>).</param>
/// <param name="RequireTargetToStart">Whether the capability starts only with a target (<c>bRequireTargetToStart</c>).</param>
/// <param name="StateMachineClass">Class path of the capability's state machine.</param>
/// <param name="WindUpSeconds">Time from the state machine's wind-up to its activation (<c>WindUpTime</c>).</param>
/// <param name="WindDownSeconds">Time from an interrupted wind-up to its stop (<c>WindDownTime</c>).</param>
/// <param name="AbilityClass">Class path of the ability the activation runs.</param>
/// <param name="TimerSeconds">Time from the activation to the blast (<c>ExplosionTimer</c>).</param>
/// <param name="DamageEffect">Class path of the gameplay effect the blast applies (<c>ExplosionEffect</c>).</param>
/// <param name="Damage">The damage of each type at the full share, before the target's modifiers.</param>
/// <param name="Area">Where the blast reaches and how it weakens.</param>
/// <param name="DestroyedPartIds">The ARC's own parts the blast breaks outright once it has dealt its damage (<c>ForceDestroyPartQuery</c>).</param>
public sealed record ArcExplosion(
    int CapabilityId,
    string Name,
    IReadOnlyList<int> PartIds,
    double RequiredIntactness,
    bool RequireTargetToStart,
    string StateMachineClass,
    double WindUpSeconds,
    double WindDownSeconds,
    string AbilityClass,
    double TimerSeconds,
    string DamageEffect,
    IReadOnlyList<ArcAttackDamage> Damage,
    ArcBlastArea Area,
    IReadOnlyList<int> DestroyedPartIds);

/// <summary>The sphere a blast reaches (a Blueprint deriving from <c>UPioneerSphereTargetType</c>).</summary>
/// <param name="TargetClass">Class path of the target type.</param>
/// <param name="Radius">The sphere's radius, in centimetres (<c>Radius</c>).</param>
/// <param name="Falloff">
/// Share of the damage by distance over <paramref name="Radius"/>, 0 to 1 (<c>DamageFalloffCurve</c>); empty when the share
/// drops evenly from 1 at the centre to 0 at the radius.
/// </param>
/// <param name="Occluded">Whether what stands behind the world's collision is spared (<c>bAffectedByOcclusion</c>).</param>
public sealed record ArcBlastArea(string TargetClass, double Radius, IReadOnlyList<FloatCurveKey> Falloff, bool Occluded);

/// <summary>The class defaults of the explosion scripts, which an ARC's explosion takes where its cooked objects set none.</summary>
public static class ArcExplosionDefaults
{
    /// <summary><c>ExplosionTimer</c> of an explode ability, in seconds.</summary>
    public const double TimerSeconds = 3;

    /// <summary><c>Radius</c> of a sphere target type, in centimetres.</summary>
    public const double Radius = 100;

    /// <summary><c>bAffectedByOcclusion</c> of a sphere target type.</summary>
    public const bool Occluded = true;

    /// <summary><c>bUseSphericOcclusionSource</c> of a sphere target type.</summary>
    public const bool SphericOcclusionSource = false;

    /// <summary><c>bCheckTeam</c> of a sphere target type.</summary>
    public const bool ChecksTeam = false;

    /// <summary><c>bIgnoreSelf</c> of a part's explosion settings.</summary>
    public const bool IgnoresSelf = false;

    /// <summary>The collision channel that shields a character from a blast.</summary>
    public const CollisionChannel OcclusionTraceChannel = GameCollisionChannels.DamageOcclusion;

    /// <summary>The collision channel that shields the parts of an ARC from a blast.</summary>
    public const CollisionChannel PartOcclusionTraceChannel = CollisionChannel.Visibility;
}
