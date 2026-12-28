using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm or firearm-related asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 1.
/// </summary>
public sealed record FirearmBatchOnePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked item skin slot definition extracted from <c>/Game/Pioneer/Items/Firearms/</c>
/// in batch 1. Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchOneItemSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 1. Unresolved import references and absent
/// fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchOneRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked modifier entry inside a firearm <c>UIGameplayItemMetaDataItem_*</c> export.
/// Empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchOneItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 1. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchOneUiMetaDataItemDefinition(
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
    ImmutableArray<FirearmBatchOneItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked floating-point or progress-bar stat inner export extracted from a firearm
/// <c>*_Stats</c> UI metadata package in batch 1.
/// </summary>
public sealed record FirearmBatchOneUiStatDefinition(
    string PackagePath,
    string ExportName,
    string StatKind,
    string StatNameKey,
    string? DefaultFormatKey,
    double StatValue,
    double? StatMaximum,
    int? CompareMode,
    int PropertyHash);

/// <summary>
/// Verified cooked dispersion state settings extracted from <c>/Game/Pioneer/Items/Firearms/</c>
/// in batch 1. Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchOneDispersionStateDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double FireDispersionMax,
    double MaxDispersion,
    double MinDispersion,
    double RecoverySpeed,
    bool LinearRecovery,
    double ZoomDispersionScale,
    double ZoomDuration,
    double ZoomRecoveryMultiplier,
    double? VelocityDispersionMax,
    double VelocityDispersion,
    double VelocityDispersionRecovery,
    double DispersionPopMax,
    double PopRecoverySpeed);

/// <summary>
/// Verified cooked recoil profile settings extracted from <c>/Game/Pioneer/Items/Firearms/</c>
/// in batch 1. Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchOneRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double RecoverySpeed,
    double AdsGainMultiplier,
    double LerpSpeed,
    double? ProceduralSwingSpeed,
    ImmutableArray<double> YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked weapon animation reload timing extracted from
/// <c>DA_WeaponAnimations_AssaultRifle_Burst_01</c>. Unresolved object references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchOneWeaponAnimationDefinition(
    string PackagePath,
    string AssetName,
    string? GunUpPose,
    double ReloadBlendOutPoint,
    double ReloadActionTriggerTime,
    ImmutableArray<double> PreferredSpeedScaleRange,
    int ReloadActionCount);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-1.json</c> with its
