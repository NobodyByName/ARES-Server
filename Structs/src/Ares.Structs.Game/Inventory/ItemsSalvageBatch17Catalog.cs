namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch17LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_Salvage_*</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch17PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch17UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsSalvageBatch17LocalizationEntry? ItemName,
    ItemsSalvageBatch17LocalizationEntry? Description,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsSalvageBatch17UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 17 from <c>/Game/Pioneer/Items/Salvage/</c> (25 packages / 37 exports).
/// </summary>
public static class ItemsSalvageBatch17Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 37;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 12;

    public static IReadOnlyList<ItemsSalvageBatch17PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_MonkPart", "/Game/Pioneer/Items/Salvage/MonkPart/DA_Persistence_Salvage_MonkPart", "DA_Persistence_Salvage_MonkPart", "Online.Item.Salvage.MonkPart", 415465622),
        new("DA_Persistence_Salvage_Monolith_Part", "/Game/Pioneer/Items/Salvage/Monolith_Part/DA_Persistence_Salvage_Monolith_Part", "DA_Persistence_Salvage_Monolith_Part", "Online.Item.Salvage.Monolith_Part", 1015139423),
        new("DA_Persistence_Salvage_Motor", "/Game/Pioneer/Items/Salvage/Motor/DA_Persistence_Salvage_Motor", "DA_Persistence_Salvage_Motor", "Online.Item.Salvage.Motor", -734190498),
        new("DA_Persistence_Salvage_MountainCompound_UtilityKey1", "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey1/DA_Persistence_Salvage_MountainCompound_UtilityKey1", "DA_Persistence_Salvage_MountainCompound_UtilityKey1", "Online.Item.Salvage.MountainCompound_UtilityKey1", -2103368401),
        new("DA_Persistence_Salvage_MountainCompound_Utilitykey2", "/Game/Pioneer/Items/Salvage/MountainCompound_Utilitykey2/DA_Persistence_Salvage_MountainCompound_Utilitykey2", "DA_Persistence_Salvage_MountainCompound_Utilitykey2", "Online.Item.Salvage.MountainCompound_Utilitykey2", 189050774),
        new("DA_Persistence_Salvage_MountainCompound_UtilityKey3", "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey3/DA_Persistence_Salvage_MountainCompound_UtilityKey3", "DA_Persistence_Salvage_MountainCompound_UtilityKey3", "Online.Item.Salvage.MountainCompound_UtilityKey3", -1845464234),
        new("DA_Persistence_Salvage_MountainCompound_UtilityKey4", "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey4/DA_Persistence_Salvage_MountainCompound_UtilityKey4", "DA_Persistence_Salvage_MountainCompound_UtilityKey4", "Online.Item.Salvage.MountainCompound_UtilityKey4", -2047792735),
        new("DA_Persistence_Salvage_MusicAlbum_01", "/Game/Pioneer/Items/Salvage/MusicAlbum_01/DA_Persistence_Salvage_MusicAlbum_01", "DA_Persistence_Salvage_MusicAlbum_01", "Online.Item.Salvage.MusicAlbum_01", 7507512),
        new("DA_Persistence_Salvage_MusicBox_01", "/Game/Pioneer/Items/Salvage/MusicBox_01/DA_Persistence_Salvage_MusicBox_01", "DA_Persistence_Salvage_MusicBox_01", "Online.Item.Salvage.MusicBox_01", -1034612605),
        new("DA_Persistence_Salvage_Napkins", "/Game/Pioneer/Items/Salvage/Napkins/DA_Persistence_Salvage_Napkins", "DA_Persistence_Salvage_Napkins", "Online.Item.Salvage.Napkins", 1163421770),
        new("DA_Persistence_Salvage_NumberPlate", "/Game/Pioneer/Items/Salvage/NumberPlate/DA_Persistence_Salvage_NumberPlate", "DA_Persistence_Salvage_NumberPlate", "Online.Item.Salvage.NumberPlate", -1243897466),
        new("DA_Persistence_Salvage_Oil", "/Game/Pioneer/Items/Salvage/Oil/DA_Persistence_Salvage_Oil", "DA_Persistence_Salvage_Oil", "Online.Item.Salvage.Oil", 1741060583),
        new("DA_Persistence_Salvage_OldBook", "/Game/Pioneer/Items/Salvage/OldBook/DA_Persistence_Salvage_OldBook", "DA_Persistence_Salvage_OldBook", "Online.Item.Salvage.OldBook", 1622100049),
    ];

    public static IReadOnlyList<ItemsSalvageBatch17UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Salvage_ModComponents", "/Game/Pioneer/Items/Salvage/ModComponents/DA_UIMetaData_Salvage_ModComponents", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MOD_COMPONENTS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTINGWEAPMODSRECYCLINGBROAD", null), 3, ["UI.ItemClassification.Theme.Security", "UI.ItemClassification.Category.CraftingMaterial.Refined"], "/Game/Pioneer/Items/Salvage/ModComponents/T_UI_Icon_Salvage_ModComponents.T_UI_Icon_Salvage_ModComponents", "/Game/Pioneer/Items/Salvage/ModComponents/T_UI_Icon_Salvage_ModComponents.T_UI_Icon_Salvage_ModComponents"),
        new("DA_UIMetaData_Salvage_MonkPart", "/Game/Pioneer/Items/Salvage/MonkPart/DA_UIMetaData_Salvage_MonkPart", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MORTAR_CHONK_PART", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 4, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/MonkPart/T_UI_Icon_Salvage_MonkPart.T_UI_Icon_Salvage_MonkPart", "/Game/Pioneer/Items/Salvage/MonkPart/T_UI_Icon_Salvage_MonkPart.T_UI_Icon_Salvage_MonkPart"),
        new("DA_UIMetaData_Salvage_Monolith_Part", "/Game/Pioneer/Items/Salvage/Monolith_Part/DA_UIMetaData_Salvage_Monolith_Part", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MONOLITH_PART", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 4, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Property.Usable"], "/Game/Pioneer/Items/Salvage/Monolith_Part/T_UI_Icon_Salvage_Monolith_Part.T_UI_Icon_Salvage_Monolith_Part", "/Game/Pioneer/Items/Salvage/Monolith_Part/T_UI_Icon_Salvage_Monolith_Part.T_UI_Icon_Salvage_Monolith_Part"),
        new("DA_UIMetaData_Salvage_Motor", "/Game/Pioneer/Items/Salvage/Motor/DA_UIMetaData_Salvage_Motor", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MOTOR", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Mechanical"], "/Game/Pioneer/Items/Salvage/Motor/T_UI_Icon_Salvage_Motor.T_UI_Icon_Salvage_Motor", "/Game/Pioneer/Items/Salvage/Motor/T_UI_Icon_Salvage_Motor.T_UI_Icon_Salvage_Motor"),
        new("DA_UIMetaData_Salvage_MountainCompound_UtilityKey1", "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey1/DA_UIMetaData_Salvage_MountainCompound_UtilityKey1", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_STELLA_MONTIS_SECURITY_TOWER_KEY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_MOUNTAINCOMPOUNDKEY1", null), 3, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Shared/StellaMontisKey/T_UI_Icon_Salvage_MountainCompound_UtilityKey.T_UI_Icon_Salvage_MountainCompound_UtilityKey", "/Game/Pioneer/Items/Shared/StellaMontisKey/T_UI_Icon_Salvage_MountainCompound_UtilityKey.T_UI_Icon_Salvage_MountainCompound_UtilityKey"),
        new("DA_UIMetaData_Salvage_MountainCompound_Utilitykey2", "/Game/Pioneer/Items/Salvage/MountainCompound_Utilitykey2/DA_UIMetaData_Salvage_MountainCompound_Utilitykey2", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_STELLA_MONTIS_MEDICAL_STORAGE_KEY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_UNLOCKS_A_DOOR_IN_MEDICAL_RESEARCH_IN_STELLA_MONTIS", null), 2, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Shared/StellaMontisKey/T_UI_Icon_Salvage_MountainCompound_UtilityKey.T_UI_Icon_Salvage_MountainCompound_UtilityKey", "/Game/Pioneer/Items/Shared/StellaMontisKey/T_UI_Icon_Salvage_MountainCompound_UtilityKey.T_UI_Icon_Salvage_MountainCompound_UtilityKey"),
        new("DA_UIMetaData_Salvage_MountainCompound_UtilityKey3", "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey3/DA_UIMetaData_Salvage_MountainCompound_UtilityKey3", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_STELLA_MONTIS_ARCHIVES_KEY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_UNLOCKS_A_DOOR_IN_THE_ARCHIVES_IN_STELLA_MONTIS", null), 4, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Shared/StellaMontisKey/T_UI_Icon_Salvage_MountainCompound_UtilityKey.T_UI_Icon_Salvage_MountainCompound_UtilityKey", "/Game/Pioneer/Items/Shared/StellaMontisKey/T_UI_Icon_Salvage_MountainCompound_UtilityKey.T_UI_Icon_Salvage_MountainCompound_UtilityKey"),
        new("DA_UIMetaData_Salvage_MountainCompound_UtilityKey4", "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey4/DA_UIMetaData_Salvage_MountainCompound_UtilityKey4", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_STELLA_MONTIS_ASSEMBLY_ADMIN_KEY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTION_MOUNTAINCOMPOUNDKEY4", null), 2, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Shared/StellaMontisKey/T_UI_Icon_Salvage_MountainCompound_UtilityKey.T_UI_Icon_Salvage_MountainCompound_UtilityKey", "/Game/Pioneer/Items/Shared/StellaMontisKey/T_UI_Icon_Salvage_MountainCompound_UtilityKey.T_UI_Icon_Salvage_MountainCompound_UtilityKey"),
        new("DA_UIMetaData_Salvage_MusicAlbum_01", "/Game/Pioneer/Items/Salvage/MusicAlbum_01/DA_UIMetaData_Salvage_MusicAlbum_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MUSIC_ALBUM", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_MUSIC_ALBUM", null), 3, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/MusicAlbum_01/T_UI_Icon_Salvage_MusicAlbum_01.T_UI_Icon_Salvage_MusicAlbum_01", "/Game/Pioneer/Items/Salvage/MusicAlbum_01/T_UI_Icon_Salvage_MusicAlbum_01.T_UI_Icon_Salvage_MusicAlbum_01"),
        new("DA_UIMetaData_Salvage_MusicBox_01", "/Game/Pioneer/Items/Salvage/MusicBox_01/DA_UIMetaData_Salvage_MusicBox_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MUSIC_BOX", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_SELLINGHIGH", null), 3, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/MusicBox_01/T_UI_Icon_Salvage_MusicBox_01.T_UI_Icon_Salvage_MusicBox_01", "/Game/Pioneer/Items/Salvage/MusicBox_01/T_UI_Icon_Salvage_MusicBox_01.T_UI_Icon_Salvage_MusicBox_01"),
        new("DA_UIMetaData_Salvage_NumberPlate", "/Game/Pioneer/Items/Salvage/NumberPlate/DA_UIMetaData_Salvage_NumberPlate", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_NUMBER_PLATE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGSCRAP", null), 2, ["UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/NumberPlate/T_UI_Icon_Salvage_NumberPlate.T_UI_Icon_Salvage_NumberPlate", "/Game/Pioneer/Items/Salvage/NumberPlate/T_UI_Icon_Salvage_NumberPlate.T_UI_Icon_Salvage_NumberPlate"),
        new("DA_UIMetaData_Salvage_Oil", "/Game/Pioneer/Items/Salvage/Oil/DA_UIMetaData_Salvage_Oil", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_OIL", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTINGWEAPONSEXPLOSIVESREYCLINGCHEMICALS", null), 2, ["UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Category.CraftingMaterial.Topside"], "/Game/Pioneer/Items/Salvage/Oil/T_UI_Icon_Salvage_Oil.T_UI_Icon_Salvage_Oil", "/Game/Pioneer/Items/Salvage/Oil/T_UI_Icon_Salvage_Oil.T_UI_Icon_Salvage_Oil"),
    ];

    public static IReadOnlyList<ItemsSalvageBatch17UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Salvage_ModComponents", "/Game/Pioneer/Items/Salvage/ModComponents/DA_UIMetaData_Salvage_ModComponents", "DA_UIMetaData_Salvage_ModComponents", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MonkPart", "/Game/Pioneer/Items/Salvage/MonkPart/DA_UIMetaData_Salvage_MonkPart", "DA_UIMetaData_Salvage_MonkPart", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Monolith_Part", "/Game/Pioneer/Items/Salvage/Monolith_Part/DA_UIMetaData_Salvage_Monolith_Part", "DA_UIMetaData_Salvage_Monolith_Part", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Motor", "/Game/Pioneer/Items/Salvage/Motor/DA_UIMetaData_Salvage_Motor", "DA_UIMetaData_Salvage_Motor", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MountainCompound_UtilityKey1", "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey1/DA_UIMetaData_Salvage_MountainCompound_UtilityKey1", "DA_UIMetaData_Salvage_MountainCompound_UtilityKey1", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MountainCompound_Utilitykey2", "/Game/Pioneer/Items/Salvage/MountainCompound_Utilitykey2/DA_UIMetaData_Salvage_MountainCompound_Utilitykey2", "DA_UIMetaData_Salvage_MountainCompound_Utilitykey2", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MountainCompound_UtilityKey3", "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey3/DA_UIMetaData_Salvage_MountainCompound_UtilityKey3", "DA_UIMetaData_Salvage_MountainCompound_UtilityKey3", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MountainCompound_UtilityKey4", "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey4/DA_UIMetaData_Salvage_MountainCompound_UtilityKey4", "DA_UIMetaData_Salvage_MountainCompound_UtilityKey4", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MusicAlbum_01", "/Game/Pioneer/Items/Salvage/MusicAlbum_01/DA_UIMetaData_Salvage_MusicAlbum_01", "DA_UIMetaData_Salvage_MusicAlbum_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MusicBox_01", "/Game/Pioneer/Items/Salvage/MusicBox_01/DA_UIMetaData_Salvage_MusicBox_01", "DA_UIMetaData_Salvage_MusicBox_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_NumberPlate", "/Game/Pioneer/Items/Salvage/NumberPlate/DA_UIMetaData_Salvage_NumberPlate", "DA_UIMetaData_Salvage_NumberPlate", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Oil", "/Game/Pioneer/Items/Salvage/Oil/DA_UIMetaData_Salvage_Oil", "DA_UIMetaData_Salvage_Oil", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
