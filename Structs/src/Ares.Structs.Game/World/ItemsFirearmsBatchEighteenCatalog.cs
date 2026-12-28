using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 18.
/// </summary>
public sealed record FirearmBatchEighteenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 18. Unresolved import references and
/// absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchEighteenRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked weapon animation reload definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 18. Unresolved import references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchEighteenWeaponAnimationDefinition(
    string PackagePath,
    string AssetName,
    string? LeftHandWeaponGrip,
    string? RightHandWeaponGrip,
    string? WeaponGripGunDown,
    string? WeaponGripGunDownBlendMask,
    string? GunDownToAds,
    string? AdsToGunUp,
    string? BaseReloadAnimSequence,
    double BaseReloadBlendOutPoint,
    double ReloadActionTriggerTime,
    ImmutableArray<double> PreferredSpeedScaleRange,
    int ReloadActionCount,
    int SpawnInCount);

/// <summary>
/// Verified cooked item effect modifier entry in batch 18. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchEighteenItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_0</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 18. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchEighteenUiMetaDataItemDefinition(
    string PackagePath,
    string InnerExportName,
    string? OuterPayload,
    string? PersistenceDataAsset,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    int? QualityLevel,
    int? UpgradeLevel,
    ImmutableArray<string> DisplayTags,
    string TinyIconPath,
    string IconPath,
    string BigIconPath,
    string? FiringModeKey,
    ImmutableArray<FirearmBatchEighteenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked stat modifier entry extracted from <c>DA_StatModifiers_*</c> in batch 18.
/// </summary>
public sealed record FirearmBatchEighteenStatModifierEntry(
    int Stat,
    int Operation,
    double Value);

/// <summary>
/// Verified cooked <c>DA_StatModifiers_*</c> definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 18. Absent fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchEighteenStatModifiersDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<FirearmBatchEighteenStatModifierEntry> Modifiers,
    bool? OverrideBlockSprint);

/// <summary>
/// Verified cooked <c>DA_Upgrade_*</c> ascension node definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 18. Empty <c>Source</c> strings remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchEighteenUpgradeNodeDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Children,
    ImmutableArray<ImmutableArray<string>> IncompatibleNodeGroups,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    string IconPath,
    bool IsAscensionNode);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-18.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchEighteenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 18) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 31 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// covering <c>SMG_LowTier_01</c> and <c>SMG_Medium_01/Ascended</c>
/// (24 <c>complete</c> exports and 7 undecoded/errored exports explicitly left <see langword="null"/>).
/// </summary>
public static class ItemsFirearmsBatchEighteenCatalog
{
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string AscendedDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended";
    private const string ModifiersNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";
    private const string InventoryNs = "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory";
    private const string MediumAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium";
    private const string SmgMediumAscendedIcon = "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/T_UI_Icon_SMG_Medium_01_Ascended_T0.T_UI_Icon_SMG_Medium_01_Ascended_T0";
    private const string SmgMediumAscendedBigIcon = "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/T_UI_Icon_SMG_Medium_01_Ascended_BigIcon_T0.T_UI_Icon_SMG_Medium_01_Ascended_BigIcon_T0";
    private const string SmgMediumCarbineIcon = "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/T_UI_Icon_SMG_Medium_01_Carbine_T0.T_UI_Icon_SMG_Medium_01_Carbine_T0";
    private const string SmgMediumCarbineBigIcon = "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/T_UI_Icon_SMG_Medium_01_Carbine_BigIcon_T0.T_UI_Icon_SMG_Medium_01_Carbine_BigIcon_T0";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";
    private const string SmgMediumUpgradeIncendiary = "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Upgrades/DA_Upgrade_SMG_Medium_01_IncendiaryRounds.DA_Upgrade_SMG_Medium_01_IncendiaryRounds";
    private const string SmgMediumUpgradeCarbine = "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Upgrades/DA_Upgrade_SMG_Medium_01_Carbine.DA_Upgrade_SMG_Medium_01_Carbine";
    private const string SmgMediumUpgradeSprintShooting = "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Upgrades/DA_Upgrade_SMG_Medium_01_SprintShooting.DA_Upgrade_SMG_Medium_01_SprintShooting";

