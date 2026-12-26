using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// How the body of a hovering ARC is tilted: it balances square to the ground under its thrusters, and leans over to the
/// side whose thrusters it lost until that side lies on the ground. Its legs turn to the ground under their own thrusters.
/// </summary>
/// <param name="profile">How it tilts.</param>
/// <param name="height">How far its middle is above level ground, in centimetres.</param>
/// <param name="below">The ground below a point, no deeper than some centimetres, or null for none.</param>
internal sealed class ArcHoverTilt(ArcHoverTiltProfile profile, double height, Func<Double3, double, Double3?> below)
{
    // How fast its thrusters push it back to the slope of the ground, in degrees per second.
    private const double PushRate = 360;

    // A tilt nearer than this to where it goes is there, in degrees.
    private const double Settled = 0.02;

    // It leans to no side while the thrusters it has left are this near to its middle, in centimetres.
    private const double Balanced = 10;

    // A leg turns only by at least this much, in degrees.
    private const double LeastLegTurn = 2.5;

    // It looks at the ground again only once it moved by this much, in centimetres, or turned by as much of a unit vector.
    private const double Unmoved = 1e-4;

    // Where the ground was looked at: the point it stands on, the way it faces and the slope there.
    private (Double3 Foot, Double3 Heading, Double3 Slope)? _looked;
    private Double3 _ground = ArcHoverMath.Up;
    private readonly Double3[] _under = new Double3[profile.Thrusters.Count];
    private bool[] _working = [.. profile.Thrusters.Select(_ => true)];

    // How far it leans over, and how far it is to, in degrees ahead and to the right.
    private (double Ahead, double Right) _lean;
    private (double Ahead, double Right) _leansTo;

    // How far the thrusters it has left are from its middle on the whole.
    private double _arm;

    /// <summary>Its up without what it leans: square to the ground once it settled.</summary>
    public Double3 Level { get; private set; } = ArcHoverMath.Up;

    /// <summary>How its legs are turned.</summary>
    public ArcLegAngles Legs { get; private set; } = ArcLegAngles.AtRest;

    /// <summary>How much lower its middle is for the thrusters it lost, in centimetres.</summary>
    public double Drop => Array.TrueForAll(_working, works => !works)
        ? height - profile.GroundedHeight
        : Math.Sin(double.Hypot(_lean.Ahead, _lean.Right) * Math.PI / 180) * _arm;

    /// <summary>Tells it which of its thrusters still push.</summary>
    /// <param name="working">Whether each of them does, in the order of their parts.</param>
    public void Keep(IReadOnlyList<bool> working)
    {
        _working = [.. profile.Thrusters.Select((_, thruster) => thruster >= working.Count || working[thruster])];
        ArcThrusterPlace[] left = [.. profile.Thrusters.Where((_, thruster) => _working[thruster])];
        int lost = _working.Length - left.Length;
        IReadOnlyList<double> leans = profile.LostThrusterLeans;
        (double ahead, double right) = left.Length == 0 ? default : (left.Average(place => place.Ahead), left.Average(place => place.Right));
        _arm = double.Hypot(ahead, right);

        // It leans away from the thrusters it has left.
        double lean = lost == 0 || leans.Count == 0 || _arm < Balanced ? 0 : leans[Math.Min(lost, leans.Count) - 1];
        _leansTo = lean > 0 ? (-ahead / _arm * lean, -right / _arm * lean) : default;
    }

    /// <summary>Puts it square to the ground at once.</summary>
    /// <param name="foot">The point it stands on.</param>
    /// <param name="slope">The ground's normal there.</param>
    /// <param name="ahead">Where it faces.</param>
    /// <returns>Its up.</returns>
    public Double3 Place(Double3 foot, Double3 slope, Double3 ahead)
    {
        Look(foot, slope, ArcHoverMath.SafeNormal2D(ahead));
        Level = _ground;
        return Leaned(ahead);
    }

    /// <summary>Starts from how it came down.</summary>
    /// <param name="up">Its up as it landed.</param>
    public void Land(Double3 up) => (Level, _lean, _looked) = (up, default, null);

    /// <summary>Tilts it for a step.</summary>
    /// <param name="step">The step, in seconds.</param>
    /// <param name="foot">The point it stands on.</param>
    /// <param name="slope">The ground's normal there.</param>
    /// <param name="ahead">Where it faces.</param>
    /// <returns>Its up.</returns>
    public Double3 Step(double step, Double3 foot, Double3 slope, Double3 ahead)
    {
        Look(foot, slope, ArcHoverMath.SafeNormal2D(ahead));
        double off = ArcHoverMath.Angle(Level, _ground);
        Level = ArcHoverMath.Toward(Level, _ground, Math.Max(Balance(off, step), Math.Min(off - profile.Play, PushRate * step)), ahead);

        (double leanAhead, double leanRight) = (_leansTo.Ahead - _lean.Ahead, _leansTo.Right - _lean.Right);
        double left = double.Hypot(leanAhead, leanRight);
        double share = left > 0 ? Balance(left, step) / left : 0;
        _lean = (_lean.Ahead + (leanAhead * share), _lean.Right + (leanRight * share));

        Double3 up = Leaned(ahead);
        Legs = new ArcLegAngles(Leg(Legs.LeftPitch, up, right: false), 0, Leg(Legs.RightPitch, up, right: true), 0);
        return up;
    }

