using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>The gameplay tables of one map (see <see cref="MapRulesExtractor"/>).</summary>
/// <param name="GameMode">The map's game mode, game state and location tag.</param>
/// <param name="Doors">The regular doors placed in the cells.</param>
/// <param name="ExploitPreventionAreas">The exploit prevention areas placed in the cells.</param>
/// <param name="SplinePaths">The AI spline paths placed in the persistent level and the cells.</param>
/// <param name="PlayableAreas">The playable areas placed in the persistent level and the cells.</param>
/// <param name="DistantLandings">The distant ARC activity actors placed in the cells.</param>
/// <param name="Rounds">The map's round configurations.</param>
/// <param name="LightingScenarios">The scenarios of the map's lighting lookup.</param>
/// <param name="RoundLightingGroups">The round lighting groups.</param>
/// <param name="Extraction">The elevator extraction points.</param>
/// <param name="Hatches">The raider hatches.</param>
/// <param name="ZiplineDefaults">What every rideable zipline shares.</param>
/// <param name="PlayerStartCapsule">Capsule of generated group spawn points.</param>
internal sealed record MapRulesData(
    MapGameMode GameMode,
    ImmutableArray<DoorPlacement> Doors,
    ImmutableArray<ExploitPreventionAreaPlacement> ExploitPreventionAreas,
    ImmutableArray<SplinePathPlacement> SplinePaths,
    ImmutableArray<PlayableAreaPlacement> PlayableAreas,
    ImmutableArray<DistantLandingsPlacement> DistantLandings,
    ImmutableArray<RoundConfiguration> Rounds,
    ImmutableArray<LightingScenario> LightingScenarios,
    ImmutableArray<RoundLightingGroup> RoundLightingGroups,
    ExtractionData Extraction,
    HatchData Hatches,
    ZiplineLineDefaults ZiplineDefaults,
    PlayerStartCapsule PlayerStartCapsule);

/// <summary>
/// Extracts a map's gameplay tables: the game mode, the regular doors, the exploit prevention areas, the AI spline paths, the playable areas, the distant ARC activity, the round
/// configurations, the lighting, the extraction points, the raider hatches, the zipline defaults and the group spawn point
/// capsule (<see cref="PlayerStartCapsule.Group"/>).
/// </summary>
internal static class MapRulesExtractor
{
    /// <summary>The gameplay tables of map package <paramref name="mapPackage"/>.</summary>
    /// <param name="packages">The game's packages.</param>
    /// <param name="layouts">The script layouts.</param>
    /// <param name="mapPackage">The map package.</param>
    /// <param name="world">The map's persistent world objects.</param>
    /// <param name="cellPackages">The map's generated cell packages.</param>
    /// <param name="rounds">The map's round configuration packages, in table order.</param>
    /// <exception cref="InvalidDataException">An object the tables need does not decode.</exception>
    public static MapRulesData Extract(
        PackageCache packages,
        ScriptLayouts layouts,
        string mapPackage,
        MapWorldObjects world,
        IReadOnlyList<string> cellPackages,
        IReadOnlyList<string> rounds)
    {
        MapRuleSources sources = new(packages, layouts);
        ComponentReader components = new(packages);
        SceneResolver scenes = components.Scenes;
        (MapGameMode gameMode, ExportRef lighting, ExportRef roundLighting) = MapGameModeReader.Read(sources, mapPackage, world);
        DoorReader doors = new(sources);
        ExploitPreventionAreaReader areas = new(sources, components);
        SplinePathReader paths = new(sources, scenes);
        PlayableAreaReader playable = new(sources);
        DistantLandingsReader landings = new(sources, scenes);
        CookedPackage persistent = sources.Load(mapPackage);
        paths.ReadLevel(persistent);
        playable.ReadLevel(mapPackage, persistent);
        foreach (string cell in cellPackages)
        {
            CookedPackage package = sources.Load(cell);
            doors.ReadCell(cell, package);
            areas.ReadCell(cell, package);
            paths.ReadLevel(package);
            playable.ReadLevel(cell, package);
            landings.ReadCell(cell, package);
        }

        return new MapRulesData(
            gameMode,
            doors.Build(),
            areas.Build(),
            paths.Build(),
            playable.Build(),
            landings.Build(),
            [.. rounds.Select(round => RoundReader.Read(sources, round))],
            LightingReader.Scenarios(sources, lighting),
            LightingReader.Groups(sources, roundLighting),
            ExtractionReader.Read(sources, scenes, mapPackage, world),
            HatchReader.Read(sources, scenes, mapPackage, world),
            ZiplineDefaultsReader.Read(sources),
            PlayerStartCapsule.Group);
    }
}
