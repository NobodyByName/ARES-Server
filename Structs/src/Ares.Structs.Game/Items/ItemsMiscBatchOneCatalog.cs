namespace Ares.Structs.Game.Items;

public sealed record ItemsMiscLocalizedText(
    string History,
    string Namespace,
    string Key,
    string? Source);

public sealed record ItemsMiscUnarmedCharacterWeaponAnimations(
    int GunDownPoseImportIndex,
    string? GunDownPoseTargetPath,
    int GunUpPoseImportIndex,
    string? GunUpPoseTargetPath,
    int SprintSequenceImportIndex,
    string? SprintSequenceTargetPath,
    int ShoulderSwapAdsPoseImportIndex,
    string? ShoulderSwapAdsPoseTargetPath,
    int OneHandedItemPoseImportIndex,
    string? OneHandedItemPoseTargetPath,
    int LeftHandWeaponGripImportIndex,
    string? LeftHandWeaponGripTargetPath,
    int RightHandWeaponGripImportIndex,
    string? RightHandWeaponGripTargetPath,
    int WeaponGripRestPoseImportIndex,
    string? WeaponGripRestPoseTargetPath,
    IReadOnlyList<int> SpawnInImportIndices);

public sealed record ItemsMiscAnimationArchetypeEntry(
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    ItemsMiscUnarmedCharacterWeaponAnimations CharacterWeaponAnimations);

public sealed record ItemsMiscPersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string IdentifierTag,
    int AssetId);

public sealed record ItemsMiscUiGameplayMetaDataItemEntry(
    string OwnerAssetName,
    string ExportName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    int PersistenceDataAssetImportIndex,
    string? PersistenceDataAssetTargetPath,
    ItemsMiscLocalizedText ItemName,
    ItemsMiscLocalizedText Description,
    int QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string IconPath,
    string BigIconPath);

public sealed record ItemsMiscUiStatsMetaDataItemEntry(
    string OwnerAssetName,
    string ExportName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    int PersistenceDataAssetImportIndex,
    string? PersistenceDataAssetTargetPath);

public sealed record ItemsMiscUndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string SchemaStatus,
    object? Properties);

public static class ItemsMiscBatchOneCatalog
{
    public static IReadOnlyList<ItemsMiscAnimationArchetypeEntry> AnimationArchetypes { get; } = new ItemsMiscAnimationArchetypeEntry[]
    {
        new(
            "DA_Animation_Archetype_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_Animation_Archetype_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_Animation_Archetype_Unarmed.DA_Animation_Archetype_Unarmed",
            "ScriptImport:206374d18944446",
            52,
            new(
                -2,
                null,
                -2,
                null,
                -1,
                null,
                -5,
                null,
                -3,
                null,
                -2,
                null,
                -2,
                null,
                -5,
                null,
                new int[] { -4 })),
    };

    public static IReadOnlyList<ItemsMiscPersistenceEntry> PersistenceEntries { get; } = new ItemsMiscPersistenceEntry[]
    {
        new(
            "DA_Persistence_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_Persistence_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_Persistence_Unarmed.DA_Persistence_Unarmed",
            "ScriptImport:3a2e3362c240f94b",
            24,
            "Online.Item.Unarmed",
            1051968888),
    };

    public static IReadOnlyList<ItemsMiscUiGameplayMetaDataItemEntry> UiGameplayMetaDataItems { get; } = new ItemsMiscUiGameplayMetaDataItemEntry[]
    {
        new(
            "DA_UIMetaData_Unarmed",
            "UIGameplayItemMetaDataItem_0",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_UIMetaData_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_UIMetaData_Unarmed.DA_UIMetaData_Unarmed:UIGameplayItemMetaDataItem_0",
            "ScriptImport:ebe6411796c0f47",
            144,
            -10,
            null,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_UNARMED", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_UNARMED", null),
            1,
            new string[] { "UI.ItemClassification.Category.Unarmed" },
            "/Game/Pioneer/Items/Misc/Unarmed/T_Icon_Unarmed.T_Icon_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/T_Icon_Unarmed.T_Icon_Unarmed"),
    };

    public static IReadOnlyList<ItemsMiscUiStatsMetaDataItemEntry> UiStatsMetaDataItems { get; } = new ItemsMiscUiStatsMetaDataItemEntry[]
    {
        new(
            "DA_UIMetaData_Unarmed_Stats",
            "UIStatsMetaDataItem_4",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_UIMetaData_Unarmed_Stats",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_UIMetaData_Unarmed_Stats.DA_UIMetaData_Unarmed_Stats:UIStatsMetaDataItem_4",
            "ScriptImport:2a13919f2d283d0d",
            10,
            -7,
            null),
    };

    public static IReadOnlyList<ItemsMiscUndecodedExportEntry> UndecodedExports { get; } = new ItemsMiscUndecodedExportEntry[]
    {
        new(
            "DA_Animation_Container_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_Animation_Container_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_Animation_Container_Unarmed.DA_Animation_Container_Unarmed",
            "ScriptImport:1ba54361c5f646cc",
            1894,
            "error: /Game/Pioneer/Items/Misc/Unarmed/DA_Animation_Container_Unarmed: WeaponItemAnimationContainer.WeaponLocoStates at offset 973: Struct BWABlendSettings has no known layout",
            null),
        new(
            "DA_UIMetaData_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_UIMetaData_Unarmed",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_UIMetaData_Unarmed.DA_UIMetaData_Unarmed",
            "ScriptImport:2b79c39079edd6b7",
            14,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null),
        new(
            "DA_UIMetaData_Unarmed_Stats",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_UIMetaData_Unarmed_Stats",
            "/Game/Pioneer/Items/Misc/Unarmed/DA_UIMetaData_Unarmed_Stats.DA_UIMetaData_Unarmed_Stats",
            "ScriptImport:2b79c39079edd6b7",
            14,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null),
    };
}
