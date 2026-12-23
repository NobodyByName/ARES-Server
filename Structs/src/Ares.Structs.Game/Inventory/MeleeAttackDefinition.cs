using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// One attack of a melee item (<c>FMeleeAttackMetrics</c>, an entry of the item's <c>MeleeMetricsDataAsset</c>), or a gun's
/// bash, which is measured the same way.
/// </summary>
/// <param name="ItemClass">Class path of the item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="Tag">The gameplay tag that names the attack (<c>MeleeTag</c>); empty for a bash without one.</param>
/// <param name="Damage">Damage of a hit (<c>Damage</c>).</param>
/// <param name="DamageRadius">Radius of the sphere that follows the weapon and hits, in centimetres (<c>DamageRadius</c>).</param>
/// <param name="StaminaCost">Stamina an attack chained to this one costs (<c>StaminaCost</c>).</param>
/// <param name="WindUpSeconds">Seconds before the attack hits (<c>TransitionToDamageTime</c>).</param>
/// <param name="DamageSeconds">Seconds the attack hits for (<c>DamageTime</c>).</param>
/// <param name="RecoverySeconds">Seconds after that until the attack is over (<c>RecoveryTime</c>).</param>
/// <param name="CanCombo">Whether another attack can be chained to this one (<c>bCanCombo</c>).</param>
/// <param name="MinimumDelaySeconds">Seconds after which the next attack can start (<c>MinDelayBeforeNewAttack</c>).</param>
/// <param name="MaximumDelaySeconds">Seconds until which the next attack is chained to this one (<c>MaxDelayBeforeNewAttack</c>).</param>
/// <param name="SpeedScale">Speed of the attack: every time above is divided by it (<c>AnimationSpeedScale</c>).</param>
/// <param name="MinimumPitch">Lowest pitch the attack follows the aim to, in degrees (<c>MaxVerticalDeltaAngle.X</c>).</param>
/// <param name="MaximumPitch">Highest pitch the attack follows the aim to, in degrees (<c>MaxVerticalDeltaAngle.Y</c>).</param>
/// <param name="SwingPositions">
/// Where the sphere that hits is during the attack, <see cref="MeleeAttackDefaults.SwingPositionsPerSecond"/> positions a
/// second at a speed of 1, in centimetres from the character's feet with X forward: the point
/// <see cref="MeleeAttackDefaults.SwingReach"/> ahead of each of the weapon's places (<c>MeleeSwingTransforms</c>). A bash
/// has none: it hits along the aim.
/// </param>
public sealed record MeleeAttackDefinition(
    string ItemClass,
    string Tag,
    double Damage,
    double DamageRadius,
    double StaminaCost,
    double WindUpSeconds,
    double DamageSeconds,
    double RecoverySeconds,
    bool CanCombo,
    double MinimumDelaySeconds,
    double MaximumDelaySeconds,
    double SpeedScale,
    double MinimumPitch,
    double MaximumPitch,
    IReadOnlyList<Vector3D> SwingPositions);

/// <summary>The members of an <c>FMeleeAttackMetrics</c> that does not set them.</summary>
public static class MeleeAttackDefaults
{
    /// <summary><c>Damage</c>.</summary>
    public const double Damage = 15;

    /// <summary><c>DamageRadius</c>.</summary>
    public const double DamageRadius = 50;

    /// <summary><c>StaminaCost</c>. An attack from rest costs it too: the character pays before the attack's own members are known.</summary>
    public const double StaminaCost = 30;

    /// <summary><c>TransitionToDamageTime</c>.</summary>
    public const double WindUpSeconds = 0.5;

    /// <summary><c>DamageTime</c>.</summary>
    public const double DamageSeconds = 0.5;

    /// <summary><c>RecoveryTime</c>.</summary>
    public const double RecoverySeconds = 0.5;

    /// <summary><c>MinDelayBeforeNewAttack</c>.</summary>
    public const double MinimumDelaySeconds = 1;

    /// <summary><c>MaxDelayBeforeNewAttack</c>.</summary>
    public const double MaximumDelaySeconds = 1.5;

    /// <summary><c>AnimationSpeedScale</c>.</summary>
    public const double SpeedScale = 1;

    /// <summary><c>MaxVerticalDeltaAngle.X</c>.</summary>
    public const double MinimumPitch = 0;

    /// <summary><c>MaxVerticalDeltaAngle.Y</c>.</summary>
    public const double MaximumPitch = 45;

    /// <summary>Positions a second in <see cref="MeleeAttackDefinition.SwingPositions"/>.</summary>
    public const double SwingPositionsPerSecond = 30;

    /// <summary>How far ahead of the weapon, along the way it points, the sphere that hits is, in centimetres.</summary>
    public const double SwingReach = 75;

    /// <summary>Height above the character's feet of the point the attack turns around with the aim, in centimetres.</summary>
    public const double PivotHeight = 100;

    /// <summary>
    /// The trace channel (trace type query 5, simple collision) that shields a target: what blocks it between the attacker
    /// and the impact stops the hit.
    /// </summary>
    public const CollisionChannel SightTraceChannel = GameCollisionChannels.Climbable;
}
