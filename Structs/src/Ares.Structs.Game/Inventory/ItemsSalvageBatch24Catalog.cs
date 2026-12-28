
namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch24LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_Salvage_*</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch24PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch24UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsSalvageBatch24LocalizationEntry? ItemName,
    ItemsSalvageBatch24LocalizationEntry? Description,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsSalvageBatch24UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 24 from <c>/Game/Pioneer/Items/Salvage/</c> (25 packages / 38 exports).
/// </summary>
public static class ItemsSalvageBatch24Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 38;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 13;

    public static IReadOnlyList<ItemsSalvageBatch24PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_RocketThruster", "/Game/Pioneer/Items/Salvage/RocketThruster/DA_Persistence_Salvage_RocketThruster", "DA_Persistence_Salvage_RocketThruster", "Online.Item.Salvage.RocketThruster", -1503671306),
        new("DA_Persistence_Salvage_RockSalt_01", "/Game/Pioneer/Items/Salvage/RockSalt_01/DA_Persistence_Salvage_RockSalt_01", "DA_Persistence_Salvage_RockSalt_01", "Online.Item.Salvage.RockSalt_01", 972768070),
        new("DA_Persistence_Salvage_Rollbot_Part", "/Game/Pioneer/Items/Salvage/Rollbot_Part/DA_Persistence_Salvage_Rollbot_Part", "DA_Persistence_Salvage_Rollbot_Part", "Online.Item.Salvage.Rollbot_Part", -1333721780),
        new("DA_Persistence_Salvage_Roots", "/Game/Pioneer/Items/Salvage/Roots/DA_Persistence_Salvage_Roots", "DA_Persistence_Salvage_Roots", "Online.Item.Salvage.Roots", -1066783360),
        new("DA_Persistence_Salvage_Rope", "/Game/Pioneer/Items/Salvage/Rope/DA_Persistence_Salvage_Rope", "DA_Persistence_Salvage_Rope", "Online.Item.Salvage.Rope", 130254116),
        new("DA_Persistence_Salvage_Rosary_01", "/Game/Pioneer/Items/Salvage/Rosary_01/DA_Persistence_Salvage_Rosary_01", "DA_Persistence_Salvage_Rosary_01", "Online.Item.Salvage.Rosary_01", 1902251599),
        new("DA_Persistence_Salvage_RotaryEncoder", "/Game/Pioneer/Items/Salvage/RotaryEncoder/DA_Persistence_Salvage_RotaryEncoder", "DA_Persistence_Salvage_RotaryEncoder", "Online.Item.Salvage.RotaryEncoder", 897279399),
        new("DA_Persistence_Salvage_Rubber", "/Game/Pioneer/Items/Salvage/Rubber/DA_Persistence_Salvage_Rubber", "DA_Persistence_Salvage_Rubber", "Online.Item.Salvage.Rubber2", -2048050889),
        new("DA_Persistence_Salvage_RubberBand_01", "/Game/Pioneer/Items/Salvage/RubberBand_01/DA_Persistence_Salvage_RubberBand_01", "DA_Persistence_Salvage_RubberBand_01", "Online.Item.Salvage.RubberBands_01", -660832239),
        new("DA_Persistence_Salvage_RubberPad", "/Game/Pioneer/Items/Salvage/RubberPad/DA_Persistence_Salvage_RubberPad", "DA_Persistence_Salvage_RubberPad", "Online.Item.Salvage.RubberPad", 423997188),
        new("DA_Persistence_Salvage_RuinedAugment", "/Game/Pioneer/Items/Salvage/RuinedAugment/DA_Persistence_Salvage_RuinedAugment", "DA_Persistence_Salvage_RuinedAugment", "Online.Item.Salvage.RuinedAugment", -486305029),
        new("DA_Persistence_Salvage_RunnerPart", "/Game/Pioneer/Items/Salvage/RunnerPart/DA_Persistence_Salvage_RunnerPart", "DA_Persistence_Salvage_RunnerPart", "Online.Item.Salvage.RunnerPart", -1407135982),
    ];

    public static IReadOnlyList<ItemsSalvageBatch24UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Salvage_RivenTidesWaveBreakerKey2", "/Game/Pioneer/Items/Salvage/RivenTides_WaveBreakerKey2/DA_UIMetaData_Salvage_RivenTidesWaveBreakerKey2", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_RIVENTIDES_WAVEBREAKERKEY2", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_RIVENTIDES_WAVEBREAKERKEY2", null), 4, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/RivenTides_WaveBreakerKey2/T_UI_Icon_Salvage_RivenTidesWaveBreakerKey2.T_UI_Icon_Salvage_RivenTidesWaveBreakerKey2", "/Game/Pioneer/Items/Salvage/RivenTides_WaveBreakerKey2/T_UI_Icon_Salvage_RivenTidesWaveBreakerKey2.T_UI_Icon_Salvage_RivenTidesWaveBreakerKey2"),
        new("DA_UIMetaData_Salvage_RocketThruster", "/Game/Pioneer/Items/Salvage/RocketThruster/DA_UIMetaData_Salvage_RocketThruster", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ROCKET_THRUSTER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Theme.Exodus", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/RocketThruster/T_UI_Icon_Salvage_RocketThruster.T_UI_Icon_Salvage_RocketThruster", "/Game/Pioneer/Items/Salvage/RocketThruster/T_UI_Icon_Salvage_RocketThruster.T_UI_Icon_Salvage_RocketThruster"),
        new("DA_UIMetaData_Salvage_RockSalt_01", "/Game/Pioneer/Items/Salvage/RockSalt_01/DA_UIMetaData_Salvage_RockSalt_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ROCKSALT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_ROCKSALT", null), 2, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/RockSalt_01/T_UI_Icon_Salvage_RockSalt_01.T_UI_Icon_Salvage_RockSalt_01", "/Game/Pioneer/Items/Salvage/RockSalt_01/T_UI_Icon_Salvage_RockSalt_01.T_UI_Icon_Salvage_RockSalt_01"),
        new("DA_UIMetaData_Salvage_Rollbot_Part", "/Game/Pioneer/Items/Salvage/Rollbot_Part/DA_UIMetaData_Salvage_Rollbot_Part", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ROLLBOT_PART", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Rollbot_Part/T_UI_Icon_Salvage_Rollbot_Part.T_UI_Icon_Salvage_Rollbot_Part", "/Game/Pioneer/Items/Salvage/Rollbot_Part/T_UI_Icon_Salvage_Rollbot_Part.T_UI_Icon_Salvage_Rollbot_Part"),
        new("DA_UIMetaData_Salvage_Roots", "/Game/Pioneer/Items/Salvage/Roots/DA_UIMetaData_Salvage_Roots", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ROOTS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_SELLINGLOW", null), 2, ["UI.ItemClassification.Theme.Nature", "UI.ItemClassification.Category.Misc.Nature"], "/Game/Pioneer/Items/Salvage/Roots/T_UI_Icon_Salvage_Roots.T_UI_Icon_Salvage_Roots", "/Game/Pioneer/Items/Salvage/Roots/T_UI_Icon_Salvage_Roots.T_UI_Icon_Salvage_Roots"),
        new("DA_UIMetaData_Salvage_Rope", "/Game/Pioneer/Items/Salvage/Rope/DA_UIMetaData_Salvage_Rope", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ROPE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTING", null), 2, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/Rope/T_UI_Icon_Salvage_Rope.T_UI_Icon_Salvage_Rope", "/Game/Pioneer/Items/Salvage/Rope/T_UI_Icon_Salvage_Rope.T_UI_Icon_Salvage_Rope"),
        new("DA_UIMetaData_Salvage_Rosary_01", "/Game/Pioneer/Items/Salvage/Rosary_01/DA_UIMetaData_Salvage_Rosary_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ROSARY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_SELLINGLOW", null), 3, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/Rosary_01/T_UI_Icon_Salvage_Rosary_01.T_UI_Icon_Salvage_Rosary_01", "/Game/Pioneer/Items/Salvage/Rosary_01/T_UI_Icon_Salvage_Rosary_01.T_UI_Icon_Salvage_Rosary_01"),
        new("DA_UIMetaData_Salvage_RotaryEncoder", "/Game/Pioneer/Items/Salvage/RotaryEncoder/DA_UIMetaData_Salvage_RotaryEncoder", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMDISPLAYTAGS_ROTARY_ENCODER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Theme.Exodus", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/RotaryEncoder/T_UI_Icon_Salvage_RotaryEncoder.T_UI_Icon_Salvage_RotaryEncoder", "/Game/Pioneer/Items/Salvage/RotaryEncoder/T_UI_Icon_Salvage_RotaryEncoder.T_UI_Icon_Salvage_RotaryEncoder"),
        new("DA_UIMetaData_Salvage_Rubber", "/Game/Pioneer/Items/Salvage/Rubber/DA_UIMetaData_Salvage_Rubber", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_RUBBER_PARTS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTINGBROAD", null), 1, ["UI.ItemClassification.Category.CraftingMaterial.Basic", "UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Theme.Industrial", "UI.ItemClassification.Theme.Electrical"], "/Game/Pioneer/Items/Salvage/Rubber/T_UI_Icon_Salvage_Rubber.T_UI_Icon_Salvage_Rubber", "/Game/Pioneer/Items/Salvage/Rubber/T_UI_Icon_Salvage_Rubber.T_UI_Icon_Salvage_Rubber"),
        new("DA_UIMetaData_Salvage_RubberBand_01", "/Game/Pioneer/Items/Salvage/RubberBand_01/DA_UIMetaData_Salvage_RubberBand_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage", "ID_ITEMNAMES_RUBBER_BANDS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/RubberBand_01/T_UI_Icon_Salvage_RubberBand_01.T_UI_Icon_Salvage_RubberBand_01", "/Game/Pioneer/Items/Salvage/RubberBand_01/T_UI_Icon_Salvage_RubberBand_01.T_UI_Icon_Salvage_RubberBand_01"),
        new("DA_UIMetaData_Salvage_RubberPad", "/Game/Pioneer/Items/Salvage/RubberPad/DA_UIMetaData_Salvage_RubberPad", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_RUBBER_PAD", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGRUBBER", null), 3, ["UI.ItemClassification.Theme.Electrical", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/RubberPad/T_UI_Icon_Salvage_RubberPad.T_UI_Icon_Salvage_RubberPad", "/Game/Pioneer/Items/Salvage/RubberPad/T_UI_Icon_Salvage_RubberPad.T_UI_Icon_Salvage_RubberPad"),
        new("DA_UIMetaData_Salvage_RuinedAugment", "/Game/Pioneer/Items/Salvage/RuinedAugment/DA_UIMetaData_Salvage_RuinedAugment", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Augments.ST_ItemNames_Augments", "ID_ITEMNAMES_AUGMENT_RUINED", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Augments.ST_ItemDescriptions_Augments", "ID_ITEMDESC_AUGMENT_RUINED", null), null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/RuinedAugment/T_UI_Icon_Salvage_RuinedAugment.T_UI_Icon_Salvage_RuinedAugment", "/Game/Pioneer/Items/Salvage/RuinedAugment/T_UI_Icon_Salvage_RuinedAugment.T_UI_Icon_Salvage_RuinedAugment"),
        new("DA_UIMetaData_Salvage_RunnerPart", "/Game/Pioneer/Items/Salvage/RunnerPart/DA_UIMetaData_Salvage_RunnerPart", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_RUNNER_PART", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/RunnerPart/T_UI_Icon_Salvage_RunnerPart.T_UI_Icon_Salvage_RunnerPart", "/Game/Pioneer/Items/Salvage/RunnerPart/T_UI_Icon_Salvage_RunnerPart.T_UI_Icon_Salvage_RunnerPart"),
    ];

    public static IReadOnlyList<ItemsSalvageBatch24UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Salvage_RivenTidesWaveBreakerKey2", "/Game/Pioneer/Items/Salvage/RivenTides_WaveBreakerKey2/DA_UIMetaData_Salvage_RivenTidesWaveBreakerKey2", "DA_UIMetaData_Salvage_RivenTidesWaveBreakerKey2", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_RocketThruster", "/Game/Pioneer/Items/Salvage/RocketThruster/DA_UIMetaData_Salvage_RocketThruster", "DA_UIMetaData_Salvage_RocketThruster", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_RockSalt_01", "/Game/Pioneer/Items/Salvage/RockSalt_01/DA_UIMetaData_Salvage_RockSalt_01", "DA_UIMetaData_Salvage_RockSalt_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Rollbot_Part", "/Game/Pioneer/Items/Salvage/Rollbot_Part/DA_UIMetaData_Salvage_Rollbot_Part", "DA_UIMetaData_Salvage_Rollbot_Part", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Roots", "/Game/Pioneer/Items/Salvage/Roots/DA_UIMetaData_Salvage_Roots", "DA_UIMetaData_Salvage_Roots", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Rope", "/Game/Pioneer/Items/Salvage/Rope/DA_UIMetaData_Salvage_Rope", "DA_UIMetaData_Salvage_Rope", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Rosary_01", "/Game/Pioneer/Items/Salvage/Rosary_01/DA_UIMetaData_Salvage_Rosary_01", "DA_UIMetaData_Salvage_Rosary_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_RotaryEncoder", "/Game/Pioneer/Items/Salvage/RotaryEncoder/DA_UIMetaData_Salvage_RotaryEncoder", "DA_UIMetaData_Salvage_RotaryEncoder", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Rubber", "/Game/Pioneer/Items/Salvage/Rubber/DA_UIMetaData_Salvage_Rubber", "DA_UIMetaData_Salvage_Rubber", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_RubberBand_01", "/Game/Pioneer/Items/Salvage/RubberBand_01/DA_UIMetaData_Salvage_RubberBand_01", "DA_UIMetaData_Salvage_RubberBand_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_RubberPad", "/Game/Pioneer/Items/Salvage/RubberPad/DA_UIMetaData_Salvage_RubberPad", "DA_UIMetaData_Salvage_RubberPad", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_RuinedAugment", "/Game/Pioneer/Items/Salvage/RuinedAugment/DA_UIMetaData_Salvage_RuinedAugment", "DA_UIMetaData_Salvage_RuinedAugment", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_RunnerPart", "/Game/Pioneer/Items/Salvage/RunnerPart/DA_UIMetaData_Salvage_RunnerPart", "DA_UIMetaData_Salvage_RunnerPart", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
