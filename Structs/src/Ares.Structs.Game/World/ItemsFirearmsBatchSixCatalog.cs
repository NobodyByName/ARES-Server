using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 6.
/// </summary>
public sealed record FirearmBatchSixPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 6. Unresolved import references and absent
/// fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked item effect modifier entry in batch 6. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 6. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixUiMetaDataItemDefinition(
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
    ImmutableArray<FirearmBatchSixItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked item skin slot definition extracted from
/// <c>DA_ItemSkinSlot_BattleRifleBreachAction01</c> in batch 6. Unresolved import references
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>DA_RecoilProfile_BattleRifle_BreachAction_01</c> in batch 6. Absent fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int? SampleCount,
    double? RecoverySpeed,
    double? AdsGainMultiplier,
    double? LerpSpeed,
    double? ProceduralSwingSpeed,
    ImmutableArray<double>? YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked weapon animation reload timing extracted from
/// <c>DA_WeaponAnimations_BattleRifle_BreachAction_01</c> in batch 6. Unresolved object
/// references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixWeaponAnimationDefinition(
    string PackagePath,
    string AssetName,
    string? GunUpPose,
    double? ReloadBlendOutPoint,
    double? ReloadActionTriggerTime,
    ImmutableArray<double> PreferredSpeedScaleRange,
    int ReloadActionCount);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-6.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 6) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 32 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// (28 <c>complete</c> exports, 3 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c>
