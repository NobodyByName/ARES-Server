using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;

namespace Ares.Raid.World.Actors;

/// <summary>Where a character lets go of an item: the item starts to fall a little ahead of it.</summary>
/// <param name="Feet">The character's feet.</param>
/// <param name="HalfHeight">Half the height of its capsule, in centimetres; the item leaves at the capsule's centre.</param>
/// <param name="Yaw">Its facing, in degrees.</param>
public readonly record struct PickupRelease(Vector3D Feet, double HalfHeight, double Yaw)
{
    /// <summary>
    /// Whether the character may stand on something the map collision does not have (a hatch or an elevator is near). When
    /// the collision then has no ground at its feet, the item lands at the height of the feet instead of falling through.
    /// </summary>
    public bool OnRaidActor { get; init; }

    /// <summary>
    /// Whether something the map collision does not have (a hatch) stands where the item would start: it then falls at the
    /// character's own place, as it does in front of a wall.
    /// </summary>
    public bool Blocked { get; init; }

    /// <summary>The centre of the character's capsule.</summary>
    public Vector3D Center => Feet with { Z = Feet.Z + HalfHeight };

    /// <summary>Where the item starts when nothing is in the way: <see cref="Pickups.DropDistance"/> ahead of the centre.</summary>
    public Vector3D Ahead
    {
        get
        {
            (double sine, double cosine) = Math.SinCos(Yaw * Math.PI / 180);
            return new Vector3D(Feet.X + (Pickups.DropDistance * cosine), Feet.Y + (Pickups.DropDistance * sine), Feet.Z + HalfHeight);
        }
    }
}
