using System.Text;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Animations;

/// <summary>
/// Reads the root path of an animation sequence export compressed with ACL (<see cref="AclFormat"/>). Each segment holds the
/// precision of every track, the ranges of its values and the packed samples, all rotations before the translations. Anything
/// but a root that keeps its rotation and moves in several segments, of bones that all keep their size, is
/// refused, and so is a block whose sizes do not add up.
/// </summary>
internal static class AclRootReader
{
    private const int Axes = 3;
    private const int MaxTracks = 1024;
    private const int MaxSamples = 10000;

    private static readonly byte[] s_codecPrefix = Encoding.ASCII.GetBytes(AclFormat.CodecPrefix);
    private static readonly byte[] s_tag = ExportBytes.Bytes(unchecked((int)AclFormat.Tag));

    /// <summary>Whether the export's bones are compressed with ACL.</summary>
    public static bool Reads(ReadOnlySpan<byte> export) => ExportBytes.Find(export, s_codecPrefix) >= 0;

    /// <summary>The root's horizontal position at each frame at <paramref name="sampleRate"/>.</summary>
    /// <exception cref="InvalidDataException">The block is not found once, is laid out differently or has a root this reader does not support.</exception>
    public static IReadOnlyList<RootPoint> ReadHorizontalPath(ReadOnlySpan<byte> export, int sampleRate)
    {
        ReadOnlySpan<byte> block = Block(export, sampleRate, out int samples);
        ReadOnlySpan<byte> data = block[AclFormat.Header..];
        int tracks = Count(block, AclFormat.TracksAt, 1, MaxTracks);
        int segments = Count(data, AclFormat.SegmentsAt, 2, samples);
        int rotations = Count(data, AclFormat.RotationsAt, 0, tracks);
        int translations = Count(data, AclFormat.TranslationsAt, 1, tracks);
        _ = Count(data, AclFormat.ScalesAt, 0, 0);
        int filled = (rotations + AclFormat.RotationGroup - 1) / AclFormat.RotationGroup * AclFormat.RotationGroup;
        int precisions = Count(data, AclFormat.PrecisionsAt, filled + translations, filled + translations);
        int kinds = ExportBytes.Int32(data, AclFormat.KindsAt);
        int words = (tracks + AclFormat.KindsPerWord - 1) / AclFormat.KindsPerWord;
        if (RootKind(data, kinds) != AclFormat.KindDefault || RootKind(data, kinds + (words * sizeof(uint))) != AclFormat.KindAnimated)
        {
            throw new InvalidDataException("The root of an ACL animation turns, or does not move");
        }

        // The root is the first track, so its translation is the first of those that change.
        int range = ExportBytes.Int32(data, AclFormat.RangesAt) + (AclFormat.RangeSize * rotations);
        List<RootPoint> points = [];
        for (int segment = 0; segment < segments; segment++)
        {
            int header = ExportBytes.Int32(data, AclFormat.SegmentHeadersAt) + (AclFormat.SegmentSize * segment);
            int start = ExportBytes.Int32(data, AclFormat.SegmentStartsAt + (sizeof(int) * segment));
            int end = segment + 1 < segments ? ExportBytes.Int32(data, AclFormat.SegmentStartsAt + (sizeof(int) * (segment + 1))) : samples;
            if (start != points.Count || end <= start || end > samples)
            {
                throw new InvalidDataException("The segments of an ACL animation do not follow each other");
            }

            int sampleBits = ExportBytes.Int32(data, header);
            int rotationBits = ExportBytes.Int32(data, header + 4);
            int at = ExportBytes.Int32(data, header + 12);
            int bits = ExportBytes.Byte(data, at + filled);
            if (bits > AclFormat.MostRangedBits)
            {
                throw new InvalidDataException($"An ACL root of {bits} bits is not supported");
            }

            int segmentRanges = Aligned(at + precisions, sizeof(ushort));
            int packed = Aligned(segmentRanges + (AclFormat.SegmentRangeSize * precisions), sizeof(uint));
            int rootRange = segmentRanges + (AclFormat.SegmentRangeSize * filled);
            int next = packed + (int)((((long)sampleBits * (end - start)) + 7) / 8);
            if (sampleBits < rotationBits + (Axes * bits) || rotationBits < 0 || next > data.Length
                || (segment + 1 < segments && next != ExportBytes.Int32(data, header + AclFormat.SegmentSize + 12)))
            {
                throw new InvalidDataException("The samples of an ACL animation do not fill their segment");
            }

            for (int sample = 0; sample < end - start; sample++)
            {
                double[] position = new double[Axes];
                for (int axis = 0; axis < Axes; axis++)
                {
                    double share = bits == AclFormat.StillBits
                        ? ExportBytes.UInt16(data, rootRange + (sizeof(ushort) * axis)) / (double)ushort.MaxValue
                        : Share(data, rootRange + axis, (packed * 8L) + ((long)sampleBits * sample) + rotationBits + (axis * bits), bits);
                    position[axis] = ExportBytes.Single(data, range + (sizeof(float) * axis)) + (share * ExportBytes.Single(data, range + (sizeof(float) * (Axes + axis))));
                }

                points.Add(RootTrackReader.Point(position));
            }
        }

        return points;
    }

