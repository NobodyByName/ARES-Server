using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Physics;

namespace Ares.Common.GameData;

/// <summary>
/// How a giant stomps: it raises the allowed foot nearest its target, brings it down there, and what the foot does to those
/// around is an explosion (<see cref="ArcExplosion.Stomp"/>). Times are in seconds.
/// </summary>
/// <param name="LegPartIds">The parts of the legs it may stomp with (<c>LegsAllowedToStompQuery</c>).</param>
/// <param name="FollowSeconds">For how long after its start the foot still goes after its target (<c>TargetFollowTime</c>).</param>
/// <param name="RecoverySeconds">How long the ARC then stands with its foot down (<c>RecoveryTime</c>).</param>
/// <param name="OriginHeight">How far above the foot's place the blow starts, in centimetres (<c>AttackOriginOffset</c>).</param>
public sealed record ArcStomp(IReadOnlyList<int> LegPartIds, double FollowSeconds, double RecoverySeconds, double OriginHeight);

/// <summary>The class defaults of the stomp ability script, which an ability takes where its cooked objects set none.</summary>
public static class ArcStompDefaults
{
    /// <summary><c>ShockwaveMaxDamage</c>.</summary>
    public const double Damage = 30;

    /// <summary><c>PlayerKnockbackRange</c>, in centimetres.</summary>
    public const double PushRadius = 400;

    /// <summary><c>MaximumPlayerKnockbackAmount</c>.</summary>
    public const ForceMagnitude HardestPush = ForceMagnitude.VeryHeavy;

    /// <summary><c>MinimumPlayerKnockbackAmount</c>.</summary>
    public const ForceMagnitude WeakestPush = ForceMagnitude.Small;

    /// <summary><c>TargetFollowTime</c>, in seconds.</summary>
    public const double FollowSeconds = 1.75;

    /// <summary><c>ActionTime</c>, in seconds.</summary>
    public const double ActionSeconds = 2.5;

    /// <summary><c>RecoveryTime</c>, in seconds.</summary>
    public const double RecoverySeconds = 1;

    /// <summary><c>AttackOriginOffset</c>, in centimetres.</summary>
    public static Vector3D Origin { get; } = new(0, 0, 50);
}
