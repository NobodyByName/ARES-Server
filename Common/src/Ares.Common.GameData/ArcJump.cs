using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Common.GameData;

/// <summary>The jumps of an ARC class: the capabilities of its capability service that throw it at a place.</summary>
/// <param name="ArcClass">The ARC's Blueprint class path.</param>
/// <param name="Jumps">Its jump capabilities, by capability id.</param>
public sealed record ArcJumpSet(string ArcClass, IReadOnlyList<ArcJump> Jumps);

/// <summary>
/// A capability with which an ARC jumps in two stages: it is thrown to a place above its target, then falls hard. Whoever is
/// near where it lands is hurt. Times are in seconds, distances in centimetres, speeds in cm/s and angles in degrees.
/// </summary>
/// <param name="CapabilityId">The capability id (see <see cref="ArcWeapon"/>).</param>
/// <param name="Name">The capability's name (<c>OptionalName</c>), for example <c>Short Range Jump Attack</c>.</param>
/// <param name="PartIds">The parts the capability belongs to, by part id (see <see cref="ArcDamageModel"/>).</param>
/// <param name="RequiredIntactness">Share of <paramref name="PartIds"/> that must be intact for the capability to work (see <see cref="ArcWeapon"/>).</param>
/// <param name="StateMachineClass">Class path of the capability's state machine.</param>
/// <param name="WindUpSeconds">Time from the state machine's wind-up to its activation (<c>WindUpTime</c>).</param>
/// <param name="ReadySeconds">Time it waits wound up before its activation (<c>ReadyTime</c>).</param>
/// <param name="WindDownSeconds">Time from the end of the jump until it can jump again (<c>WindDownTime</c>).</param>
/// <param name="AbilityClass">Class path of the ability the activation runs.</param>
/// <param name="Frees">Whether it jumps to some place around it to get free, not at a target.</param>
/// <param name="HeightAboveTarget">How far above its target the first stage ends (<c>Stage1_HeightAboveTarget</c>).</param>
/// <param name="TargetOffset">How far before the target that place is (<c>Stage1_TargetLocationOffset</c>).</param>
/// <param name="BehindOffset">How far behind the target it is moved, by how steep the way to the target is (<c>Stage1_VerticalAngleToBehindOffset</c>).</param>
/// <param name="MaxLaunchAngle">The steepest it is thrown (<c>MaxAllowedVerticalLaunchAngle</c>).</param>
/// <param name="MaxLaunchSpeed">The fastest it is thrown (<c>MaxAllowedLaunchVelocity</c>).</param>
/// <param name="Airtime">Seconds the first stage takes, by how far the target is (<c>DistToTargetToStage1_Airtime</c>).</param>
/// <param name="Prediction">Seconds the target's movement is foreseen, by the seconds of the first stage (<c>AirtimeToPredictionTime</c>).</param>
/// <param name="FallFactor">How many times its weight pulls it down in the second stage, on top of its weight (<c>Stage2_GFactor</c>).</param>
/// <param name="Contacts">After this many touches of the ground it has landed (<c>RequiredCollisionForImpact</c>).</param>
/// <param name="HitEffects">Class paths of the gameplay effects whoever it lands beside gets (<c>HitEffects</c>).</param>
/// <param name="Damage">The damage of each type they deal at the full share.</param>
/// <param name="Area">Where its landing reaches and how it weakens.</param>
public sealed record ArcJump(
    int CapabilityId,
    string Name,
    IReadOnlyList<int> PartIds,
    double RequiredIntactness,
    string StateMachineClass,
    double WindUpSeconds,
    double ReadySeconds,
    double WindDownSeconds,
    string AbilityClass,
    bool Frees,
    double HeightAboveTarget,
    double TargetOffset,
    IReadOnlyList<FloatCurveKey> BehindOffset,
    double MaxLaunchAngle,
    double MaxLaunchSpeed,
    IReadOnlyList<FloatCurveKey> Airtime,
    IReadOnlyList<FloatCurveKey> Prediction,
    double FallFactor,
    int Contacts,
    IReadOnlyList<string> HitEffects,
    IReadOnlyList<ArcAttackDamage> Damage,
    BlastArea Area)
{
    /// <summary>How its landing pushes the characters near it (<c>NormalizedMaxDistanceToKnockbackForce</c>); null when it does not.</summary>
    public BlastPush? Push { get; init; }
}

/// <summary>The class defaults of the jump ability script, which an ARC's jump takes where its cooked objects set none.</summary>
public static class ArcJumpDefaults
{
    /// <summary><c>Stage1_HeightAboveTarget</c>, in centimetres.</summary>
    public const double HeightAboveTarget = 400;

    /// <summary><c>MaxAllowedVerticalLaunchAngle</c>, in degrees.</summary>
    public const double MaxLaunchAngle = 75;

    /// <summary><c>MaxAllowedLaunchVelocity</c>, in cm/s.</summary>
    public const double MaxLaunchSpeed = 5000;

    /// <summary>Seconds of the first stage without a curve.</summary>
    public const double AirtimeSeconds = 1.6;

    /// <summary>The fastest a target is taken to move when its movement is foreseen, in cm/s (<c>PlayerDefaultRunSpeed</c>).</summary>
    public const double TargetSpeed = 300;

    /// <summary><c>Stage2_GFactor</c>.</summary>
    public const double FallFactor = 3;

    /// <summary><c>RequiredCollisionForImpact</c>.</summary>
    public const int Contacts = 10;

    /// <summary><c>LandingSphereTraceRadius</c>, in centimetres.</summary>
    public const double LandingRadius = 800;
}
