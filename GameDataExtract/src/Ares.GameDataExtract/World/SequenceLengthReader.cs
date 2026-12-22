using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads how long an animation component of a Blueprint (<see cref="ExtractionMembers.AnimationComponentClass"/>) plays. Its
/// tracks hold a native struct of unknown layout, so their curves are the packages the tracks' bytes refer to (four-byte
/// package import references), audio left out; each must be a rich-curve asset.
/// </summary>
internal static class SequenceLengthReader
{
    private const int TracksIndex = 0;
    private const int PlaySpeedIndex = 1;
    private const string AudioFolder = "/Game/Pioneer/Audio/";

    /// <summary>
    /// The seconds <paramref name="animation"/> plays: the latest key of its tracks' curves, as a float, over the animation
    /// class's default play speed.
    /// </summary>
    /// <exception cref="InvalidDataException">The template sets no tracks, or a play speed of its own; or a curve does not decode.</exception>
    public static double Seconds(MapRuleSources sources, ExportRef animation)
    {
        string[] reflected = [.. sources.Layouts.Type(ExtractionMembers.AnimationComponentClass).Members.Take(2).Select(member => member.Name)];
        if (!reflected.SequenceEqual([ExtractionMembers.AnimationTracks, ExtractionMembers.StandardPlaySpeed], StringComparer.Ordinal))
        {
            throw new InvalidDataException($"{ExtractionMembers.AnimationComponentClass} members start ({string.Join(", ", reflected)})");
        }

        CookedPackage package = animation.Package;
        int start = CookedPackage.StartOf(animation.Export);
        UnversionedHeader header = UnversionedHeader.Read(package.Data, start);
        if (!header.IsNonZero(TracksIndex) || header.Contains(PlaySpeedIndex) || ExportBytes.Int32(package.Data, header.ValuesOffset) <= 0)
        {
            throw new InvalidDataException($"{animation.Path} has no tracks, or its own play speed");
        }

        ReadOnlySpan<byte> body = package.Data.AsSpan(header.ValuesOffset, start + (int)animation.Export.SerialSize - header.ValuesOffset);
        SortedSet<string> curves = new(StringComparer.Ordinal);
        for (int at = 0; at + sizeof(int) <= body.Length; at++)
        {
            if (ImportedPackage(package, ExportBytes.Int32(body, at)) is { } name && !name.StartsWith(AudioFolder, StringComparison.Ordinal))
            {
                curves.Add(name);
            }
        }

        if (curves.Count == 0)
        {
            throw new InvalidDataException($"{animation.Path} refers to no curve");
        }

        float latest = 0;
        foreach (string name in curves)
        {
            CookedPackage curve = sources.Load(name);
            latest = curve.Exports.Count == 1
                ? Math.Max(latest, CurveKeyReader.LatestKeyTime(curve, curve.Exports[0], AnimationFormats.TranslateRotateCurveTrailer))
                : throw new InvalidDataException($"{name}: expected one curve export, found {curve.Exports.Count}");
        }

        return LootNumbers.Single(latest) / ExtractionDefaults.AnimationPlaySpeed;
    }

    /// <summary>The package a reference value of <paramref name="package"/> imports, when it is a package import.</summary>
    private static string? ImportedPackage(CookedPackage package, int value)
    {
        return package.IsImportReference(value) && package.Header.Imports[-value - 1] is { Kind: PackageObjectKind.PackageImport } import
            ? package.Header.ImportedPackageNames[import.ImportedPackageIndex]
            : null;
    }
}
