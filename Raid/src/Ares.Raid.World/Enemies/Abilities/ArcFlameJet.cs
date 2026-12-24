using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>A player a flame touched.</summary>
/// <param name="Target">The player's AI target component.</param>
/// <param name="Entry">Where it touched them.</param>
internal readonly record struct ArcFlameTouch(ulong Target, ArcCapsuleEntry Entry);

/// <summary>
/// The fire an ARC's flamethrower has in the air: traces that start at the barrel one after the other while a flame burns,
/// each flying the way the flame pointed when it started. A trace grows to the flame's radius, sinks by its share of
/// gravity and ends at the flame's range or at the world. It touches the players within its latest stretch whom a line
/// from the barrel reaches. Traces already in the air fly on when the flame goes out.
/// </summary>
/// <param name="flame">The flamethrower (game data).</param>
/// <param name="profile">The ARC's flame profile.</param>
/// <param name="collision">The map's collision, null for none.</param>
/// <param name="random">Random numbers.</param>
internal sealed class ArcFlameJet(ArcFlame flame, ArcFlameProfile profile, CollisionWorld? collision, Random random)
{
    // How far behind its front a trace still burns, in centimetres.
    private const double Length = 300;

    // How far off the capsule's axis the point that must be in sight lies, as a share of its radius.
    private const double SightSpread = 0.6;

    private const double NoLength = 1e-6;

    // Time a trace flies: the flame's radius is part of its range at both ends.
    private readonly double _life = (flame.Range - (2 * flame.Radius)) / flame.TravelSpeed;
    private readonly List<Trace> _traces = [];
    private int _flameId;
    private double _nextTraceAt;
    private double _aimedAt;

    // The way the flame points now (unit); null before it first aims.
    private Vector3D? _direction;

    /// <summary>Turns the flame toward a point, no faster than it can; the first time it points there at once.</summary>
    /// <param name="muzzle">The barrel.</param>
    /// <param name="aim">The point.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    public void Aim(Vector3D muzzle, Vector3D aim, double now)
    {
        double seconds = now - _aimedAt;
        _aimedAt = now;
        Vector3D toward = Sub(aim, muzzle);
        double length = Size(toward);
        if (!(length > NoLength))
        {
            return;
        }

        Vector3D wanted = Scale(toward, 1 / length);
        if (_direction is not { } from)
        {
            _direction = wanted;
            return;
        }

        double angle = Math.Acos(Math.Clamp(Dot(from, wanted), -1, 1));
        double most = profile.AimTurnRate * Math.PI / 180 * Math.Max(seconds, 0);
        if (angle <= most)
        {
            _direction = wanted;
            return;
        }

        // Along the arc between them; opposite ways have none, so it turns by a sideways one.
        double sine = Math.Sin(angle);
        Vector3D turned = sine > NoLength
            ? Add(Scale(from, Math.Sin(angle - most) / sine), wanted, Math.Sin(most) / sine)
            : Add(Scale(from, Math.Cos(most)), Math.Abs(from.Z) < 0.9 ? new Vector3D(-from.Y, from.X, 0) : new Vector3D(1, 0, 0), Math.Sin(most));
        _direction = Scale(turned, 1 / Size(turned));
    }

    /// <summary>Forgets where it pointed, so its next aim is immediate.</summary>
    public void Lower() => _direction = null;

    /// <summary>Flies the traces on to a time, starting those due while a flame burns.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="flameId">The flame that burns now, 0 for none.</param>
    /// <param name="flameStartedAt">Raid clock at its start.</param>
    /// <param name="muzzle">The barrel now.</param>
    /// <param name="players">The players it can touch.</param>
    /// <returns>Who it touches, each player once.</returns>
    public IReadOnlyList<ArcFlameTouch> Advance(double now, int flameId, double flameStartedAt, Vector3D muzzle, IReadOnlyList<ArcSensedPlayer> players)
    {
        if (flameId != 0 && _direction is { } direction)
        {
            if (flameId != _flameId)
            {
                _nextTraceAt = flameStartedAt + profile.HitDelaySeconds;
            }

            // One after a long pause starts now rather than catching up on those missed.
            _nextTraceAt = Math.Max(_nextTraceAt, now - _life);
            for (; _nextTraceAt <= now; _nextTraceAt += _life / flame.MaxTraces)
            {
                Vector3D start = Add(muzzle, direction, flame.Radius);
                _traces.Add(new Trace(_nextTraceAt, start, direction));
            }
        }

        _flameId = flameId;
        if (_traces.Count == 0)
        {
            return [];
        }

        List<ArcFlameTouch> touches = [];
        foreach (Trace trace in _traces)
        {
            Fly(trace, now, muzzle, players, touches);
        }

        _traces.RemoveAll(trace => trace.Ended);
        return touches;
    }

