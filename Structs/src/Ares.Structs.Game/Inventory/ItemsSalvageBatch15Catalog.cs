namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch15LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted item trait entry from <c>UIGameplayItemMetaDataItem_0</c>.
/// </summary>
public sealed record ItemsSalvageBatch15TraitEntry(
    int? DisplayType,
    ItemsSalvageBatch15LocalizationEntry? HeaderText,
    ItemsSalvageBatch15LocalizationEntry? DescriptionText,
    double? ModifierValue);

/// <summary>
/// Extracted item effect stat entry from <c>UIGameplayItemMetaDataItem_0</c>.
/// </summary>
public sealed record ItemsSalvageBatch15ItemEffectStatEntry(
    bool? UseStaticTitle,
    ItemsSalvageBatch15LocalizationEntry? StaticTitle,
    ItemsSalvageBatch15LocalizationEntry? TextFormat,
    double? ModifierValue,
    bool? AlwaysShowSign,
    int? EffectType);

/// <summary>
/// Extracted Niagara settings block preserving absent fields as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch15NiagaraSettings(
    bool? AttachToComponent,
    string? DefaultNiagaraSystemPath);

/// <summary>
/// Extracted audio settings block preserving absent fields as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch15AudioSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    double? NormalOffset,
    double? FadeOutTime,
    string? DefaultSoundPath);

/// <summary>
/// Extracted camera shake settings block preserving unresolved class imports as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch15CameraShakeSettings(
    bool? EnableCameraShake,
    string? CameraShakeClass,
    double? CameraShakeInnerRadius,
    double? CameraShakeOuterRadius);

/// <summary>
/// Extracted <c>DA_Persistence_Salvage_*</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch15PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch15UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsSalvageBatch15LocalizationEntry? ItemName,
    ItemsSalvageBatch15LocalizationEntry? Description,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath,
    IReadOnlyList<ItemsSalvageBatch15TraitEntry> Traits,
    IReadOnlyList<ItemsSalvageBatch15ItemEffectStatEntry> ItemEffectData);

/// <summary>
/// Extracted effects data asset export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch15EffectEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    ItemsSalvageBatch15NiagaraSettings? NiagaraSettings,
    ItemsSalvageBatch15AudioSettings? AudioSettings,
    ItemsSalvageBatch15CameraShakeSettings? CameraShakeSettings);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsSalvageBatch15UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 15 from <c>/Game/Pioneer/Items/Salvage/</c> (25 packages / 33 exports).