/// decoded payload explicitly <see langword="null"/> and the exact schema error string preserved.
/// </summary>
public sealed record FirearmBatchOneUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 45 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// (37 <c>complete</c> exports, 4 undecoded <c>UIMetaDataAsset</c> exports, 2
/// <c>BWABlendSettings</c> errors, 1 <c>UIFloatingPointStat</c> error, and 1
/// <c>UIProgressBarStat</c> error covering <c>AssaultRifle_Bullpup_01</c> and
/// <c>AssaultRifle_Burst_01</c>). All undecoded, errored, unresolved, and absent/empty fields
/// remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsFirearmsBatchOneCatalog
{
    /// <summary>All 8 extracted <c>DA_Persistence_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<FirearmBatchOnePersistenceDefinition> PersistenceAssets { get; } = [
        new FirearmBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_Persistence_AssaultRifle_Bullpup_01",
            AssetName: "DA_Persistence_AssaultRifle_Bullpup_01",
            IdentifierTag: "Online.Item.Weapon.Rifle.AssaultRifle_01",
            AssetId: 607122405),
        new FirearmBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_Persistence_ItemSkinSlot_AssaultRifleBullpup01",
            AssetName: "DA_Persistence_ItemSkinSlot_AssaultRifleBullpup01",
            IdentifierTag: "Online.Item.ItemSkinSlot.AssaultRifleBullpup01",
            AssetId: -348004054),
        new FirearmBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Qualities/DA_Persistence_AssaultRifle_01_T0",
            AssetName: "DA_Persistence_AssaultRifle_01_T0",
            IdentifierTag: "Online.Item.Weapon.Rifle.AssaultRifle_01.0",
            AssetId: 1433303640),
        new FirearmBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Qualities/DA_Persistence_AssaultRifle_01_T1",
            AssetName: "DA_Persistence_AssaultRifle_01_T1",
            IdentifierTag: "Online.Item.Weapon.Rifle.AssaultRifle_01.1",
            AssetId: -1259129540),
        new FirearmBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Qualities/DA_Persistence_AssaultRifle_01_T2",
            AssetName: "DA_Persistence_AssaultRifle_01_T2",
            IdentifierTag: "Online.Item.Weapon.Rifle.AssaultRifle_01.2",
            AssetId: -672186450),
        new FirearmBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Qualities/DA_Persistence_AssaultRifle_01_T3",
            AssetName: "DA_Persistence_AssaultRifle_01_T3",
            IdentifierTag: "Online.Item.Weapon.Rifle.AssaultRifle_01.3",
            AssetId: 1629645384),
        new FirearmBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_Persistence_AssaultRifle_Burst_01",
            AssetName: "DA_Persistence_AssaultRifle_Burst_01",
            IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Burst_01",
            AssetId: -2005124131),
        new FirearmBatchOnePersistenceDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_Persistence_ItemSkinSlot_AssaultRifleBurst01",
            AssetName: "DA_Persistence_ItemSkinSlot_AssaultRifleBurst01",
            IdentifierTag: "Online.Item.ItemSkinSlot.AssaultRifleBurst01",
            AssetId: 483596378),
    ];

    /// <summary>Both extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<FirearmBatchOneItemSkinSlotDefinition> ItemSkinSlots { get; } = [
        new FirearmBatchOneItemSkinSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_ItemSkinSlot_AssaultRifleBullpup01",
            AssetName: "DA_ItemSkinSlot_AssaultRifleBullpup01",
            PersistenceDataAsset: null,
            Tags: ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.AssaultRifleBullpup01", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
        new FirearmBatchOneItemSkinSlotDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_ItemSkinSlot_AssaultRifleBurst01",
            AssetName: "DA_ItemSkinSlot_AssaultRifleBurst01",
            PersistenceDataAsset: null,
            Tags: ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.AssaultRifleBurst01", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
    ];

    /// <summary>All 4 extracted <c>DA_Redirector_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<FirearmBatchOneRedirectorDefinition> Redirectors { get; } = [
        new FirearmBatchOneRedirectorDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Qualities/DA_Redirector_AssaultRifle_01_T0",
            AssetName: "DA_Redirector_AssaultRifle_01_T0",
            PersistenceDataAsset: null,
            ActualItem: null,
            QualityLevel: null),
        new FirearmBatchOneRedirectorDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Qualities/DA_Redirector_AssaultRifle_01_T1",
            AssetName: "DA_Redirector_AssaultRifle_01_T1",
            PersistenceDataAsset: null,
            ActualItem: null,
            QualityLevel: 1),
        new FirearmBatchOneRedirectorDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Qualities/DA_Redirector_AssaultRifle_01_T2",
            AssetName: "DA_Redirector_AssaultRifle_01_T2",
            PersistenceDataAsset: null,
            ActualItem: null,
            QualityLevel: 2),
        new FirearmBatchOneRedirectorDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Qualities/DA_Redirector_AssaultRifle_01_T3",
            AssetName: "DA_Redirector_AssaultRifle_01_T3",
            PersistenceDataAsset: null,
            ActualItem: null,
            QualityLevel: 3),
    ];

    /// <summary>All 10 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 1.</summary>
    public static ImmutableArray<FirearmBatchOneUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01",
            InnerExportName: "UIGameplayItemMetaDataItem_250",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BULLPUP_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BULLPUP_01_SHORT",
            DescriptionSource: null,
            QualityLevel: null,
            UpgradeLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_T3.T_UI_Icon_AssaultRifle_Bullpup_01_T3",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T3.T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T3",
            ItemEffectData: []),
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01",
            InnerExportName: "UIGameplayItemMetaDataItem_251",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BULLPUP_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BULLPUP_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 4,
            UpgradeLevel: 1,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_T0.T_UI_Icon_AssaultRifle_Bullpup_01_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T0.T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T0",
            ItemEffectData: []),
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01",
            InnerExportName: "UIGameplayItemMetaDataItem_252",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BULLPUP_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BULLPUP_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 4,
            UpgradeLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_T1.T_UI_Icon_AssaultRifle_Bullpup_01_T1",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T1.T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T1",
            ItemEffectData: [
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_POSITIVE", null, 16.6),
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 13),
            ]),
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01",
            InnerExportName: "UIGameplayItemMetaDataItem_253",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BULLPUP_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BULLPUP_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 4,
            UpgradeLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_T2.T_UI_Icon_AssaultRifle_Bullpup_01_T2",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T2.T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T2",
            ItemEffectData: [
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_POSITIVE", null, 33.3),
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 26),
            ]),
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01",
            InnerExportName: "UIGameplayItemMetaDataItem_254",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BULLPUP_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BULLPUP_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 4,
            UpgradeLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_T3.T_UI_Icon_AssaultRifle_Bullpup_01_T3",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T3.T_UI_Icon_AssaultRifle_Bullpup_01_Big_A_T3",
            ItemEffectData: [
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_POSITIVE", null, 50),
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 40),
            ]),
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_UIMetaData_AssaultRifle_Burst_01",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BURST_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BURST_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 2,
            UpgradeLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_T3.T_UI_Icon_AssaultRifle_Burst_01_T3",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_Big_A_T3.T_UI_Icon_AssaultRifle_Burst_01_Big_A_T3",
            ItemEffectData: [
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 60),
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50),
            ]),
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_UIMetaData_AssaultRifle_Burst_01",
            InnerExportName: "UIGameplayItemMetaDataItem_1",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BURST_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BURST_01_SHORT",
            DescriptionSource: null,
            QualityLevel: null,
            UpgradeLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_T3.T_UI_Icon_AssaultRifle_Burst_01_T3",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_Big_A_T3.T_UI_Icon_AssaultRifle_Burst_01_Big_A_T3",
            ItemEffectData: []),
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_UIMetaData_AssaultRifle_Burst_01",
            InnerExportName: "UIGameplayItemMetaDataItem_2",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BURST_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BURST_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 2,
            UpgradeLevel: 1,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_T0.T_UI_Icon_AssaultRifle_Burst_01_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_Big_A_T0.T_UI_Icon_AssaultRifle_Burst_01_Big_A_T0",
            ItemEffectData: []),
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_UIMetaData_AssaultRifle_Burst_01",
            InnerExportName: "UIGameplayItemMetaDataItem_3",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BURST_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BURST_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 2,
            UpgradeLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_T1.T_UI_Icon_AssaultRifle_Burst_01_T1",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_Big_A_T1.T_UI_Icon_AssaultRifle_Burst_01_Big_A_T1",
            ItemEffectData: [
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 20),
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 12.5),
            ]),
        new FirearmBatchOneUiMetaDataItemDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_UIMetaData_AssaultRifle_Burst_01",
            InnerExportName: "UIGameplayItemMetaDataItem_4",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_BURST_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_ASSAULTRIFLE_BURST_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 2,
            UpgradeLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
            IconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_T2.T_UI_Icon_AssaultRifle_Burst_01_T2",
            BigIconPath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/T_UI_Icon_AssaultRifle_Burst_01_Big_A_T2.T_UI_Icon_AssaultRifle_Burst_01_Big_A_T2",
            ItemEffectData: [
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 40),
                new FirearmBatchOneItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 25),
            ]),
    ];

    /// <summary>All 5 completely decoded stat inner exports in <c>DA_UIMetaData_AssaultRifle_Bullpup_01_Stats</c>.</summary>
    public static ImmutableArray<FirearmBatchOneUiStatDefinition> UiStats { get; } = [
        new FirearmBatchOneUiStatDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01_Stats",
            ExportName: "UIFloatingPointStat_1",
            StatKind: "FloatingPoint",
            StatNameKey: "ID_STATS_RELOAD_TIME",
            DefaultFormatKey: "ID_STATS_FORMAT_TIME",
            StatValue: 2.25,
            StatMaximum: null,
            CompareMode: 1,
            PropertyHash: 357935440),
        new FirearmBatchOneUiStatDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01_Stats",
            ExportName: "UIFloatingPointStat_2",
            StatKind: "FloatingPoint",
            StatNameKey: "ID_STATS_FIRE_RATE",
            DefaultFormatKey: "ID_STATS_FORMAT_RPM",
            StatValue: 350,
            StatMaximum: null,
            CompareMode: null,
            PropertyHash: 1553116747),
        new FirearmBatchOneUiStatDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01_Stats",
            ExportName: "UIProgressBarStat_1",
            StatKind: "ProgressBar",
            StatNameKey: "ID_STATS_DAMAGE_RANGE",
            DefaultFormatKey: null,
            StatValue: 6996.09375,
            StatMaximum: 20000,
            CompareMode: null,
            PropertyHash: 7023609),
        new FirearmBatchOneUiStatDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01_Stats",
            ExportName: "UIProgressBarStat_2",
            StatKind: "ProgressBar",
            StatNameKey: "ID_STATS_HANDLING",
            DefaultFormatKey: null,
            StatValue: 2.1239371299743652,
            StatMaximum: 5,
            CompareMode: null,
            PropertyHash: 1039726891),
        new FirearmBatchOneUiStatDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01_Stats",
            ExportName: "UIProgressBarStat_3",
            StatKind: "ProgressBar",
            StatNameKey: "ID_STATS_ACCURACY",
            DefaultFormatKey: null,
            StatValue: 4.209446430206299,
            StatMaximum: 10,
            CompareMode: null,
            PropertyHash: 1601760706),
    ];

    /// <summary>Both extracted <c>DA_DispersionState_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<FirearmBatchOneDispersionStateDefinition> DispersionStates { get; } = [
        new FirearmBatchOneDispersionStateDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_DispersionState_AssaultRifle_Bullpup_01",
            AssetName: "DA_DispersionState_AssaultRifle_Bullpup_01",
            SampleCount: 25,
            FireDispersionMax: 2,
            MaxDispersion: 6,
            MinDispersion: 0.05,
            RecoverySpeed: 3.125,
            LinearRecovery: true,
            ZoomDispersionScale: 0.4000000059604645,
            ZoomDuration: 2,
            ZoomRecoveryMultiplier: 0.75,
            VelocityDispersionMax: 3,
            VelocityDispersion: 2.5,
            VelocityDispersionRecovery: 5.5,
            DispersionPopMax: 0.15,
            PopRecoverySpeed: 0.1),
        new FirearmBatchOneDispersionStateDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_DispersionState_AssaultRifle_Burst_01",
            AssetName: "DA_DispersionState_AssaultRifle_Burst_01",
            SampleCount: 24,
            FireDispersionMax: 2,
            MaxDispersion: 6,
            MinDispersion: 0.05,
            RecoverySpeed: 3,
            LinearRecovery: true,
            ZoomDispersionScale: 0.1,
            ZoomDuration: 1.85,
            ZoomRecoveryMultiplier: 0.8,
            VelocityDispersionMax: null,
            VelocityDispersion: 1.5,
            VelocityDispersionRecovery: 6,
            DispersionPopMax: 0.15,
            PopRecoverySpeed: 0.1),
    ];

    /// <summary>Both extracted <c>DA_RecoilProfile_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<FirearmBatchOneRecoilProfileDefinition> RecoilProfiles { get; } = [
        new FirearmBatchOneRecoilProfileDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_RecoilProfile_AssaultRifle_Bullpup_01",
            AssetName: "DA_RecoilProfile_AssaultRifle_Bullpup_01",
            SampleCount: 25,
            RecoverySpeed: 0.6,
            AdsGainMultiplier: 0.6,
            LerpSpeed: 0.3,
            ProceduralSwingSpeed: null,
            YawProceduralRange: [-0.699999988079071, 0.699999988079071],
            PitchProceduralRange: [0, 0.10000000149011612]),
        new FirearmBatchOneRecoilProfileDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_RecoilProfile_AssaultRifle_Burst_01",
            AssetName: "DA_RecoilProfile_AssaultRifle_Burst_01",
            SampleCount: 24,
            RecoverySpeed: 1.5,
            AdsGainMultiplier: 0.6,
            LerpSpeed: 0.4000000059604645,
            ProceduralSwingSpeed: 5,
            YawProceduralRange: [-0.1, 0.1],
            PitchProceduralRange: [0.35, 0.35]),
    ];

    /// <summary>The extracted <c>DA_WeaponAnimations_AssaultRifle_Burst_01</c> definition in batch 1.</summary>
    public static ImmutableArray<FirearmBatchOneWeaponAnimationDefinition> WeaponAnimations { get; } = [
        new FirearmBatchOneWeaponAnimationDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_WeaponAnimations_AssaultRifle_Burst_01",
            AssetName: "DA_WeaponAnimations_AssaultRifle_Burst_01",
            GunUpPose: null,
            ReloadBlendOutPoint: 2.5,
            ReloadActionTriggerTime: 2,
            PreferredSpeedScaleRange: [0.9, 1.2],
            ReloadActionCount: 3),
    ];

    /// <summary>All 8 undecoded or errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchOneUndecodedExportDefinition> UndecodedExports { get; } = [
        new FirearmBatchOneUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_ItemAnimationContainer_AssaultRifle_Bullpup_01",
            ExportName: "DA_ItemAnimationContainer_AssaultRifle_Bullpup_01",
            SchemaError: "Struct BWABlendSettings has no known layout",
            DecodedPayload: null),
        new FirearmBatchOneUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01",
            ExportName: "DA_UIMetaData_AssaultRifle_Bullpup_01",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
        new FirearmBatchOneUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01_Stats",
            ExportName: "DA_UIMetaData_AssaultRifle_Bullpup_01_Stats",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
        new FirearmBatchOneUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01_Stats",
            ExportName: "UIFloatingPointStat_0",
            SchemaError: "UIFloatingPointStat.AttirbuteOverride at offset 2288: String length 1331734580 at offset 2344 is too large",
            DecodedPayload: null),
        new FirearmBatchOneUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/DA_UIMetaData_AssaultRifle_Bullpup_01_Stats",
            ExportName: "UIProgressBarStat_0",
            SchemaError: "UIProgressBarStat.Modifiers at offset 2604: Count -1934671434 at offset 2663 is outside 0..1048576",
            DecodedPayload: null),
        new FirearmBatchOneUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_ItemAnimationContainer_AssaultRifle_Burst_01",
            ExportName: "DA_ItemAnimationContainer_AssaultRifle_Burst_01",
            SchemaError: "Struct BWABlendSettings has no known layout",
            DecodedPayload: null),
        new FirearmBatchOneUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_UIMetaData_AssaultRifle_Burst_01",
            ExportName: "DA_UIMetaData_AssaultRifle_Burst_01",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
        new FirearmBatchOneUndecodedExportDefinition(
            PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/DA_UIMetaData_AssaultRifle_Burst_01_Stats",
            ExportName: "DA_UIMetaData_AssaultRifle_Burst_01_Stats",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
    ];
}
