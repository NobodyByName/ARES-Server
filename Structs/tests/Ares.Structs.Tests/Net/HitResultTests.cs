using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Net;

public sealed class HitResultTests
{
    [Fact]
    public void A_full_hit_round_trips_with_quantized_vectors()
    {
        HitResult hit = FullHit();
        BitWriter writer = new();
        hit.Write(writer);
        BitReader reader = new(writer.ToArray(), writer.Length);
        HitResult read = HitResult.Read(reader);

        Assert.Equal(0, reader.Remaining);
        Assert.Equal((true, true, 0.25f, 3.5f, 4, 17, (byte)2), (read.BlockingHit, read.StartPenetrating, read.Time, read.PenetrationDepth, read.Item, read.FaceIndex, read.ElementIndex));
        Assert.Equal(new Vector3D(445240, 564216, -36980), read.Location);
        Assert.Equal(new Vector3D(445241, 564215, -36980), read.ImpactPoint);
        Assert.Equal(new Vector3D(-1000000, 2, 0), read.TraceStart);
        Assert.Equal(new Vector3D(445155, 564213, -36935), read.TraceEnd);
        AssertClose(new Vector3D(0.6, 0.8, 0), read.Normal);
        AssertClose(new Vector3D(0, 0, -1), read.ImpactNormal);
        Assert.Equal(hit.PhysMaterial, read.PhysMaterial);
        Assert.Equal(hit.HitObject, read.HitObject);
        Assert.Equal(hit.Component, read.Component);
        Assert.Equal(new NetworkName("Head_01", 0), read.BoneName);
        Assert.Equal(Math.Sqrt((1445241.0 * 1445241.0) + (564213.0 * 564213.0) + (36980.0 * 36980.0)), read.Distance, 6);
    }

    [Fact]
    public void Values_at_their_defaults_or_equal_to_the_location_and_normal_are_not_sent()
    {
        HitResult plain = new()
        {
            BlockingHit = true,
            Location = new Vector3D(10, 20, 30),
            ImpactPoint = new Vector3D(10, 20, 30),
            Normal = new Vector3D(0, 0, 1),
            ImpactNormal = new Vector3D(0, 0, 1),
            TraceStart = new Vector3D(0, 0, 0),
            TraceEnd = new Vector3D(100, 0, 0),
        };
        HitResult distinct = plain with { ImpactPoint = new Vector3D(11, 20, 30), ImpactNormal = new Vector3D(0, 1, 0), Item = 5, FaceIndex = 6, PenetrationDepth = 1 };

        long plainBits = Bits(plain);
        long distinctBits = Bits(distinct);

        // An impact point of 6-bit components, a normal and three 32-bit numbers.
        Assert.Equal(7 + (3 * 6) + QuantizedNormal.Bits + (3 * 32), distinctBits - plainBits);
        HitResult read = HitResult.Read(Reader(plain));
        Assert.Equal((plain.Location, plain.Normal, -1, -1, 0f), (read.ImpactPoint, read.ImpactNormal, read.Item, read.FaceIndex, read.PenetrationDepth));
    }

    [Fact]
    public void A_flagged_absent_element_index_reads_as_none()
    {
        BitWriter writer = new();
        new HitResult { TraceEnd = new Vector3D(1, 0, 0) }.Write(writer);
        byte[] data = writer.ToArray();
        data[0] |= 0x80;

        BitReader reader = new(data, writer.Length - 8);
        Assert.Equal(HitResult.NoElementIndex, HitResult.Read(reader).ElementIndex);
        Assert.Equal(0, reader.Remaining);
    }

    [Fact]
    public void Non_finite_numbers_are_rejected()
    {
        Assert.Throws<InvalidPacketException>(() => new HitResult { Time = float.NaN }.Write(new BitWriter()));
        BitWriter writer = new();
        writer.WriteBits(0, 8);
        writer.WriteBits(BitConverter.SingleToUInt32Bits(float.PositiveInfinity), 32);
        Assert.Throws<InvalidPacketException>(() => HitResult.Read(new BitReader(writer.ToArray(), writer.Length)));
    }

