using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.Movement;

namespace Ares.GameDataExtract.Movement;

/// <summary>
/// Reads an animation's play length and its horizontal root path at <see cref="MovementAssets.AnimationSampleRate"/>, from
/// either of the two codecs the movement animations are compressed with.
/// </summary>
internal static class RootMotionClipReader
{
    /// <summary>Reads an animation.</summary>
    /// <param name="packages">The game's packages.</param>
    /// <param name="sequence">Package path of the animation.</param>
    /// <returns>The animation.</returns>
    /// <exception cref="InvalidDataException">The animation does not have the expected layout.</exception>
    public static RootMotionClip Read(PackageCache packages, string sequence)
    {
        try
        {
            CookedPackage animation = MovementPackages.Load(packages, sequence);
            string name = MovementPackages.ShortName(sequence);
            ReadOnlySpan<byte> bytes = MovementPackages.Bytes(animation, MovementPackages.Named(animation, name));
            IReadOnlyList<RootPoint> root = AclRootReader.Reads(bytes)
                ? AclRootReader.ReadHorizontalPath(bytes, MovementAssets.AnimationSampleRate)
                : RootTrackReader.ReadHorizontalPath(bytes, MovementAssets.AnimationSampleRate);
            const double Step = 1.0 / MovementAssets.AnimationSampleRate;
            float length = RootTrackReader.PlayLength(bytes, MovementAssets.AnimationSampleRate, root.Count > 1 ? (root.Count - 1) * Step : null, Step,
                RootTrackReader.LongLengthSearchBytes);
            return new RootMotionClip(name, MovementAssets.AnimationSampleRate, SingleRounding.ToSingle(length),
                [.. root.Select(point => new HeavyLandingRootPoint(SingleRounding.ToSingle(point.Right), SingleRounding.ToSingle(point.Forward)))]);
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"{sequence}: {error.Message}", error);
        }
    }
}
