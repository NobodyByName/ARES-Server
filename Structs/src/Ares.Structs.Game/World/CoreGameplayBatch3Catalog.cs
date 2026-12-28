using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>String-table reference extracted from a core gameplay data asset.</summary>
/// <param name="Namespace">String table namespace path.</param>
/// <param name="Key">String table entry key.</param>
public sealed record CoreGameplayBatch3StringTableEntry(
    string Namespace,
    string Key);

/// <summary>Verified cooked properties for a <c>DA_ExtractionPoint_*</c> asset in core gameplay batch 3.</summary>
public sealed record CoreGameplayBatch3ExtractionPointEntry(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string SchemaStatus,
    CoreGameplayBatch3StringTableEntry TitleText,
    CoreGameplayBatch3StringTableEntry DescriptiveText,
    string DialogueTag);

/// <summary>
/// Verified cooked properties for a <c>DA_PingInfo_*</c> asset in core gameplay batch 3.
/// Absent <c>ObjectTag</c> values remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CoreGameplayBatch3PingInfoEntry(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string SchemaStatus,
    CoreGameplayBatch3StringTableEntry Title,
    string IconPath,
    string? ObjectTag,
    string DialogueTag);

/// <summary>
/// Verified batch 3 catalog of 25 extracted <c>DA_*</c> assets under <c>/Game/Pioneer/Core/Gameplay/</c>
/// from <c>next-batch-core-gameplay-3.json</c> (Arc Raiders 2.3.0, UE 5.7.4, CL1438640):
/// 4 <c>DA_ExtractionPoint_*</c> entries and 21 <c>DA_PingInfo_*</c> entries.
/// </summary>
public static class CoreGameplayBatch3Catalog
{
    public const int TotalPackageCount = 25;

