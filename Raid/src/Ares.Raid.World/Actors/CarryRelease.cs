using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>A raider with an object in their hands: where they stand, look and move to, which decides where the object is and how it leaves their hands.</summary>
/// <param name="Body">Where they stand.</param>
/// <param name="Pitch">How far up they aim, in degrees.</param>
/// <param name="Velocity">Their velocity, in cm/s.</param>
/// <param name="Crouched">Whether they crouch.</param>
public readonly record struct CarryRelease(PickupRelease Body, double Pitch, Vector3D Velocity, bool Crouched)
{
    /// <summary>Where they hold the object.</summary>
    public Vector3D Hands
    {
        get
        {
            Carryables.HoldOffset offset = Crouched ? Carryables.Crouching : Carryables.Standing;
            (double sine, double cosine) = Math.SinCos(Body.Yaw * Math.PI / 180);
            Vector3D feet = Body.Feet;
            return new Vector3D(
                feet.X + (offset.Forward * cosine) - (offset.Right * sine),
                feet.Y + (offset.Forward * sine) + (offset.Right * cosine),
                feet.Z + offset.Up);
        }
    }

    /// <summary>The velocity the object leaves with: a light throw along the aim, on top of the raider's own velocity.</summary>
    public Vector3D Throw
    {
        get
        {
            double speed = Carryables.ThrowSpeed * (Crouched ? Carryables.CrouchedThrowShare : 1);
            (double rise, double level) = Math.SinCos(Math.Clamp(Pitch, -Carryables.LowestThrow, Carryables.HighestThrow) * Math.PI / 180);
            (double sine, double cosine) = Math.SinCos(Body.Yaw * Math.PI / 180);
            return new Vector3D(Velocity.X + (speed * level * cosine), Velocity.Y + (speed * level * sine), Velocity.Z + (speed * rise));
        }
    }
}
