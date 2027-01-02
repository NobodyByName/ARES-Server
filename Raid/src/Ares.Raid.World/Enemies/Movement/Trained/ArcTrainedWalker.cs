using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>Takes what an ARC that is still learning sees and feels.</summary>
/// <param name="points">What it sees, point after point.</param>
/// <param name="features">What it feels.</param>
internal delegate void ArcWalkLearning(ReadOnlySpan<float> points, ReadOnlySpan<float> features);

/// <summary>
/// An ARC that walks by itself: each step of the physics its body moves and it feels what happens, and every few steps its
/// network decides where its joints turn and how its body twists.
/// </summary>
internal sealed class ArcTrainedWalker
{
    /// <summary>How many of its actions twist the body: the two axes it is to twist toward.</summary>
    public const int TwistActions = 6;

    private const double Degrees = 180 / Math.PI;

    private readonly ArcTrainedGaits _gaits;
    private readonly ArcWalkSenses _senses;
    private readonly ArcWalkScratch _scratch;
    private readonly float[] _actions;
    private readonly float[] _second;
    private readonly Glide[] _joints;
    private ArcTrainedStep _step;
    private double _sinceDecision;

    // How much of each decision its network for rough ground makes, from 0 to 1.
    private double _rough;

    /// <summary>Makes an ARC that stands.</summary>
    /// <param name="gaits">The ways it learned to walk.</param>
    /// <param name="surroundings">What is around it.</param>
    /// <param name="scratch">Room for its networks to work in.</param>
    /// <param name="random">Where it looks.</param>
    public ArcTrainedWalker(ArcTrainedGaits gaits, ArcSurroundings surroundings, ArcWalkScratch scratch, Random random)
    {
        _gaits = gaits;
        _scratch = scratch;
        _step = gaits.Choose(ArcTrainedGait.Stand, maimed: false);
        _actions = new float[gaits.Walks.Max(walk => walk.Actions)];
        _second = gaits.RoughGround is null ? [] : new float[_actions.Length];
        _joints = new Glide[gaits.Frame.Limbs.Length * ArcLimb.Speeds];
        Body = new ArcJointedBody(gaits.Frame, surroundings) { Drives = DrivesOf(_step.Walk) };
        _senses = new ArcWalkSenses(Body, surroundings, gaits.Walks, random);
    }

    /// <summary>Its body.</summary>
    public ArcJointedBody Body { get; }

    /// <summary>How it is built.</summary>
    public ArcWalkerFrame Frame => _gaits.Frame;

    /// <summary>Whether it has no strength: nothing turns its joints or its body, and it falls.</summary>
    public bool Limp { get; set; }

    /// <summary>Gets what it sees and feels instead of its network, for an ARC that is still learning: who teaches it sets its <see cref="Actions"/> before the next step.</summary>
    public ArcWalkLearning? Learns { get; set; }

    /// <summary>Whether it went over to its walk for rough ground and is not all the way back yet. Never for an ARC without one.</summary>
    public bool OnRoughGround { get; private set; }

    /// <summary>The fastest it can be told to go as it walks now, in centimetres per second.</summary>
    public double Fastest => _step.Fastest;

    /// <summary>What it decided last.</summary>
    public Span<float> Actions => _actions;

    /// <summary>The way it would walk now.</summary>
    /// <param name="gait">How it is to move.</param>
    /// <returns>The way.</returns>
    public ArcTrainedWalk WalkOf(ArcTrainedGait gait) => Choose(gait).Walk;

    /// <summary>Changes the way it walks.</summary>
    /// <param name="gait">How it is to move.</param>
    public void Change(ArcTrainedGait gait)
    {
        ArcTrainedStep step = Choose(gait);
        if (step == _step)
        {
            return;
        }

        _step = step;
        _senses.Change();
    }

    /// <summary>Puts it somewhere, standing.</summary>
    /// <param name="place">Where its body goes.</param>
    /// <param name="turn">How it is turned.</param>
    public void Put(Double3 place, Quaternion turn)
    {
        Body.Reset(place, turn);
        Array.Clear(_actions);
        Array.Clear(_joints);
        (_sinceDecision, _rough, OnRoughGround) = (0, 0, false);
        _senses.Forget();
    }

    /// <summary>Moves it on by a step of the physics.</summary>
    /// <param name="goal">What it is told.</param>
    /// <param name="seconds">The step.</param>
    public void Tick(in ArcWalkGoal goal, double seconds)
    {
        ArcTrainedWalk walk = _step.Walk;
        Steer(walk.Drives, seconds);
        Body.Drives = Limp ? ArcJointDrives.Slack : DrivesOf(walk);
        _senses.Remember();
        Body.Tick(seconds);
        _senses.Feel(walk, goal, seconds);
        _sinceDecision += seconds;
        if (_sinceDecision + (seconds / 2) < 1 / walk.DecisionsPerSecond)
        {
            return;
        }

        _sinceDecision = 0;
        (Memory<float> points, Memory<float> features) = _scratch.Input(_step.Network);
        Span<float> actions = _actions.AsSpan(0, walk.Actions);
        _senses.Write(walk, goal, actions, seconds, features.Span, points.Span);
        if (Learns is { } learns)
        {
            learns(points.Span, features.Span);
            return;
        }

        if (_gaits.RoughGround is { } ground)
        {
            Feel(ground, ArcUnevenness.Of(points.Span, walk.BodyLength * walk.Sight.Lengths, ground.Reach), 1 / walk.DecisionsPerSecond);
        }

        // Only while it goes over from one to the other both networks decide, and then each has its share.
        double share = _step.Rough is null ? 0 : _rough;
        if (share < 1)
        {
            _step.Network.Decide(points.Span, features.Span, actions, _scratch);
        }

        if (share <= 0)
        {
            return;
        }

        Span<float> there = share < 1 ? _second.AsSpan(0, walk.Actions) : actions;
        _step.Rough!.Decide(points.Span, features.Span, there, _scratch);
        for (int action = 0; share < 1 && action < actions.Length; action++)
        {
            actions[action] += (float)share * (there[action] - actions[action]);
        }
    }