    /// <summary>All 1 extracted <c>DA_WeaponAnimations_*</c> definition in batch 18.</summary>
    public static ImmutableArray<FirearmBatchEighteenWeaponAnimationDefinition> WeaponAnimations { get; } = [
        new(
            "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_WeaponAnimations_SMG_LowTier_01",
            "DA_WeaponAnimations_SMG_LowTier_01",
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            2,
            1.67,
            [0.99, 1.1],
            6,
            1),
    ];

    /// <summary>All 10 extracted <c>DA_Persistence_*</c> definitions in batch 18.</summary>
    public static ImmutableArray<FirearmBatchEighteenPersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Qualities/DA_Persistence_SMG_LowTier_01_T0", "DA_Persistence_SMG_LowTier_01_T0", "Online.Item.Weapon.Firearm.SMG.LowTier_01.T0", -302696283),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Qualities/DA_Persistence_SMG_LowTier_01_T1", "DA_Persistence_SMG_LowTier_01_T1", "Online.Item.Weapon.Firearm.SMG.LowTier_01.T1", 1549911570),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Qualities/DA_Persistence_SMG_LowTier_01_T2", "DA_Persistence_SMG_LowTier_01_T2", "Online.Item.Weapon.Firearm.SMG.LowTier_01.T2", -2007835076),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Qualities/DA_Persistence_SMG_LowTier_01_T3", "DA_Persistence_SMG_LowTier_01_T3", "Online.Item.Weapon.Firearm.SMG.LowTier_01.T3", 1516184045),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/DA_Persistence_SMG_Medium_01_Ascended", "DA_Persistence_SMG_Medium_01_Ascended", "Online.Item.Weapon.Firearm.SMG.Medium_01.Ascended", -1607668389),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Persistence_SMG_Medium_01_Carbine", "DA_Persistence_SMG_Medium_01_Carbine", "Online.Item.Weapon.Firearm.SMG.Medium_01.Ascended.Carbine", -285476202),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Persistence_SMG_Medium_01_IncendiaryRounds", "DA_Persistence_SMG_Medium_01_IncendiaryRounds", "Online.Item.Weapon.Firearm.SMG.Medium_01.Ascended.IncendiaryRounds", 664292705),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Persistence_SMG_Medium_01_IncendiaryRounds_Carbine", "DA_Persistence_SMG_Medium_01_IncendiaryRounds_Carbine", "Online.Item.Weapon.Firearm.SMG.Medium_01.Ascended.IncendiaryRounds_Carbine", -1503501168),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Persistence_SMG_Medium_01_IncendiaryRounds_SprintShooting", "DA_Persistence_SMG_Medium_01_IncendiaryRounds_SprintShooting", "Online.Item.Weapon.Firearm.SMG.Medium_01.Ascended.IncendiaryRounds_SprintShooting", -1420208036),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_Persistence_SMG_Medium_01_SprintShooting", "DA_Persistence_SMG_Medium_01_SprintShooting", "Online.Item.Weapon.Firearm.SMG.Medium_01.Ascended.SprintShooting", -1331678428),
    ];

    /// <summary>All 4 extracted <c>DA_Redirector_*</c> definitions in batch 18.</summary>
    public static ImmutableArray<FirearmBatchEighteenRedirectorDefinition> Redirectors { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Qualities/DA_Redirector_SMG_LowTier_01_T0", "DA_Redirector_SMG_LowTier_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Qualities/DA_Redirector_SMG_LowTier_01_T1", "DA_Redirector_SMG_LowTier_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Qualities/DA_Redirector_SMG_LowTier_01_T2", "DA_Redirector_SMG_LowTier_01_T2", null, null, 2),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Qualities/DA_Redirector_SMG_LowTier_01_T3", "DA_Redirector_SMG_LowTier_01_T3", null, null, 3),
    ];

    /// <summary>All 6 extracted <c>UIGameplayItemMetaDataItem_0</c> inner exports in batch 18.</summary>
    public static ImmutableArray<FirearmBatchEighteenUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/DA_UIMetaData_SMG_Medium_01_Ascended", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_SMG_MEDIUM_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_SMG_MEDIUM_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.SMG"], MediumAmmoIcon, SmgMediumAscendedIcon, SmgMediumAscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null, 45, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 43, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_Carbine", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_SMG_MEDIUM_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_SMG_MEDIUM_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.SMG"], MediumAmmoIcon, SmgMediumCarbineIcon, SmgMediumCarbineBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null, 45, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 43, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_IncendiaryRounds", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_SMG_MEDIUM_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_SMG_MEDIUM_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.SMG"], MediumAmmoIcon, SmgMediumAscendedIcon, SmgMediumAscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null, 45, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 43, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_IncendiaryRounds_Carbine", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_SMG_MEDIUM_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_SMG_MEDIUM_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.SMG"], MediumAmmoIcon, SmgMediumCarbineIcon, SmgMediumCarbineBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null, 45, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 43, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_IncendiaryRounds_SprintShooting", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_SMG_MEDIUM_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_SMG_MEDIUM_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.SMG"], MediumAmmoIcon, SmgMediumAscendedIcon, SmgMediumAscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null, 45, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 43, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_SprintShooting", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_SMG_MEDIUM_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_SMG_MEDIUM_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.SMG"], MediumAmmoIcon, SmgMediumAscendedIcon, SmgMediumAscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null, 45, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 43, 0)]),
    ];

    /// <summary>All 2 extracted <c>DA_StatModifiers_*</c> definitions in batch 18.</summary>
    public static ImmutableArray<FirearmBatchEighteenStatModifiersDefinition> StatModifiers { get; } = [
        new(
            "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Upgrades/DA_StatModifiers_SMG_Medium_01_Carbine",
            "DA_StatModifiers_SMG_Medium_01_Carbine",
            [
                new(4, 1, 0.8999999761581421),
                new(12, 1, 0.5),
                new(16, 1, 0.800000011920929),
                new(17, 1, 0.800000011920929),
                new(18, 1, 0.800000011920929),
                new(27, 0, 0.20000000298023224),
                new(28, 0, 0.20000000298023224),
            ],
            null),
        new(
            "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Upgrades/DA_StatModifiers_SMG_Medium_01_SprintShooting",
            "DA_StatModifiers_SMG_Medium_01_SprintShooting",
            [],
            true),
    ];

    /// <summary>All 1 extracted <c>DA_Upgrade_*</c> definition in batch 18.</summary>
    public static ImmutableArray<FirearmBatchEighteenUpgradeNodeDefinition> UpgradeNodes { get; } = [
        new(
            "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Upgrades/DA_Upgrade_SMG_Medium_01_Ascended",
            "DA_Upgrade_SMG_Medium_01_Ascended",
            [
                SmgMediumUpgradeIncendiary,
                SmgMediumUpgradeCarbine,
                SmgMediumUpgradeSprintShooting,
            ],
            [
                [
                    SmgMediumUpgradeCarbine,
                    SmgMediumUpgradeSprintShooting,
                ],
            ],
            InventoryNs,
            "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE",
            null,
            InventoryNs,
            "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO",
            null,
            "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified",
            true),
    ];

    /// <summary>All 7 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchEighteenUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/DA_UIMetaData_SMG_Medium_01_Ascended", "DA_UIMetaData_SMG_Medium_01_Ascended", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_ItemAnimationContainer_SMG_Medium_01_Carbine", "DA_ItemAnimationContainer_SMG_Medium_01_Carbine", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_ItemAnimationContainer_SMG_Medium_01_Carbine: WeaponItemAnimationContainer.WeaponLocoStates at offset 1822: Struct BWABlendSettings has no known layout", null),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_Carbine", "DA_UIMetaData_SMG_Medium_01_Carbine", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_IncendiaryRounds", "DA_UIMetaData_SMG_Medium_01_IncendiaryRounds", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_IncendiaryRounds_Carbine", "DA_UIMetaData_SMG_Medium_01_IncendiaryRounds_Carbine", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_IncendiaryRounds_SprintShooting", "DA_UIMetaData_SMG_Medium_01_IncendiaryRounds_SprintShooting", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/SMG_Medium_01/Ascended/Permutations/DA_UIMetaData_SMG_Medium_01_SprintShooting", "DA_UIMetaData_SMG_Medium_01_SprintShooting", UiMetaDataError, null),
    ];
}
