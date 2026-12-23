using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Animations;

/// <summary>A span of an animation during which it raises a gameplay tag.</summary>
/// <param name="Tag">The gameplay tag.</param>
/// <param name="Start">Start, in animation seconds.</param>
/// <param name="End">End, in animation seconds.</param>
internal readonly record struct TagWindow(string Tag, float Start, float End);

/// <summary>Reads the gameplay-tag notify windows of an animation sequence: one per tag of each tag notify-state object (<see cref="AnimationFormats.PendulumAnimTag"/>).</summary>
internal static class TagWindowReader
{
    /// <summary>The windows, ordered by start, then tag.</summary>
    /// <param name="package">The animation's package.</param>
    /// <param name="sequence">The animation sequence export.</param>
    /// <exception cref="InvalidDataException">A tag object or a window does not have the expected layout, or a tag object has no notify event.</exception>
    public static IReadOnlyList<TagWindow> Read(CookedPackage package, ZenExport sequence)
    {
        Dictionary<int, string[]> tags = package.Exports
            .Where(export => export.Name == AnimationFormats.AnimTagExport || export.Name.StartsWith(AnimationFormats.AnimTagExport + "_", StringComparison.Ordinal))
            .ToDictionary(export => export.Index + 1, export => Tags(package, export));
        return
        [
            .. NotifyWindowReader.Read(package, sequence, tags.Keys)
                .SelectMany(window => tags[window.StateClass].Select(tag => new TagWindow(tag, window.Start, window.End)))
                .OrderBy(window => window.Start).ThenBy(window => window.Tag, StringComparer.Ordinal),
        ];
    }

    private static string[] Tags(CookedPackage package, ZenExport export) =>
        PropertyReader.Read(package, CookedPackage.StartOf(export), AnimationFormats.PendulumAnimTag, out _).Get("GameplayTags", Array.Empty<string>());
}
