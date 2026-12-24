using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies;

/// <summary>
/// ARCs an operator has carried up and back, as platforms to stand on. One on a lift does not move by itself and nothing pushes
/// it; it goes on from its place when it is back, or when it dies.
/// </summary>
public sealed partial class WorldArcs
{
    // How far above the top of its body one drops onto an ARC from, in centimetres.
    private const double DropHeight = 200;

    /// <summary>Has an ARC carried up, ahead and back.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="order">How far and how fast.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <returns>The flight, or null for a despawned ARC, a wreck or one on a lift already.</returns>
    public ArcLiftFlight? Lift(WorldArc arc, ArcLiftOrder order, double now)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ArgumentNullException.ThrowIfNull(order);
        ArcMotion motion = _motions[arc.Index];
        if (_arcs[arc.Index].Destroyed || IsWreck(arc) || motion.Lift is not null)
        {
            return null;
        }

        ForgetStates();
        ArcPose pose = Pose(arc);
        motion.Lift = new ArcLift(order, pose.Yaw, now);
        return new ArcLiftFlight(motion.Lift.Seconds, pose.Location with { Z = pose.Location.Z + (motion.Movement?.BodyRadius ?? 0) + DropHeight });
    }

    // The lift that carries an ARC; a wreck falls from where the ARC stood.
    private ArcLift? LiftOf(WorldArc arc) => _motions[arc.Index].Lift is { } lift && !IsWreck(arc) ? lift : null;

    // Moves an ARC's lift on. Whether it still carries the ARC, which does not move by itself meanwhile.
    private bool AdvanceLift(WorldArc arc, ArcMotion motion, double now)
    {
        if (motion.Lift is not { } lift)
        {
            return false;
        }

        if (!IsWreck(arc) && lift.Advance(now))
        {
            return true;
        }

        motion.Lift = null;
        motion.Ground?.Wake(now);
        if (motion is { Flight: { } flight, Hit: null })
        {
            flight.Resume(flight.Pose, now);
        }

        return false;
    }

    // Where the parts of an ARC are shown.
    private ArcPartPoses Lifted(WorldArc arc, ArcPartPoses poses) => LiftOf(arc) is { } lift
        ? new ArcPartPoses([.. poses.Parts.Select(part => part with { Location = lift.Carried(part.Location) })])
        : poses;
}
