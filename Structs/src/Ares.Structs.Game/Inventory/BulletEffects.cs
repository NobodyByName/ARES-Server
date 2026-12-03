using System.Numerics;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// A client call on a player's bullet proxy component (<see cref="BulletProxyCall.ComponentName"/>) that shows a bullet
/// fired by someone else: the client flies the tracer, plays its fly-by and stops it on its own collision. It is visual
/// only and never deals damage.
/// </summary>
/// <param name="ProjectileClass">The projectile class.</param>
/// <param name="StartLocation">Where the bullet starts (the muzzle), in centimetres.</param>
/// <param name="Velocity">Its velocity, in centimetres per second.</param>
/// <param name="Range">How far it flies, in centimetres.</param>
/// <param name="GravityMod">Its gravity scale.</param>
/// <param name="TraceChannel">The collision channel it is traced on.</param>
/// <param name="FiredBy">The shooting pawn.</param>
public sealed record BulletSpawnEffect(
    NetObjectReference ProjectileClass,
    Vector3 StartLocation,
    Vector3 Velocity,
    float Range,
    float GravityMod,
    CollisionChannel TraceChannel,
    NetObjectReference FiredBy)
{
    /// <summary>The function (<c>Client_SpawnBulletEffect</c>).</summary>
    public const string Function = FunctionNames.ClientSpawnBulletEffect;

    /// <summary>Bits of the trace channel: the engine's collision channel enum, up to its count entry 33.</summary>
    public const int TraceChannelBits = 6;

    /// <summary>
    /// Writes the parameters: the class, the spawn data struct (always sent; its members are eight floats without
    /// presence bits), the channel and the shooter, each but the struct left out when zero.
    /// </summary>
    /// <param name="writer">Destination.</param>
    public void WriteParameters(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(ProjectileClass);
        ArgumentNullException.ThrowIfNull(FiredBy);
        if ((byte)TraceChannel >= 1 << TraceChannelBits)
        {
            throw new InvalidPacketException("Trace channel outside its field");
        }

        BulletEffect.WriteObject(writer, ProjectileClass);
        writer.WriteBit(true);
        foreach (float value in (ReadOnlySpan<float>)[StartLocation.X, StartLocation.Y, StartLocation.Z, Velocity.X, Velocity.Y, Velocity.Z, Range, GravityMod])
        {
            writer.WriteBits(BitConverter.SingleToUInt32Bits(float.IsFinite(value) ? value : throw new InvalidPacketException("Bullet effect numbers must be finite")), 32);
        }

        writer.WriteBit(TraceChannel != 0);
        if (TraceChannel != 0)
        {
            writer.WriteBits((byte)TraceChannel, TraceChannelBits);
        }

        BulletEffect.WriteObject(writer, FiredBy);
    }

    /// <summary>The call as a content block for the player's bullet proxy component.</summary>
    /// <returns>The block.</returns>
    public ActorContentBlock ToBlock()
    {
        BitWriter writer = new();
        WriteParameters(writer);
        return BulletEffect.Block(Function, writer);
    }

    /// <summary>Reads the parameters of a call.</summary>
    /// <param name="payload">The call.</param>
    /// <returns>The call.</returns>
    public static BulletSpawnEffect Read(ActorFieldPayload payload)
    {
        BitReader reader = BulletEffect.Reader(payload, Function);
        NetObjectReference projectileClass = BulletEffect.ReadObject(reader);
        float[] spawn = new float[8];
        if (reader.ReadBit())
        {
            for (int index = 0; index < spawn.Length; index++)
            {
                spawn[index] = BitConverter.UInt32BitsToSingle((uint)reader.ReadBits(32));
            }
        }

        CollisionChannel channel = reader.ReadBit() ? (CollisionChannel)reader.ReadBits(TraceChannelBits) : 0;
        NetObjectReference firedBy = BulletEffect.ReadObject(reader);
        return reader.Remaining == 0 && spawn.All(float.IsFinite)
            ? new BulletSpawnEffect(projectileClass, new Vector3(spawn[0], spawn[1], spawn[2]), new Vector3(spawn[3], spawn[4], spawn[5]), spawn[6], spawn[7], channel, firedBy)
            : throw new InvalidPacketException("Malformed bullet effect");
    }
}

/// <summary>
/// A client call on a player's bullet proxy component (<see cref="BulletProxyCall.ComponentName"/>) that shows a bullet
/// impact: its decal, particles and sound. The data struct is always sent.
/// </summary>
/// <param name="Data">The impact.</param>
public sealed record BulletHitEffect(BulletHitData Data)
{
    /// <summary>The function (<c>Client_SpawnHitEffect</c>).</summary>
    public const string Function = FunctionNames.ClientSpawnHitEffect;

