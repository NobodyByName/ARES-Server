using System.Collections.Immutable;

namespace Ares.Structs.Game.Pings;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_PingInfo_*</c> data asset in core gameplay batch 4.
/// Absent fields (<c>Icon</c>, <c>ObjectTag</c>) and empty <c>Title.Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record PingInfoBatchFourDefinition(
    string Name,
    string DataAssetPackage,
    string TitleNamespace,
    string TitleKey,
    string? TitleSource,
    string? IconPath,
    string? ObjectTag,
    string DialogueTag);

/// <summary>
/// Verified core gameplay ping info definitions (batch 4) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Core/Gameplay/Ping/</c>.
/// All twenty-five assets decoded with <c>schemaStatus: complete</c>.
/// </summary>
public static class CoreGameplayBatchFourCatalog
{
    /// <summary><c>DA_PingInfo_Zipline</c>.</summary>
    public static PingInfoBatchFourDefinition Zipline { get; } = new(
        Name: "DA_PingInfo_Zipline",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Zipline",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_ZIPLINE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Items/Deployables/Zipline/T_UI_Icon_Zipline.T_UI_Icon_Zipline",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Item.Zipline");

    /// <summary><c>DA_PingInfo_WaspHusk</c>.</summary>
    public static PingInfoBatchFourDefinition WaspHusk { get; } = new(
        Name: "DA_PingInfo_WaspHusk",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_WaspHusk",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_WASPHUSK",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Drone_Light.T_UI_Ping_Enemy_Drone_Light",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.LootContainer.WaspHusk");

    /// <summary><c>DA_PingInfo_Wasp</c>.</summary>
    public static PingInfoBatchFourDefinition Wasp { get; } = new(
        Name: "DA_PingInfo_Wasp",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Wasp",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_WASP_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Drone_Light.T_UI_Ping_Enemy_Drone_Light",
        ObjectTag: "Enemy.Assault.Light.Flying.Drone",
        DialogueTag: "DialogueBucketParameter.Enemy.LightDrone");

    /// <summary><c>DA_PingInfo_Turret</c>.</summary>
    public static PingInfoBatchFourDefinition Turret { get; } = new(
        Name: "DA_PingInfo_Turret",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Turret",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_TURRET_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Turret.T_UI_Ping_Enemy_Turret",
        ObjectTag: "Enemy.Assault",
        DialogueTag: "DialogueBucketParameter.Enemy.Turret");

    /// <summary><c>DA_PingInfo_TubeRequestTerminal</c>.</summary>
    public static PingInfoBatchFourDefinition TubeRequestTerminal { get; } = new(
        Name: "DA_PingInfo_TubeRequestTerminal",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_TubeRequestTerminal",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_TUBEREQUESTTERMINAL",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Supply-Station.T_UI_Icon_Map_Supply-Station",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.CapsuleRequest");

    /// <summary><c>DA_PingInfo_TubeDeliveryStation</c>.</summary>
    public static PingInfoBatchFourDefinition TubeDeliveryStation { get; } = new(
        Name: "DA_PingInfo_TubeDeliveryStation",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_TubeDeliveryStation",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_TUBEDELIVERYTERMINAL",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Supply-Station.T_UI_Icon_Map_Supply-Station",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.CapsuleDelivery");

    /// <summary><c>DA_PingInfo_Tick</c>.</summary>
    public static PingInfoBatchFourDefinition Tick { get; } = new(
        Name: "DA_PingInfo_Tick",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Tick",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_TICKBOT_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Tick.T_UI_Ping_Enemy_Tick",
        ObjectTag: "Enemy.Immobilizer.Light.Ground.Crab",
        DialogueTag: "DialogueBucketParameter.Enemy.TickBot");

    /// <summary><c>DA_PingInfo_ThermalRock</c>.</summary>
    public static PingInfoBatchFourDefinition ThermalRock { get; } = new(
        Name: "DA_PingInfo_ThermalRock",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ThermalRock",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECTS_THERMAL_ROCK",
        TitleSource: null,
        IconPath: null,
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.ThermalRock");

    /// <summary><c>DA_PingInfo_Tarragon</c>.</summary>
    public static PingInfoBatchFourDefinition Tarragon { get; } = new(
        Name: "DA_PingInfo_Tarragon",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Tarragon",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_TARRAGON",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Tarragon.T_UI_Ping_Enemy_Tarragon",
        ObjectTag: "Enemy.Assault.Elite.Ground",
        DialogueTag: "DialogueBucketParameter.Enemy.Tarragon");

    /// <summary><c>DA_PingInfo_SupplyDrop</c>.</summary>
    public static PingInfoBatchFourDefinition SupplyDrop { get; } = new(
        Name: "DA_PingInfo_SupplyDrop",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_SupplyDrop",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_SUPPLYDROP",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Event-Raider-Supply.T_UI_Icon_Event-Raider-Supply",
        ObjectTag: "SupplyCrate",
        DialogueTag: "DialogueBucketParameter.Object.SupplyDrop");

    /// <summary><c>DA_PingInfo_SupplyCallStationFlare</c>.</summary>
    public static PingInfoBatchFourDefinition SupplyCallStationFlare { get; } = new(
        Name: "DA_PingInfo_SupplyCallStationFlare",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_SupplyCallStationFlare",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_SUPPLYFLARE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Character_Class_Damagedealer.T_UI_Icon_System_Character_Class_Damagedealer",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.Flare");

    /// <summary><c>DA_PingInfo_SupplyCallStation</c>.</summary>
    public static PingInfoBatchFourDefinition SupplyCallStation { get; } = new(
        Name: "DA_PingInfo_SupplyCallStation",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_SupplyCallStation",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_SUPPLYCALLSTATION",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Supply-Station.T_UI_Icon_Map_Supply-Station",
        ObjectTag: "WorldItem.RechargeStation.PayloadStation",
        DialogueTag: "DialogueBucketParameter.Object.SupplyCallStation");

    /// <summary><c>DA_PingInfo_StrongRoom_MultiPowerStation</c>.</summary>
    public static PingInfoBatchFourDefinition StrongRoomMultiPowerStation { get; } = new(
        Name: "DA_PingInfo_StrongRoom_MultiPowerStation",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_StrongRoom_MultiPowerStation",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_MULTIPOWERSTATION_CARRYABLE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Loot-Electrical.T_UI_Icon_Loot-Electrical",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.AccessCapacitor");

    /// <summary><c>DA_PingInfo_StrongRoom_MultiPowerRack_01</c>.</summary>
    public static PingInfoBatchFourDefinition StrongRoomMultiPowerRack01 { get; } = new(
        Name: "DA_PingInfo_StrongRoom_MultiPowerRack_01",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_StrongRoom_MultiPowerRack_01",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_MULTIPOWERRACK",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Loot-Electrical.T_UI_Icon_Loot-Electrical",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.AccessCapacitorRack");

    /// <summary><c>DA_PingInfo_Spearmint</c>.</summary>
    public static PingInfoBatchFourDefinition Spearmint { get; } = new(
        Name: "DA_PingInfo_Spearmint",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Spearmint",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_SPEARMINT_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Spearmint.T_UI_Ping_Enemy_Spearmint",
        ObjectTag: "Enemy.Boss.Large",
        DialogueTag: "DialogueBucketParameter.Enemy.Boss.Baron.Spearmint");

    /// <summary><c>DA_PingInfo_Snitch</c>.</summary>
    public static PingInfoBatchFourDefinition Snitch { get; } = new(
        Name: "DA_PingInfo_Snitch",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Snitch",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_SNITCHBOT_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Drone_Scout.T_UI_Ping_Enemy_Drone_Scout",
        ObjectTag: "Enemy.Scout.Light.Flying.Drone",
        DialogueTag: "DialogueBucketParameter.Enemy.SnitchBot");

    /// <summary><c>DA_PingInfo_Shredder</c>.</summary>
    public static PingInfoBatchFourDefinition Shredder { get; } = new(
        Name: "DA_PingInfo_Shredder",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Shredder",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_RUNNER",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_Enemy_Shredder.T_UI_Ping_Enemy_Shredder",
        ObjectTag: "Enemy.Assault.Heavy.Ground",
        DialogueTag: "DialogueBucketParameter.Enemy.Shredder");

    /// <summary><c>DA_PingInfo_Sentinel</c>.</summary>
    public static PingInfoBatchFourDefinition Sentinel { get; } = new(
        Name: "DA_PingInfo_Sentinel",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Sentinel",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_SNIPER_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Sniper.T_UI_Ping_Enemy_Sniper",
        ObjectTag: "Enemy.Assault",
        DialogueTag: "DialogueBucketParameter.Enemy.Sentinel");

    /// <summary><c>DA_PingInfo_SecurityScan</c>.</summary>
    public static PingInfoBatchFourDefinition SecurityScan { get; } = new(
        Name: "DA_PingInfo_SecurityScan",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_SecurityScan",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_SOUNDTRAP_SCANNER",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_MetalDetector.T_UI_Ping_MetalDetector",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.SecurityGate");

    /// <summary><c>DA_PingInfo_Rollbot</c>.</summary>
    public static PingInfoBatchFourDefinition Rollbot { get; } = new(
        Name: "DA_PingInfo_Rollbot",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Rollbot",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_ROLLBOT_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Rollbot.T_UI_Ping_Enemy_Rollbot",
        ObjectTag: "Enemy.Assault.Light.Ground.Rollbot",
        DialogueTag: "DialogueBucketParameter.Enemy.RollBot");

    /// <summary><c>DA_PingInfo_RocketeerHusk</c>.</summary>
    public static PingInfoBatchFourDefinition RocketeerHusk { get; } = new(
        Name: "DA_PingInfo_RocketeerHusk",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_RocketeerHusk",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_ROCKETEERHUSK",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Drone_Heavy.T_UI_Ping_Enemy_Drone_Heavy",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.LootContainer.RocketeerHusk");

    /// <summary><c>DA_PingInfo_Rocketeer</c>.</summary>
    public static PingInfoBatchFourDefinition Rocketeer { get; } = new(
        Name: "DA_PingInfo_Rocketeer",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Rocketeer",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_ROCKETEER_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Drone_Heavy.T_UI_Ping_Enemy_Drone_Heavy",
        ObjectTag: "Enemy.Assault.Heavy.Flying.Drone",
        DialogueTag: "DialogueBucketParameter.Enemy.HeavyDrone.Missile");

    /// <summary><c>DA_PingInfo_RedirectionTransmitterPanel</c>.</summary>
    public static PingInfoBatchFourDefinition RedirectionTransmitterPanel { get; } = new(
        Name: "DA_PingInfo_RedirectionTransmitterPanel",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_RedirectionTransmitterPanel",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Location_FrozenTrail.ST_Location_FrozenTrail",
        TitleKey: "ID_LOCATION_FROZENTRAIL_CALIBRATIONPOINT",
        TitleSource: null,
        IconPath: null,
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.CollectorBeaconSocket");

    /// <summary><c>DA_PingInfo_RedirectionTransmitterDropDebris</c>.</summary>
    public static PingInfoBatchFourDefinition RedirectionTransmitterDropDebris { get; } = new(
        Name: "DA_PingInfo_RedirectionTransmitterDropDebris",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_RedirectionTransmitterDropDebris",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_HARVESTERPAYLOAD_WRECKED_ALT1",
        TitleSource: null,
        IconPath: null,
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.WreckedCollectorPayload");

    /// <summary><c>DA_PingInfo_RedirectionTransmitterDrop</c>.</summary>
    public static PingInfoBatchFourDefinition RedirectionTransmitterDrop { get; } = new(
        Name: "DA_PingInfo_RedirectionTransmitterDrop",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_RedirectionTransmitterDrop",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Map.ST_Map",
        TitleKey: "ID_MARKER_ARC_PAYLOAD_DROP",
        TitleSource: null,
        IconPath: null,
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.CollectorPayload");

    /// <summary>All twenty-five extracted <c>DA_PingInfo_*</c> definitions in core gameplay batch 4.</summary>
    public static ImmutableArray<PingInfoBatchFourDefinition> All { get; } = [
        Zipline,
        WaspHusk,
        Wasp,
        Turret,
        TubeRequestTerminal,
        TubeDeliveryStation,
        Tick,
        ThermalRock,
        Tarragon,
        SupplyDrop,
        SupplyCallStationFlare,
        SupplyCallStation,
        StrongRoomMultiPowerStation,
        StrongRoomMultiPowerRack01,
        Spearmint,
        Snitch,
        Shredder,
        Sentinel,
        SecurityScan,
        Rollbot,
        RocketeerHusk,
        Rocketeer,
        RedirectionTransmitterPanel,
        RedirectionTransmitterDropDebris,
        RedirectionTransmitterDrop,
    ];
}
