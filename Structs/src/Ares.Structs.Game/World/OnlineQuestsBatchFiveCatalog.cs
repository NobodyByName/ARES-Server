using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_QuestArea_*</c> asset under <c>/Game/Pioneer/Online/Quests/</c>
/// in batch 5.
/// </summary>
public sealed record OnlineQuestBatchFiveDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified online quest area definitions (batch 5) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five <c>DA_QuestArea_*</c> assets decoded with <c>schemaStatus: complete</c>.
/// </summary>
public static class OnlineQuestsBatchFiveCatalog
{
    /// <summary><c>DA_QuestArea_Spaceport_HiddenBunker_PowerRoom</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaSpaceportHiddenBunkerPowerRoom { get; } = new(
        Name: "DA_QuestArea_Spaceport_HiddenBunker_PowerRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_Spaceport_HiddenBunker_PowerRoom",
        IdentifierTag: "Online.Quest.Area.Spaceport.Bunker.PowerRoom",
        AssetId: 1356014067);

    /// <summary><c>DA_QuestArea_Spaceport_HiddenBunker_MonitoringRoom</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaSpaceportHiddenBunkerMonitoringRoom { get; } = new(
        Name: "DA_QuestArea_Spaceport_HiddenBunker_MonitoringRoom",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_Spaceport_HiddenBunker_MonitoringRoom",
        IdentifierTag: "Online.Quest.Area.Spaceport.Bunker.MonitoringRoom",
        AssetId: 1477934461);

    /// <summary><c>DA_QuestArea_Spaceport_HiddenBunker_FloodedCellar</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaSpaceportHiddenBunkerFloodedCellar { get; } = new(
        Name: "DA_QuestArea_Spaceport_HiddenBunker_FloodedCellar",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_Spaceport_HiddenBunker_FloodedCellar",
        IdentifierTag: "Online.Quest.Area.Spaceport.Bunker.FloodedCellar",
        AssetId: -1321668255);

    /// <summary><c>DA_QuestArea_Spaceport_HiddenBunker_Entrance</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaSpaceportHiddenBunkerEntrance { get; } = new(
        Name: "DA_QuestArea_Spaceport_HiddenBunker_Entrance",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_Spaceport_HiddenBunker_Entrance",
        IdentifierTag: "Online.Quest.Area.Spaceport.Bunker.Entrance",
        AssetId: 1466440959);

    /// <summary><c>DA_QuestArea_RustBeltMutiny5_WaterTower</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRustBeltMutiny5WaterTower { get; } = new(
        Name: "DA_QuestArea_RustBeltMutiny5_WaterTower",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RustBeltMutiny5_WaterTower",
        IdentifierTag: "Online.Quest.Area.Spaceport.MutinyQuest.WaterTower",
        AssetId: 240538230);

    /// <summary><c>DA_QuestArea_RustBeltMutiny5_Photo_SecurityBooth</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRustBeltMutiny5PhotoSecurityBooth { get; } = new(
        Name: "DA_QuestArea_RustBeltMutiny5_Photo_SecurityBooth",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RustBeltMutiny5_Photo_SecurityBooth",
        IdentifierTag: "Online.Quest.Area.Spaceport.MutinyQuest.PhotoObj.SecurityBooth",
        AssetId: 1623082987);

    /// <summary><c>DA_QuestArea_RustBeltMutiny5_Photo_LaunchTowersPortA</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRustBeltMutiny5PhotoLaunchTowersPortA { get; } = new(
        Name: "DA_QuestArea_RustBeltMutiny5_Photo_LaunchTowersPortA",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RustBeltMutiny5_Photo_LaunchTowersPortA",
        IdentifierTag: "Online.Quest.Area.Spaceport.MutinyQuest.PhotoObj.LaunchTowersPortA",
        AssetId: -496227165);

    /// <summary><c>DA_QuestArea_RustBeltMutiny5_Photo_LaunchTowersPlatform</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRustBeltMutiny5PhotoLaunchTowersPlatform { get; } = new(
        Name: "DA_QuestArea_RustBeltMutiny5_Photo_LaunchTowersPlatform",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RustBeltMutiny5_Photo_LaunchTowersPlatform",
        IdentifierTag: "Online.Quest.Area.Spaceport.MutinyQuest.PhotoObj.LaunchTowersPlatform",
        AssetId: 534340270);

    /// <summary><c>DA_QuestArea_RustBeltMutiny5_Photo_LaunchTowersControl</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRustBeltMutiny5PhotoLaunchTowersControl { get; } = new(
        Name: "DA_QuestArea_RustBeltMutiny5_Photo_LaunchTowersControl",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RustBeltMutiny5_Photo_LaunchTowersControl",
        IdentifierTag: "Online.Quest.Area.Spaceport.MutinyQuest.PhotoObj.LaunchTowersControl",
        AssetId: -1703233660);

    /// <summary><c>DA_QuestArea_RustBeltMutiny5_Photo_Bus</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRustBeltMutiny5PhotoBus { get; } = new(
        Name: "DA_QuestArea_RustBeltMutiny5_Photo_Bus",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RustBeltMutiny5_Photo_Bus",
        IdentifierTag: "Online.Quest.Area.Spaceport.MutinyQuest.PhotoObj.Bus",
        AssetId: 423595479);

    /// <summary><c>DA_QuestArea_RustBeltMutiny5_Photo_BrokenWall</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRustBeltMutiny5PhotoBrokenWall { get; } = new(
        Name: "DA_QuestArea_RustBeltMutiny5_Photo_BrokenWall",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RustBeltMutiny5_Photo_BrokenWall",
        IdentifierTag: "Online.Quest.Area.Spaceport.MutinyQuest.PhotoObj.BrokenWall",
        AssetId: 1463730804);

    /// <summary><c>DA_QuestArea_RustBeltMutiny5_Photo_Arrival</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRustBeltMutiny5PhotoArrival { get; } = new(
        Name: "DA_QuestArea_RustBeltMutiny5_Photo_Arrival",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RustBeltMutiny5_Photo_Arrival",
        IdentifierTag: "Online.Quest.Area.Spaceport.MutinyQuest.PhotoObj.Arrival",
        AssetId: -65867406);

    /// <summary><c>DA_QuestArea_RivenTides_YoungCelestes_Room</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRivenTidesYoungCelestesRoom { get; } = new(
        Name: "DA_QuestArea_RivenTides_YoungCelestes_Room",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RivenTides_YoungCelestes_Room",
        IdentifierTag: "Online.Quest.Area.RivenTides.Hotel.YoungCelestesRoom",
        AssetId: -1292657545);

    /// <summary><c>DA_QuestArea_RivenTides_YoungCelestes_RaiderCamp</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRivenTidesYoungCelestesRaiderCamp { get; } = new(
        Name: "DA_QuestArea_RivenTides_YoungCelestes_RaiderCamp",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RivenTides_YoungCelestes_RaiderCamp",
        IdentifierTag: "Online.Quest.Area.RivenTides.YoungCeleste.RaiderCamp",
        AssetId: 1523580281);

    /// <summary><c>DA_QuestArea_RivenTides_YoungCelestes_PracticeArea</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRivenTidesYoungCelestesPracticeArea { get; } = new(
        Name: "DA_QuestArea_RivenTides_YoungCelestes_PracticeArea",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RivenTides_YoungCelestes_PracticeArea",
        IdentifierTag: "Online.Quest.Area.RivenTides.YoungCeleste.PracticeArea",
        AssetId: 712904828);

    /// <summary><c>DA_QuestArea_RivenTides_YoungCelestes_Hideout</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRivenTidesYoungCelestesHideout { get; } = new(
        Name: "DA_QuestArea_RivenTides_YoungCelestes_Hideout",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RivenTides_YoungCelestes_Hideout",
        IdentifierTag: "Online.Quest.Area.RivenTides.YoungCeleste.Hideout",
        AssetId: 1415403954);

    /// <summary><c>DA_QuestArea_RivenTides_YoungCelestes_Antenna</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaRivenTidesYoungCelestesAntenna { get; } = new(
        Name: "DA_QuestArea_RivenTides_YoungCelestes_Antenna",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_RivenTides_YoungCelestes_Antenna",
        IdentifierTag: "Online.Quest.Area.RivenTides.YoungCeleste.AntennaCouch",
        AssetId: 104931585);

    /// <summary><c>DA_QuestArea_GondolaPrototype_Spaceport</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaGondolaPrototypeSpaceport { get; } = new(
        Name: "DA_QuestArea_GondolaPrototype_Spaceport",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_GondolaPrototype_Spaceport",
        IdentifierTag: "Online.Quest.Area.Skybucket.FindPrototype.Spaceport",
        AssetId: -685157930);

    /// <summary><c>DA_QuestArea_GondolaPrototype_RivenTides</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaGondolaPrototypeRivenTides { get; } = new(
        Name: "DA_QuestArea_GondolaPrototype_RivenTides",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_GondolaPrototype_RivenTides",
        IdentifierTag: "Online.Quest.Area.Skybucket.FindPrototype.RivenTides",
        AssetId: -1719701028);

    /// <summary><c>DA_QuestArea_GondolaPrototype_Dam</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaGondolaPrototypeDam { get; } = new(
        Name: "DA_QuestArea_GondolaPrototype_Dam",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_GondolaPrototype_Dam",
        IdentifierTag: "Online.Quest.Area.Skybucket.FindPrototype.Dam",
        AssetId: 719350439);

    /// <summary><c>DA_QuestArea_GondolaPrototype_BlueGate</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaGondolaPrototypeBlueGate { get; } = new(
        Name: "DA_QuestArea_GondolaPrototype_BlueGate",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_GondolaPrototype_BlueGate",
        IdentifierTag: "Online.Quest.Area.Skybucket.FindPrototype.BlueGate",
        AssetId: -1640922010);

    /// <summary><c>DA_QuestArea_FrozenTrails_Village_Supermarket</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaFrozenTrailsVillageSupermarket { get; } = new(
        Name: "DA_QuestArea_FrozenTrails_Village_Supermarket",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_FrozenTrails_Village_Supermarket",
        IdentifierTag: "Online.Quest.Area.FrozenTrails.Village.Supermarket",
        AssetId: -329621041);

    /// <summary><c>DA_QuestArea_FrozenTrails_Village_OldTown</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaFrozenTrailsVillageOldTown { get; } = new(
        Name: "DA_QuestArea_FrozenTrails_Village_OldTown",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_FrozenTrails_Village_OldTown",
        IdentifierTag: "Online.Quest.Area.FrozenTrails.Village.OldTown",
        AssetId: 1875367313);

    /// <summary><c>DA_QuestArea_FrozenTrails_Village_Church</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaFrozenTrailsVillageChurch { get; } = new(
        Name: "DA_QuestArea_FrozenTrails_Village_Church",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_FrozenTrails_Village_Church",
        IdentifierTag: "Online.Quest.Area.FrozenTrails.Village.Church",
        AssetId: 1379459972);

    /// <summary><c>DA_QuestArea_FrozenTrails_Village_CentralStation</c>.</summary>
    public static OnlineQuestBatchFiveDefinition AreaFrozenTrailsVillageCentralStation { get; } = new(
        Name: "DA_QuestArea_FrozenTrails_Village_CentralStation",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_QuestArea_FrozenTrails_Village_CentralStation",
        IdentifierTag: "Online.Quest.Area.FrozenTrails.Village.CentralStation",
        AssetId: 174972867);

    /// <summary>All twenty-five extracted <c>DA_QuestArea_*</c> definitions in batch 5.</summary>
    public static ImmutableArray<OnlineQuestBatchFiveDefinition> All { get; } = [
        AreaSpaceportHiddenBunkerPowerRoom,
        AreaSpaceportHiddenBunkerMonitoringRoom,
        AreaSpaceportHiddenBunkerFloodedCellar,
        AreaSpaceportHiddenBunkerEntrance,
        AreaRustBeltMutiny5WaterTower,
        AreaRustBeltMutiny5PhotoSecurityBooth,
        AreaRustBeltMutiny5PhotoLaunchTowersPortA,
        AreaRustBeltMutiny5PhotoLaunchTowersPlatform,
        AreaRustBeltMutiny5PhotoLaunchTowersControl,
        AreaRustBeltMutiny5PhotoBus,
        AreaRustBeltMutiny5PhotoBrokenWall,
        AreaRustBeltMutiny5PhotoArrival,
        AreaRivenTidesYoungCelestesRoom,
        AreaRivenTidesYoungCelestesRaiderCamp,
        AreaRivenTidesYoungCelestesPracticeArea,
        AreaRivenTidesYoungCelestesHideout,
        AreaRivenTidesYoungCelestesAntenna,
        AreaGondolaPrototypeSpaceport,
        AreaGondolaPrototypeRivenTides,
        AreaGondolaPrototypeDam,
        AreaGondolaPrototypeBlueGate,
        AreaFrozenTrailsVillageSupermarket,
        AreaFrozenTrailsVillageOldTown,
        AreaFrozenTrailsVillageChurch,
        AreaFrozenTrailsVillageCentralStation,
    ];
}
