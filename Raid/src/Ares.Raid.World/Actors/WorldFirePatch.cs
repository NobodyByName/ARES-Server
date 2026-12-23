using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The fire a dead ARC leaves on the ground (see <see cref="ArcFirePatches"/>). It throws its balls all around at once; they
/// fly, bounce and roll in fixed steps, so the same throw spreads the same way however often the raid advances it.
/// </summary>
public sealed class WorldFirePatch
{
    // Actor ids of the patches: clear of the ARCs (from 0x10000000), the flares (from 0x20000000), the missiles (from
    // 0x30000000) and the arriving ARCs' trails (from 0x38000000).
    private const ulong FirstGuid = 0x3C000000;
    private const ulong GuidStride = 2;

    private const double StepSeconds = 1.0 / 30;
    private const double Gravity = 980;

    // Surfaces a ball can meet in one step, and how far it stays off them, in centimetres.
    private const int MaxContacts = 3;
    private const double Skin = 0.1;
    private const double Still = 1e-6;

    private readonly ArcFlameProfile _profile;
    private readonly ArcGroundFireProfile _fire;
    private readonly CollisionWorld _collision;
    private readonly List<Ball> _balls = [];
    private readonly List<Vector3D> _flames = [];
    private int _steps;
    private int _burns;

    /// <summary>Throws the fire.</summary>
    /// <param name="number">Its number in the raid, from 0.</param>
    /// <param name="arc">The ARC that left it.</param>
    /// <param name="location">Where the ARC died, in world centimetres.</param>
    /// <param name="rotation">How the ARC lay.</param>
    /// <param name="litAt">Raid clock at that moment.</param>
    /// <param name="profile">The ARC's flame profile, for the size of a player.</param>
    /// <param name="fire">How the balls fly.</param>
    /// <param name="collision">The map's collision.</param>
    /// <param name="random">Draws the throw.</param>
    internal WorldFirePatch(int number, WorldArc arc, Vector3D location, Rotator rotation, double litAt, ArcFlameProfile profile, ArcGroundFireProfile fire,
        CollisionWorld collision, Random random)
    {
        (Number, Arc, Location, Rotation, LitAt) = (number, arc, location, rotation, litAt);
        (_profile, _fire, _collision) = (profile, fire, collision);
        for (int ball = 0; ball < ArcFirePatches.MaxFlames; ball++)
        {
            double speed = Between(random, ArcFirePatches.MinThrowSpeed, ArcFirePatches.MaxThrowSpeed);
            double pitch = Between(random, fire.MinPitchDegrees, fire.MaxPitchDegrees) * Math.PI / 180;
            double heading = Between(random, 0, 2 * Math.PI);
            _balls.Add(new Ball(location, new Vector3D(Math.Cos(heading) * Math.Cos(pitch) * speed, Math.Sin(heading) * Math.Cos(pitch) * speed, Math.Sin(pitch) * speed)));
        }
    }

    /// <summary>Its number in the raid, from 0.</summary>
    public int Number { get; }

    /// <summary>The ARC that left it.</summary>
    public WorldArc Arc { get; }

    /// <summary>The actor.</summary>
    public ulong Guid => FirstGuid + (GuidStride * (ulong)Number);

    /// <summary>Where it was thrown from, in world centimetres.</summary>
    public Vector3D Location { get; }

    /// <summary>How the ARC lay.</summary>
    public Rotator Rotation { get; }

    /// <summary>Raid clock at which it was lit.</summary>
    public double LitAt { get; }

    /// <summary>Raid clock at which it is out.</summary>
    public double EndsAt => LitAt + ArcFirePatches.Seconds;

    /// <summary>Its flames, in world centimetres, in the order they settled. A flame stays where it is until the fire is out.</summary>
    public IReadOnlyList<Vector3D> Flames => _flames;

    /// <summary>Spreads the fire on and tells who burns in it.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="players">The players, where they stand now.</param>
    /// <returns>Those in a flame when it was time to burn them again, each once.</returns>
    internal IReadOnlyList<ArcGroundFireHit> Advance(double now, IReadOnlyList<ArcSensedPlayer> players)
    {
        double age = Math.Min(now, EndsAt) - LitAt;
        for (int due = (int)Math.Floor((age / StepSeconds) + Still); _steps < due; _steps++)
        {
            _balls.RemoveAll(Step);
        }

        // It burns whoever is in it every so often, but not again as it goes out; advances that skipped one burn once.
        int burns = Math.Min((int)Math.Floor((age / ArcFirePatches.BurnInterval) + Still), (int)Math.Ceiling(ArcFirePatches.Seconds / ArcFirePatches.BurnInterval) - 1);
        if (burns <= _burns)
        {
            return [];
        }

        _burns = burns;
        return [.. players.Where(player => player.Perceivable).Select(Touch).OfType<ArcGroundFireHit>()];
    }

