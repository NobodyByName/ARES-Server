using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.World;

namespace Ares.Common.GameData;

/// <summary>What the feet of a giant do to those near them: each one that comes down, and each one on its way.</summary>
/// <param name="DamageEffect">The effect class that deals the damage.</param>
/// <param name="Damage">The most a foot that comes down deals; it weakens with the distance.</param>
/// <param name="Area">Whom a foot that comes down reaches.</param>
/// <param name="MinimumSpeed">A foot slower than this does nothing where it comes down, in centimetres per second.</param>
/// <param name="Push">How it pushes them.</param>
/// <param name="Swing">What a foot on its way does.</param>
public sealed record ArcTrample(string DamageEffect, ArcAttackDamage Damage, BlastArea Area, double MinimumSpeed, BlastPush Push, ArcFootSwing Swing);

/// <summary>What a foot on its way does to a player it meets; how much goes by how fast it is as seen from the player.</summary>
/// <param name="Radius">How near it meets a player, in centimetres.</param>
/// <param name="MinimumSpeed">Slower than this it does nothing, in centimetres per second.</param>
/// <param name="FullSpeed">From this speed on it does the most, in centimetres per second.</param>
/// <param name="Weakest">Its push at the least speed.</param>
/// <param name="Hardest">Its push at full speed.</param>
/// <param name="LeastDamage">The damage with the weakest push.</param>
/// <param name="MostDamage">The damage with the hardest push.</param>
/// <param name="ImmuneSeconds">How long the feet spare a player afterwards.</param>
public sealed record ArcFootSwing(double Radius, double MinimumSpeed, double FullSpeed, ForceMagnitude Weakest, ForceMagnitude Hardest, double LeastDamage, double MostDamage, double ImmuneSeconds)
{
    /// <summary>How hard it pushes at a speed: the classes between its weakest and its hardest push share the speeds evenly.</summary>
    /// <param name="speed">Its speed as seen from the player, in centimetres per second.</param>
    /// <returns>The push; <see cref="ForceMagnitude.None"/> below the least speed.</returns>
    public ForceMagnitude PushAt(double speed) => speed < MinimumSpeed
        ? ForceMagnitude.None
        : Weakest + (int)(Math.Clamp((speed - MinimumSpeed) / (FullSpeed - MinimumSpeed), 0, 1) * (Hardest - Weakest));

    /// <summary>The damage that goes with a push.</summary>
    /// <param name="push">The push (<see cref="PushAt"/>).</param>
    /// <returns>The damage.</returns>
    public double DamageOf(ForceMagnitude push) =>
        Hardest == Weakest ? MostDamage : LeastDamage + ((MostDamage - LeastDamage) * Math.Clamp((push - Weakest) / (double)(Hardest - Weakest), 0, 1));
}

/// <summary>The class defaults of the script that lets feet hurt, which an ARC takes where its cooked objects set none.</summary>
public static class ArcTrampleDefaults
{
    /// <summary>How far a foot that comes down pushes, in centimetres.</summary>
    public const double PushRadius = 250;

    /// <summary>The push right under a foot that comes down.</summary>
    public const ForceMagnitude HardestPush = ForceMagnitude.VeryHeavy;

    /// <summary>The push where it ends.</summary>
    public const ForceMagnitude WeakestPush = ForceMagnitude.Medium;

    /// <summary>The most damage of a foot that comes down.</summary>
    public const double Damage = 25;

    /// <summary>The least speed of a foot that comes down, in centimetres per second.</summary>
    public const double MinimumSpeed = 100;

    /// <summary>What a foot on its way does.</summary>
    public static ArcFootSwing Swing { get; } = new(150, 500, 2500, ForceMagnitude.Medium, ForceMagnitude.VeryHeavy, 15, 25, 2);
}
