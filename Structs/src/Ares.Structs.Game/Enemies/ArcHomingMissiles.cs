using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// The missiles of an ARC that find their target by themselves. Like a mortar's shell (<see cref="ArcShells"/>) each is a world
/// item and explodes with the same call, but the client does not fly it: it goes from one place it is told to the next. It takes
/// a new place only with a new time stamp in the missile's movement component, so each movement needs that too.
/// </summary>
public static class ArcHomingMissiles
{
    /// <summary>Class whose replication layout a missile uses.</summary>
    public const string ActorClass = ClassPaths.WorldItem;

    /// <summary>Name of the component that moves it.</summary>
    public const string MovementComponent = "MissileMovementComponent";

    /// <summary>Export checksum of that component. Its own is not known; 0 makes the client skip the check.</summary>
    public const uint MovementExportChecksum = 0;

    private const uint MaxSpeedHandle = 3;
    private const uint TimeStampHandle = 4;
    private const uint EndHandle = 0;

    /// <summary>What a missile's movement component tells the client with each of its movements.</summary>
    /// <param name="maxSpeed">The fastest it flies now, in centimetres per second (<c>MaxSpeedVal</c>).</param>
    /// <param name="time">When it was at its place, in seconds (<c>LocationKnownTimeStamp_Authority</c>). It must grow.</param>
    /// <returns>The content block.</returns>
    /// <exception cref="InvalidPacketException">A value is not finite.</exception>
    public static ActorContentBlock Movement(double maxSpeed, double time)
    {
        if (!double.IsFinite(maxSpeed) || !double.IsFinite(time))
        {
            throw new InvalidPacketException("Missile speed and time must be finite");
        }

        BitWriter writer = new();
        writer.WriteBit(false);
        writer.WritePacked(MaxSpeedHandle);
        writer.WriteBits(BitConverter.DoubleToUInt64Bits(maxSpeed), 64);
        writer.WritePacked(TimeStampHandle);
        writer.WriteBits(BitConverter.DoubleToUInt64Bits(time), 64);
        writer.WritePacked(EndHandle);
        return new ActorContentBlock(writer.ToArray(), writer.Length, true);
    }
}
