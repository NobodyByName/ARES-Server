using System.Text;
using Ares.GameDataExtract.Animations;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Tests;

/// <summary>
/// The root path of an animation of two bones in two segments: the root only moves and the other bone only turns, so the
/// root's packed position comes after the other bone's rotation.
/// </summary>
public sealed class AclRootReaderTests
{
    private const int SampleRate = 30;
    private const int RotationBits = 3;
    private const int RootBits = 8;
    private const int SampleBits = 3 * (RotationBits + RootBits);
    private const uint Turns = 2u << 28;
    private const uint Moves = 2u << 30;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_path_follows_the_samples_through_the_segments_also_where_the_root_stands_still(bool still)
    {
        byte[] export = Export(still);

        Assert.True(AclRootReader.Reads(export));
        IReadOnlyList<RootPoint> path = AclRootReader.ReadHorizontalPath(export, SampleRate);

        // A share of the range within the segment, which is itself a share of the range over all samples.
        Assert.Equal([0, -100, -80], path.Select(point => Math.Round(point.Forward, 3)));
        Assert.Equal([-50, 0, -10], path.Select(point => Math.Round(point.Right, 3)));
    }

    [Fact]
    public void An_animation_of_the_other_codec_is_not_read() => Assert.False(AclRootReader.Reads(Encoding.ASCII.GetBytes(AnimationFormats.PerTrackCodecPrefix + "0\0")));

    [Theory]
    [InlineData(AclFormat.VersionAt, 11, "version 11")]
    [InlineData(AclFormat.TrackTypeAt, 0, "bone tracks")]
    [InlineData(AclFormat.RateAt, 1, "samples a second")]
    [InlineData(AclFormat.Header + AclFormat.SegmentsAt, 1, "expected 2")]
    [InlineData(AclFormat.Header + AclFormat.ScalesAt, 1, "expected 0")]
    [InlineData(AclFormat.Header + AclFormat.PrecisionsAt, 6, "expected 5")]
    [InlineData(AclFormat.Header + AclFormat.SegmentStartsAt + 4, 0, "follow each other")]
    [InlineData(AclFormat.Header + SegmentsOffset, SampleBits + 9, "fill their segment")]
    [InlineData(AclFormat.Header + KindsOffset + 3, 0x40, "turns")]
    [InlineData(AclFormat.Header + KindsOffset + 7, 0x40, "does not move")]
    [InlineData(AclFormat.Header + DataOffset + AclFormat.RotationGroup, 31, "31 bits")]
    public void Another_layout_is_refused(int at, int value, string reason)
    {
        byte[] export = Export();
        export[Lead.Length + at] = (byte)value;

        Assert.Contains(reason, Assert.Throws<InvalidDataException>(() => AclRootReader.ReadHorizontalPath(export, SampleRate)).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_second_animation_or_one_cut_off_is_refused()
    {
        byte[] export = Export();

        Assert.Throws<InvalidDataException>(() => AclRootReader.ReadHorizontalPath([.. export, .. export], SampleRate));
        Assert.Throws<InvalidDataException>(() => AclRootReader.ReadHorizontalPath([.. export.AsSpan(0, Lead.Length + 100), .. Name], SampleRate));
    }

    // Offsets that count from the header of bone tracks.
    private const int SegmentsOffset = AclFormat.SegmentStartsAt + (3 * sizeof(int));
    private const int KindsOffset = SegmentsOffset + (2 * AclFormat.SegmentSize);
    private const int RangesOffset = KindsOffset + (2 * sizeof(uint));
    private const int DataOffset = RangesOffset + (2 * AclFormat.RangeSize);

    private static byte[] Lead => [1, 2, 3, 4, 5];

    private static byte[] Name => Encoding.ASCII.GetBytes(AclFormat.CodecPrefix + "0\0");

    private static byte[] Export(bool still = false)
    {
        // The whole range in the first segment; in the second, the first fifth of it.
        byte[] first = Segment(DataOffset, byte.MaxValue, [(255, 255), (0, 0)]);
        int second = DataOffset + first.Length;
        byte[] last = still ? StillSegment(second) : Segment(second, 51, [(255, 255)]);
        byte[] header =
        [
            .. Ints(2, AclFormat.RotationGroup + 1, 1, 1, 0, 0, 0, 0, -1, SegmentsOffset, KindsOffset, RangesOffset, RangesOffset),
            .. Ints(0, 2, -1),
            .. Ints(SampleBits, 3 * RotationBits, 3 * RootBits, DataOffset), .. still ? Ints(3 * RotationBits, 3 * RotationBits, 0, second) : Ints(SampleBits, 3 * RotationBits, 3 * RootBits, second),
            .. BitConverter.GetBytes(Turns), .. BitConverter.GetBytes(Moves),
            .. Floats(-1, -1, -1, 2, 2, 2), .. Floats(0, -100, 0, 50, 100, 0),
        ];
        Assert.Equal(DataOffset, header.Length);
        byte[] block =
        [
            .. BitConverter.GetBytes(AclFormat.Tag), .. BitConverter.GetBytes((ushort)AclFormat.Version), AclFormat.UniformAlgorithm, AclFormat.BoneTracks,
            .. Ints(2, 3), .. BitConverter.GetBytes((float)SampleRate), 0, 0, 0, 0,
            .. header, .. first, .. last,
        ];
        return [.. Lead, .. Ints(AclFormat.TagAt + block.Length, 0), .. block, .. Name];
    }

    /// <summary>One segment with samples of the root's X and Y, whose Z stays 0.</summary>
    private static byte[] Segment(int offset, byte extent, (byte X, byte Y)[] samples) =>
        Segment(offset, RootBits, [0, 0, 0, extent, extent, 0], [.. samples.Select(sample => $"{sample.X:b8}{sample.Y:b8}{0:b8}")]);

    /// <summary>A segment of one sample in which the root stands still, a fifth of the way.</summary>
    private static byte[] StillSegment(int offset)
    {
        const ushort Fifth = ushort.MaxValue / 5;
        return Segment(offset, AclFormat.StillBits, [.. BitConverter.GetBytes(Fifth), .. BitConverter.GetBytes(Fifth), 0, 0], [""]);
    }

    /// <summary>One segment: the precisions, the ranges and the samples, each the other bone's rotation and the bits of the root.</summary>
    private static byte[] Segment(int offset, byte precision, byte[] range, string[] samples)
    {
        List<byte> bytes = [RotationBits, 0, 0, 0, precision];
        Fill(sizeof(ushort));
        bytes.AddRange(new byte[AclFormat.RotationGroup * AclFormat.SegmentRangeSize]);
        bytes.AddRange(range);
        Fill(sizeof(uint));
        string bits = string.Concat(samples.Select(root => new string('1', 3 * RotationBits) + root));
        bits = bits.PadRight((bits.Length + 7) / 8 * 8, '0');
        bytes.AddRange(Enumerable.Range(0, bits.Length / 8).Select(index => Convert.ToByte(bits.Substring(index * 8, 8), 2)));
        return [.. bytes];

        void Fill(int size)
        {
            while ((offset + bytes.Count) % size != 0)
            {
                bytes.Add(0);
            }
        }
    }

    private static byte[] Ints(params int[] values) => [.. values.SelectMany(BitConverter.GetBytes)];

    private static byte[] Floats(params float[] values) => [.. values.SelectMany(BitConverter.GetBytes)];
}
