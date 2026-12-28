namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsFirearmsBatch23LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted item trait entry from <c>UIGameplayItemMetaDataItem_0</c>.
/// </summary>
public sealed record ItemsFirearmsBatch23TraitEntry(
    int? DisplayType,
    ItemsFirearmsBatch23LocalizationEntry? HeaderText,
    ItemsFirearmsBatch23LocalizationEntry? DescriptionText,
    double? ModifierValue);

/// <summary>
/// Extracted item effect stat entry from <c>DA_Upgrade_*</c>.
/// </summary>
public sealed record ItemsFirearmsBatch23ItemEffectStatEntry(
    bool? UseStaticTitle,
    ItemsFirearmsBatch23LocalizationEntry? StaticTitle,
    ItemsFirearmsBatch23LocalizationEntry? TextFormat,
    double? ModifierValue,
    bool? AlwaysShowSign,
    int? EffectType);

/// <summary>
/// Extracted <c>DA_Persistence_*</c> export from <c>/Game/Pioneer/Items/Firearms/</c>.
/// </summary>
public sealed record ItemsFirearmsBatch23PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem_0</c> export from <c>/Game/Pioneer/Items/Firearms/</c>.
/// </summary>
public sealed record ItemsFirearmsBatch23UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsFirearmsBatch23LocalizationEntry? ItemName,
    ItemsFirearmsBatch23LocalizationEntry? Description,
    int? QualityLevel,
    int? UpgradeLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath,
    string? TinyIconPath,
    IReadOnlyList<ItemsFirearmsBatch23TraitEntry> Traits);

/// <summary>
/// Extracted <c>DA_Redirector_*</c> export preserving unresolved import refs and absent quality levels as <see langword="null"/>.
/// </summary>
public sealed record ItemsFirearmsBatch23RedirectorEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Extracted <c>DA_Upgrade_*</c> export preserving unresolved weapon mod imports as <see langword="null"/>.
/// </summary>
public sealed record ItemsFirearmsBatch23UpgradeEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? WeaponMod,
    ItemsFirearmsBatch23LocalizationEntry? DisplayName,
    ItemsFirearmsBatch23LocalizationEntry? Description,
    string? IconPath,
    bool? IsAscensionNode,
    IReadOnlyList<string> Children,
    IReadOnlyList<IReadOnlyList<string>> IncompatibleNodeGroups,
    IReadOnlyList<ItemsFirearmsBatch23ItemEffectStatEntry> ItemEffectData);

/// <summary>
/// Extracted weapon animations export preserving unresolved animation sequence imports as <see langword="null"/>.
/// </summary>
public sealed record ItemsFirearmsBatch23WeaponAnimationsEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? GunUpPose,
    string? LeftHandWeaponGrip,
    string? RightHandWeaponGrip,
    bool? UseGunDownGripAsRestGrip,
    double? BaseReloadBlendOutPoint,
    double? ReloadActionTriggerTime,
    IReadOnlyList<double> PreferredSpeedScaleRange,
    int ReloadActionCount,
    double? FireEndBlendOutPoint,
    double? AdsFireEndBlendOutPoint,
    IReadOnlyList<double> FireActionBlendOutPoints,
    IReadOnlyList<double> AdsFireActionBlendOutPoints,
    bool? UseCustomOneHandedFireAction,
    IReadOnlyList<double> OneHandedFireActionBlendOutPoints,
    bool? UseCustomAdsOneHandedFireAction,
    IReadOnlyList<double> AdsOneHandedFireActionBlendOutPoints);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsFirearmsBatch23UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 23 from <c>/Game/Pioneer/Items/Firearms/</c> (25 packages / 31 exports).
