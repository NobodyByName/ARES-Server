using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 3.
/// </summary>
public sealed record FirearmBatchThreePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 3. Unresolved import references and absent
/// fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThreeRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> modifier entry in batch 3.
/// Empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThreeItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 3. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThreeUiMetaDataItemDefinition(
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
    ImmutableArray<FirearmBatchThreeItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>DA_RecoilProfile_AssaultRifle_Heavy_01</c> in batch 3.
/// </summary>
public sealed record FirearmBatchThreeRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int? SampleCount,
    double? RecoverySpeed,
    double? AdsGainMultiplier,
    double? LerpSpeed,
    double? ProceduralSwingSpeed,
    ImmutableArray<double> YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked weapon animation reload timing extracted from
/// <c>DA_WeaponAnimations_Special_ARHeavy_01</c> in batch 3. Unresolved object references
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThreeWeaponAnimationDefinition(
    string PackagePath,
    string AssetName,
    string? GunUpPose,
    double? ReloadBlendOutPoint,
    double? ReloadActionTriggerTime,
    ImmutableArray<double> PreferredSpeedScaleRange,
    int ReloadActionCount);

/// <summary>
/// Records an undecoded outer <c>UIMetaDataAsset</c> export from
/// <c>next-batch-items-firearms-3.json</c> with its decoded payload explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThreeUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 3) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 36 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// (29 <c>complete</c> exports and 7 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c>
/// exports covering <c>AssaultRifle_Heavy_01</c> and <c>AssaultRifle_LowTier_01/Ascended</c>
/// permutations). All undecoded, unresolved, and absent/empty fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public static class ItemsFirearmsBatchThreeCatalog
{
    /// <summary>All 12 extracted <c>DA_Persistence_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<FirearmBatchThreePersistenceDefinition> PersistenceAssets { get; } = [
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_Persistence_AssaultRifle_Heavy_01", AssetName: "DA_Persistence_AssaultRifle_Heavy_01", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01", AssetId: 1293279143),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_Persistence_ItemSkinSlot_AssaultRifleHeavy01", AssetName: "DA_Persistence_ItemSkinSlot_AssaultRifleHeavy01", IdentifierTag: "Online.Item.ItemSkinSlot.AssaultRifleHeavy01", AssetId: 323524490),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Qualities/DA_Persistence_AssaultRifle_Heavy_01_T0", AssetName: "DA_Persistence_AssaultRifle_Heavy_01_T0", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.T0", AssetId: -1236612582),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Qualities/DA_Persistence_AssaultRifle_Heavy_01_T1", AssetName: "DA_Persistence_AssaultRifle_Heavy_01_T1", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.T1", AssetId: 392764783),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Qualities/DA_Persistence_AssaultRifle_Heavy_01_T2", AssetName: "DA_Persistence_AssaultRifle_Heavy_01_T2", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.T2", AssetId: -1884805671),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Qualities/DA_Persistence_AssaultRifle_Heavy_01_T3", AssetName: "DA_Persistence_AssaultRifle_Heavy_01_T3", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.T3", AssetId: 1506939307),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/DA_Persistence_AssaultRifle_LowTier_01_Ascended", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_Ascended", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.Ascended", AssetId: 736160231),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Persistence_AssaultRifle_LowTier_01_IncendiaryRounds", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_IncendiaryRounds", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.Ascended.IncendiaryRounds", AssetId: -1077562019),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Persistence_AssaultRifle_LowTier_01_MoreReload", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_MoreReload", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.Ascended.MoreReload", AssetId: -45536706),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Persistence_AssaultRifle_LowTier_01_MoreReload_DrumMag", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_MoreReload_DrumMag", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.Ascended.MoreReload_DrumMag", AssetId: -769633243),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Persistence_AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.Ascended.MoreReload_DrumMag_IncendiaryRounds", AssetId: 436475618),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_Persistence_AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds", AssetName: "DA_Persistence_AssaultRifle_LowTier_01_MoreReload_IncendiaryRounds", IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.Ascended.MoreReload_IncendiaryRounds", AssetId: 200993014),
    ];

    /// <summary>All 4 extracted <c>DA_Redirector_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<FirearmBatchThreeRedirectorDefinition> Redirectors { get; } = [
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Qualities/DA_Redirector_AssaultRifle_Heavy_01_T0", AssetName: "DA_Redirector_AssaultRifle_Heavy_01_T0", PersistenceDataAsset: null, ActualItem: null, QualityLevel: null),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Qualities/DA_Redirector_AssaultRifle_Heavy_01_T1", AssetName: "DA_Redirector_AssaultRifle_Heavy_01_T1", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 1),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Qualities/DA_Redirector_AssaultRifle_Heavy_01_T2", AssetName: "DA_Redirector_AssaultRifle_Heavy_01_T2", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 2),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Qualities/DA_Redirector_AssaultRifle_Heavy_01_T3", AssetName: "DA_Redirector_AssaultRifle_Heavy_01_T3", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 3),
    ];

    /// <summary>All 10 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 3.</summary>
    public static ImmutableArray<FirearmBatchThreeUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_UIMetaData_AssaultRifle_Heavy_01",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_HEAVY_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_HEAVY_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 3,
            UpgradeLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_T0.T_UI_Icon_AssaultRifle_Heavy_01_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T0.T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T0",
            ItemEffectData: []),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_UIMetaData_AssaultRifle_Heavy_01",
            InnerExportName: "UIGameplayItemMetaDataItem_1",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_HEAVY_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_HEAVY_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 4,
            UpgradeLevel: 1,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_T0.T_UI_Icon_AssaultRifle_Heavy_01_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T0.T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T0",
            ItemEffectData: []),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_UIMetaData_AssaultRifle_Heavy_01",
            InnerExportName: "UIGameplayItemMetaDataItem_2",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_HEAVY_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_HEAVY_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 4,
            UpgradeLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_T1.T_UI_Icon_AssaultRifle_Heavy_01_T1",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T1.T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T1",
            ItemEffectData: [new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 5), new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 11.1)]),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_UIMetaData_AssaultRifle_Heavy_01",
            InnerExportName: "UIGameplayItemMetaDataItem_3",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_HEAVY_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_HEAVY_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 4,
            UpgradeLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_T2.T_UI_Icon_AssaultRifle_Heavy_01_T2",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T2.T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T2",
            ItemEffectData: [new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 10), new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 22.2)]),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_UIMetaData_AssaultRifle_Heavy_01",
            InnerExportName: "UIGameplayItemMetaDataItem_4",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_HEAVY_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_HEAVY_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 4,
            UpgradeLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_T3.T_UI_Icon_AssaultRifle_Heavy_01_T3",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T3.T_UI_Icon_AssaultRifle_Heavy_01_BigIcon_T3",
            ItemEffectData: [new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 15), new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 33.3)]),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/DA_UIMetaData_AssaultRifle_LowTier_01_Ascended",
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
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_IncendiaryRounds",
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
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload",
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
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload_DrumMag",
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
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/T_UI_Icon_AssaultRifle_LowTier_01_MoreReload_DrumMag_T0.T_UI_Icon_AssaultRifle_LowTier_01_MoreReload_DrumMag_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/T_UI_Icon_AssaultRifle_LowTier_01_MoreReload_DrumMag_Big_A_T0.T_UI_Icon_AssaultRifle_LowTier_01_MoreReload_DrumMag_Big_A_T0",
            ItemEffectData: []),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds",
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
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/T_UI_Icon_AssaultRifle_LowTier_01_MoreReload_DrumMag_T0.T_UI_Icon_AssaultRifle_LowTier_01_MoreReload_DrumMag_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/T_UI_Icon_AssaultRifle_LowTier_01_MoreReload_DrumMag_Big_A_T0.T_UI_Icon_AssaultRifle_LowTier_01_MoreReload_DrumMag_Big_A_T0",
            ItemEffectData: []),
    ];

    /// <summary>All 1 extracted <c>DA_RecoilProfile_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<FirearmBatchThreeRecoilProfileDefinition> RecoilProfiles { get; } = [
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_RecoilProfile_AssaultRifle_Heavy_01", AssetName: "DA_RecoilProfile_AssaultRifle_Heavy_01", SampleCount: 20, RecoverySpeed: 0.8, AdsGainMultiplier: 0.8, LerpSpeed: 0.35, ProceduralSwingSpeed: null, YawProceduralRange: [-0.4, 0.4], PitchProceduralRange: [0.25, 0.5]),
    ];

    /// <summary>All 1 extracted <c>DA_WeaponAnimations_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<FirearmBatchThreeWeaponAnimationDefinition> WeaponAnimations { get; } = [
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_WeaponAnimations_Special_ARHeavy_01", AssetName: "DA_WeaponAnimations_Special_ARHeavy_01", GunUpPose: null, ReloadBlendOutPoint: 3.2, ReloadActionTriggerTime: 2.72, PreferredSpeedScaleRange: [1, 1], ReloadActionCount: 5),
    ];

    /// <summary>All 7 undecoded outer <c>UIMetaDataAsset</c> exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchThreeUndecodedExportDefinition> UndecodedExports { get; } = [
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_UIMetaData_AssaultRifle_Heavy_01", ExportName: "DA_UIMetaData_AssaultRifle_Heavy_01", SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", DecodedPayload: null),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_UIMetaData_AssaultRifle_Heavy_01_Stats", ExportName: "DA_UIMetaData_AssaultRifle_Heavy_01_Stats", SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", DecodedPayload: null),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/DA_UIMetaData_AssaultRifle_LowTier_01_Ascended", ExportName: "DA_UIMetaData_AssaultRifle_LowTier_01_Ascended", SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", DecodedPayload: null),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_IncendiaryRounds", ExportName: "DA_UIMetaData_AssaultRifle_LowTier_01_IncendiaryRounds", SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", DecodedPayload: null),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload", ExportName: "DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload", SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", DecodedPayload: null),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload_DrumMag", ExportName: "DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload_DrumMag", SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", DecodedPayload: null),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds", ExportName: "DA_UIMetaData_AssaultRifle_LowTier_01_MoreReload_DrumMag_IncendiaryRounds", SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", DecodedPayload: null),
    ];
}
