using System.Globalization;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Game;
using Ares.Structs.Game.Experience;

namespace Ares.GameDataExtract.Characters;

/// <summary>
/// Reads the assets the client knows experience by (<see cref="ExperienceAssets"/>): the asset ids the asset registry
/// gives the experience item and the experience categories, found by asset name (<see cref="GameNames.Experience"/>).
/// </summary>
internal static class ExperienceReader
{
    /// <summary>Registry tag holding an asset's asset id.</summary>
    private const string AssetIdTag = "AssetId";

    private static readonly string[] s_categories =
    [
        GameNames.Experience.DamageArc,
        GameNames.Experience.DamageRaider,
        GameNames.Experience.Explore,
        GameNames.Experience.Extract,
        GameNames.Experience.KillArc,
        GameNames.Experience.KillAssistArc,
        GameNames.Experience.KillAssistRaider,
        GameNames.Experience.KillRaider,
        GameNames.Experience.QuestObjective,
        GameNames.Experience.Scavenge,
        GameNames.Experience.TimeOnSurface,
    ];

    /// <summary>Reads the experience item and categories from <paramref name="registry"/>.</summary>
    /// <exception cref="InvalidDataException">The registry lists none or several assets of one of the names, or one without an asset id.</exception>
    public static ExperienceAssets Read(AssetRegistry registry) => new(
        AssetId(registry, GameNames.Experience.Item),
        [.. s_categories.Order(StringComparer.Ordinal).Select(name => new ExperienceCategoryAsset(name, AssetId(registry, name)))]);

    private static long AssetId(AssetRegistry registry, string name)
    {
        RegistryAsset[] found = [.. registry.Assets.Where(asset => asset.AssetName == name).Take(2)];
        if (found.Length != 1)
        {
            throw new InvalidDataException($"Expected one asset {name} in the asset registry, found {(found.Length == 0 ? "none" : "several")}");
        }

        return registry.Tags(found[0]).TryGetValue(AssetIdTag, out string? id)
            ? long.Parse(id, CultureInfo.InvariantCulture)
            : throw new InvalidDataException($"{found[0].PackageName} has no asset id in the registry");
    }
}
