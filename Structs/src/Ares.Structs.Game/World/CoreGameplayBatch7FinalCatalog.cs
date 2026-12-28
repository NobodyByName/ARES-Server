using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>String-table reference extracted from a core gameplay ping info data asset.</summary>
/// <param name="Namespace">String table namespace path.</param>
/// <param name="Key">String table entry key.</param>
public sealed record CoreGameplayBatch7StringTableEntry(
    string Namespace,
    string Key);

/// <summary>
/// Verified cooked properties for a <c>DA_PingInfo_*</c> asset in core gameplay batch 7 (final).
/// Absent <c>ObjectTag</c> and <c>DialogueTag</c> values remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CoreGameplayBatch7PingInfoEntry(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string SchemaStatus,
    CoreGameplayBatch7StringTableEntry Title,
    string IconPath,
    string? ObjectTag,
    string? DialogueTag);

/// <summary>
/// Verified final batch 7 catalog of the remaining 21 extracted <c>DA_PingInfo_*</c> assets under
/// <c>/Game/Pioneer/Core/Gameplay/</c> from <c>next-batch-core-gameplay-7-final.json</c>
/// (Arc Raiders 2.3.0, UE 5.7.4, CL1438640; 0 remaining in <c>/Game/Pioneer/Core/Gameplay/</c>).
/// </summary>
public static class CoreGameplayBatch7FinalCatalog
{
    public const int TotalPackageCount = 21;

