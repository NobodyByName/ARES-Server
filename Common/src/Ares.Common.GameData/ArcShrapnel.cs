using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Common.GameData;

/// <summary>The shrapnel blasts of an ARC class: the capabilities of its capability service that throw shrapnel all around it.</summary>
/// <param name="ArcClass">The ARC's Blueprint class path.</param>
/// <param name="Blasts">Its shrapnel capabilities, by capability id.</param>
public sealed record ArcShrapnelSet(string ArcClass, IReadOnlyList<ArcShrapnel> Blasts);

/// <summary>
/// A capability with which an ARC throws waves of fragments all around itself, each wave with a shockwave. Times are in
/// seconds and distances in centimetres.
/// </summary>
/// <param name="Weapon">
/// What a fragment is, as the bullet of a weapon: the capability, its parts, its state machine and its timing, one
/// activation per wave, and the fragment's speed, damage and longest travel.
/// </param>
/// <param name="ReadySeconds">Time it waits wound up before its activation (<c>ReadyTime</c>).</param>
/// <param name="DelaySeconds">Time from its activation to its first wave (<c>InitialDelay</c>).</param>
/// <param name="FragmentsPerWave">How many fragments a wave throws (<c>NumberOfShotsperWave</c>).</param>
/// <param name="MinRange">The shortest range a fragment draws (<c>ProjectileMaxRange</c>).</param>
/// <param name="MaxRange">The longest range a fragment draws (<c>ProjectileMaxRange</c>).</param>
/// <param name="TravelFactor">How far a fragment flies, as a multiple of its range (<c>ProjectileTravelDistanceMultiplier</c>).</param>
/// <param name="DegreesPerFragment">
/// The angle between two directions it throws in, and how far a target may be off a fragment's direction to be aimed at
/// (<c>DegreesPerFragment</c>).
/// </param>
/// <param name="AimedPerTarget">How many fragments of a blast are aimed at one target at most (<c>MaxAimedProjectilesPerTarget</c>).</param>
/// <param name="TargetShrinkage">How far inside its target's bounds an aimed fragment goes (<c>TargetBoxShrinkageFactor</c>).</param>
/// <param name="Shockwave">Where the shockwave of a wave reaches.</param>
/// <param name="ShockwaveEffect">Class path of the gameplay effect that deals the shockwave's damage (<c>ShockwaveDamageEffect</c>).</param>
/// <param name="ShockwaveDamage">The damage the shockwave of a wave deals at its middle.</param>
public sealed record ArcShrapnel(
    ArcWeapon Weapon,
    double ReadySeconds,
    double DelaySeconds,
    int FragmentsPerWave,
    double MinRange,
    double MaxRange,
    double TravelFactor,
    double DegreesPerFragment,
    int AimedPerTarget,
    double TargetShrinkage,
    BlastArea Shockwave,
    string ShockwaveEffect,
    ArcAttackDamage ShockwaveDamage)
{
    /// <summary>How the shockwave of a wave pushes characters (<c>ShockwaveForceMagnitudeCurve</c>); null when it does not.</summary>
    public BlastPush? Push { get; init; }
}

/// <summary>The class defaults of the shrapnel blast ability script, which an ARC's blast takes where its cooked objects set none.</summary>
public static class ArcShrapnelDefaults
{
    /// <summary><c>SpawnLocationOutOffset</c>, in centimetres.</summary>
    public const double SpawnLocationOutOffset = 0;

    /// <summary><c>MuzzleSpeed</c>, in cm/s.</summary>
    public const double MuzzleSpeed = 40000;

    /// <summary>The lower bound of <c>ProjectileMaxRange</c>, in centimetres.</summary>
    public const double MinRange = 1000;

    /// <summary>The upper bound of <c>ProjectileMaxRange</c>, in centimetres.</summary>
    public const double MaxRange = 1500;

    /// <summary><c>ProjectileTravelDistanceMultiplier</c>.</summary>
    public const double TravelFactor = 1.5;

    /// <summary><c>DegreesPerFragment</c>.</summary>
    public const double DegreesPerFragment = 26;

    /// <summary><c>NumberOfWaves</c>.</summary>
    public const int Waves = 4;

    /// <summary><c>NumberOfShotsperWave</c>.</summary>
    public const int FragmentsPerWave = 8;

    /// <summary><c>InitialDelay</c>, in seconds.</summary>
    public const double DelaySeconds = 0;

    /// <summary><c>TimeBetweenActivations</c>, in seconds.</summary>
    public const double WaveSeconds = 0.2;

    /// <summary><c>MaxAimedProjectilesPerTarget</c>.</summary>
    public const int AimedPerTarget = 3;

    /// <summary><c>TargetBoxShrinkageFactor</c>, in centimetres.</summary>
    public const double TargetShrinkage = 20;

    /// <summary><c>ShockwaveRadius</c>, in centimetres.</summary>
    public const double ShockwaveRadius = 800;

    /// <summary>The gravity scale the ability fires its fragments with.</summary>
    public const double GravityScale = 1;
}
