using Ares.Structs.Core;

namespace Ares.Structs.Game.World;

/// <summary>
/// A raid map as matchmaking knows it: the client finds a scenario's place in its map selection by the location's asset id,
/// and the location of a scenario without one by the scenario's name.
/// </summary>
/// <param name="World">World name, for example <see cref="GameNames.Maps.Dam"/>.</param>
/// <param name="MapPackage">Package of the map.</param>
/// <param name="LocationTag">Gameplay tag of the location, for example <c>GameMode.Location.TheDam</c>.</param>
/// <param name="Scenario">Name of the matchmaking scenario of regular raids on the map, for example <c>TheDam</c>.</param>
/// <param name="LocationAssetId">Asset id of the location's persistence asset.</param>
public sealed record RaidMap(string World, string MapPackage, string LocationTag, string Scenario, int LocationAssetId);

/// <summary>The assets and settings that tell matchmaking's raid maps (<see cref="RaidMap"/>), and their members by script name.</summary>
public static class RaidMapAssets
{
    /// <summary>Class of the asset that makes a map available to matchmaking.</summary>
    public const string LevelClass = "/Script/Angelscript.PioneerMatchmakableLevelDataAsset";

    /// <summary><c>ULevelDataAsset.Level</c>: soft path of the map.</summary>
    public const string Level = "Level";

    /// <summary><c>PersistenceDataAsset</c> of a level asset and of a location: the persistence asset whose id is the location's.</summary>
    public const string PersistenceDataAsset = "PersistenceDataAsset";

    /// <summary>Class of the assets that describe things to the client's screens; a location's is next to its level asset.</summary>
    public const string MetaDataClass = "/Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>Class of the location in such an asset.</summary>
    public const string LocationClass = "/Script/Angelscript.UIGameModeLocationMetaDataItem";

    /// <summary><c>UUIGameModeLocationMetaDataItem.LocationTag</c>: the location's gameplay tag.</summary>
    public const string LocationTag = "LocationTag";

    /// <summary>Path in the config pak of the file with the matchmaking settings.</summary>
    public const string SettingsFile = GameBuild.ProjectName + "/Config/DefaultGame.ini";

    /// <summary>Section of the matchmaking settings.</summary>
    public const string SettingsSection = "/Script/Angelscript.PioneerMatchmakingSettings";

    /// <summary>The setting with each location's scenario name: a map from gameplay tag to string.</summary>
    public const string ScenarioNamesKey = "LocationTagToMatchmakingScenarioName";
}