/// exports, and 1 <c>BWABlendSettings</c> error on
/// <c>DA_ItemAnimationContainer_BattleRifle_BreachAction_01</c>). Covers
/// <c>AssaultRifle_Pneumatic_01/Qualities</c>, <c>BattleRifle_BreachAction_01</c>, and
/// <c>BattleRifle_EnergyBurst_01/Ascended</c>. All undecoded, errored, unresolved, and
/// absent/empty fields remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsFirearmsBatchSixCatalog
{
    /// <summary>All 9 extracted <c>DA_Persistence_*</c> definitions in batch 6.</summary>
    public static ImmutableArray<FirearmBatchSixPersistenceDefinition> PersistenceAssets { get; } = [
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_Persistence_BattleRifle_BreachAction_01", AssetName: "DA_Persistence_BattleRifle_BreachAction_01", IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.BreachAction_01", AssetId: -1180768360),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_Persistence_ItemSkinSlot_BattleRifleBreachAction01", AssetName: "DA_Persistence_ItemSkinSlot_BattleRifleBreachAction01", IdentifierTag: "Online.Item.ItemSkinSlot.BattleRifleBreachAction01", AssetId: 1076186770),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Qualities/DA_Persistence_BattleRifle_BreachAction_01_T0", AssetName: "DA_Persistence_BattleRifle_BreachAction_01_T0", IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.BreachAction_01.T0", AssetId: -1300343709),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Qualities/DA_Persistence_BattleRifle_BreachAction_01_T1", AssetName: "DA_Persistence_BattleRifle_BreachAction_01_T1", IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.BreachAction_01.T1", AssetId: -1347969810),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Qualities/DA_Persistence_BattleRifle_BreachAction_01_T2", AssetName: "DA_Persistence_BattleRifle_BreachAction_01_T2", IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.BreachAction_01.T2", AssetId: 1143818817),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Qualities/DA_Persistence_BattleRifle_BreachAction_01_T3", AssetName: "DA_Persistence_BattleRifle_BreachAction_01_T3", IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.BreachAction_01.T3", AssetId: -14963185),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/DA_Persistence_BattleRifle_EnergyBurst_01_Ascended", AssetName: "DA_Persistence_BattleRifle_EnergyBurst_01_Ascended", IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended", AssetId: 1340631445),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag", AssetName: "DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag", IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.BiggerMag", AssetId: -922576224),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/Permutations/DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst", AssetName: "DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst", IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.BiggerMag_ChargedBurst", AssetId: 184929121),
    ];

    /// <summary>All 8 extracted <c>DA_Redirector_*</c> definitions in batch 6.</summary>
    public static ImmutableArray<FirearmBatchSixRedirectorDefinition> Redirectors { get; } = [
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Redirector_AssaultRifle_Pneumatic_01_T0", AssetName: "DA_Redirector_AssaultRifle_Pneumatic_01_T0", PersistenceDataAsset: null, ActualItem: null, QualityLevel: null),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Redirector_AssaultRifle_Pneumatic_01_T1", AssetName: "DA_Redirector_AssaultRifle_Pneumatic_01_T1", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 1),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Redirector_AssaultRifle_Pneumatic_01_T2", AssetName: "DA_Redirector_AssaultRifle_Pneumatic_01_T2", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 2),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Redirector_AssaultRifle_Pneumatic_01_T3", AssetName: "DA_Redirector_AssaultRifle_Pneumatic_01_T3", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 3),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Qualities/DA_Redirector_BattleRifle_BreachAction_01_T0", AssetName: "DA_Redirector_BattleRifle_BreachAction_01_T0", PersistenceDataAsset: null, ActualItem: null, QualityLevel: null),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Qualities/DA_Redirector_BattleRifle_BreachAction_01_T1", AssetName: "DA_Redirector_BattleRifle_BreachAction_01_T1", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 1),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Qualities/DA_Redirector_BattleRifle_BreachAction_01_T2", AssetName: "DA_Redirector_BattleRifle_BreachAction_01_T2", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 2),
        new(PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Qualities/DA_Redirector_BattleRifle_BreachAction_01_T3", AssetName: "DA_Redirector_BattleRifle_BreachAction_01_T3", PersistenceDataAsset: null, ActualItem: null, QualityLevel: 3),
    ];

    /// <summary>All 6 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 6.</summary>
    public static ImmutableArray<FirearmBatchSixUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_UIMetaData_BattleRifle_BreachAction_01",
            InnerExportName: "UIGameplayItemMetaDataItem_1",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_BATTLERIFLE_BREACHACTION_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_BATTLERIFLE_BREACHACTION_01_SHORT",
            DescriptionSource: null,
            QualityLevel: null,
            UpgradeLevel: null,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.BattleRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T3.T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T3",
            BigIconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T3.T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T3",
            ItemEffectData: []),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_UIMetaData_BattleRifle_BreachAction_01",
            InnerExportName: "UIGameplayItemMetaDataItem_16",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_BATTLERIFLE_BREACHACTION_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_BATTLERIFLE_BREACHACTION_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 1,
            UpgradeLevel: 1,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.BattleRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T0.T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T0.T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T0",
            ItemEffectData: []),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_UIMetaData_BattleRifle_BreachAction_01",
            InnerExportName: "UIGameplayItemMetaDataItem_23",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_BATTLERIFLE_BREACHACTION_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_BATTLERIFLE_BREACHACTION_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 1,
            UpgradeLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.BattleRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T1.T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T1",
            BigIconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T1.T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T1",
            ItemEffectData: [
                new FirearmBatchSixItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 13, 0),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_UIMetaData_BattleRifle_BreachAction_01",
            InnerExportName: "UIGameplayItemMetaDataItem_30",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_BATTLERIFLE_BREACHACTION_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_BATTLERIFLE_BREACHACTION_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 1,
            UpgradeLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.BattleRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T2.T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T2",
            BigIconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T2.T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T2",
            ItemEffectData: [
                new FirearmBatchSixItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 26, 0),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_UIMetaData_BattleRifle_BreachAction_01",
            InnerExportName: "UIGameplayItemMetaDataItem_37",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
            ItemNameKey: "ST_ITEMNAME_FIREARM_BATTLERIFLE_BREACHACTION_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
            DescriptionKey: "ID_ITEMDESC_BATTLERIFLE_BREACHACTION_01_SHORT",
            DescriptionSource: null,
            QualityLevel: 1,
            UpgradeLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.BattleRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
            IconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T3.T_UI_Icon_BattleRifle_BreachAction_01_SmallIcon_T3",
            BigIconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T3.T_UI_Icon_BattleRifle_BreachAction_01_BigIcon_T3",
            ItemEffectData: [
                new FirearmBatchSixItemEffectDefinition("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 39, 0),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/DA_UIMetaData_BattleRifle_EnergyBurst_01_Ascended",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended",
            ItemNameKey: "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_ENERGYBURST_01",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended",
            DescriptionKey: "ID_ITEMDESC_ASCENDED_BATTLERIFLE_ENERGYBURST_01",
            DescriptionSource: null,
            QualityLevel: 6,
            UpgradeLevel: 5,
            DisplayTags: ["UI.ItemClassification.Category.Firearm.BattleRifle"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy",
            IconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/T_UI_Icon_BattleRifle_EnergyBurst_01_Ascended_A_T0.T_UI_Icon_BattleRifle_EnergyBurst_01_Ascended_A_T0",
            BigIconPath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/T_UI_Icon_BattleRifle_EnergyBurst_01_Ascended_BigIcon_T0.T_UI_Icon_BattleRifle_EnergyBurst_01_Ascended_BigIcon_T0",
            ItemEffectData: []),
    ];

    /// <summary>All 1 extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 6.</summary>
    public static ImmutableArray<FirearmBatchSixSkinSlotDefinition> SkinSlots { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_ItemSkinSlot_BattleRifleBreachAction01",
            AssetName: "DA_ItemSkinSlot_BattleRifleBreachAction01",
            PersistenceDataAsset: null,
            Tags: ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.BattleRifleBreachAction01", "Online.Release.2.0"],
            DevelopmentAvailability: 2),
    ];

    /// <summary>All 1 extracted <c>DA_RecoilProfile_*</c> definitions in batch 6.</summary>
    public static ImmutableArray<FirearmBatchSixRecoilProfileDefinition> RecoilProfiles { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_RecoilProfile_BattleRifle_BreachAction_01",
            AssetName: "DA_RecoilProfile_BattleRifle_BreachAction_01",
            SampleCount: 2,
            RecoverySpeed: -1,
            AdsGainMultiplier: 0.699999988079071,
            LerpSpeed: 0.4,
            ProceduralSwingSpeed: null,
            YawProceduralRange: null,
            PitchProceduralRange: [4, 4]),
    ];

    /// <summary>All 1 extracted <c>DA_WeaponAnimations_*</c> definitions in batch 6.</summary>
    public static ImmutableArray<FirearmBatchSixWeaponAnimationDefinition> WeaponAnimations { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_WeaponAnimations_BattleRifle_BreachAction_01",
            AssetName: "DA_WeaponAnimations_BattleRifle_BreachAction_01",
            GunUpPose: null,
            ReloadBlendOutPoint: 1.75,
            ReloadActionTriggerTime: 0.26,
            PreferredSpeedScaleRange: [1, 1],
            ReloadActionCount: 6),
    ];

    /// <summary>All 4 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchSixUndecodedExportDefinition> UndecodedExports { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_ItemAnimationContainer_BattleRifle_BreachAction_01",
            ExportName: "DA_ItemAnimationContainer_BattleRifle_BreachAction_01",
            SchemaError: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_ItemAnimationContainer_BattleRifle_BreachAction_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1853: Struct BWABlendSettings has no known layout",
            DecodedPayload: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_UIMetaData_BattleRifle_BreachAction_01",
            ExportName: "DA_UIMetaData_BattleRifle_BreachAction_01",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/DA_UIMetaData_BattleRifle_BreachAction_01_Stats",
            ExportName: "DA_UIMetaData_BattleRifle_BreachAction_01_Stats",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Ascended/DA_UIMetaData_BattleRifle_EnergyBurst_01_Ascended",
            ExportName: "DA_UIMetaData_BattleRifle_EnergyBurst_01_Ascended",
            SchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            DecodedPayload: null),
    ];
}