/// </summary>
public static class ItemsFirearmsBatch23Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 31;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 6;

    public static IReadOnlyList<ItemsFirearmsBatch23PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_SniperRifle_BoltAction_Medium_01_T0", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Qualities/DA_Persistence_SniperRifle_BoltAction_Medium_01_T0", "DA_Persistence_SniperRifle_BoltAction_Medium_01_T0", "Online.Item.Weapon.Firearm.SniperRifle.BoltAction_Medium_01.T0", -1435588212),
        new("DA_Persistence_SniperRifle_BoltAction_Medium_01_T1", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Qualities/DA_Persistence_SniperRifle_BoltAction_Medium_01_T1", "DA_Persistence_SniperRifle_BoltAction_Medium_01_T1", "Online.Item.Weapon.Firearm.SniperRifle.BoltAction_Medium_01.T1", 1640126922),
        new("DA_Persistence_SniperRifle_BoltAction_Medium_01_T2", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Qualities/DA_Persistence_SniperRifle_BoltAction_Medium_01_T2", "DA_Persistence_SniperRifle_BoltAction_Medium_01_T2", "Online.Item.Weapon.Firearm.SniperRifle.BoltAction_Medium_01.T2", 30472313),
        new("DA_Persistence_SniperRifle_BoltAction_Medium_01_T3", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Qualities/DA_Persistence_SniperRifle_BoltAction_Medium_01_T3", "DA_Persistence_SniperRifle_BoltAction_Medium_01_T3", "Online.Item.Weapon.Firearm.SniperRifle.BoltAction_Medium_01.T3", 352204774),
        new("DA_Persistence_Special_BeamRifle_01_Ascended", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/DA_Persistence_Special_BeamRifle_01_Ascended", "DA_Persistence_Special_BeamRifle_01_Ascended", "Online.Item.Weapon.Firearm.Special.BeamRifle_01.Ascended", 1665323061),
        new("DA_Persistence_Special_BeamRifle_01_AntiWeakPoint", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Persistence_Special_BeamRifle_01_AntiWeakPoint", "DA_Persistence_Special_BeamRifle_01_AntiWeakPoint", "Online.Item.Weapon.Firearm.Special.BeamRifle_01.Ascended.AntiWeakPoint", 1603607589),
        new("DA_Persistence_Special_BeamRifle_01_AntiWeakPoint_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Persistence_Special_BeamRifle_01_AntiWeakPoint_BiggerMag", "DA_Persistence_Special_BeamRifle_01_AntiWeakPoint_BiggerMag", "Online.Item.Weapon.Firearm.Special.BeamRifle_01.Ascended.AntiWeakPoint_BiggerMag", 1830584054),
        new("DA_Persistence_Special_BeamRifle_01_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Persistence_Special_BeamRifle_01_BiggerMag", "DA_Persistence_Special_BeamRifle_01_BiggerMag", "Online.Item.Weapon.Firearm.Special.BeamRifle_01.Ascended.BiggerMag", -1783409882),
        new("DA_Persistence_Special_BeamRifle_01_RampingDamage", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Persistence_Special_BeamRifle_01_RampingDamage", "DA_Persistence_Special_BeamRifle_01_RampingDamage", "Online.Item.Weapon.Firearm.Special.BeamRifle_01.Ascended.RampingDamage", -490530563),
        new("DA_Persistence_Special_BeamRifle_01_RampingDamage_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Persistence_Special_BeamRifle_01_RampingDamage_BiggerMag", "DA_Persistence_Special_BeamRifle_01_RampingDamage_BiggerMag", "Online.Item.Weapon.Firearm.Special.BeamRifle_01.Ascended.RampingDamage_BiggerMag", 371744513),
    ];

    public static IReadOnlyList<ItemsFirearmsBatch23UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_Special_BeamRifle_01_Ascended", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/DA_UIMetaData_Special_BeamRifle_01_Ascended", "UIGameplayItemMetaDataItem_11", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_SPECIAL_BEAMRIFLE_01", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_SPECIAL_BEAMRIFLE_01", null), 6, 5, ["UI.ItemClassification.Category.Firearm.Special"], "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0", "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy", [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYSTRONG", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT_EXPERIMENTAL", null), 0)]),
        new("DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint", "UIGameplayItemMetaDataItem_11", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_SPECIAL_BEAMRIFLE_01", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_SPECIAL_BEAMRIFLE_01", null), 6, 5, ["UI.ItemClassification.Category.Firearm.Special"], "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0", "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy", [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_MODERATE", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT_EXPERIMENTAL", null), 0)]),
        new("DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint_BiggerMag", "UIGameplayItemMetaDataItem_11", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_SPECIAL_BEAMRIFLE_01", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_SPECIAL_BEAMRIFLE_01", null), 6, 5, ["UI.ItemClassification.Category.Firearm.Special"], "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0", "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy", [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_MODERATE", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT_EXPERIMENTAL", null), 0)]),
        new("DA_UIMetaData_Special_BeamRifle_01_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_BiggerMag", "UIGameplayItemMetaDataItem_11", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_SPECIAL_BEAMRIFLE_01", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_SPECIAL_BEAMRIFLE_01", null), 6, 5, ["UI.ItemClassification.Category.Firearm.Special"], "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0", "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy", [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYSTRONG", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT_EXPERIMENTAL", null), 0)]),
        new("DA_UIMetaData_Special_BeamRifle_01_RampingDamage", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_RampingDamage", "UIGameplayItemMetaDataItem_11", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_SPECIAL_BEAMRIFLE_01", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_SPECIAL_BEAMRIFLE_01", null), 6, 5, ["UI.ItemClassification.Category.Firearm.Special"], "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0", "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy", [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYSTRONG", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT_EXPERIMENTAL", null), 0)]),
        new("DA_UIMetaData_Special_BeamRifle_01_RampingDamage_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_RampingDamage_BiggerMag", "UIGameplayItemMetaDataItem_11", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_SPECIAL_BEAMRIFLE_01", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_SPECIAL_BEAMRIFLE_01", null), 6, 5, ["UI.ItemClassification.Category.Firearm.Special"], "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0.T_UI_Icon_Special_BeamRifle_01_Ascended_Big_A_T0", "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy", [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYSTRONG", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT_EXPERIMENTAL", null), 0)]),
    ];

    public static IReadOnlyList<ItemsFirearmsBatch23RedirectorEntry> RedirectorEntries { get; } =
    [
        new("DA_Redirector_SniperRifle_BoltAction_Medium_01_T0", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Qualities/DA_Redirector_SniperRifle_BoltAction_Medium_01_T0", "DA_Redirector_SniperRifle_BoltAction_Medium_01_T0", null, null, null),
        new("DA_Redirector_SniperRifle_BoltAction_Medium_01_T1", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Qualities/DA_Redirector_SniperRifle_BoltAction_Medium_01_T1", "DA_Redirector_SniperRifle_BoltAction_Medium_01_T1", null, null, 1),
        new("DA_Redirector_SniperRifle_BoltAction_Medium_01_T2", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Qualities/DA_Redirector_SniperRifle_BoltAction_Medium_01_T2", "DA_Redirector_SniperRifle_BoltAction_Medium_01_T2", null, null, 2),
        new("DA_Redirector_SniperRifle_BoltAction_Medium_01_T3", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Qualities/DA_Redirector_SniperRifle_BoltAction_Medium_01_T3", "DA_Redirector_SniperRifle_BoltAction_Medium_01_T3", null, null, 3),
    ];

    public static IReadOnlyList<ItemsFirearmsBatch23UpgradeEntry> UpgradeEntries { get; } =
    [
        new("DA_Upgrade_Special_BeamRifle_01_AntiWeakPoint", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Upgrades/DA_Upgrade_Special_BeamRifle_01_AntiWeakPoint", "DA_Upgrade_Special_BeamRifle_01_AntiWeakPoint", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_ANTIWEAKPOINT", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_ANTIWEAKPOINT", null), "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ArcWeakPoint.T_UI_Icon_Upgrade_ArcWeakPoint", null, [], [], [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_ARCWEAKPOINTDAMAGE_POSITIVE", null), 67, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_ARCARMORDAMAGE_NEGATIVE", null), 60, false, 1)]),
        new("DA_Upgrade_Special_BeamRifle_01_Ascended", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Upgrades/DA_Upgrade_Special_BeamRifle_01_Ascended", "DA_Upgrade_Special_BeamRifle_01_Ascended", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", null), "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified", true, ["/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Upgrades/DA_Upgrade_Special_BeamRifle_01_RampingDamage.DA_Upgrade_Special_BeamRifle_01_RampingDamage", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Upgrades/DA_Upgrade_Special_BeamRifle_01_AntiWeakPoint.DA_Upgrade_Special_BeamRifle_01_AntiWeakPoint", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Upgrades/DA_Upgrade_Special_BeamRifle_01_BiggerMag.DA_Upgrade_Special_BeamRifle_01_BiggerMag"], [["/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Upgrades/DA_Upgrade_Special_BeamRifle_01_RampingDamage.DA_Upgrade_Special_BeamRifle_01_RampingDamage", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Upgrades/DA_Upgrade_Special_BeamRifle_01_AntiWeakPoint.DA_Upgrade_Special_BeamRifle_01_AntiWeakPoint"]], []),
        new("DA_Upgrade_Special_BeamRifle_01_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Upgrades/DA_Upgrade_Special_BeamRifle_01_BiggerMag", "DA_Upgrade_Special_BeamRifle_01_BiggerMag", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_BIGGERMAG", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_BIGGERMAG", null), "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncreaseMag.T_UI_Icon_Upgrade_IncreaseMag", null, [], [], [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_CLIPSIZE_POSITIVE", null), 30, false, 0)]),
        new("DA_Upgrade_Special_BeamRifle_01_RampingDamage", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Upgrades/DA_Upgrade_Special_BeamRifle_01_RampingDamage", "DA_Upgrade_Special_BeamRifle_01_RampingDamage", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_RAMPINGDAMAGE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_RAMPINGDAMAGE", null), "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_RampingDamage.T_UI_Icon_Upgrade_RampingDamage", null, [], [], []),
    ];

    public static IReadOnlyList<ItemsFirearmsBatch23WeaponAnimationsEntry> WeaponAnimationEntries { get; } =
    [
        new("DA_WeaponAnimations_SniperRifle_BoltAction_Medium_01", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/DA_WeaponAnimations_SniperRifle_BoltAction_Medium_01", "DA_WeaponAnimations_SniperRifle_BoltAction_Medium_01", null, null, null, false, 2.8, 0.4, [0.9, 0.9], 6, 1.3, 1.3, [1, 1.3, 1.6], [1, 1.3, 1.6], true, [1.15], true, [1.15]),
    ];

    public static IReadOnlyList<ItemsFirearmsBatch23UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_Special_BeamRifle_01_Ascended", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/DA_UIMetaData_Special_BeamRifle_01_Ascended", "DA_UIMetaData_Special_BeamRifle_01_Ascended", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint", "DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint_BiggerMag", "DA_UIMetaData_Special_BeamRifle_01_AntiWeakPoint_BiggerMag", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Special_BeamRifle_01_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_BiggerMag", "DA_UIMetaData_Special_BeamRifle_01_BiggerMag", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Special_BeamRifle_01_RampingDamage", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_RampingDamage", "DA_UIMetaData_Special_BeamRifle_01_RampingDamage", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_Special_BeamRifle_01_RampingDamage_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_UIMetaData_Special_BeamRifle_01_RampingDamage_BiggerMag", "DA_UIMetaData_Special_BeamRifle_01_RampingDamage_BiggerMag", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
