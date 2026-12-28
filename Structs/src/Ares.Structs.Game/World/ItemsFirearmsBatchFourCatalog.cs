using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 4.
/// </summary>
public sealed record FirearmBatchFourPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 4. Unresolved import references and absent
/// fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked item effect modifier entry in batch 4. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 4. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourUiMetaDataItemDefinition(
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
    string? TinyIconPath,
    string? IconPath,
    string? BigIconPath,
    ImmutableArray<FirearmBatchFourItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked upgrade asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Upgrades/</c> in batch 4.
/// Preserves verbatim <c>ST_ITEMNAME_ACSENDEDUPGRADE_*</c> and
/// <c>ST_ITEMDESC_ACSENDEDUPGRADE_*</c> localization keys. Unresolved <c>WeaponMod</c>
/// import references and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourUpgradeDefinition(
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
    ImmutableArray<FirearmBatchFourItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked item skin slot definition extracted from
/// <c>DA_ItemSkinSlot_AssaultRifleLowTier01</c> in batch 4. Unresolved import references
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>DA_RecoilProfile_AssaultRifle_LowTier_01</c> in batch 4.
/// </summary>
public sealed record FirearmBatchFourRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double RecoverySpeed,
    double AdsGainMultiplier,
    double LerpSpeed,
    double ProceduralSwingSpeed,
    ImmutableArray<double> YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-4.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 4) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 33 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// (28 <c>complete</c> exports, 4 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c>
