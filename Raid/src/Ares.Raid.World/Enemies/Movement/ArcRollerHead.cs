using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// Which way the head of a rolling ARC is turned (<see cref="ArcRollingHeadProfile"/>), and with it the ring around its
/// ball. It does not roll with the ball: it follows its heading and leans sideways as its axle does, but stays level along
/// its way. When the ball sets off the other way the head does not swing around: it dips forward and goes over the top,
/// and then rides upside down until the next time. The ring hangs loosely: it tips forward as the ball speeds up and back
/// as it brakes, and sways a while after that and after bumps. While nothing steers the ball, such as after a hard knock or in a leap,
/// every sudden change of its speed tips the ring, which only levels again once the ball steers on.
/// </summary>
internal sealed class ArcRollerHead
{
    private const double ToDegrees = 180 / Math.PI;

    // Within this much of a half turn (the cosine of half the angle), either way around is about as short.
    private const double HalfTurn = 0.15;

    // Farthest it leans with the axle, in radians: a ball that tumbles does not take it all the way.
    private const double MostLean = 0.6;

    // It has turned over once it is this close to where it belongs, in radians.
    private const double TurnedOver = 0.02;

    // Farthest one jolt tips it, and farthest it tips for speeding up or braking, in radians.
    private const double MostTip = 0.9;
    private const double MostForwardTip = 0.5;

    // Going up or down over a bump sways it as much as this share of the same change of speed ahead does, the other way.
    private const double ClimbShare = 0.5;

    private readonly double _stepSeconds;
    private readonly double _mostPerStep;
    private readonly double _easePerStep;
    private readonly double _tip;
    private readonly double _tipSeconds;
    private readonly double _forwardTip;
    private readonly double _swayPull;
    private readonly double _swayLoss;
    private Double3 _spin;

    // How far it has swayed forward, in radians, how fast it sways, and the speed it had along its heading and upward.
    private double _sway;
    private double _swaying;
    private double _pace;
    private double _climb;

    // How it is turned but for its swaying, and as clients see it now and a step ago.
    private Quaternion _rotation;
    private Quaternion _shown;
    private Quaternion _previous;
    private bool _upsideDown;
    private bool _turningOver;

    /// <summary>A level head.</summary>
    /// <param name="profile">How it turns.</param>
    /// <param name="heading">The ball's heading, in radians.</param>
    /// <param name="stepSeconds">Length of a step, in seconds.</param>
    public ArcRollerHead(ArcRollingHeadProfile profile, double heading, double stepSeconds)
    {
        _mostPerStep = profile.TurnRate * stepSeconds / ToDegrees;
        _easePerStep = 1 - Math.Exp(-stepSeconds / profile.EaseSeconds);
        (_stepSeconds, _tip, _tipSeconds) = (stepSeconds, profile.Tip / 100 / ToDegrees, profile.TipSeconds);
        _forwardTip = profile.ForwardTip / 1000 / ToDegrees;
        double rate = 2 * Math.PI / profile.SwaySeconds;
        (_swayPull, _swayLoss) = (rate * rate, 2 * profile.SwayDamping * rate);
        _rotation = _shown = _previous = Wanted(heading, 0);
    }

    /// <summary>The ball's speed changed at once while nothing steered it: the ring tips, its near side up when the ball is stopped.</summary>
    /// <param name="change">The change of its velocity, in cm/s.</param>
    public void Jolt(Double3 change)
    {
        _spin += Double3.Cross(ArcHoverMath.Up, change) * (_tip / _tipSeconds);
        double rate = _spin.Length();
        if (rate * _tipSeconds > MostTip)
        {
            _spin *= MostTip / (rate * _tipSeconds);
        }
    }

    /// <summary>The ball's heading turned right around: the head goes over the top to it.</summary>
    public void TurnOver()
    {
        (_upsideDown, _turningOver) = (!_upsideDown, true);
        // What was forward is backward now.
        (_pace, _sway, _swaying) = (-_pace, -_sway, -_swaying);
    }

    /// <summary>Turns it toward the ball's heading and lean for a step.</summary>
    /// <param name="heading">The heading, in radians.</param>
    /// <param name="lean">How far the ball's axle is tilted, in radians: positive turns it about its heading from the world's Y toward its Z.</param>
    /// <param name="pace">How fast the ball goes along its heading, in cm/s.</param>
    /// <param name="climb">How fast the ball goes up, in cm/s.</param>
    /// <param name="loose">Whether nothing steers the ball, so that the ring swings on as it was jolted.</param>
    public void Step(double heading, double lean, double pace, double climb, bool loose)
    {
        _previous = _shown;
        double gained = (pace - _pace - ((climb - _climb) * ClimbShare)) / _stepSeconds;
        (_pace, _climb) = (pace, climb);
        if (loose)
        {
            // It levels as gently as it ends turning over.
            _turningOver = true;
            _rotation = _shown = ArcWheel.Turned(_shown, _spin, _stepSeconds);
            _spin *= Math.Exp(-_stepSeconds / _tipSeconds);
            (_sway, _swaying) = (0, 0);
            return;
        }

        _spin = default;
        Turn(heading, lean);

        // It hangs like a pendulum: how hard the ball speeds up is how far it is pulled off level, and it sways about that.
        double pulled = Math.Clamp(gained * _forwardTip, -MostForwardTip, MostForwardTip);
        _swaying += (((pulled - _sway) * _swayPull) - (_swaying * _swayLoss)) * _stepSeconds;
        _sway += _swaying * _stepSeconds;
        (double sin, double cos) = Math.SinCos(heading);
        _shown = ArcWheel.Turned(_rotation, new Double3(-sin, cos, 0) * _sway, 1);
    }

    /// <summary>Its world rotation a share of the way through its last step.</summary>
    /// <param name="share">The share, 0 to 1.</param>
    /// <returns>The rotation, in degrees.</returns>
    public Rotator Rotation(double share) => ArcHoverMath.ToRotator(ArcHoverMath.FastLerp(_previous, _shown, share));

    // Turns it toward the ball's heading and lean, swaying aside.
    private void Turn(double heading, double lean)
    {
        Quaternion wanted = Wanted(heading, Math.Clamp(lean, -MostLean, MostLean));
        Quaternion turn = ArcHoverMath.Multiply(wanted, new Quaternion(-_rotation.X, -_rotation.Y, -_rotation.Z, _rotation.W));
        if (turn.W < 0)
        {
            turn = new Quaternion(-turn.X, -turn.Y, -turn.Z, -turn.W);
        }

        double angle = 2 * Math.Acos(Math.Min(turn.W, 1));
        _turningOver &= angle > TurnedOver;
        double most = _turningOver ? Math.Min(_mostPerStep, angle * _easePerStep) : _mostPerStep;
        if (angle <= most)
        {
            _rotation = wanted;
            return;
        }

        Double3 axis = ArcHoverMath.SafeNormal(new Double3(turn.X, turn.Y, turn.Z));
        if (turn.W < HalfTurn && Double3.Cross(axis, ArcHoverMath.Rotate(_rotation, new Double3(1, 0, 0))).Z > 0)
        {
            // Its face goes down first.
            axis = -axis;
        }

        _rotation = ArcWheel.Turned(_rotation, axis, most);
    }

    private Quaternion Wanted(double heading, double lean)
    {
        (double sin, double cos) = Math.SinCos(heading);
        return ArcWheel.Turned(ArcHoverMath.FromRotator(new Rotator(0, heading * ToDegrees, _upsideDown ? 180 : 0)), new Double3(cos, sin, 0) * lean, 1);
    }
}