    // It is quick to go over to its walk for rough ground and slow to come back, so that it doesn't change with every stone.
    private void Feel(ArcRoughGround ground, double uneven, double seconds)
    {
        double wanted = Math.Clamp((uneven - ground.From) / (ground.To - ground.From), 0, 1);
        _rough = wanted > _rough ? Math.Min(wanted, _rough + (seconds / ground.OverSeconds)) : Math.Max(wanted, _rough - (seconds / ground.BackSeconds));
        OnRoughGround = _rough >= 1 || (OnRoughGround && _rough > 0);
    }

    private ArcTrainedStep Choose(ArcTrainedGait gait)
    {
        ArcTrainedStep step = _gaits.Choose(gait, maimed: Body.Limbs.Any(static limb => !limb.HasLower));
        return OnRoughGround && step.OnRough is { } there ? there : step;
    }

    private static ArcJointDrives DrivesOf(ArcTrainedWalk walk) => new(walk.Drives.Stiffness, walk.Drives.Damping, walk.Drives.MostForce);

    // The actions are the friction of each leg for a walk that decides that, the knee of each leg, then three angles of each hip,
    // then the two axes the body is to twist toward.
    private void Steer(ArcWalkDrives drives, double seconds)
    {
        int limbs = Body.Limbs.Length;
        int grips = drives.Grip is null ? 0 : limbs;
        for (int index = 0; index < limbs; index++)
        {
            ArcLimb limb = Body.Limbs[index];
            ArcLimbFrame frame = limb.Frame;
            double side = drives.Mirrored && frame.Mirrored ? -1 : 1;
            int hip = limbs + ((ArcLimb.Speeds - 1) * index);
            limb.Grip = drives.Grip is { } grip ? grip.Least + ((grip.Most - grip.Least) * (_actions[index] + 1) / 2) : null;
            limb.KneeTarget = -Turned(index, frame.Fold);
            double swing2 = Turned(hip, frame.Swing2);
            double swing1 = Turned(hip + 1, drives.Swing1 / Degrees ?? frame.Swing1) * side;
            double twist = Turned(hip + 2, frame.Twist) * side;
            limb.HipTarget = ArcHoverMath.FromRotator(new Rotator(swing2 * Degrees, swing1 * Degrees, twist * Degrees));
        }

        Body.Twist = Limp || drives.Twist == 0 ? default : Twisted(_actions.AsSpan(grips + (limbs * ArcLimb.Speeds), TwistActions)) * drives.Twist;
        return;

        double Turned(int joint, double most) => _joints[joint].Toward(_actions[grips + joint] * drives.Range * most, seconds, drives.Seconds);
    }

    private static Double3 Twisted(ReadOnlySpan<float> actions)
    {
        Double3 ahead = new Double3(actions[0], actions[1], actions[2]).Normalized();
        Double3 up = Double3.Cross(ahead, new Double3(actions[3], actions[4], actions[5])).Normalized();
        return ahead == default || up == default ? default : ArcTurns.Of(ArcHoverMath.FromZx(up, ahead));
    }

    /// <summary>A joint's angle on its way to where it is wanted: it speeds up and slows down as gently as it can.</summary>
    private struct Glide
    {
        private double _angle;
        private double _speed;
        private double _gain;

        /// <summary>Moves on toward an angle, to be there at rest a full time from now.</summary>
        /// <param name="target">The angle.</param>
        /// <param name="seconds">The step.</param>
        /// <param name="whole">The full time.</param>
        /// <returns>The angle now.</returns>
        public double Toward(double target, double seconds, double whole)
        {
            double step = seconds / whole;
            double square = step * step;
            double left = target - _angle;
            double speed = _speed * whole;
            double gain = _gain * whole * whole;
            double cubic = (10 * left) - (6 * speed) - (1.5 * gain);
            double fourth = (-15 * left) + (8 * speed) + (1.5 * gain);
            double fifth = (6 * left) - (3 * speed) - (0.5 * gain);
            _angle += (speed * step) + (0.5 * gain * square) + (cubic * square * step) + (fourth * square * square) + (fifth * square * square * step);
            _speed = (speed + (gain * step) + (3 * cubic * square) + (4 * fourth * square * step) + (5 * fifth * square * square)) / whole;
            _gain = (gain + (6 * cubic * step) + (12 * fourth * square) + (20 * fifth * square * step)) / (whole * whole);
            return _angle;
        }
    }
}