    // Its front moves on until it meets the world; what lies between its tail and its front burns.
    private void Fly(Trace trace, double now, Vector3D muzzle, IReadOnlyList<ArcSensedPlayer> players, List<ArcFlameTouch> touches)
    {
        double age = Math.Min(now - trace.StartedAt, _life);
        double tail = Math.Max(Math.Min(trace.Age, age - (Length / flame.TravelSpeed)), 0);
        Vector3D front = At(trace, age);
        if (collision is not null)
        {
            Vector3D path = Sub(front, trace.Front);
            double length = Size(path);
            if (length > NoLength
                && collision.Raycast(trace.Front, Single(Scale(path, 1 / length)), length, GameCollisionChannels.AiTraceProjectile, CollisionComplexity.Simple) is { } hit)
            {
                age = trace.Age + ((age - trace.Age) * Math.Clamp(hit.Distance / length, 0, 1));
                front = At(trace, age);
                trace.Ended = true;
            }
        }

        (trace.Age, trace.Front) = (age, front);
        trace.Ended |= age >= _life;
        double radius = flame.FullRadiusSeconds > 0
            ? flame.StartRadius + ((flame.Radius - flame.StartRadius) * Math.Min(age / flame.FullRadiusSeconds, 1))
            : flame.Radius;
        Vector3D from = At(trace, tail);
        foreach (ArcSensedPlayer player in players)
        {
            if (!player.Perceivable || touches.Any(touch => touch.Target == player.Target))
            {
                continue;
            }

            Vector3D centre = player.Location with { Z = player.Location.Z + profile.TargetHalfHeight };
            if (ArcGunnery.CapsuleEntry(from, front, centre, profile.TargetRadius + radius, profile.TargetHalfHeight + radius) is { } entry && Sees(muzzle, trace.Direction, centre))
            {
                touches.Add(new ArcFlameTouch(player.Target, entry));
            }
        }
    }

    // Whether a line from the barrel reaches a random point of a player's body.
    private bool Sees(Vector3D muzzle, Vector3D direction, Vector3D centre)
    {
        if (collision is null)
        {
            return true;
        }

        double around = random.NextDouble() * 2 * Math.PI;
        double aside = random.NextDouble() * profile.TargetRadius * SightSpread;
        double up = ((random.NextDouble() * 2) - 1) * Math.Max(profile.TargetHalfHeight - profile.TargetRadius, 0);
        Vector3D point = new(centre.X + (Math.Cos(around) * aside), centre.Y + (Math.Sin(around) * aside), centre.Z + up);
        Vector3D start = Add(muzzle, direction, flame.TraceStartOffset);
        Vector3D line = Sub(point, start);
        double length = Size(line);
        return !(length > NoLength)
            || collision.Raycast(start, Single(Scale(line, 1 / length)), length, GameCollisionChannels.AiTraceProjectile, CollisionComplexity.Simple) is null;
    }

    private Vector3D At(Trace trace, double age)
    {
        Vector3D straight = Add(trace.Start, trace.Direction, flame.TravelSpeed * age);
        return straight with { Z = straight.Z + (0.5 * ArcHoverTuning.GravityZ * flame.GravityScale * age * age) };
    }

    private static Vector3D Add(Vector3D a, Vector3D b, double scale) => new(a.X + (b.X * scale), a.Y + (b.Y * scale), a.Z + (b.Z * scale));

    private static Vector3D Sub(Vector3D a, Vector3D b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    private static Vector3D Scale(Vector3D a, double scale) => new(a.X * scale, a.Y * scale, a.Z * scale);

    private static Vector3 Single(Vector3D a) => new((float)a.X, (float)a.Y, (float)a.Z);

    private static double Dot(Vector3D a, Vector3D b) => (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);

    private static double Size(Vector3D a) => Math.Sqrt(Dot(a, a));

    // A trace: when and where it started, which way, and how far it has flown.
    private sealed class Trace(double startedAt, Vector3D start, Vector3D direction)
    {
        public double StartedAt { get; } = startedAt;

        public Vector3D Start { get; } = start;

        public Vector3D Direction { get; } = direction;

        public double Age { get; set; }

        public Vector3D Front { get; set; } = start;

        public bool Ended { get; set; }
    }
}
