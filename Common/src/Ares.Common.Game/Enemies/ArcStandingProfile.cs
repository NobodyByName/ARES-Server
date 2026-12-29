namespace Ares.Common.Game.Enemies;

/// <summary>
/// How an ARC that stands where it spawned turns its gun, which it sees along. Idle, it looks at its post's guard points by
/// turns; alert, at where it last noticed something; in combat, at its target.
/// </summary>
/// <param name="BodyRadius">Radius of the sphere other ARCs collide with, in centimetres.</param>
/// <param name="Mass">Its mass, in kilograms.</param>
/// <param name="GunHeight">How far above the surface it stands on its gun turns, in centimetres; it sees from there.</param>
/// <param name="IdleTurnRate">Fastest turn of the gun while idle, in degrees per second.</param>
/// <param name="AlertTurnRate">Fastest turn of the gun while alert, in degrees per second.</param>
/// <param name="CombatTurnRate">Fastest turn of the gun in combat, in degrees per second.</param>
/// <param name="GuardAngle">It has reached a guard point once its gun is this near to it, in degrees.</param>
/// <param name="GuardSeconds">How long it looks at a guard point it reached, in seconds.</param>
public sealed record ArcStandingProfile(double BodyRadius, double Mass, double GunHeight, double IdleTurnRate, double AlertTurnRate, double CombatTurnRate,
    double GuardAngle, double GuardSeconds) : IArcMovement
{
    /// <summary>How it meets other ARCs: its sphere pushes them away, and nothing moves it.</summary>
    public ArcContactProfile Contact { get; } = ArcContactProfile.For(BodyRadius);

    /// <summary>Per-turret heights and turn rates for standing ARCs with multiple independently aimed guns; empty otherwise.</summary>
    public IReadOnlyList<ArcStandingTurret> Turrets { get; init; } = [];

    double IArcMovement.IdleSpeed => 0;

    /// <summary>It stands on the surface itself.</summary>
    double? IArcMovement.GroundHeight => 0;
}

/// <summary>Height and turn rates of one independently aimed turret on a standing ARC.</summary>
/// <param name="PartId">The turret part id from the ARC's damage model.</param>
/// <param name="GunHeight">How far above the surface it stands on this turret turns, in centimetres.</param>
/// <param name="IdleTurnRate">Fastest turn of this turret while idle, in degrees per second.</param>
/// <param name="AlertTurnRate">Fastest turn of this turret while alert, in degrees per second.</param>
/// <param name="CombatTurnRate">Fastest turn of this turret in combat, in degrees per second.</param>
public sealed record ArcStandingTurret(int PartId, double GunHeight, double IdleTurnRate, double AlertTurnRate, double CombatTurnRate);
