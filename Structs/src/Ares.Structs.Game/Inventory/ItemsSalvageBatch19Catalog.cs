namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch19LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted item trait entry from <c>UIGameplayItemMetaDataItem_0</c>.
/// </summary>
public sealed record ItemsSalvageBatch19TraitEntry(
    int? DisplayType,
    ItemsSalvageBatch19LocalizationEntry? HeaderText,
    ItemsSalvageBatch19LocalizationEntry? DescriptionText,
    double? ModifierValue);

/// <summary>
/// Extracted Niagara settings block preserving absent fields as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch19NiagaraSettings(
    bool? AttachToComponent,
    string? DefaultNiagaraSystemPath);

/// <summary>
/// Extracted audio settings block preserving absent fields as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch19AudioSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    double? NormalOffset,
    double? FadeOutTime,
    string? DefaultSoundPath);

/// <summary>
/// Extracted camera shake settings block preserving unresolved class imports as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch19CameraShakeSettings(
    bool? EnableCameraShake,
    string? CameraShakeClass,
    double? CameraShakeInnerRadius,
    double? CameraShakeOuterRadius);

/// <summary>
/// Extracted <c>DA_Persistence_Salvage_*</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch19PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch19UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsSalvageBatch19LocalizationEntry? ItemName,
    ItemsSalvageBatch19LocalizationEntry? Description,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath,
    IReadOnlyList<ItemsSalvageBatch19TraitEntry> Traits);

/// <summary>
/// Extracted effect data asset export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch19EffectEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    ItemsSalvageBatch19NiagaraSettings? NiagaraSettings,
    ItemsSalvageBatch19AudioSettings? AudioSettings,
    ItemsSalvageBatch19CameraShakeSettings? CameraShakeSettings);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsSalvageBatch19UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 19 from <c>/Game/Pioneer/Items/Salvage/</c> (25 packages / 37 exports).
