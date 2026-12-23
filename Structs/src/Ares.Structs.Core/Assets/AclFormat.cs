namespace Ares.Structs.Core.Assets;

/// <summary>
/// The bone animations the game compresses with the Animation Compression Library (ACL): one block that starts with its size
/// and a hash. Its samples are split into segments. Every offset it holds counts from <see cref="Header"/>, and integers and
/// floats are little-endian; the packed samples are bits, the highest first.
/// </summary>
public static class AclFormat
{
    /// <summary>Name of the codec object, followed by its decimal instance number.</summary>
    public const string CodecPrefix = "AnimBoneCompressionCodec_ACL_";

    /// <summary>The tag of compressed tracks, a uint32.</summary>
    public const uint Tag = 0xAC11AC11;

    /// <summary>Offset of <see cref="Tag"/> in the block.</summary>
    public const int TagAt = 8;

    /// <summary>Offset of the format's version, a uint16.</summary>
    public const int VersionAt = 12;

    /// <summary>Offset of the algorithm, a byte.</summary>
    public const int AlgorithmAt = 14;

    /// <summary>Offset of the type of the tracks, a byte.</summary>
    public const int TrackTypeAt = 15;

    /// <summary>Offset of the number of tracks.</summary>
    public const int TracksAt = 16;

    /// <summary>Offset of the number of samples.</summary>
    public const int SamplesAt = 20;

    /// <summary>Offset of the samples per second, a float.</summary>
    public const int RateAt = 24;

    /// <summary>Offset of the header of bone tracks: thirteen uint32, then the first sample of each segment.</summary>
    public const int Header = 32;

    /// <summary>Offset in <see cref="Header"/> of the number of segments.</summary>
    public const int SegmentsAt = 0;

    /// <summary>Offset in <see cref="Header"/> of the number of precisions each segment holds.</summary>
    public const int PrecisionsAt = 4;

    /// <summary>Offset in <see cref="Header"/> of the number of rotations that change.</summary>
    public const int RotationsAt = 8;

    /// <summary>Offset in <see cref="Header"/> of the number of translations that change.</summary>
    public const int TranslationsAt = 12;

    /// <summary>Offset in <see cref="Header"/> of the number of scales that change.</summary>
    public const int ScalesAt = 16;

    /// <summary>Offset in <see cref="Header"/> of the offset of the segments, <see cref="SegmentSize"/> bytes each.</summary>
    public const int SegmentHeadersAt = 36;

    /// <summary>Offset in <see cref="Header"/> of the offset of the kinds of the rotations, then those of the translations: two bits a track.</summary>
    public const int KindsAt = 40;

    /// <summary>Offset in <see cref="Header"/> of the offset of the ranges over all samples: of each rotation that changes, then of each translation.</summary>
    public const int RangesAt = 48;

    /// <summary>Offset in <see cref="Header"/> of the first sample of each segment.</summary>
    public const int SegmentStartsAt = 52;

    /// <summary>Bytes of a segment: the bits of one sample of all tracks, those of its rotations, those of its translations, and the offset of its data.</summary>
    public const int SegmentSize = 16;

    /// <summary>The version these offsets are of.</summary>
    public const int Version = 10;

    /// <summary>The algorithm that keeps a sample of every track at every step.</summary>
    public const int UniformAlgorithm = 0;

    /// <summary>Tracks of a rotation, a translation and a scale.</summary>
    public const int BoneTracks = 12;

    /// <summary>The tracks whose kinds share a uint32, the first in its highest bits.</summary>
    public const int KindsPerWord = 16;

    /// <summary>The kind of a rotation, translation or scale that stays as the skeleton has it.</summary>
    public const int KindDefault = 0;

    /// <summary>The kind of a rotation, translation or scale that changes.</summary>
    public const int KindAnimated = 2;

    /// <summary>The rotations of a segment come in groups of this many; the last group is filled up.</summary>
    public const int RotationGroup = 4;

    /// <summary>Bytes of a range over all samples: the lowest value and the extent of X, Y and Z, floats.</summary>
    public const int RangeSize = 24;

    /// <summary>Bytes of a range within a segment: the lowest value and the extent of X, Y and Z, bytes that are shares of the range over all samples.</summary>
    public const int SegmentRangeSize = 6;

    /// <summary>
    /// The precision of a track that stands still in a segment. It has no samples there: its range within the segment holds its
    /// value instead, X, Y and Z as uint16 that are shares of the range over all samples.
    /// </summary>
    public const int StillBits = 0;

    /// <summary>The highest precision, in bits a component, whose values are shares of their ranges.</summary>
    public const int MostRangedBits = 23;
}
