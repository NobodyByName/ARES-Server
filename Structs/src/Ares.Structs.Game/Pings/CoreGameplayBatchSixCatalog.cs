using System.Collections.Immutable;

namespace Ares.Structs.Game.Pings;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_PingInfo_*</c> data asset in core gameplay batch 6.
/// Absent fields (<c>Icon</c>, <c>ObjectTag</c>) and empty <c>Title.Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record PingInfoBatchSixDefinition(
    string Name,
    string DataAssetPackage,
    string TitleNamespace,
    string TitleKey,
    string? TitleSource,
    string? IconPath,
    string? ObjectTag,
    string DialogueTag);

/// <summary>
/// Verified core gameplay ping info definitions (batch 6) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Core/Gameplay/Ping/</c>.
/// All twenty-five assets decoded with <c>schemaStatus: complete</c>.
/// </summary>
public static class CoreGameplayBatchSixCatalog
{
    /// <summary><c>DA_PingInfo_RedirectionTransmitterDeployed</c>.</summary>
    public static PingInfoBatchSixDefinition RedirectionTransmitterDeployed { get; } = new(
        Name: "DA_PingInfo_RedirectionTransmitterDeployed",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_RedirectionTransmitterDeployed",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage",
        TitleKey: "ID_ITEMNAMES_SALVAGE_CALIBRATED_TRANSMITTER",
        TitleSource: null,
        IconPath: null,
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.DeployedCollectorBeacon");

    /// <summary><c>DA_PingInfo_RechargeableBattery</c>.</summary>
    public static PingInfoBatchSixDefinition RechargeableBattery { get; } = new(
        Name: "DA_PingInfo_RechargeableBattery",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_RechargeableBattery",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        TitleKey: "ID_ITEMNAMES_RECHARGEABLE_BATTEWRY",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Generator.T_UI_Icon_System_Generator",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.RechargeableBattery");

    /// <summary><c>DA_PingInfo_RechargeStation</c>.</summary>
    public static PingInfoBatchSixDefinition RechargeStation { get; } = new(
        Name: "DA_PingInfo_RechargeStation",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_RechargeStation",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECTS_RECHARGE_STATION",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Generator.T_UI_Icon_System_Generator",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.RechargeStation");

    /// <summary><c>DA_PingInfo_RaiderFlare</c>.</summary>
    public static PingInfoBatchSixDefinition RaiderFlare { get; } = new(
        Name: "DA_PingInfo_RaiderFlare",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_RaiderFlare",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_RAIDERFLARE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Character_Class_Damagedealer.T_UI_Icon_System_Character_Class_Damagedealer",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.RaiderFlare");

    /// <summary><c>DA_PingInfo_RaiderCache</c>.</summary>
    public static PingInfoBatchSixDefinition RaiderCache { get; } = new(
        Name: "DA_PingInfo_RaiderCache",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_RaiderCache",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_RAIDERCACHE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Raider-Cache.T_UI_Icon_Map_Raider-Cache",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.LootContainer.RaiderCache");

    /// <summary><c>DA_PingInfo_Quest_PrototypeBattery_Charged</c>.</summary>
    public static PingInfoBatchSixDefinition QuestPrototypeBatteryCharged { get; } = new(
        Name: "DA_PingInfo_Quest_PrototypeBattery_Charged",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Quest_PrototypeBattery_Charged",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_CHARGEDBATTERYPROTOTYPE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_FuelCell.T_UI_Ping_FuelCell",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Item.ChargedBatteryPrototype");

    /// <summary><c>DA_PingInfo_Quest_PrototypeBattery</c>.</summary>
    public static PingInfoBatchSixDefinition QuestPrototypeBattery { get; } = new(
        Name: "DA_PingInfo_Quest_PrototypeBattery",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Quest_PrototypeBattery",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_BATTERYPROTOTYPE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_FuelCell.T_UI_Ping_FuelCell",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Item.BatteryPrototype");

    /// <summary><c>DA_PingInfo_QuestObjective_WithAView</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveWithAView { get; } = new(
        Name: "DA_PingInfo_QuestObjective_WithAView",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_WithAView",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECTS_SERVER_SWITCH",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Item.ServerSwitch");

    /// <summary><c>DA_PingInfo_QuestObjective_Trailmarker</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveTrailmarker { get; } = new(
        Name: "DA_PingInfo_QuestObjective_Trailmarker",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_Trailmarker",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECTS_TRAIL_MARKER",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.TrailMarker");

    /// <summary><c>DA_PingInfo_QuestObjective_Skybucket_Prototype</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveSkybucketPrototype { get; } = new(
        Name: "DA_PingInfo_QuestObjective_Skybucket_Prototype",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_Skybucket_Prototype",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_SKYBUCKET_PROTOTYPE_ALT1",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.GondolaPrototype");

    /// <summary><c>DA_PingInfo_QuestObjective_SecurityTerminal</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveSecurityTerminal { get; } = new(
        Name: "DA_PingInfo_QuestObjective_SecurityTerminal",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_SecurityTerminal",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_SECURITYTERMINAL",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.SecurityTerminal");

    /// <summary><c>DA_PingInfo_QuestObjective_Safe</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveSafe { get; } = new(
        Name: "DA_PingInfo_QuestObjective_Safe",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_Safe",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_SAFE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.Safe");

    /// <summary><c>DA_PingInfo_QuestObjective_PreciousCrate</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectivePreciousCrate { get; } = new(
        Name: "DA_PingInfo_QuestObjective_PreciousCrate",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_PreciousCrate",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_CARGOCRATE_ALT1",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.PreciousCargoCrate");

    /// <summary><c>DA_PingInfo_QuestObjective_PaperBox</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectivePaperBox { get; } = new(
        Name: "DA_PingInfo_QuestObjective_PaperBox",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_PaperBox",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_MYSTERIOUSPAPERBOX",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.MysteriousPaperBox");

    /// <summary><c>DA_PingInfo_QuestObjective_MusicPlayer</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveMusicPlayer { get; } = new(
        Name: "DA_PingInfo_QuestObjective_MusicPlayer",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_MusicPlayer",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_MUSICPLAYER",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.MusicPlayer");

    /// <summary><c>DA_PingInfo_QuestObjective_FieldRadio</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveFieldRadio { get; } = new(
        Name: "DA_PingInfo_QuestObjective_FieldRadio",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_FieldRadio",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_FIELDRADIO",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.FieldRadio");

    /// <summary><c>DA_PingInfo_QuestObjective_EmergencySiren</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveEmergencySiren { get; } = new(
        Name: "DA_PingInfo_QuestObjective_EmergencySiren",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_EmergencySiren",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_EMERGENCYSIREN",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.EmergencySiren");

    /// <summary><c>DA_PingInfo_QuestObjective_DodgersStash</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveDodgersStash { get; } = new(
        Name: "DA_PingInfo_QuestObjective_DodgersStash",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_DodgersStash",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_DODGERSSTASH",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.DodgersStash");

    /// <summary><c>DA_PingInfo_QuestObjective_DodgersBackpack</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveDodgersBackpack { get; } = new(
        Name: "DA_PingInfo_QuestObjective_DodgersBackpack",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_DodgersBackpack",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_DODGERSBACKPACK",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.DodgersBackpack");

    /// <summary><c>DA_PingInfo_QuestObjective_CrashedPayload</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveCrashedPayload { get; } = new(
        Name: "DA_PingInfo_QuestObjective_CrashedPayload",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_CrashedPayload",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_HARVESTERPAYLOAD_BURIED",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.BuriedPayload");

    /// <summary><c>DA_PingInfo_QuestObjective_ComputerTerminal</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveComputerTerminal { get; } = new(
        Name: "DA_PingInfo_QuestObjective_ComputerTerminal",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_ComputerTerminal",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_COMPUTERTERMINAL",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.ComputerTerminal");

    /// <summary><c>DA_PingInfo_QuestObjective_CombatSupplies</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveCombatSupplies { get; } = new(
        Name: "DA_PingInfo_QuestObjective_CombatSupplies",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_CombatSupplies",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECTS_COMBAT_SUPPLIES",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Quest.CombatSupplies");

    /// <summary><c>DA_PingInfo_QuestObjective_CardPrinter</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveCardPrinter { get; } = new(
        Name: "DA_PingInfo_QuestObjective_CardPrinter",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_CardPrinter",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_ACCESSCARDPRINTER",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.AccessCardPrinter");

    /// <summary><c>DA_PingInfo_QuestObjective_BioSuite</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveBioSuite { get; } = new(
        Name: "DA_PingInfo_QuestObjective_BioSuite",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_BioSuite",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_BIOSUITE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.BioSuit");

    /// <summary><c>DA_PingInfo_QuestObjective_BatteryChargeStation</c>.</summary>
    public static PingInfoBatchSixDefinition QuestObjectiveBatteryChargeStation { get; } = new(
        Name: "DA_PingInfo_QuestObjective_BatteryChargeStation",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective_BatteryChargeStation",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_INDUSTRIALRECHARGER",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.IndustrialRecharger");

    /// <summary>All twenty-five extracted <c>DA_PingInfo_*</c> definitions in core gameplay batch 6.</summary>
    public static ImmutableArray<PingInfoBatchSixDefinition> All { get; } = [
        RedirectionTransmitterDeployed,
        RechargeableBattery,
        RechargeStation,
        RaiderFlare,
        RaiderCache,
        QuestPrototypeBatteryCharged,
        QuestPrototypeBattery,
        QuestObjectiveWithAView,
        QuestObjectiveTrailmarker,
        QuestObjectiveSkybucketPrototype,
        QuestObjectiveSecurityTerminal,
        QuestObjectiveSafe,
        QuestObjectivePreciousCrate,
        QuestObjectivePaperBox,
        QuestObjectiveMusicPlayer,
        QuestObjectiveFieldRadio,
        QuestObjectiveEmergencySiren,
        QuestObjectiveDodgersStash,
        QuestObjectiveDodgersBackpack,
        QuestObjectiveCrashedPayload,
        QuestObjectiveComputerTerminal,
        QuestObjectiveCombatSupplies,
        QuestObjectiveCardPrinter,
        QuestObjectiveBioSuite,
        QuestObjectiveBatteryChargeStation,
    ];
}
