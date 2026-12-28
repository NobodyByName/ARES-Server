using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 7.
/// </summary>
public sealed record FirearmBatchSevenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked item effect modifier entry in batch 7. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSevenItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_0</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/</c> in
/// batch 7. Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved
/// <c>PersistenceDataAsset</c> references, and empty <c>Source</c> strings remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSevenUiMetaDataItemDefinition(
    string PackagePath,
    string InnerExportName,
    string? OuterPayload,
    string? PersistenceDataAsset,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    int? QualityLevel,
    int? UpgradeLevel,
    ImmutableArray<string> DisplayTags,
    string TinyIconPath,
    string IconPath,
    string BigIconPath,
    string FiringModeKey);

/// <summary>
/// Verified cooked upgrade asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/</c> in batch 7.
/// Preserves verbatim <c>ST_ITEMNAME_ACSENDEDUPGRADE_*</c> and
/// <c>ST_ITEMDESC_ACSENDEDUPGRADE_*</c> localization keys. Unresolved <c>WeaponMod</c>
/// import references and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSevenUpgradeDefinition(
    string PackagePath,
    string AssetName,
    string? WeaponMod,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    string IconPath,
    bool? IsAscensionNode,
    ImmutableArray<string> ChildrenPaths,
    ImmutableArray<FirearmBatchSevenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Records an undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> export from
