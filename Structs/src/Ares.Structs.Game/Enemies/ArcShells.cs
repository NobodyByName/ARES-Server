using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// The shells of ARCs with a mortar: unlike a missile (<see cref="ArcMissiles"/>), each is a world item. It opens with the
/// velocity it was fired with in its projectile component, from which the client flies it, and its replicated movement
/// follows. The call that it hit something (<see cref="Hit"/>) makes the client show its explosion.
/// </summary>
public static class ArcShells
{
    /// <summary>Class whose replication layout a shell uses.</summary>
    public const string ActorClass = ClassPaths.WorldItem;

    /// <summary>Name of the component that lets the client fly the shell by itself.</summary>
    public const string ProjectileComponent = "ProjectileWorldItemComponent";

    /// <summary>Export checksum of the projectile component.</summary>
    public const uint ProjectileExportChecksum = 1947739964;

    /// <summary>The call that tells clients what a shell hit.</summary>
    public const string Hit = FunctionNames.MulticastDestroyFromImpactWithHitResult;

    /// <summary>The collision a flying shell has: it is found by queries and does not push anything.</summary>
    public const ulong CollisionEnabled = 1;

    /// <summary>Seconds between two movements of a shell.</summary>
    public const double MovementInterval = 0.1;

    private const uint VelocityHandle = 3;
    private const uint EndHandle = 0;

    /// <summary>What a shell's projectile component tells the client when the shell opens.</summary>
    /// <param name="velocity">Its velocity when it was fired, in centimetres per second (<c>InitialVelocityRep</c>).</param>
    /// <returns>The content block.</returns>
    /// <exception cref="InvalidPacketException">The velocity is not finite.</exception>
    public static ActorContentBlock Launch(Vector3D velocity)
    {
        BitWriter writer = new();
        writer.WriteBit(false);
        writer.WritePacked(VelocityHandle);
        foreach (double axis in (ReadOnlySpan<double>)[velocity.X, velocity.Y, velocity.Z])
        {
            if (!double.IsFinite(axis))
            {
                throw new InvalidPacketException("Shell velocity must be finite");
            }

            writer.WriteBits(BitConverter.DoubleToUInt64Bits(axis), 64);
        }

        writer.WritePacked(EndHandle);
        return new ActorContentBlock(writer.ToArray(), writer.Length, true);
    }
}
