using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Physics;

namespace Ares.GameDataExtract.Movement;

/// <summary>
/// Reads the knockback levels (<see cref="MovementAssetSchemas.KnockbackAnimations"/>) and their animations. Those of light
/// pushes are compressed with another codec than the others.
/// </summary>
internal static class KnockbackReader
{
    private const int MaxLevels = 64;

    // The script's default of a level that sets none.
    private const double DefaultDuration = 2.0;

    /// <summary>Reads the levels, in the asset's order.</summary>
    /// <param name="packages">The game's packages.</param>
    /// <returns>The levels.</returns>
    /// <exception cref="InvalidDataException">The asset or an animation does not have the expected layout.</exception>
    public static IReadOnlyList<KnockbackLevel> Read(PackageCache packages)
    {
        CookedPackage package = MovementPackages.Load(packages, MovementAssets.KnockbackAnimationsPackage);
        PropertyBag asset = MovementPackages.ReadAsset(package, MovementPackages.OnlyExport(package), MovementAssetSchemas.KnockbackAnimations, [0]);
        object[] entries = asset.Get<object[]>("KnockbackAnimations");
        if (entries.Length is <= 0 or >= MaxLevels)
        {
            throw new InvalidDataException($"{package.Name}: {entries.Length} knockback levels");
        }

        Dictionary<string, RootMotionClip> clips = new(StringComparer.Ordinal);
        return [.. entries.Cast<PropertyBag>().Select(level => new KnockbackLevel(Strength(package, level), level.Get("Duration", DefaultDuration),
            [.. Enum.GetValues<KnockbackSide>().Select(side => Clip(packages, package, level, side, clips))]))];
    }

    private static ForceMagnitude Strength(CookedPackage package, PropertyBag level)
    {
        ForceMagnitude strength = (ForceMagnitude)level.Get("MagnitudeLevel", (byte)0);
        return strength < ForceMagnitude.Custom ? strength : throw new InvalidDataException($"{package.Name}: a knockback level of strength {strength}");
    }

    private static RootMotionClip? Clip(PackageCache packages, CookedPackage package, PropertyBag level, KnockbackSide side, Dictionary<string, RootMotionClip> clips)
    {
        if (MovementPackages.ImportedPackage(package, level.Get(side.ToString(), new ObjectReference(0)), side.ToString()) is not { } sequence)
        {
            return null;
        }

        if (clips.TryGetValue(sequence, out RootMotionClip? known))
        {
            return known;
        }

        RootMotionClip clip = RootMotionClipReader.Read(packages, sequence);
        clips[sequence] = clip;
        return clip;
    }
}
