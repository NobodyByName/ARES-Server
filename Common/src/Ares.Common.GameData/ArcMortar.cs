using System.Text.Json.Serialization;
using Ares.Structs.Game.World;

namespace Ares.Common.GameData;

/// <summary>
/// How a weapon that fires shells in a high arc aims them (<see cref="ArcWeapon.Mortar"/>). It tries its angles in order
/// and fires at the first one with a free way to its target, only as fast as that takes: the ability's
/// <see cref="ArcProjectileAbility.MuzzleSpeed"/> is the fastest it can. Angles are in degrees and distances in centimetres.
/// </summary>
/// <param name="Area">Where the explosion of a shell, or of each grenade it bursts into, reaches, and how the weapon's damage weakens there.</param>
/// <param name="HurtsOwner">Whether these hurt the ARC that fired them (<c>bServer_CanDamageInstigator</c>).</param>
/// <param name="ShellRadius">Radius of the ball that must fit along a shell's way (<c>ProjectileRadius</c>).</param>
/// <param name="Angles">The angles it tries, in order (<c>FiringAnglesSorted</c>).</param>
/// <param name="MaxDegrees">The steepest angle it fires at (<c>MaxAllowedAngle</c>); the script does not use its flattest one.</param>
/// <param name="RaisesForHeight">Whether it adds the angle up to a higher target to each angle (<c>bIncreaseAngleByTargetsAngle</c>).</param>
/// <param name="Traces">Into how many straight pieces a shell's way is cut to see whether it is free; 0 not to look (<c>NumAllowedTracesPerTrajectory</c>).</param>
/// <param name="AimsGun">
/// Whether its gun turns to the launch before it fires (<c>bAimWithWeapon</c>). Otherwise a shell keeps its pitch, but one that
/// would leave more than <see cref="ArcProjectileAbility.MaxMuzzleDeviationDegrees"/> away from where the gun points is turned
/// toward that sideways, by as much of its way there as is too far.
/// </param>
/// <param name="UsesLastKnown">
/// Whether it fires at where it last knew its target to be (<c>bOverrideLocationWithLastKnown</c>), not at where the target is.
/// </param>
public sealed record ArcMortar(
    BlastArea Area,
    bool HurtsOwner,
    double ShellRadius,
    IReadOnlyList<double> Angles,
    double MaxDegrees,
    bool RaisesForHeight,
    int Traces,
    bool AimsGun,
    bool UsesLastKnown)
{
    /// <summary>How its shells burst into grenades; null for shells that explode where they hit.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ArcScatter? Scatter { get; init; }

    /// <summary>How it aims when it lobs several grenades after each other; null for one that takes the first free way.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ArcLob? Lob { get; init; }
}

/// <summary>The defaults of the mortar ability script, which an ARC's mortar takes where its cooked objects set none.</summary>
public static class ArcMortarDefaults
{
    /// <summary><c>ProjectileRadius</c>, in centimetres.</summary>
    public const double ShellRadius = 5;

    /// <summary><c>ProjectileMaxSpeed</c>, in cm/s.</summary>
    public const double MaxSpeed = 20000;

    /// <summary><c>ProjectileWorldGravityScale</c>.</summary>
    public const double GravityScale = 1;

    /// <summary><c>MaxAllowedAngle</c>, in degrees.</summary>
    public const double MaxDegrees = 85;

    /// <summary><c>bIncreaseAngleByTargetsAngle</c>.</summary>
    public const bool RaisesForHeight = true;

    /// <summary><c>bOnlyPredictVelocityWithSight</c>.</summary>
    public const bool OnlyPredictWithSight = false;

    /// <summary><c>VelocityPredictionMultiplier</c>.</summary>
    public const double PredictionWeight = 1;

    /// <summary><c>MuzzleSocketName</c>.</summary>
    public const string MuzzleSocketName = "Muzzle";

    /// <summary><c>MuzzleForwardOffset</c>, in centimetres.</summary>
    public const double MuzzleForwardOffset = 0;

    /// <summary><c>bAimWithWeapon</c>.</summary>
    public const bool AimsGun = true;

    /// <summary>How near its launch a gun that turns to it must point before it fires, in degrees: the script asks for a cosine of 0.97.</summary>
    public const double AimedDegrees = 14.07;

    /// <summary><c>MaxDegreesFromWeaponForward</c>: no limit.</summary>
    public const double MaxGunDegrees = -1;

    /// <summary><c>NumAllowedTracesPerTrajectory</c>.</summary>
    public const int Traces = 3;

    /// <summary><c>bOverrideLocationWithLastKnown</c>.</summary>
    public const bool UsesLastKnown = false;

    /// <summary><c>FiringAnglesSorted</c>, in degrees.</summary>
    public static IReadOnlyList<double> Angles { get; } = [35, 25, 50, 75, 10, 85];
}
