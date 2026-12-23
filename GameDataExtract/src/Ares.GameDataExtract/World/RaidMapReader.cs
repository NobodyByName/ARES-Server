using System.Collections.Immutable;
using System.Text;
using Ares.GameDataExtract.Archives;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Profiles;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>A map matchmaking can start, with the asset id of its location.</summary>
internal readonly record struct MatchmakableLevel(string MapPackage, long LocationAssetId);

/// <summary>A location of the client's map selection, with the asset id it is found by.</summary>
internal readonly record struct MatchmakingLocation(string Tag, long AssetId);

/// <summary>
/// Reads the raid maps matchmaking knows (<see cref="RaidMap"/>): the level assets of the raid maps, the location the
/// client's map selection shows for their asset id, and the scenario name the game's settings give that location.
/// </summary>
internal static class RaidMapReader
{
    private static readonly PackageObjectIndex s_location = PackageObjectIndex.FromScriptPath(RaidMapAssets.LocationClass);

    /// <summary>The scenario name of each location tag, from the config pak.</summary>
    /// <exception cref="InvalidDataException">The settings file is missing or the setting is malformed.</exception>
    public static IReadOnlyDictionary<string, string> Scenarios(PakFile pak)
    {
        ArgumentNullException.ThrowIfNull(pak);
        return pak.Contains(RaidMapAssets.SettingsFile)
            ? Scenarios(Encoding.UTF8.GetString(pak.Read(RaidMapAssets.SettingsFile)))
            : throw new InvalidDataException($"The config pak has no {RaidMapAssets.SettingsFile}");
    }

    /// <summary>The scenario name of each location tag, from the text of <see cref="RaidMapAssets.SettingsFile"/>.</summary>
    /// <exception cref="InvalidDataException">The setting is missing or malformed.</exception>
    public static IReadOnlyDictionary<string, string> Scenarios(string settings)
    {
        ConfigLine line = ConfigSection.Read(settings, RaidMapAssets.SettingsSection).LastOrDefault(line => line.Key == RaidMapAssets.ScenarioNamesKey)
            ?? throw new InvalidDataException($"{RaidMapAssets.SettingsFile} has no {RaidMapAssets.ScenarioNamesKey}");
        return ConfigSection.Elements(line.Value).Select(ConfigSection.Elements).ToDictionary(
            entry => entry.Count == 2 && ConfigSection.Members(entry[0]).TryGetValue(RoundConfigurationMembers.TagName, out string? tag)
                ? tag
                : throw new InvalidDataException($"{RaidMapAssets.ScenarioNamesKey} has an entry that is no location and name"),
            entry => entry[1].Trim('"'),
            StringComparer.Ordinal);
    }

    /// <summary>The raid maps of the game data, in the given order.</summary>
    /// <param name="sources">The asset sources.</param>
    /// <param name="worlds">World names of the maps.</param>
    /// <param name="scenarios">The scenario name of each location tag.</param>
    /// <exception cref="InvalidDataException">An asset does not decode, or one of the maps has no single level asset, location or scenario name.</exception>
    public static ImmutableArray<RaidMap> Read(ItemSources sources, IReadOnlyList<string> worlds, IReadOnlyDictionary<string, string> scenarios)
    {
        List<MatchmakableLevel> levels = [];
        List<MatchmakingLocation> locations = [];
        foreach (RegistryAsset asset in sources.AssetsOf(RaidMapAssets.LevelClass))
        {
            PropertyBag level = sources.ReadAsset(asset);
            levels.Add(new MatchmakableLevel(level.Get<SoftObjectPath>(RaidMapAssets.Level).PackageName, sources.PersistenceId(sources.Package(asset), level)));
            string folder = asset.PackageName[..(asset.PackageName.LastIndexOf('/') + 1)];
            locations.AddRange(sources.AssetsOf(RaidMapAssets.MetaDataClass)
                .Where(metaData => metaData.PackageName.StartsWith(folder, StringComparison.Ordinal))
                .SelectMany(metaData => Locations(sources, sources.Package(metaData))));
        }

        return Join(worlds, levels, locations, scenarios);
    }

    /// <summary>The raid maps <paramref name="worlds"/>, in the given order.</summary>
    /// <exception cref="InvalidDataException">One of them has no single level, location or scenario name, or its asset id is out of range.</exception>
    public static ImmutableArray<RaidMap> Join(IReadOnlyList<string> worlds, IReadOnlyList<MatchmakableLevel> levels, IReadOnlyList<MatchmakingLocation> locations,
        IReadOnlyDictionary<string, string> scenarios) =>
    [
        .. worlds.Select(world =>
        {
            MatchmakableLevel level = Single(levels.Where(level => level.MapPackage.EndsWith("/" + world, StringComparison.Ordinal)), $"level asset of {world}");
            string tag = Single(locations.Where(location => location.AssetId == level.LocationAssetId), $"map selection location of {world}").Tag;
            return new RaidMap(world, level.MapPackage, tag,
                scenarios.TryGetValue(tag, out string? scenario) ? scenario : throw new InvalidDataException($"{RaidMapAssets.ScenarioNamesKey} names no scenario for {tag}"),
                level.LocationAssetId is >= int.MinValue and <= int.MaxValue and not 0
                    ? (int)level.LocationAssetId
                    : throw new InvalidDataException($"{world}: invalid location asset id {level.LocationAssetId}"));
        }),
    ];

    private static IEnumerable<MatchmakingLocation> Locations(ItemSources sources, CookedPackage package) =>
        package.Exports.Where(export => export.Class == s_location).Select(export =>
        {
            PropertyBag location = PropertyReader.ReadExport(package, export, sources.ChainOf(new ExportRef(package, export)), ItemSources.ExportTrailer);
            return new MatchmakingLocation(MapRuleSources.Tag(location.Get<PropertyBag>(RaidMapAssets.LocationTag)), sources.PersistenceId(package, location));
        });

    private static T Single<T>(IEnumerable<T> found, string what)
    {
        T[] all = [.. found.Take(2)];
        return all.Length == 1 ? all[0] : throw new InvalidDataException($"Expected one {what}, found {(all.Length == 0 ? "none" : "several")}");
    }
}
