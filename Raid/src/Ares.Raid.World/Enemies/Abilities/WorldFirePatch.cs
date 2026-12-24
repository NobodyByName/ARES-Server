using Ares.Common.Game.Enemies;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Abilities;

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

    private const double Still = 1e-6;

    private readonly ArcFlameProfile _profile;
    private readonly ArcGroundFireProfile _fire;
    private readonly List<BouncingBall> _balls = [];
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
        (_profile, _fire) = (profile, fire);
        for (int ball = 0; ball < ArcFirePatches.MaxFlames; ball++)
        {
            double speed = Between(random, ArcFirePatches.MinThrowSpeed, ArcFirePatches.MaxThrowSpeed);
            double pitch = Between(random, fire.MinPitchDegrees, fire.MaxPitchDegrees) * Math.PI / 180;
            double heading = Between(random, 0, 2 * Math.PI);
            _balls.Add(new BouncingBall(location,
                new Vector3D(Math.Cos(heading) * Math.Cos(pitch) * speed, Math.Sin(heading) * Math.Cos(pitch) * speed, Math.Sin(pitch) * speed), fire.BallRadius, collision));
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
        for (int due = BouncingBall.Steps(age); _steps < due; _steps++)
        {
            _balls.RemoveAll(ball => ball.Step(normal => Settles(ball) ? null : Rolling(BouncingBall.Bounced(ball.Velocity, normal, _fire.Bounciness))));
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
        int touching = _flames.FindIndex(flame => ArcRoutes.Distance(Middle(flame), Axis(flame)) <= ArcFirePatches.FlameRadius + _profile.TargetRadius);
        if (touching < 0)
        {
            return null;
        }

        (Vector3D middle, Vector3D axis) = (Middle(_flames[touching]), Axis(_flames[touching]));
        double distance = ArcRoutes.Distance(middle, axis);
        Vector3D normal = distance > Still ? new Vector3D((middle.X - axis.X) / distance, (middle.Y - axis.Y) / distance, (middle.Z - axis.Z) / distance) : new Vector3D(0, 0, 1);
        double reach = Math.Min(distance, _profile.TargetRadius);
        Vector3D impact = new(axis.X + (normal.X * reach), axis.Y + (normal.Y * reach), axis.Z + (normal.Z * reach));
        return new ArcGroundFireHit(this, player.Target, _flames[touching], impact, normal);

        // The point on the axis of the player's capsule nearest to a flame.
        Vector3D Axis(Vector3D flame) => player.Location with { Z = Math.Clamp(Middle(flame).Z, low, Math.Max(low, high)) };
    }

    private static Vector3D Middle(Vector3D flame) => flame with { Z = flame.Z + ArcFirePatches.FlameHeight };

    // A ball that touches something far enough from every flame becomes one.
    private bool Settles(BouncingBall ball)
    {
        if (_flames.Exists(flame => ArcRoutes.Distance(flame, ball.Location) < ArcFirePatches.Spacing))
        {
            return false;
        }

        _flames.Add(ball.Location);
        return true;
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
}
