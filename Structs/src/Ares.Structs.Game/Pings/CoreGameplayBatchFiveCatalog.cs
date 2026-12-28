using System.Collections.Immutable;

namespace Ares.Structs.Game.Pings;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_PingInfo_*</c> data asset in core gameplay batch 5.
/// Absent <c>ObjectTag</c> fields and empty <c>Title.Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record PingInfoBatchFiveDefinition(
    string Name,
    string DataAssetPackage,
    string TitleNamespace,
    string TitleKey,
    string? TitleSource,
    string IconPath,
    string? ObjectTag,
    string DialogueTag);

/// <summary>
/// Verified core gameplay ping info definitions (batch 5) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Core/Gameplay/Ping/</c>.
/// All twenty-five assets decoded with <c>schemaStatus: complete</c>.
/// </summary>
public static class CoreGameplayBatchFiveCatalog
{
    /// <summary><c>DA_PingInfo_Container_WeaponCase</c>.</summary>
    public static PingInfoBatchFiveDefinition ContainerWeaponCase { get; } = new(
        Name: "DA_PingInfo_Container_WeaponCase",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_WeaponCase",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_CONTAINER_WEAPONCASE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_LootingHere.T_UI_Ping_LootingHere",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.LootContainer.WeaponCase");

    /// <summary><c>DA_PingInfo_CrashedARCProbe</c>.</summary>
    public static PingInfoBatchFiveDefinition CrashedArcProbe { get; } = new(
        Name: "DA_PingInfo_CrashedARCProbe",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_CrashedARCProbe",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_CRASHEDARCPROBE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Event-ARC-Probe.T_UI_Icon_Event-ARC-Probe",
        ObjectTag: "WorldItem.SpacerTech.Beacon",
        DialogueTag: "DialogueBucketParameter.Object.LootContainer.ARCProbe");

    /// <summary><c>DA_PingInfo_DeadPlayerCharacter</c>.</summary>
    public static PingInfoBatchFiveDefinition DeadPlayerCharacter { get; } = new(
        Name: "DA_PingInfo_DeadPlayerCharacter",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_DeadPlayerCharacter",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Ping.ST_Ping",
        TitleKey: "ID_PING_PLAYER",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_DeadPlayer.T_UI_Ping_DeadPlayer",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Enemy.Raider");

    /// <summary><c>DA_PingInfo_Deforester</c>.</summary>
    public static PingInfoBatchFiveDefinition Deforester { get; } = new(
        Name: "DA_PingInfo_Deforester",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Deforester",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_DEFORESTERHUSK",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Objective_EnemyBoss.T_UI_Icon_System_Objective_EnemyBoss",
        ObjectTag: "Loot.Activity.DeforesterHusk",
        DialogueTag: "DialogueBucketParameter.Object.Deforester");

    /// <summary><c>DA_PingInfo_Door</c>.</summary>
    public static PingInfoBatchFiveDefinition Door { get; } = new(
        Name: "DA_PingInfo_Door",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Door",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_DOOR",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_Door.T_UI_Ping_Door",
        ObjectTag: "Door",
        DialogueTag: "DialogueBucketParameter.Object.Door");

    /// <summary><c>DA_PingInfo_DownloadConsole</c>.</summary>
    public static PingInfoBatchFiveDefinition DownloadConsole { get; } = new(
        Name: "DA_PingInfo_DownloadConsole",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_DownloadConsole",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECTS_DOWNLOADCONSOLE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Supply-Station.T_UI_Icon_Map_Supply-Station",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.Console");

    /// <summary><c>DA_PingInfo_DropOffStation</c>.</summary>
    public static PingInfoBatchFiveDefinition DropOffStation { get; } = new(
        Name: "DA_PingInfo_DropOffStation",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_DropOffStation",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECTS_DROPOFF",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Supply-Station.T_UI_Icon_Map_Supply-Station",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.DropOffStation");

    /// <summary><c>DA_PingInfo_DummyRaider</c>.</summary>
    public static PingInfoBatchFiveDefinition DummyRaider { get; } = new(
        Name: "DA_PingInfo_DummyRaider",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_DummyRaider",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_DUMMY_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_Dummy.T_UI_Ping_Dummy",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.TargetDummy");

    /// <summary><c>DA_PingInfo_DummyWasp</c>.</summary>
    public static PingInfoBatchFiveDefinition DummyWasp { get; } = new(
        Name: "DA_PingInfo_DummyWasp",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_DummyWasp",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_DUMMY_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Drone_Light.T_UI_Ping_Enemy_Drone_Light",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.TargetDummy");

    /// <summary><c>DA_PingInfo_EliteDrone_Flamethrower</c>.</summary>
    public static PingInfoBatchFiveDefinition EliteDroneFlamethrower { get; } = new(
        Name: "DA_PingInfo_EliteDrone_Flamethrower",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_EliteDrone_Flamethrower",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_HORNETFLAMETHROWER_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Hornet_Flame.T_UI_Ping_Enemy_Hornet_Flame",
        ObjectTag: "Enemy.Assault.Light.Flying.Drone",
        DialogueTag: "DialogueBucketParameter.Enemy.Firefly");

    /// <summary><c>DA_PingInfo_EnemyCourier</c>.</summary>
    public static PingInfoBatchFiveDefinition EnemyCourier { get; } = new(
        Name: "DA_PingInfo_EnemyCourier",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_EnemyCourier",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_FRIGATECOURIER",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Courier.T_UI_Ping_Enemy_Courier",
        ObjectTag: "Enemy.Courier.Taxi",
        DialogueTag: "DialogueBucketParameter.Enemy.Reclaimer");

    /// <summary><c>DA_PingInfo_Extractor</c>.</summary>
    public static PingInfoBatchFiveDefinition Extractor { get; } = new(
        Name: "DA_PingInfo_Extractor",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Extractor",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_EXTRACTOR",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Extractor.T_UI_Ping_Enemy_Extractor",
        ObjectTag: "WorldItem.SpacerTech.Beacon",
        DialogueTag: "DialogueBucketParameter.Enemy.Extractor");

    /// <summary><c>DA_PingInfo_FiltrationSystem</c>.</summary>
    public static PingInfoBatchFiveDefinition FiltrationSystem { get; } = new(
        Name: "DA_PingInfo_FiltrationSystem",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_FiltrationSystem",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_FILTRATIONSYSTEM",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.FiltrationSystem");

    /// <summary><c>DA_PingInfo_Fireball</c>.</summary>
    public static PingInfoBatchFiveDefinition Fireball { get; } = new(
        Name: "DA_PingInfo_Fireball",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Fireball",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_FIREBALL_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Fireball.T_UI_Ping_Enemy_Fireball",
        ObjectTag: "Enemy.Assault.Light.Ground.Rollbot",
        DialogueTag: "DialogueBucketParameter.Enemy.Fireball");

    /// <summary><c>DA_PingInfo_FirstWaveRaiderCache</c>.</summary>
    public static PingInfoBatchFiveDefinition FirstWaveRaiderCache { get; } = new(
        Name: "DA_PingInfo_FirstWaveRaiderCache",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_FirstWaveRaiderCache",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_FIRSTWAVERAIDERCACHE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Raider-Cache.T_UI_Icon_Map_Raider-Cache",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.LootContainer.FirstWaveCache");

    /// <summary><c>DA_PingInfo_FlushingTerminal</c>.</summary>
    public static PingInfoBatchFiveDefinition FlushingTerminal { get; } = new(
        Name: "DA_PingInfo_FlushingTerminal",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_FlushingTerminal",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_FLUSHINGTERMINAL",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.FlushingTerminal");

    /// <summary><c>DA_PingInfo_Frigate</c>.</summary>
    public static PingInfoBatchFiveDefinition Frigate { get; } = new(
        Name: "DA_PingInfo_Frigate",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Frigate",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_FRIGATE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Frigate.T_UI_Ping_Enemy_Frigate",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Enemy.Boss.Frigate");

    /// <summary><c>DA_PingInfo_FruitBasket</c>.</summary>
    public static PingInfoBatchFiveDefinition FruitBasket { get; } = new(
        Name: "DA_PingInfo_FruitBasket",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_FruitBasket",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_CONTAINER_FRUITBASKET",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Loot-Nature.T_UI_Icon_Loot-Nature",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.FruitBasket");

    /// <summary><c>DA_PingInfo_FuelCell</c>.</summary>
    public static PingInfoBatchFiveDefinition FuelCell { get; } = new(
        Name: "DA_PingInfo_FuelCell",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_FuelCell",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_FUELCELL",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_FuelCell.T_UI_Ping_FuelCell",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.FuelCell");

    /// <summary><c>DA_PingInfo_FusionCore</c>.</summary>
    public static PingInfoBatchFiveDefinition FusionCore { get; } = new(
        Name: "DA_PingInfo_FusionCore",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_FusionCore",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_FUSIONCORE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_FusionCore.T_UI_Ping_FusionCore",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.FusionCore");

    /// <summary><c>DA_PingInfo_Generator</c>.</summary>
    public static PingInfoBatchFiveDefinition Generator { get; } = new(
        Name: "DA_PingInfo_Generator",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Generator",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECTS_GENERATOR",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Loot-Electrical.T_UI_Icon_Loot-Electrical",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Object.Generator");

    /// <summary><c>DA_PingInfo_Harvester</c> (preserves exact cooked spelling <c>T_IconHarverster</c>).</summary>
    public static PingInfoBatchFiveDefinition Harvester { get; } = new(
        Name: "DA_PingInfo_Harvester",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Harvester",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
        TitleKey: "ID_WORLDOBJECT_HARVESTER",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster",
        ObjectTag: "Loot.Activity.Harvester",
        DialogueTag: "DialogueBucketParameter.Enemy.Harvester");

    /// <summary><c>DA_PingInfo_HeavyDrone_Laser</c>.</summary>
    public static PingInfoBatchFiveDefinition HeavyDroneLaser { get; } = new(
        Name: "DA_PingInfo_HeavyDrone_Laser",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_HeavyDrone_Laser",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_LASERROCKETEER_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Rocketeer_Laser.T_UI_Ping_Enemy_Rocketeer_Laser",
        ObjectTag: "Enemy.Assault.Heavy.Flying.Drone",
        DialogueTag: "DialogueBucketParameter.Enemy.HeavyDrone.Laser");

    /// <summary><c>DA_PingInfo_Hornet</c>.</summary>
    public static PingInfoBatchFiveDefinition Hornet { get; } = new(
        Name: "DA_PingInfo_Hornet",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Hornet",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_HORNET_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Enemy_Drone_Hornet.T_UI_Enemy_Drone_Hornet",
        ObjectTag: "Enemy.Assault.Light.Flying.Drone",
        DialogueTag: "DialogueBucketParameter.Enemy.Hornet");

    /// <summary><c>DA_PingInfo_Kebab</c>.</summary>
    public static PingInfoBatchFiveDefinition Kebab { get; } = new(
        Name: "DA_PingInfo_Kebab",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Kebab",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
        TitleKey: "ID_ENEMY_KEBAB_NAME",
        TitleSource: null,
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Kebab.T_UI_Ping_Enemy_Kebab",
        ObjectTag: null,
        DialogueTag: "DialogueBucketParameter.Enemy.Hydra");

    /// <summary>All twenty-five extracted <c>DA_PingInfo_*</c> definitions in core gameplay batch 5.</summary>
    public static ImmutableArray<PingInfoBatchFiveDefinition> All { get; } = [
        ContainerWeaponCase,
        CrashedArcProbe,
        DeadPlayerCharacter,
        Deforester,
        Door,
        DownloadConsole,
        DropOffStation,
        DummyRaider,
        DummyWasp,
        EliteDroneFlamethrower,
        EnemyCourier,
        Extractor,
        FiltrationSystem,
        Fireball,
        FirstWaveRaiderCache,
        FlushingTerminal,
        Frigate,
        FruitBasket,
        FuelCell,
        FusionCore,
        Generator,
        Harvester,
        HeavyDroneLaser,
        Hornet,
        Kebab,
    ];
}
