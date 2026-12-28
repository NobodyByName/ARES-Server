namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsSalvageBatch18LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted trait entry from <c>UIGameplayItemMetaDataItem_0</c>.
/// </summary>
public sealed record ItemsSalvageBatch18TraitEntry(
    int DisplayType,
    ItemsSalvageBatch18LocalizationEntry? HeaderText,
    ItemsSalvageBatch18LocalizationEntry? DescriptionText,
    int ModifierValue);

/// <summary>
/// Extracted <c>DA_Persistence_Salvage_*</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch18PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Salvage/</c>.
/// </summary>
public sealed record ItemsSalvageBatch18UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsSalvageBatch18LocalizationEntry? ItemName,
    ItemsSalvageBatch18LocalizationEntry? Description,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath,
    IReadOnlyList<ItemsSalvageBatch18TraitEntry> Traits);

/// <summary>
/// Extracted <c>DA_Effect_Salvage_*</c> VFX/audio effect export.
/// </summary>
public sealed record ItemsSalvageBatch18EffectEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? NiagaraSystemPath,
    bool? AudioAttachToComponent,
    int? AudioAttachmentRule,
    string? AudioDefaultSoundPath,
    double? AudioFadeOutTime,
    bool? DecalAttachToComponent,
    string? DecalMaterialPath,
    double? DecalRadiusX,
    double? DecalRadiusY,
    double? DecalRadiusZ,
    double? DecalRandomScaleFactor,
    double? DecalLifeTime,
    double? DecalFadeOutTime,
    IReadOnlyList<string>? DecalSurfaceTypeMappings,
    bool? EnableCameraShake,
    string? CameraShakeClass,
    double? CameraShakeInnerRadius,
    double? CameraShakeOuterRadius,
    double? CameraShakeFalloff);

/// <summary>
/// Extracted <c>DA_Animation_Container_Salvage_PopPart</c> export.
/// </summary>
public sealed record ItemsSalvageBatch18AnimationContainerEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? BasePose,
    string? PrimaryUseAnimations,
    string? AnimationTagName,
    int CombatLocomotionStyle,
    double WeaponSwagTransFrequency,
    double WeaponSwagWeightScale,
    double WeaponSwagRotFrequency,
    double WeaponSwagRotationAlpha,
    int RightHandItemShape,
    string? ArchetypeLocoStateAsset,
    double RightHandItemSize,
    int LeftHandItemShape,
    double LeftHandItemSize,
    IReadOnlyList<string> IkOffsets);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsSalvageBatch18UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 18 from <c>/Game/Pioneer/Items/Salvage/</c> (25 packages / 36 exports).
