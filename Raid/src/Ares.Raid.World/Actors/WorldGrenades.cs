using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;

namespace Ares.Raid.World.Actors;

/// <summary>A live standard timed grenade thrown by a raider.</summary>
/// <param name="index">Index in <see cref="WorldGrenades.All"/>.</param>
/// <param name="owner">Who threw it.</param>
/// <param name="definition">Extracted game data for the grenade.</param>
/// <param name="thrownAt">Raid world time (seconds) when it left the hand.</param>
/// <param name="fuseSeconds">Seconds from throw until detonation (from <see cref="ThrowableDefinition.FuseSeconds"/>).</param>
/// <param name="location">Current world location, in centimetres.</param>
/// <param name="rotation">Current orientation.</param>
/// <param name="velocity">Current velocity, in centimetres per second.</param>
public sealed class RaidGrenade(
    int index,
    RoundShooter owner,
    ThrowableDefinition definition,
    double thrownAt,
    double fuseSeconds,
    Vector3D location,
    Rotator rotation,
    Vector3D velocity)
{
    /// <summary>Index in <see cref="WorldGrenades.All"/>.</summary>
    public int Index { get; } = index;

    /// <summary>Who threw it.</summary>
    public RoundShooter Owner { get; } = owner;

    /// <summary>Extracted game data for the grenade.</summary>
    public ThrowableDefinition Definition { get; } = definition;

    /// <summary>Technical name of the item that its damage and kills count for: its own, or that of the trap it was in.</summary>
    public string Item { get; init; } = definition.TechnicalName;

    /// <summary>Raid world time (seconds) when it left the hand.</summary>
    public double ThrownAt { get; } = thrownAt;

    /// <summary>Seconds from throw until detonation; infinite for one whose time runs from its first touch, until then, and for a Seeker Grenade.</summary>
    public double FuseSeconds { get; internal set; } = fuseSeconds;

    /// <summary>Current world location, in centimetres.</summary>
    public Vector3D Location { get; internal set; } = location;

    /// <summary>Current orientation.</summary>
    public Rotator Rotation { get; } = rotation;

    /// <summary>Current velocity, in centimetres per second.</summary>
    public Vector3D Velocity { get; internal set; } = velocity;

    /// <summary>Whether the grenade has detonated.</summary>
    public bool Detonated { get; internal set; }

    /// <summary>Whether it ended without detonating: after the longest flight time, in the shield of an ARC, or a light stick that burned out.</summary>
    public bool Expired { get; internal set; }

    /// <summary>Whether a light stick has hit something, which makes a quiet noise the first time.</summary>
    public bool Touched { get; internal set; }

    /// <summary>Raid world time (seconds) when it detonated, or null while live.</summary>
    public double? DetonatedAt { get; internal set; }

    internal BouncingBall? Ball { get; set; }

    internal double Radius { get; init; }

    internal Vector3D Spin { get; set; }

    internal int Stepped { get; set; }

    internal bool DetonateOnImpact { get; init; }

    internal bool DetonateNearFoes { get; init; }

    // Whether it sticks to what it touches first, and for how many seconds until it goes off; null for one whose time does not
    // start with that.
    internal bool Sticks { get; init; }

    internal double? SticksFor { get; init; }

    /// <summary>Whether it is a Lure Grenade, which ARCs take for a target and which can be broken.</summary>
    public bool IsLure { get; init; }

    /// <summary>The damage it still takes, for one that can be broken.</summary>
    public double Health { get; internal set; }

    // Raid world time (seconds) of its next call; infinite for one that does not call.
    internal double CallsAt { get; set; } = double.PositiveInfinity;

    /// <summary>Raid world time (seconds) it stuck to what it touched first; null while it flies and for one that does not stick.</summary>
    public double? StuckAt { get; internal set; }

    /// <summary>The raider or ARC whose touch set it off; null for one that hit something else, or goes off by itself.</summary>
    public ThrownHit? Met { get; internal set; }

    /// <summary>The raider or ARC it sticks to and goes along with; null for none.</summary>
    internal StuckTo? Holder { get; set; }

    /// <summary>How it looks for an ARC; null for one that does not.</summary>
    internal MissileSeeking? Seeking { get; init; }

    /// <summary>The ARCs that came near enough so far, by index, for one that looks for some; it does not forget those that left again.</summary>
    internal HashSet<int> Found { get; } = [];

    /// <summary>Raid world time (seconds) it found the first ARC, or it came to <see cref="ThrownItem.SecondsToCall"/>; null before, and for one that does neither.</summary>
    public double? FoundAt { get; internal set; }

    /// <summary>Raid world time (seconds) it gave up looking for an ARC; null before, and once it found one.</summary>
    public double? GaveUpAt { get; internal set; }

    /// <summary>Whether its missile left.</summary>
    internal bool Launched { get; set; }
}