    public static ImmutableArray<CoreGameplayBatch7PingInfoEntry> PingInfos { get; } =
        ImmutableArray.Create<CoreGameplayBatch7PingInfoEntry>(
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_LockedGateConsole",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_LockedGateConsole",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_LockedGateConsole.DA_PingInfo_LockedGateConsole",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 86,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_SECURITYCONSOLE"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Supply-Station.T_UI_Icon_Map_Supply-Station",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.SecurityConsole"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_MagneticDecryptor",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MagneticDecryptor",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MagneticDecryptor.DA_PingInfo_MagneticDecryptor",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 88,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_MAGNETICDECRYPTOR"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.MagneticDecryptor"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_MastLift",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MastLift",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MastLift.DA_PingInfo_MastLift",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 68,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECTS_MASTLIFT"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_General-Ping.T_UI_Icon_General-Ping",
            ObjectTag: null,
            DialogueTag: null),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_Meerkat",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Meerkat",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Meerkat.DA_PingInfo_Meerkat",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 80,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
                Key: "ID_ENEMY_MEERKAT"),
            IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Meerkat.T_UI_Ping_Enemy_Meerkat",
            ObjectTag: "Enemy.Assault.Heavy.Ground.Drone",
            DialogueTag: "DialogueBucketParameter.Enemy.Meerkat"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_MetalDetector",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MetalDetector",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MetalDetector.DA_PingInfo_MetalDetector",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 84,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_METALDETECTOR"),
            IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Ping_MetalDetector.T_UI_Ping_MetalDetector",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.MetalDetector"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_Monolith",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Monolith",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Monolith.DA_PingInfo_Monolith",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 86,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
                Key: "ID_ENEMY_MONOLITH_NAME"),
            IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Monolith.T_UI_Ping_Enemy_Monolith",
            ObjectTag: "Enemy.Assault.Elite.Ground",
            DialogueTag: "DialogueBucketParameter.Enemy.Monolith"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_MonolithMine",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MonolithMine",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MonolithMine.DA_PingInfo_MonolithMine",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 85,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECTS_MONOLITH_MINE"),
            IconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Mine.T_UI_Utility_Mine",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Enemy.Monolith.Mine"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_MotionSensor",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MotionSensor",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MotionSensor.DA_PingInfo_MotionSensor",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 83,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_MOTIONSENSOR"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Camera.T_UI_Ping_Enemy_Camera",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.MotionActivatedLight"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_MultiProbe",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MultiProbe",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MultiProbe.DA_PingInfo_MultiProbe",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 87,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Map.ST_Map",
                Key: "ID_MARKER_EXTRACTION_MULTIPROBE"),
            IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_SkyBucket.T_UI_Icon_SkyBucket",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.BallisticGondola"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_MultiProbe_Terminal",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MultiProbe_Terminal",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_MultiProbe_Terminal.DA_PingInfo_MultiProbe_Terminal",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 88,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Map.ST_Map",
                Key: "ID_MARKER_EXTRACTION_TRANSCEIVER"),
            IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Activation_Terminal.T_UI_Icon_Activation_Terminal",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.GondolaTransceiver"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_Peppermint",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Peppermint",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Peppermint.DA_PingInfo_Peppermint",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 88,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
                Key: "ID_ENEMY_PEPPERMINT_NAME"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Peppermint.T_UI_Ping_Enemy_Peppermint",
            ObjectTag: "Enemy.Boss.Large",
            DialogueTag: "DialogueBucketParameter.Enemy.Boss.Baron.Peppermint"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_PeppermintGrenade",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PeppermintGrenade",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PeppermintGrenade.DA_PingInfo_PeppermintGrenade",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 79,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECTS_GRENADE"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Peppermint.T_UI_Ping_Enemy_Peppermint",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.Grenade"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_Pinger",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Pinger",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Pinger.DA_PingInfo_Pinger",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 84,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
                Key: "ID_ENEMY_PINGER_NAME"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Pinger.T_UI_Ping_Enemy_Pinger",
            ObjectTag: "Enemy.Scout.Light.Flying.Drone",
            DialogueTag: "DialogueBucketParameter.Enemy.Pinger"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_PlayerCharacter",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PlayerCharacter",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PlayerCharacter.DA_PingInfo_PlayerCharacter",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 70,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Ping.ST_Ping",
                Key: "ID_PING_PLAYER"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/States_Players/T_UI_Icon_PlayerStamina_Symbol.T_UI_Icon_PlayerStamina_Symbol",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Enemy.Raider"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_Pop",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Pop",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Pop.DA_PingInfo_Pop",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 81,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy",
                Key: "ID_ENEMY_POP_NAME"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Pop.T_UI_Ping_Enemy_Pop",
            ObjectTag: "Enemy.Assault.Light.Ground.Rollbot",
            DialogueTag: "DialogueBucketParameter.Enemy.Pop"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_PowerCore",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PowerCore",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PowerCore.DA_PingInfo_PowerCore",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 80,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_POWERCORE"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Loot-Electrical.T_UI_Icon_Loot-Electrical",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.PowerCore"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_PowerSwitch",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PowerSwitch",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PowerSwitch.DA_PingInfo_PowerSwitch",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 90,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_POWERSWITCH"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Loot-Electrical.T_UI_Icon_Loot-Electrical",
            ObjectTag: "Activator.Switch",
            DialogueTag: "DialogueBucketParameter.Object.PowerSwitch"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_Printer",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Printer",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_Printer.DA_PingInfo_Printer",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 78,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_PRINTER"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_General-Ping.T_UI_Icon_General-Ping",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.CardReader"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_ProjectEchostride_Documents",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ProjectEchostride_Documents",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_ProjectEchostride_Documents.DA_PingInfo_ProjectEchostride_Documents",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 84,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_SHIPPINGNOTES"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Item.ShippingNotes"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_PurifierAntenna",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PurifierAntenna",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_PurifierAntenna.DA_PingInfo_PurifierAntenna",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 80,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECTS_PURIFIER"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Supply-Station.T_UI_Icon_Map_Supply-Station",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.AirPurifier"),
        new CoreGameplayBatch7PingInfoEntry(
            AssetName: "DA_PingInfo_QuestObjective",
            DataAssetPackage: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective",
            ExportPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_QuestObjective.DA_PingInfo_QuestObjective",
            ExportClass: "ScriptImport:3fb57942c685c61a",
            SerialSize: 85,
            SchemaStatus: "complete",
            Title: new CoreGameplayBatch7StringTableEntry(
                Namespace: "/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects",
                Key: "ID_WORLDOBJECT_QUESTOBJECTIVE"),
            IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Quest.T_UI_Icon_Quest",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Object.QuestObjective"));
}
