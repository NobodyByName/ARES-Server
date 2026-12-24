using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Movement;

namespace Ares.GameDataExtract.Movement;

/// <summary>
/// Reads the ram's metrics (<see cref="MovementAssetSchemas.RamSequenceData"/>, every member of which the asset stores), its
/// animation and those of its reactions.
/// </summary>
internal static class RamReader
{
    /// <summary>Reads the ram.</summary>
    /// <param name="packages">The game's packages.</param>
    /// <returns>The ram.</returns>
    /// <exception cref="InvalidDataException">The asset or an animation does not have the expected layout.</exception>
    public static RamSequence Read(PackageCache packages)
    {
        CookedPackage package = MovementPackages.Load(packages, MovementAssets.RamSequencePackage);
        PropertyBag ram = MovementPackages.ReadAsset(package, MovementPackages.OnlyExport(package), MovementAssetSchemas.RamSequenceData, [0, 1, 2, 3, 4, 5, 6]);
        return new RamSequence(
            ram.Get<double>("Distance"),
            ram.Get<double>("SequenceAuthoredDistance"),
            ram.Get<double>("HitReactionBlendTime"),
            Clip("Sequence"),
            [.. Enum.GetValues<RamReaction>().Select(reaction => Clip($"Hit{reaction}Sequence"))]);

        RootMotionClip Clip(string member) =>
            MovementPackages.ImportedPackage(package, ram.Get(member, new ObjectReference(0)), member) is { } sequence
                ? RootMotionClipReader.Read(packages, sequence)
                : throw new InvalidDataException($"{package.Name}: no {member}");
    }
}