/// <c>next-batch-items-firearms-7.json</c> with its decoded payload explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSevenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 7) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 36 exports under
/// <c>/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/</c>
/// (25 <c>complete</c> exports and 11 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c>
/// exports). All undecoded, unresolved, and absent/empty fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public static class ItemsFirearmsBatchSevenCatalog
{
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string AscendedDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended";
    private const string EnergyAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy";
    private const string EnergyBurstIcon = "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/T_UI_Icon_BattleRifle_EnergyBurst_01_Ascended_A_T0.T_UI_Icon_BattleRifle_EnergyBurst_01_Ascended_A_T0";
    private const string EnergyBurstBigIcon = "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/T_UI_Icon_BattleRifle_EnergyBurst_01_Ascended_BigIcon_T0.T_UI_Icon_BattleRifle_EnergyBurst_01_Ascended_BigIcon_T0";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 9 extracted <c>DA_Persistence_*</c> definitions in batch 7.</summary>
    public static ImmutableArray<FirearmBatchSevenPersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds", "DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.BiggerMag_ChargedBurst_IncendiaryRounds", 1788730605),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst", "DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.BiggerMag_ChargedBurst_IncreasedBurst", 1005967689),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds", "DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds", 1376381141),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds", "DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.BiggerMag_IncendiaryRounds", 577329604),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_ChargedBurst", "DA_Persistence_BattleRifle_EnergyBurst_01_ChargedBurst", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.ChargedBurst", -1119384332),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_ChargedBurst_IncendiaryRounds", "DA_Persistence_BattleRifle_EnergyBurst_01_ChargedBurst_IncendiaryRounds", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.ChargedBurst_IncendiaryRounds", -617782294),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst", "DA_Persistence_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.ChargedBurst_IncreasedBurst", 615382317),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst_IncendiaryRounds", "DA_Persistence_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst_IncendiaryRounds", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.ChargedBurst_IncreasedBurst_IncendiaryRounds", -565150469),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_IncendiaryRounds", "DA_Persistence_BattleRifle_EnergyBurst_01_IncendiaryRounds", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.IncendiaryRounds", 394882160),
    ];

    /// <summary>All 11 extracted <c>UIGameplayItemMetaDataItem_0</c> inner exports in batch 7.</summary>
    public static ImmutableArray<FirearmBatchSevenUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_2ROUNDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_CHARGEDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_CHARGEDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_CHARGEDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_CHARGEDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_2ROUNDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_CHARGEDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst_IncendiaryRounds", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_CHARGEDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_CHARGEDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst_IncendiaryRounds", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_CHARGEDBURST"),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_IncendiaryRounds", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.BattleRifle"], EnergyAmmoIcon, EnergyBurstIcon, EnergyBurstBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_2ROUNDBURST"),
    ];

    /// <summary>All 5 extracted <c>DA_Upgrade_*</c> definitions in batch 7.</summary>
    public static ImmutableArray<FirearmBatchSevenUpgradeDefinition> Upgrades { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_EnergyBurst_01_Ascended",
            AssetName: "DA_Upgrade_BattleRifle_EnergyBurst_01_Ascended",
            WeaponMod: null,
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            DisplayNameKey: "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE",
            DisplayNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            DescriptionKey: "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO",
            DescriptionSource: null,
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified",
            IsAscensionNode: true,
            ChildrenPaths: [
                "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_EnergyBurst_01_BiggerMag.DA_Upgrade_BattleRifle_EnergyBurst_01_BiggerMag",
                "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_EnergyBurst_01_ChargedBurst.DA_Upgrade_BattleRifle_EnergyBurst_01_ChargedBurst",
                "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_EnergyBurst_01_IncendiaryRounds.DA_Upgrade_BattleRifle_EnergyBurst_01_IncendiaryRounds",
            ],
            ItemEffectData: []),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_EnergyBurst_01_BiggerMag",
            AssetName: "DA_Upgrade_BattleRifle_EnergyBurst_01_BiggerMag",
            WeaponMod: null,
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades",
            DisplayNameKey: "ST_ITEMNAME_ACSENDEDUPGRADE_BIGGERMAG",
            DisplayNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades",
            DescriptionKey: "ST_ITEMDESC_ACSENDEDUPGRADE_BIGGERMAG",
            DescriptionSource: null,
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncreaseMag.T_UI_Icon_Upgrade_IncreaseMag",
            IsAscensionNode: null,
            ChildrenPaths: [],
            ItemEffectData: [
                new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_CLIPSIZE_POSITIVE", null, 6, 0),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_EnergyBurst_01_ChargedBurst",
            AssetName: "DA_Upgrade_BattleRifle_EnergyBurst_01_ChargedBurst",
            WeaponMod: null,
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades",
            DisplayNameKey: "ST_ITEMNAME_ACSENDEDUPGRADE_CHARGEDBURST",
            DisplayNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades",
            DescriptionKey: "ST_ITEMDESC_ACSENDEDUPGRADE_CHARGEDBURST",
            DescriptionSource: null,
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_MagReload_01.T_UI_Icon_Upgrade_MagReload_01",
            IsAscensionNode: null,
            ChildrenPaths: [
                "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_EnergyBurst_01_IncreasedBurst.DA_Upgrade_BattleRifle_EnergyBurst_01_IncreasedBurst",
            ],
            ItemEffectData: [
                new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_BURSTSIZEMAX_POSITIVE", null, 2, 0),
                new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_CLIPSIZE_POSITIVE", null, 2, 0),
                new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_DAMAGEFLAT_NEGATIVE", null, 2.5, 1),
                new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_VERTICALRECOIL_NEGATIVE", null, 60, 1),
                new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_NEGATIVE", null, 60, 1),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_EnergyBurst_01_IncendiaryRounds",
            AssetName: "DA_Upgrade_BattleRifle_EnergyBurst_01_IncendiaryRounds",
            WeaponMod: null,
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades",
            DisplayNameKey: "ST_ITEMNAME_ACSENDEDUPGRADE_INCENDIARYROUNDS",
            DisplayNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades",
            DescriptionKey: "ST_ITEMDESC_ACSENDEDUPGRADE_INCENDIARYROUNDS",
            DescriptionSource: null,
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncendiaryAmmo.T_UI_Icon_Upgrade_IncendiaryAmmo",
            IsAscensionNode: null,
            ChildrenPaths: [],
            ItemEffectData: [
                new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_BURNDAMAGEOVERTIME_POSITIVE", null, 5, 0),
                new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_BURNDURATION_POSITIVE", null, 2, 0),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_EnergyBurst_01_IncreasedBurst",
            AssetName: "DA_Upgrade_BattleRifle_EnergyBurst_01_IncreasedBurst",
            WeaponMod: null,
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades",
            DisplayNameKey: "ST_ITEMNAME_ACSENDEDUPGRADE_INCREASEDBURST",
            DisplayNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades",
            DescriptionKey: "ST_ITEMDESC_ACSENDEDUPGRADE_INCREASEDBURST",
            DescriptionSource: null,
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_BurstFirst.T_UI_Icon_Upgrade_BurstFirst",
            IsAscensionNode: null,
            ChildrenPaths: [],
            ItemEffectData: [
                new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_BURSTSIZEMAX_POSITIVE", null, 2, 0),
            ]),
    ];

    /// <summary>All 11 undecoded outer <c>UIMetaDataAsset</c> exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchSevenUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag", "DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst", "DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds", "DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncendiaryRounds", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst", "DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds", "DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds", "DA_UIMetaData_BattleRifle_EnergyBurst_01_BiggerMag_IncendiaryRounds", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst", "DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst_IncendiaryRounds", "DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst_IncendiaryRounds", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst", "DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst_IncendiaryRounds", "DA_UIMetaData_BattleRifle_EnergyBurst_01_ChargedBurst_IncreasedBurst_IncendiaryRounds", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_EnergyBurst_01_IncendiaryRounds", "DA_UIMetaData_BattleRifle_EnergyBurst_01_IncendiaryRounds", UiMetaDataError, null),
    ];
}