    public static ImmutableArray<CoreGameplayBatch3ExtractionPointEntry> ExtractionPoints { get; } =
    [
        new(
            AssetName: "DA_ExtractionPoint_TBG_HatchVillage",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TBG_HatchVillage",
            ExportPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TBG_HatchVillage.DA_ExtractionPoint_TBG_HatchVillage",
            ExportClass: "ScriptImport:479ae48fbc2ac77",
            SerialSize: 141,
            SchemaStatus: "complete",
            TitleText: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
                Key: "ID_EXTRACTIONPOINTS_BLUEGATE_VILLAGEHATCH"),
            DescriptiveText: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
                Key: "ID_EXTRACTIONPOINTS_BLUEGATE_VILLAGEHATCH_DESC"),
            DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Lucky"),
        new(
            AssetName: "DA_ExtractionPoint_TrainStation",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TrainStation",
            ExportPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TrainStation.DA_ExtractionPoint_TrainStation",
            ExportClass: "ScriptImport:479ae48fbc2ac77",
            SerialSize: 111,
            SchemaStatus: "complete",
            TitleText: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
                Key: "BURIEDCITY_TRAINSTATION_TITLE"),
            DescriptiveText: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
                Key: "BURIEDCITY_TRAINSTATION_DESC"),
            DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.TrainStation"),
        new(
            AssetName: "DA_ExtractionPoint_TrenchEast",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TrenchEast",
            ExportPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TrenchEast.DA_ExtractionPoint_TrenchEast",
            ExportClass: "ScriptImport:479ae48fbc2ac77",
            SerialSize: 107,
            SchemaStatus: "complete",
            TitleText: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
                Key: "SPACEPORT_TRENCH_EAST_TITLE"),
            DescriptiveText: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
                Key: "SPACEPORT_TRENCH_EAST_DESC"),
            DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.TrenchEast"),
        new(
            AssetName: "DA_ExtractionPoint_TrenchWest",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TrenchWest",
            ExportPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TrenchWest.DA_ExtractionPoint_TrenchWest",
            ExportClass: "ScriptImport:479ae48fbc2ac77",
            SerialSize: 107,
            SchemaStatus: "complete",
            TitleText: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
                Key: "SPACEPORT_TRENCH_WEST_TITLE"),
            DescriptiveText: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
                Key: "SPACEPORT_TRENCH_WEST_DESC"),
            DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.TrenchWest"),
    ];

    public static ImmutableArray<CoreGameplayBatch3PingInfoEntry> PingInfos { get; } =
    [
        new(
            AssetName: "DA_PingInfo_ARCCourier",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ARCCourier",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ARCCourier.DA_PingInfo_ARCCourier",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 81,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_ARCCOURIER"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Arc-Wreckage.T_UI_Icon_Map_Arc-Wreckage",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.LootContainer.ARCCourier"),
        new(
            AssetName: "DA_PingInfo_ARCProbe",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ARCProbe",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ARCProbe.DA_PingInfo_ARCProbe",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 87,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_ARCPROBE"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Event-ARC-Probe.T_UI_Icon_Event-ARC-Probe",
            ObjectTag: "WorldItem.SpacerTech.Beacon",
            DialogueTag: "DialogueBucketParameter.Object.LootContainer.ARCProbe"),
        new(
            AssetName: "DA_PingInfo_Android",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Android",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Android.DA_PingInfo_Android",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 88,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_SOUNDTRAP_DROID_2"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Loot-Electrical.T_UI_Icon_Loot-Electrical",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.Android"),
        new(
            AssetName: "DA_PingInfo_BaronHusk",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_BaronHusk",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_BaronHusk.DA_PingInfo_BaronHusk",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 88,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_BARONHUSK"),
            IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_BaronHusk.T_UI_Ping_Enemy_BaronHusk",
            ObjectTag: "WorldItem.SpacerTech.Beacon",
            DialogueTag: "DialogueBucketParameter.Object.BaronHusk"),
        new(
            AssetName: "DA_PingInfo_Bastion",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Bastion",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Bastion.DA_PingInfo_Bastion",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 83,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
                Key: "ID_ENEMY_CHONK_NAME"),
            IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Chonk.T_UI_Ping_Enemy_Chonk",
            ObjectTag: "Enemy.Assault.Elite.Ground",
            DialogueTag: "DialogueBucketParameter.Enemy.Chonk"),
        new(
            AssetName: "DA_PingInfo_Bison",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Bison",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Bison.DA_PingInfo_Bison",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 82,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
                Key: "ID_ENEMY_BULL_NAME"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Bison.T_UI_Ping_Enemy_Bison",
            ObjectTag: "Enemy.Assault.Elite.Ground",
            DialogueTag: "DialogueBucketParameter.Enemy.BullCrab"),
        new(
            AssetName: "DA_PingInfo_Boom",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Boom",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Boom.DA_PingInfo_Boom",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 82,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
                Key: "ID_ENEMY_BOOM_NAME"),
            IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Boom.T_UI_Ping_Enemy_Boom",
            ObjectTag: "Enemy.Assault.Light.Ground.Rollbot",
            DialogueTag: "DialogueBucketParameter.Enemy.Comet"),
        new(
            AssetName: "DA_PingInfo_BunkerAntenna",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_BunkerAntenna",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_BunkerAntenna.DA_PingInfo_BunkerAntenna",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 70,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Map.ST_Map",
                Key: "ID_MAP_ANTENNA"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/TempOutpostIcons/T_UI_Temp_Icon_Radar.T_UI_Temp_Icon_Radar",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.Antenna"),
        new(
            AssetName: "DA_PingInfo_BuriedMine",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_BuriedMine",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_BuriedMine.DA_PingInfo_BuriedMine",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 83,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECTS_BURIED_MINE"),
            IconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Mine.T_UI_Utility_Mine",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.BuriedMine"),
        new(
            AssetName: "DA_PingInfo_Button",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Button",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Button.DA_PingInfo_Button",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 77,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_BUTTON"),
            IconPath: "/Game/Pioneer/UI/Assets/Icons/T_Icon_Ping_Puzzle.T_Icon_Ping_Puzzle",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.Button"),
        new(
            AssetName: "DA_PingInfo_Camera",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Camera",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Camera.DA_PingInfo_Camera",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 77,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_CAMERA"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Camera.T_UI_Ping_Enemy_Camera",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.Camera"),
        new(
            AssetName: "DA_PingInfo_CarAlarm",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_CarAlarm",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_CarAlarm.DA_PingInfo_CarAlarm",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 79,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_CARALARM"),
            IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_CarAlarm.T_UI_Ping_CarAlarm",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.Car.Alarm"),
        new(
            AssetName: "DA_PingInfo_CarryableDefib",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_CarryableDefib",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_CarryableDefib.DA_PingInfo_CarryableDefib",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 82,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
                Key: "ID_ITEMNAMES_DEFIBRILLATOR"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Field-Crate.T_UI_Icon_Map_Field-Crate",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.AED"),
        new(
            AssetName: "DA_PingInfo_ChonkMortar",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ChonkMortar",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ChonkMortar.DA_PingInfo_ChonkMortar",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 90,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
                Key: "ID_ENEMY_CHONK_MORTAR_NAME"),
            IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Bombardier.T_UI_Ping_Enemy_Bombardier",
            ObjectTag: "Enemy.Assault.Elite.Ground",
            DialogueTag: "DialogueBucketParameter.Enemy.ChonkMortar"),
        new(
            AssetName: "DA_PingInfo_ColonyFieldCrate",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ColonyFieldCrate",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ColonyFieldCrate.DA_PingInfo_ColonyFieldCrate",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 77,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Map.ST_Map",
                Key: "ID_MARKER_FIELD_CRATE"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Field-Crate.T_UI_Icon_Map_Field-Crate",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.FieldCrate"),
        new(
            AssetName: "DA_PingInfo_ColonyFieldStation",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ColonyFieldStation",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ColonyFieldStation.DA_PingInfo_ColonyFieldStation",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 79,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Map.ST_Map",
                Key: "ID_MARKER_FIELD_STATION"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Field-Station.T_UI_Icon_Map_Field-Station",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.FieldDepot"),
        new(
            AssetName: "DA_PingInfo_Container_AmmoBox",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_AmmoBox",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_AmmoBox.DA_PingInfo_Container_AmmoBox",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 88,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_CONTAINER_AMMOBOX"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_LootingHere.T_UI_Ping_LootingHere",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.LootContainer.AmmoBox"),
        new(
            AssetName: "DA_PingInfo_Container_GrenadeContainer",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_GrenadeContainer",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_GrenadeContainer.DA_PingInfo_Container_GrenadeContainer",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 97,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_CONTAINER_GRENADECONTAINER"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_LootingHere.T_UI_Ping_LootingHere",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.LootContainer.GrenadeTube"),
        new(
            AssetName: "DA_PingInfo_Container_MedicalBag",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_MedicalBag",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_MedicalBag.DA_PingInfo_Container_MedicalBag",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 91,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_CONTAINER_MEDICALBAG"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_LootingHere.T_UI_Ping_LootingHere",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.LootContainer.MedicalBag"),
        new(
            AssetName: "DA_PingInfo_Container_RaiderBackpack",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_RaiderBackpack",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_RaiderBackpack.DA_PingInfo_Container_RaiderBackpack",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 95,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_CONTAINER_RAIDERBACKPACK"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_LootingHere.T_UI_Ping_LootingHere",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.LootContainer.Backpack"),
        new(
            AssetName: "DA_PingInfo_Container_SnowPile",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_SnowPile",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Container_SnowPile.DA_PingInfo_Container_SnowPile",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 80,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch3StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECTS_SNOWPILE"),
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_MapCondition_Frost.T_Icon_MapCondition_Frost",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.LootContainer.SnowPile"),
    ];
}
