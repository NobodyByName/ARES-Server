using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World;

/// <content>
/// What damages the shields of the Frigate's power cores, and who hears it. Bullets hurt a shield at its cylinder only, whoever
/// fires them; blows do up to a distance from the cylinder, and explosions wherever they reach the shield, as its shell is no
/// cover from them. Whether fire hurts one is not known: it does not.
/// </content>
public sealed partial class RaidWorld
{
    // No body of a shield is farther (cm) from the middle of its cylinder; with room to spare.
    private const double ShieldExtent = 1000;

    // The bodies of each shield: its cylinder's, and its shell's before and after a breach; null until the first damage asks for them.
    private (IReadOnlyList<int> Cylinder, IReadOnlyList<int> Shell, IReadOnlyList<int> Turned)[]? _shieldBodies;

    /// <summary>How clients get the power cores aboard the Frigate, or null in a raid without them.</summary>
    public FrigateDeviceCatalog? FrigateCatalog { get; }

    // The power cores aboard the Frigate once it has come down, else null.
    private FrigateDeviceStates? LandedDevices => Frigate is { Devices: { } devices } && Frigate.Landed(WorldSeconds(Clock())) ? devices : null;

    /// <summary>The shields aboard the Frigate that can be in the way of something now.</summary>
    /// <param name="place">Where it is.</param>
    /// <param name="reach">How far it reaches from there, in centimetres.</param>
    /// <returns>Each of them that is near enough, with its placed bodies.</returns>
    internal IEnumerable<(int Shield, IReadOnlyList<int> Bodies)> StandingShields(Vector3D place, double reach)
    {
        if (LandedDevices is not { } devices || Collision is null)
        {
            yield break;
        }

        for (int shield = 0; shield < devices.Design.Shields.Count; shield++)
        {
            FrigateShieldState state = devices.Shield(shield);
            if (state.Destroyed || (Double3.From(place) - Double3.From(devices.Cylinders[shield])).Length() > reach + ShieldExtent)
            {
                continue;
            }

            (IReadOnlyList<int> cylinder, IReadOnlyList<int> shell, IReadOnlyList<int> turned) = BodiesOf(devices, shield);
            if (cylinder.Count > 0)
            {
                yield return (shield, [.. cylinder, .. state.Breached ? turned : shell]);
            }
        }
    }

    /// <summary>A raider's blow lands on a shield aboard the Frigate.</summary>
    /// <param name="shield">Shield index.</param>
    /// <param name="damage">Its damage.</param>
    /// <param name="impact">Where it lands.</param>
    internal void StrikeShield(int shield, double damage, Vector3D impact)
    {
        if (LandedDevices is { } devices && (Double3.From(impact) - Double3.From(devices.Cylinders[shield])).Length() <= devices.Design.Shields[shield].MeleeReach)
        {
            _ = devices.Hurt(shield, damage, WorldSeconds(Clock()));
        }
    }

    // Whether the object a client hit, by its network id, is a shield aboard the Frigate.
    private bool IsShipShield(ulong actor) => FrigateCatalog?.FindShield(actor) is not null;

    // Makes the cores heard whose shields took damage.
    private void HearCores(double now, double world)
    {
        if (LandedDevices is not { } devices)
        {
            return;
        }

        for (int core = 0; core < devices.Cores.Count; core++)
        {
            if (devices.TakeNoise(core, world))
            {
                // The game has a loud noise of its own for this, whose reach is not known: a breached door's stands in for it.
                Arcs.HearWorldNoise(ArcWorldNoise.DoorBreach, devices.Cores[core], now);
            }
        }
    }

    // Lands a raider's bullet on the shield their client says it hit, if it landed on its cylinder. A client that reports pellets
    // does not say what of the shield they hit: there it is what is first in the shot's way.
    private void HurtShield(BulletHit hit)
    {
        if (LandedDevices is not { } devices || FrigateCatalog?.FindShield(hit.Actor) is not { } shield || hit.Shot is not { Damage: { Damage.Physical: > 0 } damage }
            || !(hit.Hit.Component.Guid == 0 ? MeetsCylinder(devices, shield, hit) : FrigateCatalog.IsCylinder(shield, hit.Hit.Component))
            || (Collision is not null && BodiesOf(devices, shield).Cylinder is { Count: > 0 } bodies && !Collision.Touches(bodies, hit.ImpactPoint, hit.ImpactPoint, WeakPointMargin)))
        {
            return;
        }

        _ = devices.Hurt(shield, damage.Damage.Physical * Falloff(hit, damage), WorldSeconds(hit.At));
    }

    // Lands an ARC's bullet that hit the world on the shield there, if it hit its cylinder.
    private void HurtShield(ArcWeapon weapon, ArcBulletImpact impact)
    {
        if (LandedDevices is not { } devices)
        {
            return;
        }

        for (int shield = 0; shield < devices.Design.Shields.Count; shield++)
        {
            if (devices.Shield(shield).Destroyed || !Collision!.Touches(BodiesOf(devices, shield).Cylinder, impact.Point, impact.Point, SurfaceTolerance))
            {
                continue;
            }

            _ = devices.Hurt(shield, weapon.Damage.Amount, WorldSeconds(Clock()));
            return;
        }
    }

    // Deals the damage of an explosion to the shields it reaches, as to a wall of ice.
    private void BlastShields(ArcExplosion explosion, Vector3D origin)
    {
        if (explosion.Area.ByExposure || LandedDevices is not { } devices)
        {
            return;
        }

        foreach ((int shield, IReadOnlyList<int> bodies) in StandingShields(origin, explosion.Area.Radius))
        {
            double share = BlastShare(explosion, origin, devices.Cylinders[shield], bodies);
            _ = devices.Hurt(shield, explosion.Damage.Where(damage => damage.Type != ArcDamageType.Blunt).Sum(damage => damage.Amount) * share, WorldSeconds(Clock()));
        }
    }

    // Whether the cylinder of a shield is the first thing in the way of a shot.
    private bool MeetsCylinder(FrigateDeviceStates devices, int shield, BulletHit hit)
    {
        Double3 way = Double3.From(hit.TraceEnd) - Double3.From(hit.TraceStart);
        double length = way.Length();
        return length > 0
            && Collision?.Raycast(hit.TraceStart, way.Normalized().ToVector3(), length, GameCollisionChannels.PlayerTraceProjectile, CollisionComplexity.Complex) is { } met
            && Collision.ArrivalPart(met) is { Kind: DoorPartKind.Breakable } part && part.Actor == devices.Design.Shields[shield].Actor;
    }

    private (IReadOnlyList<int> Cylinder, IReadOnlyList<int> Shell, IReadOnlyList<int> Turned) BodiesOf(FrigateDeviceStates devices, int shield)
    {
        _shieldBodies ??=
        [
            .. Enumerable.Range(0, devices.Design.Shields.Count).Select(index => (Bodies(index, DoorPartKind.Breakable), Bodies(index, DoorPartKind.ClosedLeaf), Bodies(index, DoorPartKind.OpenLeaf))),
        ];
        return _shieldBodies[shield];

        // The shields are the first of the parts.
        IReadOnlyList<int> Bodies(int index, DoorPartKind kind) => Collision?.PartsOf(devices, index, kind) ?? [];
    }
}