    // The first flame that touches a player.
    private ArcGroundFireHit? Touch(ArcSensedPlayer player)
    {
        double low = player.Location.Z + _profile.TargetRadius;
        double high = player.Location.Z + (2 * _profile.TargetHalfHeight) - _profile.TargetRadius;
        foreach (Vector3D flame in _flames)
        {
            Vector3D middle = flame with { Z = flame.Z + ArcFirePatches.FlameHeight };
            Vector3D axis = player.Location with { Z = Math.Clamp(middle.Z, low, Math.Max(low, high)) };
            double distance = ArcRoutes.Distance(middle, axis);
            if (distance > ArcFirePatches.FlameRadius + _profile.TargetRadius)
            {
                continue;
            }

            Vector3D normal = distance > Still ? new Vector3D((middle.X - axis.X) / distance, (middle.Y - axis.Y) / distance, (middle.Z - axis.Z) / distance) : new Vector3D(0, 0, 1);
            double reach = Math.Min(distance, _profile.TargetRadius);
            return new ArcGroundFireHit(this, player.Target, flame, new Vector3D(axis.X + (normal.X * reach), axis.Y + (normal.Y * reach), axis.Z + (normal.Z * reach)), normal);
        }

        return null;
    }

    // Moves a ball on by one step; true once it is a flame.
    private bool Step(Ball ball)
    {
        ball.Velocity = ball.Velocity with { Z = ball.Velocity.Z - (Gravity * StepSeconds) };
        double left = StepSeconds;
        for (int contact = 0; contact < MaxContacts && left > Still; contact++)
        {
            Vector3D velocity = ball.Velocity;
            Vector3D end = new(ball.Location.X + (velocity.X * left), ball.Location.Y + (velocity.Y * left), ball.Location.Z + (velocity.Z * left));
            double length = ArcRoutes.Distance(ball.Location, end);
            if (length < Still)
            {
                return false;
            }

            if (_collision.SweepSphereOut(ball.Location, end, _fire.BallRadius, GameCollisionChannels.Minion, CollisionComplexity.Simple) is not { } hit)
            {
                ball.Location = end;
                return false;
            }

            double share = Math.Clamp(hit.Distance / length, 0, 1);
            Vector3 normal = hit.Normal;
            ball.Location = new Vector3D(
                ball.Location.X + (velocity.X * left * share) + (normal.X * Skin),
                ball.Location.Y + (velocity.Y * left * share) + (normal.Y * Skin),
                ball.Location.Z + (velocity.Z * left * share) + (normal.Z * Skin));
            if (_flames.TrueForAll(flame => ArcRoutes.Distance(flame, ball.Location) >= ArcFirePatches.Spacing))
            {
                _flames.Add(ball.Location);
                return true;
            }

            left *= 1 - share;
            ball.Velocity = Rolling(Bounced(velocity, normal));
        }

        return false;
    }

    // What a surface leaves of a ball's speed: all of it along the surface, a share of it away from it.
    private Vector3D Bounced(Vector3D velocity, Vector3 normal)
    {
        double into = Math.Min((velocity.X * normal.X) + (velocity.Y * normal.Y) + (velocity.Z * normal.Z), 0);
        double change = -into * (1 + _fire.Bounciness);
        return new Vector3D(velocity.X + (normal.X * change), velocity.Y + (normal.Y * change), velocity.Z + (normal.Z * change));
    }

    // A slow ball that does not rise is pushed on the way it goes.
    private static Vector3D Rolling(Vector3D velocity)
    {
        double speed = ArcRoutes.Distance(velocity, default);
        if (speed >= ArcFirePatches.MinRollSpeed || velocity.Z > Still)
        {
            return velocity;
        }

        double flat = Math.Sqrt((velocity.X * velocity.X) + (velocity.Y * velocity.Y));
        (double x, double y) = flat > Still ? (velocity.X / flat, velocity.Y / flat) : (1, 0);
        double push = ArcFirePatches.MinRollSpeed - speed;
        return velocity with { X = velocity.X + (x * push), Y = velocity.Y + (y * push) };
    }

    private static double Between(Random random, double min, double max) => min + (random.NextDouble() * (max - min));

    // A ball of fire on its way.
    private sealed class Ball(Vector3D location, Vector3D velocity)
    {
        public Vector3D Location { get; set; } = location;

        public Vector3D Velocity { get; set; } = velocity;
    }
}