/// exports, and 1 <c>BWABlendSettings</c> error on
/// <c>DA_ItemAnimationContainer_AssaultRifle_LowTier_01</c>). Covers
/// <c>AssaultRifle_LowTier_01</c> and <c>AssaultRifle_Pneumatic_01/Ascended</c>. All undecoded,
/// errored, unresolved, and absent/empty fields remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsFirearmsBatchFourCatalog
{
    /// <summary>All 7 extracted <c>DA_Persistence_*</c> definitions in batch 4.</summary>
    public static ImmutableArray<FirearmBatchFourPersistenceDefinition> PersistenceAssets { get; } = [
        new FirearmBatchFourPersistenceDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_Persistence_AssaultRifle_LowTier_01", AssetName: "DA_Persistence_AssaultRifle_LowTier_01", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01", AssetId: 1361649590),
        new FirearmBatchFourPersistenceDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_Persistence_ItemSkinSlot_AssaultRifleLowTier01", AssetName: "DA_Persistence_ItemSkinSlot_AssaultRifleLowTier01", IdentifierTag: "Online.Item.ItemSkinSlot.AssaultRifleLowTier01", AssetId: -1626453129),
        new FirearmBatchFourPersistenceDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Qualities/DA_Persistence_AssaultRifle_LowTier_01_T0", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_T0", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.T0", AssetId: 549375413),
        new FirearmBatchFourPersistenceDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Qualities/DA_Persistence_AssaultRifle_LowTier_01_T1", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_T1", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.T1", AssetId: 1766749662),
        new FirearmBatchFourPersistenceDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Qualities/DA_Persistence_AssaultRifle_LowTier_01_T2", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_T2", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.T2", AssetId: -980968159),
        new FirearmBatchFourPersistenceDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Qualities/DA_Persistence_AssaultRifle_LowTier_01_T3", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_T3", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.T3", AssetId: 1984849488),
        new FirearmBatchFourPersistenceDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/DA_Persistence_AssaultRifle_Pneumatic_01_Ascended", AssetName: "DA_Persistence_AssaultRifle_Pneumatic_01_Ascended", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended", AssetId: 1913523666),
    ];

    /// <summary>All 4 extracted <c>DA_Redirector_*</c> definitions in batch 4.</summary>
    public static ImmutableArray<FirearmBatchFourRedirectorDefinition> Redirectors { get; } = [
        new FirearmBatchFourRedirectorDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Qualities/DA_Redirector_AssaultRifle_LowTier_01_T0", AssetName: "DA_Redirector_AssaultRifle_LowTier_01_T0", PersistenceDataAsset: null, ActualItem: null, QualityLevel: null),
        new FirearmBatchFourRedirectorDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Qualities/DA_Redirector_AssaultRifle_LowTier_01_T1", AssetName: "DA_Redirector_AssaultRifle_LowTier_01_T1", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 1),
        new FirearmBatchFourRedirectorDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Qualities/DA_Redirector_AssaultRifle_LowTier_01_T2", AssetName: "DA_Redirector_AssaultRifle_LowTier_01_T2", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 2),
        new FirearmBatchFourRedirectorDefinition(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Qualities/DA_Redirector_AssaultRifle_LowTier_01_T3", AssetName: "DA_Redirector_AssaultRifle_LowTier_01_T3", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 3),
    ];

    /// <summary>All 7 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 4.</summary>
    public static ImmutableArray<FirearmBatchFourUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new FirearmBatchFourUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_LOWTIER_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended",
            DescriptionKey: "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_LOWTIER_01",
            DescriptionSource: null,
            QualityLevel: 6,
            UpgradeLevel: 5,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/T_UI_Icon_AssaultRifle_LowTier_01_Ascended_T0.T_UI_Icon_AssaultRifle_LowTier_01_Ascended_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/T_UI_Icon_AssaultRifle_LowTier_01_Ascended_Big_A_T0.T_UI_Icon_AssaultRifle_LowTier_01_Ascended_Big_A_T0",
            ItemEffectData: []),
        new FirearmBatchFourUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_UIMetaData_AssaultRifle_LowTier_01",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_LOWTIER_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_LOWTIER_01_SHORT",
            DescriptionSource: null,
            QualityLevel: null,
            UpgradeLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_T3.T_UI_Icon_AssaultRifle_LowTier_01_T3",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T3.T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T3",
            ItemEffectData: []),
        new FirearmBatchFourUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_UIMetaData_AssaultRifle_LowTier_01",
            InnerExportName: "UIGameplayItemMetaDataItem_1",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_LOWTIER_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_LOWTIER_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 1,
            UpgradeLevel: 1,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_T0.T_UI_Icon_AssaultRifle_LowTier_01_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T0.T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T0",
            ItemEffectData: []),
        new FirearmBatchFourUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_UIMetaData_AssaultRifle_LowTier_01",
            InnerExportName: "UIGameplayItemMetaDataItem_2",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_LOWTIER_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_LOWTIER_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 1,
            UpgradeLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_T1.T_UI_Icon_AssaultRifle_LowTier_01_T1",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T1.T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T1",
            ItemEffectData: []),
        new FirearmBatchFourUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_UIMetaData_AssaultRifle_LowTier_01",
            InnerExportName: "UIGameplayItemMetaDataItem_3",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_LOWTIER_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_LOWTIER_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 1,
            UpgradeLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_T2.T_UI_Icon_AssaultRifle_LowTier_01_T2",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T2.T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T2",
            ItemEffectData: []),
        new FirearmBatchFourUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_UIMetaData_AssaultRifle_LowTier_01",
            InnerExportName: "UIGameplayItemMetaDataItem_4",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_LOWTIER_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_LOWTIER_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 1,
            UpgradeLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_T3.T_UI_Icon_AssaultRifle_LowTier_01_T3",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T3.T_UI_Icon_AssaultRifle_LowTier_01_Big_A_T3",
            ItemEffectData: []),
        new FirearmBatchFourUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/DA_UIMetaData_AssaultRifle_Pneumatic_01_Ascended",
            InnerExportName: "UIGameplayItemMetaDataItem_1",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended",
            DescriptionKey: "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01",
            DescriptionSource: null,
            QualityLevel: 6,
            UpgradeLevel: 5,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0",
            ItemEffectData: [
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_POSITIVE", null, 75, 0),
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 40, 0),
            ]),
    ];

    /// <summary>All 4 extracted <c>DA_Upgrade_*</c> definitions in batch 4.</summary>
    public static ImmutableArray<FirearmBatchFourUpgradeDefinition> Upgrades { get; } = [
        new FirearmBatchFourUpgradeDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_LowTier_01_Ascended",
            AssetName: "DA_Upgrade_AssaultRifle_LowTier_01_Ascended",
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
                "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_LowTier_01_MoreReload.DA_Upgrade_AssaultRifle_LowTier_01_MoreReload",
                "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_LowTier_01_IncendiaryRounds.DA_Upgrade_AssaultRifle_LowTier_01_IncendiaryRounds",
            ],
            ItemEffectData: []),
        new FirearmBatchFourUpgradeDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_LowTier_01_DrumMag",
            AssetName: "DA_Upgrade_AssaultRifle_LowTier_01_DrumMag",
            WeaponMod: null,
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades",
            DisplayNameKey: "ST_ITEMNAME_ACSENDEDUPGRADE_DRUMMAG",
            DisplayNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades",
            DescriptionKey: "ST_ITEMDESC_ACSENDEDUPGRADE_DRUMMAG",
            DescriptionSource: null,
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_DrumMag.T_UI_Icon_Upgrade_DrumMag",
            IsAscensionNode: null,
            ChildrenPaths: [],
            ItemEffectData: [
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_CLIPSIZE_POSITIVE", null, 40, 0),
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_VERTICALRECOIL_NEGATIVE", null, 50, 1),
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_NEGATIVE", null, 50, 1),
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_NEGATIVE", null, 30, 1),
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_BASEDISPERSION_NEGATIVE", null, 30, 1),
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_ZOOMDISPERSIONSCALE_NEGATIVE", null, 30, 1),
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_ZOOMDURATION_NEGATIVE", null, 10, 1),
            ]),
        new FirearmBatchFourUpgradeDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_LowTier_01_IncendiaryRounds",
            AssetName: "DA_Upgrade_AssaultRifle_LowTier_01_IncendiaryRounds",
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
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_BURNDAMAGEOVERTIME_POSITIVE", null, 5, 0),
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_BURNDURATION_POSITIVE", null, 2, 0),
            ]),
        new FirearmBatchFourUpgradeDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_LowTier_01_MoreReload",
            AssetName: "DA_Upgrade_AssaultRifle_LowTier_01_MoreReload",
            WeaponMod: null,
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades",
            DisplayNameKey: "ST_ITEMNAME_ACSENDEDUPGRADE_MORERELOAD",
            DisplayNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades",
            DescriptionKey: "ST_ITEMDESC_ACSENDEDUPGRADE_MORERELOAD",
            DescriptionSource: null,
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_MoreBulletsReload.T_UI_Icon_Upgrade_MoreBulletsReload",
            IsAscensionNode: null,
            ChildrenPaths: [
                "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_LowTier_01_DrumMag.DA_Upgrade_AssaultRifle_LowTier_01_DrumMag",
            ],
            ItemEffectData: [
                new FirearmBatchFourItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_BULLETSLOADED_POSITIVE", null, 2, 0),
            ]),
    ];

    /// <summary>All 1 extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 4.</summary>
    public static ImmutableArray<FirearmBatchFourSkinSlotDefinition> SkinSlots { get; } = [
        new FirearmBatchFourSkinSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_ItemSkinSlot_AssaultRifleLowTier01",
            AssetName: "DA_ItemSkinSlot_AssaultRifleLowTier01",
            PersistenceDataAsset: null,
            Tags: ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.AssaultRifleLowTier01", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
    ];

    /// <summary>All 1 extracted <c>DA_RecoilProfile_*</c> definitions in batch 4.</summary>
    public static ImmutableArray<FirearmBatchFourRecoilProfileDefinition> RecoilProfiles { get; } = [
        new FirearmBatchFourRecoilProfileDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_RecoilProfile_AssaultRifle_LowTier_01",
            AssetName: "DA_RecoilProfile_AssaultRifle_LowTier_01",
            SampleCount: 25,
            RecoverySpeed: 0.6,
            AdsGainMultiplier: 0.75,
            LerpSpeed: 0.4000000059604645,
            ProceduralSwingSpeed: 0.5,
            YawProceduralRange: [-0.15, 0.15],
            PitchProceduralRange: [-0.01, 0.1]),
    ];

    /// <summary>All 5 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchFourUndecodedExportDefinition> UndecodedExports { get; } = [
        new FirearmBatchFourUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds",
            ExportName: "DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
        new FirearmBatchFourUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_ItemAnimationContainer_AssaultRifle_LowTier_01",
            ExportName: "DA_ItemAnimationContainer_AssaultRifle_LowTier_01",
            SchemaError: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_ItemAnimationContainer_AssaultRifle_LowTier_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1948: Struct BWABlendSettings has no known layout",
            DecodedPayload: null),
        new FirearmBatchFourUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_UIMetaData_AssaultRifle_LowTier_01",
            ExportName: "DA_UIMetaData_AssaultRifle_LowTier_01",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
        new FirearmBatchFourUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/DA_UIMetaData_AssaultRifle_LowTier_01_Stats",
            ExportName: "DA_UIMetaData_AssaultRifle_LowTier_01_Stats",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
        new FirearmBatchFourUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/DA_UIMetaData_AssaultRifle_Pneumatic_01_Ascended",
            ExportName: "DA_UIMetaData_AssaultRifle_Pneumatic_01_Ascended",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
    ];
}