    // How far it tilts in a step by balancing itself, of what is left.
    private double Balance(double left, double step) => left <= Settled ? left : Math.Min(left * Math.Min(1, step / profile.SettleSeconds), profile.Rate * step);

    private Double3 Leaned(Double3 ahead)
    {
        double lean = double.Hypot(_lean.Ahead, _lean.Right);
        if (lean <= 0)
        {
            return Level;
        }

        Double3 heading = ArcHoverMath.SafeNormal2D(ahead);
        Double3 over = (heading * _lean.Ahead) + (Right(heading) * _lean.Right);
        return ArcHoverMath.RotateAngleAxis(Level, lean, Double3.Cross(Level, over).Normalized()).Normalized();
    }

    // Looks at the ground under its thrusters again once it moved or turned: a plane through the points there.
    private void Look(Double3 foot, Double3 slope, Double3 heading)
    {
        if (_looked is { } last && Near(last.Foot, foot) && Near(last.Heading, heading) && Near(last.Slope, slope))
        {
            return;
        }

        _looked = (foot, heading, slope);
        Double3 right = Right(heading);
        int found = Under(foot, slope, heading, right);

        // On the side of a stone or an edge the ground around does not go on as it is in the middle: it may be level.
        if (found < _under.Length && Under(foot, ArcHoverMath.Up, heading, right) <= found)
        {
            Under(foot, slope, heading, right);
        }

        _ground = Plane(heading, right);
    }

    private static bool Near(Double3 one, Double3 other) => (one - other).LengthSquared() < Unmoved * Unmoved;

    // Finds the ground under each thruster near a plane through where it stands, and says under how many there is any. What is
    // far from the plane, such as the foot of a ledge, does not count: there the ground goes on as the plane does.
    private int Under(Double3 foot, Double3 slope, Double3 heading, Double3 right)
    {
        int found = 0;
        for (int thruster = 0; thruster < _under.Length; thruster++)
        {
            ArcThrusterPlace place = profile.Thrusters[thruster];
            Double3 level = (heading * place.Ahead) + (right * place.Right);
            Double3 expected = foot + (level with { Z = -((level.X * slope.X) + (level.Y * slope.Y)) / slope.Z });
            Double3? ground = below(expected with { Z = expected.Z + profile.Reach }, 2 * profile.Reach);
            found += ground is null ? 0 : 1;
            _under[thruster] = ground ?? expected;
        }

        return found;
    }

    // The normal of the plane nearest to the ground under its thrusters.
    private Double3 Plane(Double3 heading, Double3 right)
    {
        double middle = _under.Average(point => point.Z);
        double ahead = profile.Thrusters.Average(place => place.Ahead);
        double side = profile.Thrusters.Average(place => place.Right);
        (double xx, double xy, double yy, double xz, double yz) = (0, 0, 0, 0, 0);
        for (int thruster = 0; thruster < _under.Length; thruster++)
        {
            (double x, double y, double z) = (profile.Thrusters[thruster].Ahead - ahead, profile.Thrusters[thruster].Right - side, _under[thruster].Z - middle);
            (xx, xy, yy, xz, yz) = (xx + (x * x), xy + (x * y), yy + (y * y), xz + (x * z), yz + (y * z));
        }

        double scale = (xx * yy) - (xy * xy);
        double rise = ((xz * yy) - (yz * xy)) / scale;
        double bank = ((yz * xx) - (xz * xy)) / scale;
        return ((heading * -rise) + (right * -bank) + ArcHoverMath.Up).Normalized();
    }

    // The pitch of the leg on one side: along the ground under its thrusters, as seen from its body; at rest without thrusters.
    private double Leg(double now, Double3 up, bool right)
    {
        int front = -1;
        int back = -1;
        bool works = false;
        for (int thruster = 0; thruster < _under.Length; thruster++)
        {
            ArcThrusterPlace place = profile.Thrusters[thruster];
            if (place.Right > 0 != right)
            {
                continue;
            }

            works |= _working[thruster];
            front = front < 0 || place.Ahead > profile.Thrusters[front].Ahead ? thruster : front;
            back = back < 0 || place.Ahead < profile.Thrusters[back].Ahead ? thruster : back;
        }

        if (!works || front == back)
        {
            return 0;
        }

        Double3 along = (_under[front] - _under[back]).Normalized();
        double pitch = Math.Clamp(Math.Asin(Math.Clamp(Double3.Dot(along, up), -1, 1)) * 180 / Math.PI, -ArcLegAngles.Most, ArcLegAngles.Most);
        return Math.Abs(pitch - now) >= LeastLegTurn ? pitch : now;
    }

    private static Double3 Right(Double3 heading) => new(-heading.Y, heading.X, 0);
}