/// </summary>
public static class ItemsSalvageBatch18Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 36;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 11;

    public static IReadOnlyList<ItemsSalvageBatch18PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_Paint", "/Game/Pioneer/Items/Salvage/Paint/DA_Persistence_Salvage_Paint", "DA_Persistence_Salvage_Paint", "Online.Item.Salvage.Paint", 331753631),
        new("DA_Persistence_Salvage_PaintedBox_01", "/Game/Pioneer/Items/Salvage/PaintedBox_01/DA_Persistence_Salvage_PaintedBox_01", "DA_Persistence_Salvage_PaintedBox_01", "Online.Item.Salvage.PaintedBox_01", 2066859179),
        new("DA_Persistence_Salvage_Parachute_01", "/Game/Pioneer/Items/Salvage/Parachute_01/DA_Persistence_Salvage_Parachute_01", "DA_Persistence_Salvage_Parachute_01", "Online.Item.Salvage.Parachute_01", -1170955422),
        new("DA_Persistence_Salvage_PatrolCarKey", "/Game/Pioneer/Items/Salvage/PatrolCarKey/DA_Persistence_Salvage_PatrolCarKey", "DA_Persistence_Salvage_PatrolCarKey", "Online.Item.Salvage.PatrolCarKey", -16809548),
        new("DA_Persistence_Salvage_Peppermint_Part", "/Game/Pioneer/Items/Salvage/Peppermint_Part/DA_Persistence_Salvage_Peppermint_Part", "DA_Persistence_Salvage_Peppermint_Part", "Online.Item.Salvage.Peppermint_Part", -876378926),
        new("DA_Persistence_Salvage_Phone_01", "/Game/Pioneer/Items/Salvage/Phone_01/DA_Persistence_Salvage_Phone_01", "DA_Persistence_Salvage_Phone_01", "Online.Item.Salvage.Cellphone", 2043067003),
        new("DA_Persistence_Salvage_PilgrimsPeakSecurityCode", "/Game/Pioneer/Items/Salvage/PilgrimsPeakSecurityCode/DA_Persistence_Salvage_PilgrimsPeakSecurityCode", "DA_Persistence_Salvage_PilgrimsPeakSecurityCode", "Online.Item.Salvage.PilgrimsPeakSecurityCode", 989020743),
        new("DA_Persistence_Salvage_Planks", "/Game/Pioneer/Items/Salvage/Planks/DA_Persistence_Salvage_Planks", "DA_Persistence_Salvage_Planks", "Online.Item.Salvage.Planks", 1086410133),
        new("DA_Persistence_Salvage_Plastic", "/Game/Pioneer/Items/Salvage/Plastic/DA_Persistence_Salvage_Plastic", "DA_Persistence_Salvage_Plastic", "Online.Item.Salvage.Plastic", 828947161),
        new("DA_Persistence_Salvage_PlasticTrash", "/Game/Pioneer/Items/Salvage/PlasticTrash/DA_Persistence_Salvage_PlasticTrash", "DA_Persistence_Salvage_PlasticTrash", "Online.Item.Salvage.PlasticTrash", 373384136),
        new("DA_Persistence_Salvage_PollutedAirFilter", "/Game/Pioneer/Items/Salvage/PollutedAirFilter/DA_Persistence_Salvage_PollutedAirFilter", "DA_Persistence_Salvage_PollutedAirFilter", "Online.Item.Salvage.PollutedAirFilter", 424739364),
    ];

    public static IReadOnlyList<ItemsSalvageBatch18UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Salvage_OldBook", "/Game/Pioneer/Items/Salvage/OldBook/DA_UIMetaData_Salvage_OldBook", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_OLDBOOK", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_OLDBOOK_DESCRIPTION", null), 1, ["UI.ItemClassification.Category.Misc.StudyItem"], "/Game/Pioneer/Items/Salvage/OldBook/T_UI_Icon_Salvage_OldBook.T_UI_Icon_Salvage_OldBook", "/Game/Pioneer/Items/Salvage/OldBook/T_UI_Icon_Salvage_OldBook.T_UI_Icon_Salvage_OldBook", []),
        new("DA_UIMetaData_Salvage_Paint", "/Game/Pioneer/Items/Salvage/Paint/DA_UIMetaData_Salvage_Paint", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_STENCILPARTS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_PAINT_DESCRIPTION", null), 4, ["UI.ItemClassification.Category.CraftingMaterial.Basic", "UI.ItemClassification.Theme.Commercial", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Industrial"], "/Game/Pioneer/Items/Salvage/Paint/T_UI_Icon_Salvage_Paint.T_UI_Icon_Salvage_Paint", "/Game/Pioneer/Items/Salvage/Paint/T_UI_Icon_Salvage_Paint.T_UI_Icon_Salvage_Paint", []),
        new("DA_UIMetaData_Salvage_PaintedBox_01", "/Game/Pioneer/Items/Salvage/PaintedBox_01/DA_UIMetaData_Salvage_PaintedBox_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PAINTED_BOX", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_SELLINGLOW", null), 2, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld"], "/Game/Pioneer/Items/Salvage/PaintedBox_01/T_UI_Icon_Salvage_PaintedBox_01.T_UI_Icon_Salvage_PaintedBox_01", "/Game/Pioneer/Items/Salvage/PaintedBox_01/T_UI_Icon_Salvage_PaintedBox_01.T_UI_Icon_Salvage_PaintedBox_01", []),
        new("DA_UIMetaData_Salvage_Parachute_01", "/Game/Pioneer/Items/Salvage/Parachute_01/DA_UIMetaData_Salvage_Parachute_01", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_BROKEN_PARACHUTE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 2, ["UI.ItemClassification.Theme.Exodus", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Parachute_01/T_UI_Icon_Salvage_Parachute_01.T_UI_Icon_Salvage_Parachute_01", "/Game/Pioneer/Items/Salvage/Parachute_01/T_UI_Icon_Salvage_Parachute_01.T_UI_Icon_Salvage_Parachute_01", []),
        new("DA_UIMetaData_Salvage_PatrolCarKey", "/Game/Pioneer/Items/Salvage/PatrolCarKey/DA_UIMetaData_Salvage_PatrolCarKey", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PATROL_CAR_KEY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_BLUEGATEKEY4", null), 2, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Salvage/PatrolCarKey/T_UI_Icon_Salvage_PatrolCarKey.T_UI_Icon_Salvage_PatrolCarKey", "/Game/Pioneer/Items/Salvage/PatrolCarKey/T_UI_Icon_Salvage_PatrolCarKey.T_UI_Icon_Salvage_PatrolCarKey", []),
        new("DA_UIMetaData_Salvage_Peppermint_Part", "/Game/Pioneer/Items/Salvage/Peppermint_Part/DA_UIMetaData_Salvage_Peppermint_Part", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PEPPERMINT_PART", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 5, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Peppermint_Part/T_UI_Icon_Salvage_Peppermint_Part.T_UI_Icon_Salvage_Peppermint_Part", "/Game/Pioneer/Items/Salvage/Peppermint_Part/T_UI_Icon_Salvage_Peppermint_Part.T_UI_Icon_Salvage_Peppermint_Part", []),
        new("DA_UIMetaData_Salvage_PilgrimsPeakSecurityCode", "/Game/Pioneer/Items/Salvage/PilgrimsPeakSecurityCode/DA_UIMetaData_Salvage_PilgrimsPeakSecurityCode", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PILGRIM_S_PEAK_SECURITY_CODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_SECURITYCODE", null), null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Shared/SecurityCode_01/T_UI_Icon_Salvage_AncientFortSecurityCode.T_UI_Icon_Salvage_AncientFortSecurityCode", "/Game/Pioneer/Items/Shared/SecurityCode_01/T_UI_Icon_Salvage_AncientFortSecurityCode.T_UI_Icon_Salvage_AncientFortSecurityCode", [new(1, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESCRIPTIONS_USEINDICATORS_USED_LOCKED_GATE", null), 0)]),
        new("DA_UIMetaData_Salvage_Planks", "/Game/Pioneer/Items/Salvage/Planks/DA_UIMetaData_Salvage_Planks", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PLANKS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTING", null), 1, ["UI.ItemClassification.Category.CraftingMaterial.Basic"], "/Game/Pioneer/Items/Salvage/Planks/T_UI_Icon_Salvage_Planks.T_UI_Icon_Salvage_Planks", "/Game/Pioneer/Items/Salvage/Planks/T_UI_Icon_Salvage_Planks.T_UI_Icon_Salvage_Planks", []),
        new("DA_UIMetaData_Salvage_Plastic", "/Game/Pioneer/Items/Salvage/Plastic/DA_UIMetaData_Salvage_Plastic", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PLASTIC_PARTS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTINGBROAD", null), 1, ["UI.ItemClassification.Category.CraftingMaterial.Basic", "UI.ItemClassification.Theme.Commercial", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Technological"], "/Game/Pioneer/Items/Salvage/Plastic/T_UI_Icon_Salvage_Plastic.T_UI_Icon_Salvage_Plastic", "/Game/Pioneer/Items/Salvage/Plastic/T_UI_Icon_Salvage_Plastic.T_UI_Icon_Salvage_Plastic", []),
        new("DA_UIMetaData_Salvage_PlasticTrash", "/Game/Pioneer/Items/Salvage/PlasticTrash/DA_UIMetaData_Salvage_PlasticTrash", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_PLASTIC_TRASH", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGPLASTIC", null), 2, ["UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/PlasticTrash/T_UI_Icon_Salvage_PlasticTrash.T_UI_Icon_Salvage_PlasticTrash", "/Game/Pioneer/Items/Salvage/PlasticTrash/T_UI_Icon_Salvage_PlasticTrash.T_UI_Icon_Salvage_PlasticTrash", []),
        new("DA_UIMetaData_Salvage_PollutedAirFilter", "/Game/Pioneer/Items/Salvage/PollutedAirFilter/DA_UIMetaData_Salvage_PollutedAirFilter", "UIGameplayItemMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_POLLUTED_AIR_FILTER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null), 3, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Industrial"], "/Game/Pioneer/Items/Salvage/PollutedAirFilter/T_UI_Icon_Salvage_PollutedAirFilter_A.T_UI_Icon_Salvage_PollutedAirFilter_A", "/Game/Pioneer/Items/Salvage/PollutedAirFilter/T_UI_Icon_Salvage_PollutedAirFilter_A.T_UI_Icon_Salvage_PollutedAirFilter_A", []),
    ];

    public static IReadOnlyList<ItemsSalvageBatch18EffectEntry> EffectEntries { get; } =
    [
        new("DA_Effect_Salvage_PopPart_Deployed", "/Game/Pioneer/Items/Salvage/PopPart/DA_Effect_Salvage_PopPart_Deployed", "DA_Effect_Salvage_PopPart_Deployed", null, true, 2, "/Game/Pioneer/Audio/Gadgets/TimedBomb/TimedBomb_Deploy.TimedBomb_Deploy", null, null, null, null, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_Effect_Salvage_PopPart_Explosion", "/Game/Pioneer/Items/Salvage/PopPart/DA_Effect_Salvage_PopPart_Explosion", "DA_Effect_Salvage_PopPart_Explosion", "/Game/Pioneer/Effects/Systems/Items/SalvagedPopPart/NS_SalvagePopPart_Explosion.NS_SalvagePopPart_Explosion", null, null, "/Game/Pioneer/Audio/Destruction/DroneDamage/DronePartFuel_Destroyed.DronePartFuel_Destroyed", 4, false, "/Game/Pioneer/Effects/Materials/Generic/Decals/MI_FX_GrenadeScorchMark.MI_FX_GrenadeScorchMark", 384, 384, 384, 2, 30, 5, ["[SurfaceType9, Ares.GameDataExtract.Properties.PropertyBag]"], true, null, 2500, 20000, 3),
    ];

    public static IReadOnlyList<ItemsSalvageBatch18AnimationContainerEntry> AnimationContainerEntries { get; } =
    [
        new("DA_Animation_Container_Salvage_PopPart", "/Game/Pioneer/Items/Salvage/PopPart/DA_Animation_Container_Salvage_PopPart", "DA_Animation_Container_Salvage_PopPart", null, null, "Animation.Item.Gadget.TwoHanded.Deployable", 1, 4, 0.5, 3, 0.75, 3, null, 20, 3, 4.359998, ["[EGripType::Default, Ares.GameDataExtract.Properties.PropertyBag]"]),
    ];

    public static IReadOnlyList<ItemsSalvageBatch18UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Salvage_OldBook", "/Game/Pioneer/Items/Salvage/OldBook/DA_UIMetaData_Salvage_OldBook", "DA_UIMetaData_Salvage_OldBook", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Paint", "/Game/Pioneer/Items/Salvage/Paint/DA_UIMetaData_Salvage_Paint", "DA_UIMetaData_Salvage_Paint", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PaintedBox_01", "/Game/Pioneer/Items/Salvage/PaintedBox_01/DA_UIMetaData_Salvage_PaintedBox_01", "DA_UIMetaData_Salvage_PaintedBox_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Parachute_01", "/Game/Pioneer/Items/Salvage/Parachute_01/DA_UIMetaData_Salvage_Parachute_01", "DA_UIMetaData_Salvage_Parachute_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PatrolCarKey", "/Game/Pioneer/Items/Salvage/PatrolCarKey/DA_UIMetaData_Salvage_PatrolCarKey", "DA_UIMetaData_Salvage_PatrolCarKey", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Peppermint_Part", "/Game/Pioneer/Items/Salvage/Peppermint_Part/DA_UIMetaData_Salvage_Peppermint_Part", "DA_UIMetaData_Salvage_Peppermint_Part", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PilgrimsPeakSecurityCode", "/Game/Pioneer/Items/Salvage/PilgrimsPeakSecurityCode/DA_UIMetaData_Salvage_PilgrimsPeakSecurityCode", "DA_UIMetaData_Salvage_PilgrimsPeakSecurityCode", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Planks", "/Game/Pioneer/Items/Salvage/Planks/DA_UIMetaData_Salvage_Planks", "DA_UIMetaData_Salvage_Planks", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_Plastic", "/Game/Pioneer/Items/Salvage/Plastic/DA_UIMetaData_Salvage_Plastic", "DA_UIMetaData_Salvage_Plastic", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PlasticTrash", "/Game/Pioneer/Items/Salvage/PlasticTrash/DA_UIMetaData_Salvage_PlasticTrash", "DA_UIMetaData_Salvage_PlasticTrash", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Salvage_PollutedAirFilter", "/Game/Pioneer/Items/Salvage/PollutedAirFilter/DA_UIMetaData_Salvage_PollutedAirFilter", "DA_UIMetaData_Salvage_PollutedAirFilter", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