    [Fact]
    public void Object_references_by_id_and_by_path_round_trip()
    {
        NetObjectReference[] references =
        [
            NetObjectReference.None,
            new(0x10000000),
            new(NetObjectReference.PathGuid, new NetObjectReference(0x2e72), "SkeletalMeshStyleComponent_GEN_VARIABLE", 0x1234ABCDU),
            new(NetObjectReference.PathGuid, new NetObjectReference(NetObjectReference.PathGuid, new NetObjectReference(7), "Outer"), "Inner", NoLoad: true),
            new(NetObjectReference.PathGuid, NoLoad: true),
        ];
        foreach (NetObjectReference reference in references)
        {
            BitWriter writer = new();
            reference.Write(writer);
            BitReader reader = new(writer.ToArray(), writer.Length);
            Assert.Equal(reference, NetObjectReference.Read(reader));
            Assert.Equal(0, reader.Remaining);
        }

        Assert.Equal(0x2e72UL, references[2].NearestGuid);
        Assert.Equal(7UL, references[3].NearestGuid);
    }

    [Fact]
    public void Malformed_object_references_are_rejected()
    {
        Assert.Throws<InvalidPacketException>(() => new NetObjectReference(5, Path: "Name").Write(new BitWriter()));
        Assert.Throws<InvalidPacketException>(() => new NetObjectReference(NetObjectReference.PathGuid, Path: "Name").Write(new BitWriter()));

        NetObjectReference deep = new(3);
        for (int depth = 0; depth <= NetObjectReference.MaxDepth + 1; depth++)
        {
            deep = new NetObjectReference(NetObjectReference.PathGuid, deep, "Level");
        }

        Assert.Throws<InvalidPacketException>(() => deep.Write(new BitWriter()));
    }

    [Fact]
    public void Quantized_normals_use_sixteen_bits_per_component_and_clamp()
    {
        BitWriter writer = new();
        QuantizedNormal.Write(writer, new Vector3D(1, -1, 2));
        Assert.Equal(QuantizedNormal.Bits, writer.Length);
        BitReader reader = new(writer.ToArray(), writer.Length);
        Assert.Equal((65535UL, 1UL, 65535UL), (reader.ReadBits(16), reader.ReadBits(16), reader.ReadBits(16)));
        Assert.Equal(new Vector3D(1, -1, 1), QuantizedNormal.Read(new BitReader(writer.ToArray(), writer.Length)));
    }

    internal static HitResult FullHit() => new()
    {
        BlockingHit = true,
        StartPenetrating = true,
        Time = 0.25f,
        Location = new Vector3D(445240.2, 564215.6, -36980.4),
        ImpactPoint = new Vector3D(445241, 564215, -36980),
        Normal = new Vector3D(0.6, 0.8, 0),
        ImpactNormal = new Vector3D(0, 0, -1),
        TraceStart = new Vector3D(-1000000, 2, 0),
        TraceEnd = new Vector3D(445155, 564213, -36935),
        PenetrationDepth = 3.5f,
        Item = 4,
        PhysMaterial = new NetObjectReference(5427),
        HitObject = new ActorInstanceHandle(new NetObjectReference(0x10000010), 3, new NetObjectReference(0x10000010)),
        Component = new NetObjectReference(NetObjectReference.PathGuid, new NetObjectReference(0x10000010), "SkeletalMeshStyleComponent_GEN_VARIABLE", 0x8318505BU),
        BoneName = new NetworkName("Head_01", 0),
        FaceIndex = 17,
        ElementIndex = 2,
    };

    private static long Bits(HitResult hit)
    {
        BitWriter writer = new();
        hit.Write(writer);
        return writer.Length;
    }

    private static BitReader Reader(HitResult hit)
    {
        BitWriter writer = new();
        hit.Write(writer);
        return new BitReader(writer.ToArray(), writer.Length);
    }

    private static void AssertClose(Vector3D expected, Vector3D actual)
    {
        Assert.Equal(expected.X, actual.X, 4);
        Assert.Equal(expected.Y, actual.Y, 4);
        Assert.Equal(expected.Z, actual.Z, 4);
    }
}
