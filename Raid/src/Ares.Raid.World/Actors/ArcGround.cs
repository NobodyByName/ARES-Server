using Ares.Common.Game.Enemies;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.World.Actors;

/// <summary>What the raid's ARCs that do not fly move on.</summary>
/// <param name="Profiles">How each one moves.</param>
/// <param name="Paths">Finds ways over the map's ground, or null for a map without them.</param>
public sealed record ArcGroundData(IReadOnlyDictionary<ArcClass, IArcMovement> Profiles, IGroundPaths? Paths);

/// <summary>
/// How one ARC that does not fly is moved: it stands in for the idle flight, the hit reaction and the engaged flight of a
/// flying one. A way of moving says where the ARC is, what it does about what it perceives, and what its blackboard shows
/// of that; its weapons, its health and its wreck are the same as any other ARC's.
/// </summary>
internal abstract class ArcGround
{
    /// <summary>Where it is and how it moves.</summary>
    public abstract ArcPose Pose { get; }

    /// <summary>What other ARCs push, or null for one that nothing moves.</summary>
    public abstract IArcPushable? Body { get; }

    /// <summary>Whether it lies still, for a wreck.</summary>
    public abstract bool AtRest { get; }

    /// <summary>Whether it fell out of the map.</summary>
    public virtual bool Lost => false;

    /// <summary>Where it faces, when its body's rotation does not tell (<see cref="ArcClass.FacingPartId"/>); null when it does.</summary>
    public virtual Rotator? Facing => null;

    /// <summary>Whether it is a wreck.</summary>
    protected bool Dead { get; private set; }

    /// <summary>Moves it on to a time on the raid clock.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="perception">What it perceives.</param>
    /// <param name="holdsStill">Whether it is to stop where it is, because of what it does.</param>
    public abstract void Advance(double now, ArcPerception perception, bool holdsStill);

    /// <summary>Pushes it by a bullet.</summary>
    /// <param name="direction">The way the bullet flew (any length).</param>
    /// <param name="magnitude">The bullet's force class.</param>
    /// <returns>Whether that moved it.</returns>
    public abstract bool Hit(Vector3D direction, ForceMagnitude magnitude);

    /// <summary>Makes it a wreck: it no longer moves by itself.</summary>
    public void Die() => Dead = true;

    /// <summary>How its body is turned, for a rotation field.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The rotation.</returns>
    public virtual PendulumQuaternion Rotation(PendulumQuaternionField field)
    {
        ArcPose pose = Pose;
        return PendulumRotations.FromRotation(pose.Yaw, pose.Pitch, pose.Roll, field);
    }

    /// <summary>The values of its blackboard's transform variable.</summary>
    /// <param name="index">Its number in the raid.</param>
    /// <returns>The values, or null for an ARC without that variable.</returns>
    public virtual IReadOnlyList<PendulumValue>? Transform(int index) => null;
}