/// </summary>
public static class ItemsSalvageBatch19Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 37;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 12;

    public static IReadOnlyList<ItemsSalvageBatch19PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_PopPart", "/Game/Pioneer/Items/Salvage/PopPart/DA_Persistence_Salvage_PopPart", "DA_Persistence_Salvage_PopPart", "Online.Item.Salvage.PopPart", 1041760181),
        new("DA_Persistence_Salvage_PortableTV", "/Game/Pioneer/Items/Salvage/PortableTV/DA_Persistence_Salvage_PortableTV", "DA_Persistence_Salvage_PortableTV", "Online.Item.Salvage.PortableTV", 1305834322),
        new("DA_Persistence_Salvage_PosterNature_01", "/Game/Pioneer/Items/Salvage/PosterNature_01/DA_Persistence_Salvage_PosterNature_01", "DA_Persistence_Salvage_PosterNature_01", "Online.Item.Salvage.PosterNature_01", -561477069),
        new("DA_Persistence_Salvage_PottedPlant", "/Game/Pioneer/Items/Salvage/PottedPlant/DA_Persistence_Salvage_PottedPlant", "DA_Persistence_Salvage_PottedPlant", "Online.Item.Salvage.PottedPlant", 231864220),
        new("DA_Persistence_Salvage_Pottery_01", "/Game/Pioneer/Items/Salvage/Pottery_01/DA_Persistence_Salvage_Pottery_01", "DA_Persistence_Salvage_Pottery_01", "Online.Item.Salvage.Pottery_01", -887700247),
        new("DA_Persistence_Salvage_PowerBank", "/Game/Pioneer/Items/Salvage/PowerBank/DA_Persistence_Salvage_PowerBank", "DA_Persistence_Salvage_PowerBank", "Online.Item.Salvage.PowerBank", -77932300),
        new("DA_Persistence_Salvage_PowerCable", "/Game/Pioneer/Items/Salvage/PowerCable/DA_Persistence_Salvage_PowerCable", "DA_Persistence_Salvage_PowerCable", "Online.Item.Salvage.PowerCable", 1502122136),
        new("DA_Persistence_Salvage_PowerRod", "/Game/Pioneer/Items/Salvage/PowerRod/DA_Persistence_Salvage_PowerRod", "DA_Persistence_Salvage_PowerRod", "Online.Item.Salvage.PowerRod", 313149189),
        new("DA_Persistence_Salvage_Processor", "/Game/Pioneer/Items/Salvage/Processor/DA_Persistence_Salvage_Processor", "DA_Persistence_Salvage_Processor", "Online.Item.Salvage.Processor", 303320919),
        new("DA_Persistence_Salvage_Projector_01", "/Game/Pioneer/Items/Salvage/Projector_01/DA_Persistence_Salvage_Projector_01", "DA_Persistence_Salvage_Projector_01", "Online.Item.Salvage.DVDPlayer", 915052893),
        new("DA_Persistence_Salvage_PurificationSystemBlueprint", "/Game/Pioneer/Items/Salvage/PurificationSystemBlueprint/DA_Persistence_Salvage_PurificationSystemBlueprint", "DA_Persistence_Salvage_PurificationSystemBlueprint", "Online.Item.Salvage.PurificationSystemBlueprint", -1504635614),
        new("DA_Persistence_Salvage_Quest_AivasPatch", "/Game/Pioneer/Items/Salvage/Quest_AivasPatch/DA_Persistence_Salvage_Quest_AivasPatch", "DA_Persistence_Salvage_Quest_AivasPatch", "Online.Item.Salvage.Quest_AivasPatch", -2082046880),
    ];

    public static IReadOnlyList<ItemsSalvageBatch19UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Salvage_PopPart", "/Game/Pioneer/Items/Salvage/PopPart/DA_UIMetaData_Salvage_PopPart", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_POP_PART", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 2, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Property.Usable"], "/Game/Pioneer/Items/Salvage/PopPart/T_UI_Icon_Salvage_PopPart.T_UI_Icon_Salvage_PopPart", "/Game/Pioneer/Items/Salvage/PopPart/T_UI_Icon_Salvage_PopPart.T_UI_Icon_Salvage_PopPart", [new(1, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_USEINDICATORS_POPPART", null), 0)]),
        new("DA_UIMetaData_Salvage_PortableTV", "/Game/Pioneer/Items/Salvage/PortableTV/DA_UIMetaData_Salvage_PortableTV", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PORTABLE_TV", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/PortableTV/T_UI_Icon_Salvage_PortableTV.T_UI_Icon_Salvage_PortableTV", "/Game/Pioneer/Items/Salvage/PortableTV/T_UI_Icon_Salvage_PortableTV.T_UI_Icon_Salvage_PortableTV", []),
        new("DA_UIMetaData_Salvage_PosterNature_01", "/Game/Pioneer/Items/Salvage/PosterNature_01/DA_UIMetaData_Salvage_PosterNature_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_POSTER_NATURAL_WONDERS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_POSTER_NATURAL_WONDERS", null), 2, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/PosterNature_01/T_UI_Icon_Salvage_PosterNature_01.T_UI_Icon_Salvage_PosterNature_01", "/Game/Pioneer/Items/Salvage/PosterNature_01/T_UI_Icon_Salvage_PosterNature_01.T_UI_Icon_Salvage_PosterNature_01", []),
        new("DA_UIMetaData_Salvage_PottedPlant", "/Game/Pioneer/Items/Salvage/PottedPlant/DA_UIMetaData_Salvage_PottedPlant", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_POTTED_PLANT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_POTTEDPLANT", null), 2, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/PottedPlant/T_UI_Icon_Salvage_PottedPlant.T_UI_Icon_Salvage_PottedPlant", "/Game/Pioneer/Items/Salvage/PottedPlant/T_UI_Icon_Salvage_PottedPlant.T_UI_Icon_Salvage_PottedPlant", []),
        new("DA_UIMetaData_Salvage_Pottery_01", "/Game/Pioneer/Items/Salvage/Pottery_01/DA_UIMetaData_Salvage_Pottery_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_POTTERY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_SELLINGLOW", null), 2, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/Pottery_01/T_UI_Icon_Salvage_Pottery_01.T_UI_Icon_Salvage_Pottery_01", "/Game/Pioneer/Items/Salvage/Pottery_01/T_UI_Icon_Salvage_Pottery_01.T_UI_Icon_Salvage_Pottery_01", []),
        new("DA_UIMetaData_Salvage_PowerBank", "/Game/Pioneer/Items/Salvage/PowerBank/DA_UIMetaData_Salvage_PowerBank", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_POWER_BANK", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Electrical", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/PowerBank/T_UI_Icon_Salvage_PowerBank.T_UI_Icon_Salvage_PowerBank", "/Game/Pioneer/Items/Salvage/PowerBank/T_UI_Icon_Salvage_PowerBank.T_UI_Icon_Salvage_PowerBank", []),
        new("DA_UIMetaData_Salvage_PowerCable", "/Game/Pioneer/Items/Salvage/PowerCable/DA_UIMetaData_Salvage_PowerCable", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_POWER_CABLE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Electrical", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/PowerCable/T_UI_Icon_Salvage_PowerCable.T_UI_Icon_Salvage_PowerCable", "/Game/Pioneer/Items/Salvage/PowerCable/T_UI_Icon_Salvage_PowerCable.T_UI_Icon_Salvage_PowerCable", []),
        new("DA_UIMetaData_Salvage_PowerRod", "/Game/Pioneer/Items/Salvage/PowerRod/DA_UIMetaData_Salvage_PowerRod", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_POWER_ROD", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTING", null), 4, ["UI.ItemClassification.Category.CraftingMaterial.Refined", "UI.ItemClassification.Theme.Exodus"], "/Game/Pioneer/Items/Salvage/PowerRod/T_UI_Icon_Salvage_PowerRod.T_UI_Icon_Salvage_PowerRod", "/Game/Pioneer/Items/Salvage/PowerRod/T_UI_Icon_Salvage_PowerRod.T_UI_Icon_Salvage_PowerRod", []),
        new("DA_UIMetaData_Salvage_Processor", "/Game/Pioneer/Items/Salvage/Processor/DA_UIMetaData_Salvage_Processor", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PROCESSOR", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTING", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Technological"], "/Game/Pioneer/Items/Salvage/Processor/T_UI_Icon_Salvage_Processor.T_UI_Icon_Salvage_Processor", "/Game/Pioneer/Items/Salvage/Processor/T_UI_Icon_Salvage_Processor.T_UI_Icon_Salvage_Processor", []),
        new("DA_UIMetaData_Salvage_Projector_01", "/Game/Pioneer/Items/Salvage/Projector_01/DA_UIMetaData_Salvage_Projector_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PROJECTOR", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/Projector_01/T_UI_Icon_Salvage_Projector_01.T_UI_Icon_Salvage_Projector_01", "/Game/Pioneer/Items/Salvage/Projector_01/T_UI_Icon_Salvage_Projector_01.T_UI_Icon_Salvage_Projector_01", []),
        new("DA_UIMetaData_Salvage_PurificationSystemBlueprint", "/Game/Pioneer/Items/Salvage/PurificationSystemBlueprint/DA_UIMetaData_Salvage_PurificationSystemBlueprint", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_CLEANDREAM_BLUEPRINT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_CLEANDREAM_BLUEPRINT", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Shared/QuestBlueprints/T_UI_Icon_Salvage_Quest_Report.T_UI_Icon_Salvage_Quest_Report", "/Game/Pioneer/Items/Shared/QuestBlueprints/T_UI_Icon_Salvage_Quest_Report.T_UI_Icon_Salvage_Quest_Report", []),
        new("DA_UIMetaData_Salvage_Quest_AivasPatch", "/Game/Pioneer/Items/Salvage/Quest_AivasPatch/DA_UIMetaData_Salvage_Quest_AivasPatch", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", "ID_ITEMNAMES_QUESTITEM_AIVASPATCH", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_QuestItems.ST_ItemDescriptions_QuestItems", "ID_ITEMDESC_QUESTITEM_AIVASPATCH", null), null, ["UI.ItemClassification.Category.Misc.Trinket"], "/Game/Pioneer/Items/Salvage/Quest_AivasPatch/T_UI_Icon_Salvage_Quest_AivasPatch.T_UI_Icon_Salvage_Quest_AivasPatch", "/Game/Pioneer/Items/Salvage/Quest_AivasPatch/T_UI_Icon_Salvage_Quest_AivasPatch.T_UI_Icon_Salvage_Quest_AivasPatch", []),
    ];

    public static IReadOnlyList<ItemsSalvageBatch19EffectEntry> EffectEntries { get; } =
    [
        new("DA_Effect_Salvage_PopPart_PreExplosion", "/Game/Pioneer/Items/Salvage/PopPart/DA_Effect_Salvage_PopPart_PreExplosion", "DA_Effect_Salvage_PopPart_PreExplosion", new(null, "/Game/Pioneer/Effects/Systems/Items/SalvagedPopPart/NS_SalvagePopPart_PreExplosion.NS_SalvagePopPart_PreExplosion"), new(null, null, null, null, "/Game/Pioneer/Audio/Drones/RollBot/RollBot_PrepareSelfDestruct.RollBot_PrepareSelfDestruct"), new(null, null, 5000, 20000)),
    ];

    public static IReadOnlyList<ItemsSalvageBatch19UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Salvage_PopPart", "/Game/Pioneer/Items/Salvage/PopPart/DA_UIMetaData_Salvage_PopPart", "DA_UIMetaData_Salvage_PopPart", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PortableTV", "/Game/Pioneer/Items/Salvage/PortableTV/DA_UIMetaData_Salvage_PortableTV", "DA_UIMetaData_Salvage_PortableTV", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PosterNature_01", "/Game/Pioneer/Items/Salvage/PosterNature_01/DA_UIMetaData_Salvage_PosterNature_01", "DA_UIMetaData_Salvage_PosterNature_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PottedPlant", "/Game/Pioneer/Items/Salvage/PottedPlant/DA_UIMetaData_Salvage_PottedPlant", "DA_UIMetaData_Salvage_PottedPlant", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Pottery_01", "/Game/Pioneer/Items/Salvage/Pottery_01/DA_UIMetaData_Salvage_Pottery_01", "DA_UIMetaData_Salvage_Pottery_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PowerBank", "/Game/Pioneer/Items/Salvage/PowerBank/DA_UIMetaData_Salvage_PowerBank", "DA_UIMetaData_Salvage_PowerBank", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PowerCable", "/Game/Pioneer/Items/Salvage/PowerCable/DA_UIMetaData_Salvage_PowerCable", "DA_UIMetaData_Salvage_PowerCable", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PowerRod", "/Game/Pioneer/Items/Salvage/PowerRod/DA_UIMetaData_Salvage_PowerRod", "DA_UIMetaData_Salvage_PowerRod", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Processor", "/Game/Pioneer/Items/Salvage/Processor/DA_UIMetaData_Salvage_Processor", "DA_UIMetaData_Salvage_Processor", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Projector_01", "/Game/Pioneer/Items/Salvage/Projector_01/DA_UIMetaData_Salvage_Projector_01", "DA_UIMetaData_Salvage_Projector_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PurificationSystemBlueprint", "/Game/Pioneer/Items/Salvage/PurificationSystemBlueprint/DA_UIMetaData_Salvage_PurificationSystemBlueprint", "DA_UIMetaData_Salvage_PurificationSystemBlueprint", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Quest_AivasPatch", "/Game/Pioneer/Items/Salvage/Quest_AivasPatch/DA_UIMetaData_Salvage_Quest_AivasPatch", "DA_UIMetaData_Salvage_Quest_AivasPatch", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
