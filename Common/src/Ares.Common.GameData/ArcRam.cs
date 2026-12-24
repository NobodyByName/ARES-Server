using System.Text.Json.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Physics;

namespace Ares.Common.GameData;

/// <summary>The rams of an ARC class: the capabilities of its capability service that charge at a target.</summary>
/// <param name="ArcClass">The ARC's Blueprint class path.</param>
/// <param name="Rams">Its ram capabilities, by capability id.</param>
public sealed record ArcRamSet(string ArcClass, IReadOnlyList<ArcRam> Rams);

/// <summary>
/// A capability with which an ARC charges at its target and past it, and hurts whoever is in its way: its parts, the state
/// machine that winds it up and the ability that moves it. Times are in seconds, distances in centimetres and speeds in cm/s.
/// </summary>
/// <param name="CapabilityId">The capability id (see <see cref="ArcWeapon"/>).</param>
/// <param name="Name">The capability's name (<c>OptionalName</c>), for example <c>RamMove</c>.</param>
/// <param name="PartIds">The parts the capability belongs to, by part id (see <see cref="ArcDamageModel"/>).</param>
/// <param name="RequiredIntactness">Share of <paramref name="PartIds"/> that must be intact for the capability to work (see <see cref="ArcWeapon"/>).</param>
/// <param name="StateMachineClass">Class path of the capability's state machine.</param>
/// <param name="WindUpSeconds">Time from the state machine's wind-up to its activation (<c>WindUpTime</c>).</param>
/// <param name="ReadySeconds">Time it waits wound up before its activation (<c>ReadyTime</c>).</param>
/// <param name="WindDownSeconds">Time from the end of the charge until it can charge again (<c>WindDownTime</c>).</param>
/// <param name="AbilityClass">Class path of the ability the activation runs.</param>
/// <param name="Overshoot">How far past its target it aims (<c>ExtrapolateTargetLocationByMeters</c>).</param>
/// <param name="MaxSeconds">Longest it charges (<c>MaxTime</c>).</param>
/// <param name="TrackingSpeed">How fast the place it charges at follows the target; 0 when it stays put (<c>TargetTrackingVelocity</c>).</param>
/// <param name="MaxTurnDegrees">It gives up once it is turned this far off the way it set out (<c>MaxTurnDegrees</c>).</param>
/// <param name="Hits">Whether it hits what it runs into at all (<c>bApplyKnockbacks</c>).</param>
/// <param name="Reach">Radius of the ball around its middle that hits (<c>ApplicationRadius</c>).</param>
/// <param name="LookAheadSeconds">That ball reaches ahead by as far as it moves in this time (<c>LookAheadTime</c>).</param>
/// <param name="Force">The force class with which it pushes what it hits (<c>ForceStrength</c>).</param>
/// <param name="MinSpeed">It hits only while it is faster than this (<c>MininumSpeedToDoRamming</c>).</param>
/// <param name="DamageEffect">Class path of the gameplay effect that deals its damage (of <c>Effects</c>); empty for a ram that hits nothing.</param>
/// <param name="Damage">The damage of each type it deals to whom it hits; none for a ram that hits nothing.</param>
/// <param name="DamageBySpeed">Whether that is what it deals at the speed it charges with, and a share of it when it is slower.</param>
public sealed record ArcRam(
    int CapabilityId,
    string Name,
    IReadOnlyList<int> PartIds,
    double RequiredIntactness,
    string StateMachineClass,
    double WindUpSeconds,
    double ReadySeconds,
    double WindDownSeconds,
    string AbilityClass,
    double Overshoot,
    double MaxSeconds,
    double TrackingSpeed,
    double MaxTurnDegrees,
    bool Hits,
    double Reach,
    double LookAheadSeconds,
    ForceMagnitude Force,
    double MinSpeed,
    string DamageEffect,
    IReadOnlyList<ArcAttackDamage> Damage,
    bool DamageBySpeed)
{
    /// <summary>The fire around it while it charges; null for one without.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ArcRamBurn? Burn { get; init; }
}

/// <summary>The fire around an ARC that charges.</summary>
/// <param name="Radius">Everyone this near to its middle burns, in centimetres (<c>ProximityEffectsRadius</c>).</param>
/// <param name="Effect">Class path of the gameplay effect that burns them (of <c>ProximityTargetEffects</c>).</param>
public sealed record ArcRamBurn(double Radius, string Effect);

/// <summary>The class defaults of the ram ability script, which an ARC's ram takes where its cooked objects set none.</summary>
public static class ArcRamDefaults
{
    /// <summary><c>ExtrapolateTargetLocationByMeters</c>, in metres.</summary>
    public const double OvershootMeters = 0;

    /// <summary><c>MaxTime</c>, in seconds.</summary>
    public const double MaxSeconds = 5;

    /// <summary><c>TargetTrackingVelocity</c>, in cm/s.</summary>
    public const double TrackingSpeed = 1000;

    /// <summary><c>MaxTurnDegrees</c>.</summary>
    public const double MaxTurnDegrees = 45;

    /// <summary><c>bApplyKnockbacks</c>.</summary>
    public const bool Hits = false;

    /// <summary><c>ApplicationRadius</c>, in centimetres.</summary>
    public const double Reach = 100;

    /// <summary><c>LookAheadTime</c>, in seconds.</summary>
    public const double LookAheadSeconds = 0.035;

    /// <summary><c>ForceStrength</c>.</summary>
    public const ForceMagnitude Force = ForceMagnitude.Medium;

    /// <summary><c>MininumSpeedToDoRamming</c>, in cm/s.</summary>
    public const double MinSpeed = 420;
}