/// </summary>
public static class ItemsSalvageBatch15Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<ItemsSalvageBatch15PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_Mat_Snitch_Part", "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/DA_Persistence_Salvage_Mat_Snitch_Part", "DA_Persistence_Salvage_Mat_Snitch_Part", "Online.Item.Salvage.Mat_Snitch_Part", -943023152),
        new("DA_Persistence_Salvage_Mat_Tick_Damaged_Part", "/Game/Pioneer/Items/Salvage/Mat_Tick_Damaged_Part/DA_Persistence_Salvage_Mat_Tick_Damaged_Part", "DA_Persistence_Salvage_Mat_Tick_Damaged_Part", "Online.Item.Salvage.Mat_Tick_Damaged_Part", -1403641624),
        new("DA_Persistence_Salvage_Mat_Tick_Part", "/Game/Pioneer/Items/Salvage/Mat_Tick_Part/DA_Persistence_Salvage_Mat_Tick_Part", "DA_Persistence_Salvage_Mat_Tick_Part", "Online.Item.Salvage.Mat_Tick_Part", -505000565),
        new("DA_Persistence_Salvage_Mat_Tomato", "/Game/Pioneer/Items/Salvage/Mat_Tomato/DA_Persistence_Salvage_Mat_Tomato", "DA_Persistence_Salvage_Mat_Tomato", "Online.Item.Salvage.Mat_Tomato", 612012656),
        new("DA_Persistence_Salvage_Mat_Tomato_Seeds", "/Game/Pioneer/Items/Salvage/Mat_Tomato_Seeds/DA_Persistence_Salvage_Mat_Tomato_Seeds", "DA_Persistence_Salvage_Mat_Tomato_Seeds", "Online.Item.Salvage.Mat_Tomato_Seeds", 2130192341),
        new("DA_Persistence_Salvage_Mat_Tractor_Part", "/Game/Pioneer/Items/Salvage/Mat_Tractor_Part/DA_Persistence_Salvage_Mat_Tractor_Part", "DA_Persistence_Salvage_Mat_Tractor_Part", "Online.Item.Salvage.Mat_Tractor_Part", -2083785278),
        new("DA_Persistence_Salvage_Mat_Wasp_Part", "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/DA_Persistence_Salvage_Mat_Wasp_Part", "DA_Persistence_Salvage_Mat_Wasp_Part", "Online.Item.Salvage.Mat_Wasp_Part", -1712774896),
        new("DA_Persistence_Salvage_Mat_Watermelon", "/Game/Pioneer/Items/Salvage/Mat_Watermelon/DA_Persistence_Salvage_Mat_Watermelon", "DA_Persistence_Salvage_Mat_Watermelon", "Online.Item.Salvage.Mat_Watermelon", -464067675),
        new("DA_Persistence_Salvage_Mat_Watermelon_Seeds", "/Game/Pioneer/Items/Salvage/Mat_Watermelon_Seeds/DA_Persistence_Salvage_Mat_Watermelon_Seeds", "DA_Persistence_Salvage_Mat_Watermelon_Seeds", "Online.Item.Salvage.Mat_Watermelon_Seeds", 2084473947),
        new("DA_Persistence_Salvage_MechanicalComponents", "/Game/Pioneer/Items/Salvage/MechanicalComponents/DA_Persistence_Salvage_MechanicalComponents", "DA_Persistence_Salvage_MechanicalComponents", "Online.Item.Salvage.MechanicalComponents", 1959573223),
        new("DA_Persistence_Salvage_MedicalGown", "/Game/Pioneer/Items/Salvage/MedicalGown/DA_Persistence_Salvage_MedicalGown", "DA_Persistence_Salvage_MedicalGown", "Online.Item.Salvage.MedicalGown", -1940549357),
        new("DA_Persistence_Salvage_MedicalKitBroken_01", "/Game/Pioneer/Items/Salvage/MedicalKitBroken/DA_Persistence_Salvage_MedicalKitBroken_01", "DA_Persistence_Salvage_MedicalKitBroken_01", "Online.Item.Salvage.FusedMedicalKit", 593277545),
        new("DA_Persistence_Salvage_MediumGunParts", "/Game/Pioneer/Items/Salvage/MediumGunParts/DA_Persistence_Salvage_MediumGunParts", "DA_Persistence_Salvage_MediumGunParts", "Online.Item.Salvage.MediumGunParts", -637598838),
        new("DA_Persistence_Salvage_MeerkatDronePart", "/Game/Pioneer/Items/Salvage/MeerkatDronePart/DA_Persistence_Salvage_MeerkatDronePart", "DA_Persistence_Salvage_MeerkatDronePart", "Online.Item.Salvage.MeerkatDronePart", -575510426),
    ];

    public static IReadOnlyList<ItemsSalvageBatch15UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Salvage_Mat_RollBot_Damaged_Part", "/Game/Pioneer/Items/Salvage/Mat_RollBot_Damaged_Part/DA_UIMetaData_Salvage_Mat_RollBot_Damaged_Part", "UIGameplayItemMetaDataItem_0", null, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DAMAGED_FIREBALL_BURNER", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 1, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_RollBot_Damaged_Part/T_UI_Icon_Salvage_Mat_RollBot_Damaged_Part.T_UI_Icon_Salvage_Mat_RollBot_Damaged_Part", "/Game/Pioneer/Items/Salvage/Mat_RollBot_Damaged_Part/T_UI_Icon_Salvage_Mat_RollBot_Damaged_Part.T_UI_Icon_Salvage_Mat_RollBot_Damaged_Part", [], []),
        new("DA_UIMetaData_Salvage_Mat_Snitch_Part", "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/DA_UIMetaData_Salvage_Mat_Snitch_Part", "UIGameplayItemMetaDataItem_0", null, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_SNITCH_SCANNER", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGARCALLOY", null), 2, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Property.Usable"], "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/T_UI_Icon_Salvage_Mat_Snitch_Part.T_UI_Icon_Salvage_Mat_Snitch_Part", "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/T_UI_Icon_Salvage_Mat_Snitch_Part.T_UI_Icon_Salvage_Mat_Snitch_Part", [new ItemsSalvageBatch15TraitEntry(1, new ItemsSalvageBatch15LocalizationEntry("None", null, null, null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESCRIPTIONS_USEINDICATORS_SNITCH_PART", null), 0)], []),
        new("DA_UIMetaData_Salvage_Mat_Tick_Damaged_Part", "/Game/Pioneer/Items/Salvage/Mat_Tick_Damaged_Part/DA_UIMetaData_Salvage_Mat_Tick_Damaged_Part", "UIGameplayItemMetaDataItem_0", null, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DAMAGED_TICK_POD", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 1, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Tick_Damaged_Part/T_UI_Icon_Salvage_Mat_Tick_Damaged_Part_A.T_UI_Icon_Salvage_Mat_Tick_Damaged_Part_A", "/Game/Pioneer/Items/Salvage/Mat_Tick_Damaged_Part/T_UI_Icon_Salvage_Mat_Tick_Damaged_Part_A.T_UI_Icon_Salvage_Mat_Tick_Damaged_Part_A", [], []),
        new("DA_UIMetaData_Salvage_Mat_Tick_Part", "/Game/Pioneer/Items/Salvage/Mat_Tick_Part/DA_UIMetaData_Salvage_Mat_Tick_Part", "UIGameplayItemMetaDataItem_0", null, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_TICK_POD", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 2, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Tick_Part/T_UI_Icon_Salvage_Mat_Tick_Part.T_UI_Icon_Salvage_Mat_Tick_Part", "/Game/Pioneer/Items/Salvage/Mat_Tick_Part/T_UI_Icon_Salvage_Mat_Tick_Part.T_UI_Icon_Salvage_Mat_Tick_Part", [], []),
        new("DA_UIMetaData_Salvage_Mat_Wasp_Part", "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/DA_UIMetaData_Salvage_Mat_Wasp_Part", "UIGameplayItemMetaDataItem_0", null, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_WASP_DRIVER", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGARCALLOY", null), 3, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Property.Usable"], "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/T_UI_Icon_Salvage_Mat_Wasp_Part.T_UI_Icon_Salvage_Mat_Wasp_Part", "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/T_UI_Icon_Salvage_Mat_Wasp_Part.T_UI_Icon_Salvage_Mat_Wasp_Part", [new ItemsSalvageBatch15TraitEntry(1, new ItemsSalvageBatch15LocalizationEntry("None", null, null, null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESCRIPTIONS_USEINDICATORS_WASP_PART", null), 0)], [new ItemsSalvageBatch15ItemEffectStatEntry(true, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_FLATDAMAGE", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DEFAULT", null), 80, false, 2), new ItemsSalvageBatch15ItemEffectStatEntry(true, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_RADIUS", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_RADIUS_METERS", null), 5, false, 2)]),
        new("DA_UIMetaData_Salvage_MechanicalComponents", "/Game/Pioneer/Items/Salvage/MechanicalComponents/DA_UIMetaData_Salvage_MechanicalComponents", "UIGameplayItemMetaDataItem_0", null, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MECHANICAL_COMPONENTS", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESCRIPTIONS_USEINDICATORS_MECHANICAL_COMPONENTS", null), 2, ["UI.ItemClassification.Theme.Mechanical", "UI.ItemClassification.Category.CraftingMaterial.Refined"], "/Game/Pioneer/Items/Salvage/MechanicalComponents/T_UI_Icon_Salvage_MechanicalComponents.T_UI_Icon_Salvage_MechanicalComponents", "/Game/Pioneer/Items/Salvage/MechanicalComponents/T_UI_Icon_Salvage_MechanicalComponents.T_UI_Icon_Salvage_MechanicalComponents", [], []),
        new("DA_UIMetaData_Salvage_MedicalKitBroken_01", "/Game/Pioneer/Items/Salvage/MedicalKitBroken/DA_UIMetaData_Salvage_MedicalKitBroken_01", "UIGameplayItemMetaDataItem_0", null, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_RUSTED_SHUT_MEDICAL_KIT", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Medical"], "/Game/Pioneer/Items/Salvage/MedicalKitBroken/T_UI_Icon_Salvage_MedicalKitBroken_01.T_UI_Icon_Salvage_MedicalKitBroken_01", "/Game/Pioneer/Items/Salvage/MedicalKitBroken/T_UI_Icon_Salvage_MedicalKitBroken_01.T_UI_Icon_Salvage_MedicalKitBroken_01", [], []),
        new("DA_UIMetaData_Salvage_MediumGunParts", "/Game/Pioneer/Items/Salvage/MediumGunParts/DA_UIMetaData_Salvage_MediumGunParts", "UIGameplayItemMetaDataItem_0", null, new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MEDIUM_GUN_PARTS", null), new ItemsSalvageBatch15LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_MEDIUMGUNPARTS", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Raider", "UI.ItemClassification.Theme.Security"], "/Game/Pioneer/Items/Salvage/MediumGunParts/T_UI_Icon_Salvage_MediumGunParts.T_UI_Icon_Salvage_MediumGunParts", "/Game/Pioneer/Items/Salvage/MediumGunParts/T_UI_Icon_Salvage_MediumGunParts.T_UI_Icon_Salvage_MediumGunParts", [], []),
    ];

    public static IReadOnlyList<ItemsSalvageBatch15EffectEntry> EffectEntries { get; } =
    [
        new("DA_CallReinforcements_Snitch_Part_Begin", "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/DA_CallReinforcements_Snitch_Part_Begin", "DA_CallReinforcements_Snitch_Part_Begin", new ItemsSalvageBatch15NiagaraSettings(true, "/Game/Pioneer/Effects/Systems/Enemies/Snitch/NS_SnitchSkybeam.NS_SnitchSkybeam"), new ItemsSalvageBatch15AudioSettings(true, 2, null, 2, "/Game/Pioneer/Audio/Drones/Drone_Signals/AirStrikeMarker/AirStrike_Countdown.AirStrike_Countdown"), null),
        new("DA_CallReinforcements_Snitch_Part_End", "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/DA_CallReinforcements_Snitch_Part_End", "DA_CallReinforcements_Snitch_Part_End", null, new ItemsSalvageBatch15AudioSettings(true, 2, null, 0, "/Game/Pioneer/Audio/Drones/Drone_Signals/AirStrikeMarker/AirStrike_Alarm.AirStrike_Alarm"), null),
        new("DA_Explosion_Salvage_Mat_Wasp_Part", "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/DA_Explosion_Salvage_Mat_Wasp_Part", "DA_Explosion_Salvage_Mat_Wasp_Part", new ItemsSalvageBatch15NiagaraSettings(null, "/Game/Pioneer/Effects/Systems/Explosion/NS_Explosion_HEGrenade_Medium.NS_Explosion_HEGrenade_Medium"), new ItemsSalvageBatch15AudioSettings(null, null, 20, null, "/Game/Pioneer/Audio/Explosions/Explosion_Barrel.Explosion_Barrel"), new ItemsSalvageBatch15CameraShakeSettings(true, null, 300, 3000)),
    ];

    public static IReadOnlyList<ItemsSalvageBatch15UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Salvage_Mat_RollBot_Damaged_Part", "/Game/Pioneer/Items/Salvage/Mat_RollBot_Damaged_Part/DA_UIMetaData_Salvage_Mat_RollBot_Damaged_Part", "DA_UIMetaData_Salvage_Mat_RollBot_Damaged_Part", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Mat_Snitch_Part", "/Game/Pioneer/Items/Salvage/Mat_Snitch_Part/DA_UIMetaData_Salvage_Mat_Snitch_Part", "DA_UIMetaData_Salvage_Mat_Snitch_Part", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Mat_Tick_Damaged_Part", "/Game/Pioneer/Items/Salvage/Mat_Tick_Damaged_Part/DA_UIMetaData_Salvage_Mat_Tick_Damaged_Part", "DA_UIMetaData_Salvage_Mat_Tick_Damaged_Part", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Mat_Tick_Part", "/Game/Pioneer/Items/Salvage/Mat_Tick_Part/DA_UIMetaData_Salvage_Mat_Tick_Part", "DA_UIMetaData_Salvage_Mat_Tick_Part", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Mat_Wasp_Part", "/Game/Pioneer/Items/Salvage/Mat_Wasp_Part/DA_UIMetaData_Salvage_Mat_Wasp_Part", "DA_UIMetaData_Salvage_Mat_Wasp_Part", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MechanicalComponents", "/Game/Pioneer/Items/Salvage/MechanicalComponents/DA_UIMetaData_Salvage_MechanicalComponents", "DA_UIMetaData_Salvage_MechanicalComponents", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MedicalKitBroken_01", "/Game/Pioneer/Items/Salvage/MedicalKitBroken/DA_UIMetaData_Salvage_MedicalKitBroken_01", "DA_UIMetaData_Salvage_MedicalKitBroken_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_MediumGunParts", "/Game/Pioneer/Items/Salvage/MediumGunParts/DA_UIMetaData_Salvage_MediumGunParts", "DA_UIMetaData_Salvage_MediumGunParts", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