/// <summary>A raider or an ARC that a throwable touched.</summary>
/// <param name="Point">Where, in world centimetres.</param>
/// <param name="Target">The raider, by the component ARCs target; 0 for an ARC.</param>
/// <param name="Arc">The index of the ARC; null for a raider.</param>
public sealed record ThrownHit(Vector3D Point, ulong Target, int? Arc)
{
    /// <summary>The part of the ARC; null when it is not known.</summary>
    public int? PartId { get; init; }
}

/// <summary>The raider or ARC that a throwable sticks to.</summary>
/// <param name="Point">Where the throwable met it, in world centimetres.</param>
/// <param name="Follow">Where that place of it is now; null once it is gone, which leaves the throwable where it was.</param>
public sealed record StuckTo(Vector3D Point, Func<Vector3D?> Follow)
{
    /// <summary>Index of the ARC that it is; null for a raider.</summary>
    public int? Arc { get; init; }
}

/// <summary>
/// Server-side simulation of standard timed and impact grenades thrown by raiders: reuses <see cref="BouncingBall"/> for
/// fixed-step ballistic flight and bounces, fuse expiration, and detonation callback.
/// </summary>
/// <param name="collision">The raid's collision world; null in collision-free synthetic tests.</param>
/// <param name="onDetonate">Invoked once when a grenade detonates.</param>
/// <param name="bodyHit">Optional callback returning the first raider or ARC it touches along an impact throwable's step.</param>
/// <param name="foeNear">Optional callback telling whether an ARC or a raider of another squad was within a radius along a <see cref="Showstopper"/>'s step.</param>
/// <param name="stick">Optional callback returning what a sticky throwable may stick to and meets first along its step: an ARC, or a raider of another squad.</param>
/// <param name="call">Optional callback for each call of a lure, and for the first thing that a light stick hits.</param>
/// <param name="stopped">Optional callback telling whether the shield of an ARC stops a throwable along its step, which is gone there without going off; asked with twice the same place, whether one came over it.</param>
/// <param name="arcsNear">Optional callback returning the ARCs, by index, that reach within a distance of a place.</param>
public sealed class WorldGrenades(
    CollisionWorld? collision,
    Action<RaidGrenade> onDetonate,
    Func<Vector3D, Vector3D, double, RoundShooter, ThrownHit?>? bodyHit = null,
    Func<Vector3D, Vector3D, double, RoundShooter, bool>? foeNear = null,
    Func<Vector3D, Vector3D, RaidGrenade, StuckTo?>? stick = null,
    Action<RaidGrenade>? call = null,
    Func<Vector3D, Vector3D, bool>? stopped = null,
    Func<Vector3D, double, IEnumerable<int>>? arcsNear = null)
{
    /// <summary>Longest time (seconds) an impact throwable may fly without hitting anything before ending without an explosion.</summary>
    public const double MaxFlightSeconds = 15;

    /// <summary>How long (seconds) a light stick burns from the throw (<c>AGlowstick.LightLifetime</c>). It is taken away then, so that burned out ones don't add up.</summary>
    public const double GlowstickSeconds = 40;

    // Of UThrowableItem: the upward speed added to every throw, in centimetres per second, how far ahead of the hand one starts and
    // how far below it when aiming straight down, in centimetres, and how many seconds of the raider's own way it starts ahead.
    private const double UpwardVelocity = 450;
    private const double Ahead = 80;
    private const double Below = 40;
    private const double LeadSeconds = 0.125;

    // Below this height of the aim (unit) a falling raider throws under themselves.
    private const double StraightDown = -0.97;

    // Of its body: the share of its speed the air takes in a second, and the share of its speed into a surface it bounces back with
    // (its physical material's, the lowest that counts).
    private const double Damping = 0.01;
    private const double Bounciness = 0.1;

    // It is a ball whose material grips every surface (its friction is 500), so it rolls instead of sliding. How far follows from its
    // body: the share of its spin it loses in a second, how fast it may spin at most, in radians per second, and how a solid ball's
    // mass is spread. The most it may spin is Unreal's default and not known for the game: without it, it would roll farther. No throw
    // was compared with the official game's.
    private const double SpinDamping = 8;
    private const double MaxSpin = 20 * Math.PI;
    private const double SolidBall = 2.0 / 5;

    // One slower than this lies about rather than flies, in centimetres per second.
    private const double FlyingSpeed = 100;

    private readonly Action<RaidGrenade> _onDetonate = onDetonate ?? throw new ArgumentNullException(nameof(onDetonate));
    private readonly List<RaidGrenade> _all = [];
    private readonly List<RaidGrenade> _lures = [];

    /// <summary>Every grenade thrown in this raid (live and detonated).</summary>
    public IReadOnlyList<RaidGrenade> All => _all;

    /// <summary>The Lure Grenades that still call ARCs.</summary>
    public IReadOnlyList<RaidGrenade> Lures => _lures;

    /// <summary>Whether a throwable definition is a supported standard timed blast grenade.</summary>
    /// <param name="definition">Extracted definition.</param>
    /// <returns>True when it has a timed <c>Start</c> trigger, positive fuse, positive launch speed, and blast damage.</returns>
    public static bool IsStandardTimed(ThrowableDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return !definition.RemoteTrigger
            && string.Equals(definition.TriggerType, "Start", StringComparison.Ordinal)
            && definition is { FuseSeconds: > 0, MaxLaunchVelocity: > 0, Blast.Damage: not null };
    }

    /// <summary>Whether a throwable definition is a supported impact-triggered throwable.</summary>
    /// <param name="definition">Extracted definition.</param>
    /// <returns>True when it triggers on <c>Impact</c>, is not a Crash Mat, has positive launch speed, and applies blast damage or radial push.</returns>
    public static bool IsImpact(ThrowableDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return !definition.RemoteTrigger
            && !string.Equals(definition.TechnicalName, GameNames.Items.CrashMat, StringComparison.Ordinal)
            && string.Equals(definition.TriggerType, "Impact", StringComparison.Ordinal)
            && definition.MaxLaunchVelocity > 0
            && (definition.Blast?.Damage is not null || definition.Push is not null);
    }

    /// <summary>Whether a throwable definition is a supported light stick (glowstick).</summary>
    /// <param name="definition">Extracted definition.</param>
    /// <returns>True for the throwables whose actor is a light stick.</returns>
    public static bool IsGlowstick(ThrowableDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return definition is { RemoteTrigger: false, MaxLaunchVelocity: > 0 } && ThrownItems.Of(definition.TechnicalName)?.ActorClass == ClassPaths.Glowstick;
    }

    /// <summary>Whether a throwable definition is a supported Yank Grenade (sticky tether grenade).</summary>
    /// <param name="definition">Extracted definition.</param>
    /// <returns>True for the Yank Grenade when its tether settings are present and launch speed is positive.</returns>
    public static bool IsYank(ThrowableDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return definition is { RemoteTrigger: false, MaxLaunchVelocity: > 0, Tether: not null }
            && string.Equals(definition.TechnicalName, ThrownItems.YankGrenade.TechnicalName, StringComparison.Ordinal);
    }

    /// <summary>Whether a throwable definition can be thrown and detonated by <see cref="WorldGrenades"/>.</summary>
    /// <param name="definition">Extracted definition.</param>
    /// <returns>
    /// True for standard timed blast and impact throwables, the <see cref="Showstopper"/>, the Lure Grenade, the Yank Grenade, glowsticks, those that go off by a touch
    /// (<see cref="ThrownItem.SecondsFromTouch"/>) and those that send missiles: the Seeker Grenade, the Wolfpack and the Comet Igniter.
    /// </returns>
    public static bool IsSupported(ThrowableDefinition definition) =>
        IsStandardTimed(definition) || IsImpact(definition) || IsShowstopper(definition) || IsLure(definition) || IsYank(definition) || IsSeeker(definition) || IsTimedLauncher(definition)
        || IsGlowstick(definition) || (SecondsFromTouch(definition) is not null && definition.MaxLaunchVelocity > 0);

    // How long after its first touch one goes off; null for one with a fuse from the throw.
    private static double? SecondsFromTouch(ThrowableDefinition definition) => IsImpact(definition) ? 0 : ThrownItems.Of(definition.TechnicalName)?.SecondsFromTouch;

    /// <summary>
    /// How far from the raider's hand a throwable starts (<c>UThrowableItem.GetThrowableOffset_Shared</c>): ahead along the
    /// aim, or level and a little down when aiming down, and farther ahead the faster the raider moves.
    /// </summary>
    /// <param name="aim">Aim direction (unit).</param>
    /// <param name="heading">The raider's heading in radians, which counts when the aim is straight up or down.</param>
    /// <param name="velocity">The raider's velocity, in centimetres per second.</param>
    /// <returns>The offset, in world centimetres.</returns>
    public static Vector3D ThrowOffset(Vector3D aim, double heading, Vector3D velocity)
    {
        double level = Math.Sqrt((aim.X * aim.X) + (aim.Y * aim.Y));
        (double sin, double cos) = Math.SinCos(heading);
        (double x, double y) = level > 1e-4 ? (aim.X / level, aim.Y / level) : (cos, sin);
        double lead = Math.Sqrt((velocity.X * velocity.X) + (velocity.Y * velocity.Y)) * LeadSeconds;
        return aim.Z > 0
            ? new Vector3D((x * lead) + (aim.X * Ahead), (y * lead) + (aim.Y * Ahead), aim.Z * Ahead)
            : new Vector3D(x * (lead + Ahead), y * (lead + Ahead), aim.Z * Below);
    }

    /// <summary>
    /// What a throw takes along of the raider's own velocity (<c>UThrowableItem.CalculateLaunchVelocity</c>): all of it for one
    /// who falls and throws straight down, so that it lands under them, otherwise nothing. The game also adds a ground velocity,
    /// which seems to be that of a moving ground and which the raid does not know.
    /// </summary>
    /// <param name="aim">Aim direction (unit).</param>
    /// <param name="inAir">Whether the raider is in the air.</param>
    /// <param name="velocity">The raider's velocity, in centimetres per second.</param>
    /// <returns>The velocity added to the throw.</returns>
    public static Vector3D TakenAlong(Vector3D aim, bool inAir, Vector3D velocity) => inAir && velocity.Z < 0 && aim.Z < StraightDown ? velocity : default;

    /// <summary>
    /// Throws a standard timed grenade from <paramref name="origin"/> along <paramref name="direction"/>, at the speed of
    /// <c>UThrowableItem.CalculateLaunchVelocity</c>.
    /// </summary>
    /// <param name="owner">Who threw it.</param>
    /// <param name="definition">Extracted grenade definition (must satisfy <see cref="IsSupported"/>).</param>
    /// <param name="origin">World start location in centimetres.</param>
    /// <param name="direction">Aim direction (normalized internally).</param>
    /// <param name="radius">Its radius, in centimetres.</param>
    /// <param name="now">Current raid world time in seconds.</param>
    /// <param name="chargeFactor">Share of the highest launch speed it is thrown with.</param>
    /// <param name="takenAlong">What it takes along of the raider's own velocity (<see cref="TakenAlong"/>).</param>
    /// <returns>The spawned grenade.</returns>
    public RaidGrenade Throw(RoundShooter owner, ThrowableDefinition definition, Vector3D origin, Vector3D direction, double radius, double now, double chargeFactor = 1, Vector3D takenAlong = default)
    {
        ArgumentNullException.ThrowIfNull(definition);
        double length = Math.Sqrt((direction.X * direction.X) + (direction.Y * direction.Y) + (direction.Z * direction.Z));
        Vector3D unit = length > 1e-6
            ? new Vector3D(direction.X / length, direction.Y / length, direction.Z / length)
            : new Vector3D(1, 0, 0);
        double speed = definition.MaxLaunchVelocity * chargeFactor;
        Vector3D velocity = new((unit.X * speed) + takenAlong.X, (unit.Y * speed) + takenAlong.Y, (unit.Z * speed) + UpwardVelocity + takenAlong.Z);
        return Add(owner, definition, definition.TechnicalName, origin, new Rotator(0, Math.Atan2(unit.Y, unit.X) * (180.0 / Math.PI), 0), velocity, radius, now);
    }

    /// <summary>A trap lets its grenade out, which falls from there and is like one that was thrown.</summary>
    /// <param name="owner">Who put the trap down.</param>
    /// <param name="definition">Extracted grenade definition (must satisfy <see cref="IsSupported"/>).</param>
    /// <param name="trap">Technical name of the trap's item, which its damage and kills count for.</param>
    /// <param name="origin">Where it is, in world centimetres.</param>
    /// <param name="rotation">How it lies.</param>
    /// <param name="radius">Its radius, in centimetres.</param>
    /// <param name="now">Current raid world time in seconds.</param>
    /// <returns>The spawned grenade.</returns>
    public RaidGrenade Drop(RoundShooter owner, ThrowableDefinition definition, string trap, Vector3D origin, Rotator rotation, double radius, double now) =>
        Add(owner, definition, trap, origin, rotation, default, radius, now);

    private RaidGrenade Add(RoundShooter owner, ThrowableDefinition definition, string item, Vector3D origin, Rotator rotation, Vector3D velocity, double radius, double now)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (!IsSupported(definition))
        {
            throw new ArgumentException($"{definition.TechnicalName} is not a supported throwable.", nameof(definition));
        }

        bool lure = IsLure(definition);
        bool glowstick = IsGlowstick(definition);
        bool yank = IsYank(definition);
        double? fromTouch = SecondsFromTouch(definition);
        MissileSeeking? seeking = IsSeeker(definition) ? definition.Missiles!.Seeking : null;
        double fuseSeconds = glowstick ? GlowstickSeconds
            : fromTouch is null && seeking is null ? definition.FuseSeconds!.Value
            : double.PositiveInfinity;
        RaidGrenade grenade = new(_all.Count, owner, definition, now, fuseSeconds, origin, rotation, velocity)
        {
            Item = item,
            Ball = new BouncingBall(origin, velocity, radius, collision, Damping),
            Radius = radius,
            DetonateOnImpact = fromTouch is not null,
            Sticks = fromTouch > 0 || lure || yank,
            SticksFor = fromTouch > 0 ? fromTouch : yank ? 0 : null,
            IsLure = lure,
            Health = lure ? LureGrenades.Health : 0,
            CallsAt = lure ? now : double.PositiveInfinity,
            DetonateNearFoes = IsShowstopper(definition),
            Seeking = seeking,
        };
        _all.Add(grenade);
        if (lure)
        {
            _lures.Add(grenade);
        }

        return grenade;
    }

    /// <summary>What a surface that a ball grips does to it: the point that touches stops sliding, which turns speed into spin or back.</summary>
    /// <param name="velocity">The ball's velocity, in centimetres per second.</param>
    /// <param name="spin">Its spin, in radians per second about each axis.</param>
    /// <param name="normal">The surface's normal (unit), towards the ball.</param>
    /// <param name="radius">Its radius, in centimetres.</param>
    /// <returns>Its velocity and spin afterwards.</returns>
    internal static (Vector3D Velocity, Vector3D Spin) Rolled(Vector3D velocity, Vector3D spin, Vector3 normal, double radius)
    {
        Vector3D up = new(normal.X, normal.Y, normal.Z);
        Vector3D turning = Cross(spin, up);
        double into = (velocity.X * up.X) + (velocity.Y * up.Y) + (velocity.Z * up.Z);
        Vector3D sliding = new(velocity.X - (up.X * into) - (turning.X * radius), velocity.Y - (up.Y * into) - (turning.Y * radius), velocity.Z - (up.Z * into) - (turning.Z * radius));

        const double Lost = SolidBall / (1 + SolidBall);
        Vector3D gained = Cross(up, sliding);
        double turned = (1 - Lost) / radius;
        return (new Vector3D(velocity.X - (sliding.X * Lost), velocity.Y - (sliding.Y * Lost), velocity.Z - (sliding.Z * Lost)),
            new Vector3D(spin.X + (gained.X * turned), spin.Y + (gained.Y * turned), spin.Z + (gained.Z * turned)));
    }

    // The Showstopper, whose blast stuns and hurts nobody, with a fuse and the effects it applies.
    private static bool IsShowstopper(ThrowableDefinition definition) => !definition.RemoteTrigger
        && string.Equals(definition.TechnicalName, Showstopper.TechnicalName, StringComparison.Ordinal)
        && string.Equals(definition.TriggerType, "Start", StringComparison.Ordinal)
        && definition is { FuseSeconds: > 0, MaxLaunchVelocity: > 0, Blast.Effects.Count: > 0 };

    private static bool IsLure(ThrowableDefinition definition) => definition is { RemoteTrigger: false, FuseSeconds: > 0, MaxLaunchVelocity: > 0 }
        && string.Equals(definition.TechnicalName, ThrownItems.Lure.TechnicalName, StringComparison.Ordinal);

    // The Seeker Grenade, which sends a missile at an ARC it finds.
    private static bool IsSeeker(ThrowableDefinition definition) =>
        definition is { RemoteTrigger: false, MaxLaunchVelocity: > 0, Missiles: { Flight: not null, Seeking: not null } };

    // One that sends its missiles after a while, without having to find an ARC first: the Wolfpack and the Comet Igniter.
    private static bool IsTimedLauncher(ThrowableDefinition definition) =>
        definition is { RemoteTrigger: false, TriggerType: "Start", FuseSeconds: > 0, MaxLaunchVelocity: > 0, Missiles: { Flight: not null, Seeking: null } };

    private static Vector3D Cross(Vector3D a, Vector3D b) => new((a.Y * b.Z) - (a.Z * b.Y), (a.Z * b.X) - (a.X * b.Z), (a.X * b.Y) - (a.Y * b.X));

    // A step's loss of spin, and the most there can be.
    private static Vector3D Slowed(Vector3D spin)
    {
        double speed = ArcRoutes.Distance(spin, default);
        double kept = 1 - (SpinDamping * BouncingBall.StepSeconds);
        if (speed * kept > MaxSpin)
        {
            kept = MaxSpin / speed;
        }

        return new Vector3D(spin.X * kept, spin.Y * kept, spin.Z * kept);
    }

    /// <summary>Advances live grenades to <paramref name="now"/> using fixed-step <see cref="BouncingBall"/> motion and detonates expired fuses.</summary>
    /// <param name="now">Current raid world time in seconds.</param>
    public void Tick(double now)
    {
        foreach (RaidGrenade grenade in _all.Where(grenade => grenade is { Detonated: false, Expired: false }))
        {
            bool impacted = false;
            bool bounced = false;
            Vector3D? bodyHitAt = null;
            if (grenade.Ball is { } ball)
            {
                // A shield moves along with its ARC and may have come over it since; one that lies about is none of its business.
                if (grenade.Stepped > 0 && ArcRoutes.Distance(ball.Velocity, default) >= FlyingSpeed && stopped?.Invoke(ball.Location, ball.Location) == true)
                {
                    Expire(grenade);
                    continue;
                }

                int target = BouncingBall.Steps(Math.Max(0, now - grenade.ThrownAt));
                while (grenade.Stepped < target)
                {
                    Vector3D from = ball.Location;
                    grenade.Spin = Slowed(grenade.Spin);
                    impacted = ball.Step(normal =>
                    {
                        if (grenade.DetonateOnImpact || grenade.Sticks)
                        {
                            return null;
                        }

                        bounced = true;
                        (Vector3D velocity, grenade.Spin) = Rolled(BouncingBall.Bounced(ball.Velocity, normal, Bounciness), grenade.Spin, normal, grenade.Radius);
                        return velocity;
                    });
                    grenade.Stepped++;
                    if (ball.Location != from && stopped?.Invoke(from, ball.Location) == true)
                    {
                        Expire(grenade);
                        break;
                    }

                    if (grenade.Sticks)
                    {
                        grenade.Holder = stick?.Invoke(from, ball.Location, grenade);
                        bodyHitAt = grenade.Holder?.Point;
                        impacted |= bodyHitAt is not null;
                    }
                    else if (grenade.DetonateOnImpact && bodyHit?.Invoke(from, ball.Location, grenade.Radius, grenade.Owner) is { } met)
                    {
                        grenade.Met = met;
                        bodyHitAt = met.Point;
                        impacted = true;
                        break;
                    }

                    impacted |= grenade.DetonateNearFoes && foeNear?.Invoke(from, ball.Location, Showstopper.ProximityRadius, grenade.Owner) == true;
                    if (impacted)
                    {
                        break;
                    }
                }

                grenade.Location = bodyHitAt ?? ball.Location;
                if (grenade.Expired)
                {
                    continue;
                }

                grenade.Velocity = ball.Velocity;
                if (bounced && !grenade.Touched && IsGlowstick(grenade.Definition))
                {
                    grenade.Touched = true;
                    call?.Invoke(grenade);
                }

                if (impacted && grenade.Sticks)
                {
                    impacted = false;
                    grenade.StuckAt = Math.Min(grenade.ThrownAt + (grenade.Stepped * BouncingBall.StepSeconds), now);
                    if (grenade.SticksFor is { } seconds)
                    {
                        // Its time runs from the touch, however late this is noticed.
                        grenade.FuseSeconds = grenade.StuckAt.Value - grenade.ThrownAt + seconds;
                    }

                    grenade.Velocity = default;
                    grenade.Ball = null;
                }
            }
            else if (grenade.Holder?.Follow() is { } carried)
            {
                grenade.Location = carried;
            }

            if (grenade.Seeking is { } seeking)
            {
                Seek(grenade, seeking, now);
                continue;
            }

            if (!impacted && now - grenade.ThrownAt < grenade.FuseSeconds)
            {
                if (now >= grenade.CallsAt)
                {
                    grenade.CallsAt += LureGrenades.CallInterval;
                    call?.Invoke(grenade);
                }

                if (grenade.FoundAt is null && now - grenade.ThrownAt >= ThrownItems.Of(grenade.Definition.TechnicalName)?.SecondsToCall)
                {
                    grenade.FoundAt = now;
                }

                if (grenade is { DetonateOnImpact: true, StuckAt: null } && now - grenade.ThrownAt >= MaxFlightSeconds)
                {
                    Expire(grenade);
                }

                continue;
            }

            if (IsGlowstick(grenade.Definition))
            {
                Expire(grenade);
                continue;
            }

            End(grenade, now);
            if (!grenade.IsLure)
            {
                _onDetonate(grenade);
            }
        }
    }

    /// <summary>Damage to a lure, which ends once it is broken.</summary>
    /// <param name="lure">The lure.</param>
    /// <param name="damage">The damage.</param>
    /// <param name="now">Current raid world time in seconds.</param>
    public void Hurt(RaidGrenade lure, double damage, double now)
    {
        ArgumentNullException.ThrowIfNull(lure);
        if (!(damage > 0) || lure is not { IsLure: true, Detonated: false })
        {
            return;
        }

        lure.Health = Math.Max(0, lure.Health - damage);
        if (lure.Health <= 0)
        {
            End(lure, now);
        }
    }

    // One that looks for an ARC sends its missile a moment after the first one came near and is gone soon after. It gives up when
    // none came for too long.
    private void Seek(RaidGrenade grenade, MissileSeeking seeking, double now)
    {
        if (grenade is { Launched: false, GaveUpAt: null })
        {
            grenade.Found.UnionWith(arcsNear?.Invoke(grenade.Location, seeking.Radius) ?? []);
        }

        if (grenade.GaveUpAt is { } gaveUp)
        {
            if (now - gaveUp >= seeking.GoneSeconds)
            {
                End(grenade, now);
            }
        }
        else if (grenade.Found.Count == 0)
        {
            grenade.GaveUpAt = now - grenade.ThrownAt >= seeking.GiveUpSeconds ? now : null;
        }
        else
        {
            grenade.FoundAt ??= now;
            if (!grenade.Launched && now - grenade.FoundAt >= seeking.LaunchSeconds)
            {
                grenade.Launched = true;
                _onDetonate(grenade);
            }

            if (now - grenade.FoundAt >= seeking.LaunchSeconds + seeking.StaysSeconds)
            {
                End(grenade, now);
            }
        }
    }

    // It is gone without going off.
    private void Expire(RaidGrenade grenade)
    {
        (grenade.Expired, grenade.Velocity, grenade.Ball) = (true, default, null);
        _ = _lures.Remove(grenade);
    }

    private void End(RaidGrenade grenade, double now)
    {
        grenade.Detonated = true;
        grenade.DetonatedAt = now;
        grenade.Velocity = default;
        grenade.Ball = null;
        _ = _lures.Remove(grenade);
    }
}
