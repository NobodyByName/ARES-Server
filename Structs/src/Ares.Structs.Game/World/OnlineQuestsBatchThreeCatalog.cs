using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_InteractQuest_*</c> asset under <c>/Game/Pioneer/Online/Quests/</c>
/// in batch 3. Absent optional fields (<c>DisplayName</c>, <c>LimitInteractionToQuestHavers</c>) remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineQuestBatchThreeDefinition(
    string Name,
    string DataAssetPackage,
    string? DisplayName,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified online quest definitions (batch 3) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five <c>DA_InteractQuest_*</c> assets decoded with <c>schemaStatus: complete</c>;
/// absent fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineQuestsBatchThreeCatalog
{
    /// <summary><c>DA_InteractQuest_ANewTypeOFPlant1_1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractANewTypeOfPlant11 { get; } = new(
        Name: "DA_InteractQuest_ANewTypeOFPlant1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_ANewTypeOFPlant1_1",
        DisplayName: "A New Type Of Plant 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.ANewTypeOfPlant1_1",
        AssetId: -1962130308);

    /// <summary><c>DA_InteractQuest_ANewTypeOFPlant1_2</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractANewTypeOfPlant12 { get; } = new(
        Name: "DA_InteractQuest_ANewTypeOFPlant1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_ANewTypeOFPlant1_2",
        DisplayName: "A New Type Of Plant 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.ANewTypeOfPlant1_2",
        AssetId: 1630788237);

    /// <summary><c>DA_InteractQuest_AWarmPlaceToRest_Grave</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractAWarmPlaceToRestGrave { get; } = new(
        Name: "DA_InteractQuest_AWarmPlaceToRest_Grave",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_AWarmPlaceToRest_Grave",
        DisplayName: "Grave",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.AWarmPlaceToRest.Grave",
        AssetId: 1103806409);

    /// <summary><c>DA_InteractQuest_AndroidLove1_1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractAndroidLove11 { get; } = new(
        Name: "DA_InteractQuest_AndroidLove1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_AndroidLove1_1",
        DisplayName: "Android Love 1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.AndroidLove1_1",
        AssetId: 946052743);

    /// <summary><c>DA_InteractQuest_AndroidLove1_2</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractAndroidLove12 { get; } = new(
        Name: "DA_InteractQuest_AndroidLove1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_AndroidLove1_2",
        DisplayName: "Android Love 2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.AndroidLove1_2",
        AssetId: -751988899);

    /// <summary><c>DA_InteractQuest_AndroidLove2_1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractAndroidLove21 { get; } = new(
        Name: "DA_InteractQuest_AndroidLove2_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_AndroidLove2_1",
        DisplayName: "Android Love Ice Cream",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.AndroidLove2_1",
        AssetId: 1616597973);

    /// <summary><c>DA_InteractQuest_ArmoredTransport_SpareKey</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractArmoredTransportSpareKey { get; } = new(
        Name: "DA_InteractQuest_ArmoredTransport_SpareKey",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_ArmoredTransport_SpareKey",
        DisplayName: "Dam Key",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.ArmoredVehicle.SpareKey",
        AssetId: 717047839);

    /// <summary><c>DA_InteractQuest_Bee1_1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBee11 { get; } = new(
        Name: "DA_InteractQuest_Bee1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_Bee1_1",
        DisplayName: "Bees!",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Bee1_1",
        AssetId: -3270181);

    /// <summary><c>DA_InteractQuest_BreachDoor</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBreachDoor { get; } = new(
        Name: "DA_InteractQuest_BreachDoor",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BreachDoor",
        DisplayName: "BreachDoor",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.BreachDoor",
        AssetId: -313425154);

    /// <summary><c>DA_InteractQuest_BuriedCity_Bees</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityBees { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_Bees",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_Bees",
        DisplayName: "Bees",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.Dam.Bees",
        AssetId: -1350234131);

    /// <summary><c>DA_InteractQuest_BuriedCity_Birdman1_1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityBirdman11 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_Birdman1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_Birdman1_1",
        DisplayName: "BuriedCity_Birdman1_1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.Birdman1_1",
        AssetId: -1679343519);

    /// <summary><c>DA_InteractQuest_BuriedCity_Birdman1_2</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityBirdman12 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_Birdman1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_Birdman1_2",
        DisplayName: "BuriedCity_Birdman1_2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.Birdman1_2",
        AssetId: 1545008671);

    /// <summary><c>DA_InteractQuest_BuriedCity_Com_Outpost1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityComOutpost1 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_Com_Outpost1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_Com_Outpost1",
        DisplayName: "BuriedCity_Comm_Outpost1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.EastTower.FuelCell",
        AssetId: -1280832740);

    /// <summary><c>DA_InteractQuest_BuriedCity_DiggingUpDirt</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityDiggingUpDirt { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_DiggingUpDirt",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_DiggingUpDirt",
        DisplayName: "BuriedCity_DiggingUpDirt1_2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity",
        AssetId: 1903782479);

    /// <summary><c>DA_InteractQuest_BuriedCity_EastTower_AntennaTerminal1_2</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityEastTowerAntennaTerminal12 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_EastTower_AntennaTerminal1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_EastTower_AntennaTerminal1_2",
        DisplayName: "BuriedCity_EastTower_AntennaTerminal1_2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.EastTower.AntennaTerminal1_2",
        AssetId: -1808524506);

    /// <summary><c>DA_InteractQuest_BuriedCity_EastTower_PowerCell1_1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityEastTowerPowerCell11 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_EastTower_PowerCell1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_EastTower_PowerCell1_1",
        DisplayName: "BuriedCity_EastTower_Powercell1_1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Area.BuriedCity.EastMainTower.Powercell1_1",
        AssetId: 138427052);

    /// <summary><c>DA_InteractQuest_BuriedCity_EastTower_Switch1_1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityEastTowerSwitch11 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_EastTower_Switch1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_EastTower_Switch1_1",
        DisplayName: "BuriedCity_EastTower_Switch1_1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.EastTower.Switch1_1",
        AssetId: -2014032577);

    /// <summary><c>DA_InteractQuest_BuriedCity_FloodedSolar1_1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityFloodedSolar11 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_FloodedSolar1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_FloodedSolar1_1",
        DisplayName: "BuriedCity_FloodedSolar1_1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.AfterRain1_1",
        AssetId: 1866305756);

    /// <summary><c>DA_InteractQuest_BuriedCity_HighwaySurvivorCamp</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityHighwaySurvivorCamp { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_HighwaySurvivorCamp",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_HighwaySurvivorCamp",
        DisplayName: "BuriedCityHighwaySurvivorCamp",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.HighwaySurvivorCamp",
        AssetId: 644489263);

    /// <summary><c>DA_InteractQuest_BuriedCity_LidarDevice</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityLidarDevice { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_LidarDevice",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_LidarDevice",
        DisplayName: "Lidar Device",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.LidarDevice",
        AssetId: 1708173933);

    /// <summary><c>DA_InteractQuest_BuriedCity_LifeOfPharma1_1</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityLifeOfPharma11 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_LifeOfPharma1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_LifeOfPharma1_1",
        DisplayName: "BuriedCity_LifeOfPharma1_1",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.PiazzaArbusto.LifeOfPharma1_1",
        AssetId: 891945283);

    /// <summary><c>DA_InteractQuest_BuriedCity_LifeOfPharma1_1_Photo</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityLifeOfPharma11Photo { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_LifeOfPharma1_1_Photo",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_LifeOfPharma1_1_Photo",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.PiazzaArbusto.LifeOfPharma1_1.Photo",
        AssetId: 1039844992);

    /// <summary><c>DA_InteractQuest_BuriedCity_LifeOfPharma1_2</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityLifeOfPharma12 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_LifeOfPharma1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_LifeOfPharma1_2",
        DisplayName: "BuriedCity_LifeOfPharma1_2",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.PiazzaArbusto.LifeOfPharma1_2",
        AssetId: -286665755);

    /// <summary><c>DA_InteractQuest_BuriedCity_LifeOfPharma1_2_Photo</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityLifeOfPharma12Photo { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_LifeOfPharma1_2_Photo",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_LifeOfPharma1_2_Photo",
        DisplayName: null,
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.PiazzaArbusto.LifeOfPharma1_2.Photo",
        AssetId: -1233538642);

    /// <summary><c>DA_InteractQuest_BuriedCity_LifeOfPharma1_3</c>.</summary>
    public static OnlineQuestBatchThreeDefinition InteractBuriedCityLifeOfPharma13 { get; } = new(
        Name: "DA_InteractQuest_BuriedCity_LifeOfPharma1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_BuriedCity_LifeOfPharma1_3",
        DisplayName: "BuriedCity_LifeOfPharma1_3",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BuriedCity.PiazzaArbusto.LifeOfPharma1_3",
        AssetId: -1735602742);

    /// <summary>All twenty-five extracted <c>DA_InteractQuest_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<OnlineQuestBatchThreeDefinition> All { get; } = [
        InteractANewTypeOfPlant11,
        InteractANewTypeOfPlant12,
        InteractAWarmPlaceToRestGrave,
        InteractAndroidLove11,
        InteractAndroidLove12,
        InteractAndroidLove21,
        InteractArmoredTransportSpareKey,
        InteractBee11,
        InteractBreachDoor,
        InteractBuriedCityBees,
        InteractBuriedCityBirdman11,
        InteractBuriedCityBirdman12,
        InteractBuriedCityComOutpost1,
        InteractBuriedCityDiggingUpDirt,
        InteractBuriedCityEastTowerAntennaTerminal12,
        InteractBuriedCityEastTowerPowerCell11,
        InteractBuriedCityEastTowerSwitch11,
        InteractBuriedCityFloodedSolar11,
        InteractBuriedCityHighwaySurvivorCamp,
        InteractBuriedCityLidarDevice,
        InteractBuriedCityLifeOfPharma11,
        InteractBuriedCityLifeOfPharma11Photo,
        InteractBuriedCityLifeOfPharma12,
        InteractBuriedCityLifeOfPharma12Photo,
        InteractBuriedCityLifeOfPharma13,
    ];
}