    // The one block of compressed tracks, which ends before the codec's name.
    private static ReadOnlySpan<byte> Block(ReadOnlySpan<byte> export, int sampleRate, out int samples)
    {
        int name = ExportBytes.Find(export, s_codecPrefix);
        int tag = ExportBytes.Find(export, s_tag);
        if (name < 0 || ExportBytes.Find(export, s_codecPrefix, name + 1) >= 0 || tag < AclFormat.TagAt || ExportBytes.Find(export, s_tag, tag + 1, name) >= 0)
        {
            throw new InvalidDataException("The ACL animation is not found once");
        }

        int at = tag - AclFormat.TagAt;
        int size = ExportBytes.Int32(export, at);
        if (size <= AclFormat.Header || size > name - at)
        {
            throw new InvalidDataException("The ACL animation does not end before its codec's name");
        }

        ReadOnlySpan<byte> block = export.Slice(at, size);
        int version = ExportBytes.UInt16(block, AclFormat.VersionAt);
        if (version != AclFormat.Version || ExportBytes.Byte(block, AclFormat.AlgorithmAt) != AclFormat.UniformAlgorithm
            || ExportBytes.Byte(block, AclFormat.TrackTypeAt) != AclFormat.BoneTracks)
        {
            throw new InvalidDataException($"ACL version {version} is not supported, or not of bone tracks");
        }

        float rate = ExportBytes.Single(block, AclFormat.RateAt);
        samples = Count(block, AclFormat.SamplesAt, 2, MaxSamples);
        return rate.Equals(sampleRate) ? block : throw new InvalidDataException($"An ACL animation has {rate} samples a second, expected {sampleRate}");
    }

    private static int Count(ReadOnlySpan<byte> data, int at, int least, int most) =>
        ExportBytes.Int32(data, at) is var count && count >= least && count <= most ? count
            : throw new InvalidDataException($"An ACL animation holds {count} at {at}, expected {least} to {most}");

    // The kind of the first track.
    private static uint RootKind(ReadOnlySpan<byte> data, int at) => ExportBytes.UInt32(data, at) >> 30;

    private static int Aligned(int at, int size) => (at + size - 1) / size * size;

    // A packed sample as a share of the range over all samples; the range within its segment starts at a byte.
    private static double Share(ReadOnlySpan<byte> data, int segmentRange, long at, int bits) =>
        (ExportBytes.Byte(data, segmentRange) + (Bits(data, at, bits) / (double)((1 << bits) - 1) * ExportBytes.Byte(data, segmentRange + Axes))) / byte.MaxValue;

    private static int Bits(ReadOnlySpan<byte> data, long at, int count)
    {
        int value = 0;
        for (long bit = at; bit < at + count; bit++)
        {
            value = (value << 1) | ((ExportBytes.Byte(data, (int)(bit / 8)) >> (int)(7 - (bit % 8))) & 1);
        }

        return value;
    }
}