    /// <summary>Writes the parameters.</summary>
    /// <param name="writer">Destination.</param>
    public void WriteParameters(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(Data);
        writer.WriteBit(true);
        Data.Write(writer);
    }

    /// <summary>The call as a content block for the player's bullet proxy component.</summary>
    /// <returns>The block.</returns>
    public ActorContentBlock ToBlock()
    {
        BitWriter writer = new();
        WriteParameters(writer);
        return BulletEffect.Block(Function, writer);
    }

    /// <summary>Reads the parameters of a call.</summary>
    /// <param name="payload">The call.</param>
    /// <returns>The call.</returns>
    public static BulletHitEffect Read(ActorFieldPayload payload)
    {
        BitReader reader = BulletEffect.Reader(payload, Function);
        BulletHitData data = reader.ReadBit() ? BulletHitData.Read(reader) : BulletHitData.None;
        return reader.Remaining == 0 ? new BulletHitEffect(data) : throw new InvalidPacketException("Trailing bullet effect bits");
    }
}

/// <summary>
/// A client call on the damaged player's bullet proxy component (<see cref="BulletProxyCall.ComponentName"/>) that shows a
/// bullet hitting the player (<c>Client_SpawnExpensiveHitEffect</c>): the hit (always sent), whether it is the bullet's main
/// hit, the projectile class (left out when none) and whether the shield kept health from being damaged.
/// </summary>
/// <param name="Hit">The hit.</param>
/// <param name="MainHit">Whether this is the bullet's main hit.</param>
/// <param name="ProjectileClass">The projectile class.</param>
/// <param name="NoHealthDamageWhileArmored">Whether the hit dealt no health damage because of the shield.</param>
public sealed record BulletExpensiveHitEffect(HitResult Hit, bool MainHit, NetObjectReference ProjectileClass, bool NoHealthDamageWhileArmored)
{
    /// <summary>The function (<c>Client_SpawnExpensiveHitEffect</c>).</summary>
    public const string Function = FunctionNames.ClientSpawnExpensiveHitEffect;

    /// <summary>Writes the parameters.</summary>
    /// <param name="writer">Destination.</param>
    public void WriteParameters(BitWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(Hit);
        ArgumentNullException.ThrowIfNull(ProjectileClass);
        writer.WriteBit(true);
        Hit.Write(writer);
        writer.WriteBit(MainHit);
        BulletEffect.WriteObject(writer, ProjectileClass);
        writer.WriteBit(NoHealthDamageWhileArmored);
    }

    /// <summary>The call as a content block for the player's bullet proxy component.</summary>
    /// <returns>The block.</returns>
    public ActorContentBlock ToBlock()
    {
        BitWriter writer = new();
        WriteParameters(writer);
        return BulletEffect.Block(Function, writer);
    }

    /// <summary>Reads the parameters of a call.</summary>
    /// <param name="payload">The call.</param>
    /// <returns>The call.</returns>
    public static BulletExpensiveHitEffect Read(ActorFieldPayload payload)
    {
        BitReader reader = BulletEffect.Reader(payload, Function);
        HitResult hit = reader.ReadBit() ? HitResult.Read(reader) : new HitResult();
        bool mainHit = reader.ReadBit();
        NetObjectReference projectileClass = BulletEffect.ReadObject(reader);
        bool noHealthDamage = reader.ReadBit();
        return reader.Remaining == 0
            ? new BulletExpensiveHitEffect(hit, mainHit, projectileClass, noHealthDamage)
            : throw new InvalidPacketException("Trailing bullet effect bits");
    }
}

/// <summary>Field addressing shared by the bullet effect calls.</summary>
internal static class BulletEffect
{
    private static readonly NetFieldTable s_fields = new(GameReplication.Catalog, BulletProxyCall.ComponentClass);

    public static ActorContentBlock Block(string function, BitWriter parameters)
    {
        NetField field = s_fields.Field(function).RequireDirection(RpcDirection.Client);
        BitWriter writer = new();
        new ActorFieldPayload(field.Index, parameters.ToArray(), parameters.Length).Write(writer, s_fields.Count);
        return new ActorContentBlock(writer.ToArray(), writer.Length, false);
    }

    public static BitReader Reader(ActorFieldPayload payload, string function)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return s_fields.FieldAt(payload.Index).Name == function
            ? new BitReader(payload.Payload, payload.PayloadBits)
            : throw new InvalidPacketException("Not the expected bullet effect call");
    }

    public static void WriteObject(BitWriter writer, NetObjectReference value)
    {
        writer.WriteBit(value.Guid != 0);
        if (value.Guid != 0)
        {
            value.Write(writer);
        }
    }

    public static NetObjectReference ReadObject(BitReader reader) => reader.ReadBit() ? NetObjectReference.Read(reader) : NetObjectReference.None;
}
