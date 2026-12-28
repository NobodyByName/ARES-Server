using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a launcher item asset extracted from
/// <c>/Game/Pioneer/Items/Launchers/</c> in batch 1.
/// </summary>
public sealed record ItemLauncherPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UIGameplayItemMetaDataItem</c> export for a launcher item asset
/// extracted from <c>/Game/Pioneer/Items/Launchers/</c> in batch 1. Unresolved
/// <c>PersistenceDataAsset</c> references and absent fields are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemLauncherUiMetaDataItemDefinition(
    string ExportName,
    string? PersistenceDataAsset,
    string ItemNameNamespace,
    string ItemNameKey,
    string DescriptionNamespace,
    string DescriptionKey,
    int QualityLevel,
    int? UpgradeLevel,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    double? FireRateModifierValue);

/// <summary>
/// Verified cooked <c>DA_UIMetaData_*</c> package summary for a launcher item asset extracted from
/// <c>/Game/Pioneer/Items/Launchers/</c> in batch 1. Undecoded outer <c>UIMetaDataAsset</c>
/// exports are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemLauncherUiMetaDataPackageDefinition(
    string PackagePath,
    string AssetName,
    string? OuterPayload,
    ImmutableArray<ItemLauncherUiMetaDataItemDefinition> Items);

/// <summary>
/// Verified cooked <c>DA_Upgrade_*</c> definition extracted from <c>/Game/Pioneer/Items/Launchers/</c>
/// in batch 1. Absent fields are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemLauncherUpgradeDefinition(
    string PackagePath,
    string AssetName,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string DescriptionNamespace,
    string DescriptionKey,
    string IconPath,
    bool? IsAscensionNode,
    ImmutableArray<string>? ChildPackagePaths);

/// <summary>
/// Verified cooked dispersion state summary for <c>DA_DispersionState_Launcher_AntiArc_Medium_01</c>.
/// </summary>
public sealed record ItemLauncherDispersionStateDefinition(
    string PackagePath,
    string AssetName,
    double FireDispersionMax,
    double MaxDispersion,
    double MinDispersion,
    double RecoverySpeed,
    double ZoomDispersionScale,
    double ZoomDuration,
    double VelocityDispersionRecovery,
    double DispersionPopMax);

/// <summary>
/// Verified cooked recoil profile summary for <c>DA_RecoilProfile_Launcher_AntiArc_Medium_01</c>.
/// </summary>
public sealed record ItemLauncherRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    double RecoverySpeed,
    double AdsGainMultiplier,
    double LerpSpeed,
    int SampleCount);

/// <summary>
/// Verified cooked skin slot summary for <c>DA_ItemSkinSlot_LauncherAntiArcMedium01</c>.
/// </summary>
public sealed record ItemLauncherSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked weapon animations summary for <c>DA_WeaponAnimations_Launcher_AntiArc_Medium_01</c>.
/// </summary>
public sealed record ItemLauncherWeaponAnimationsDefinition(
    string PackagePath,
    string AssetName,
    double ReloadBlendOutPoint,
    double ReloadActionTriggerTime,
    int FireActionCount,
    int AdsFireActionCount,
    bool UseCustomOneHandedFireAction,
    bool UseCustomAdsOneHandedFireAction);

/// <summary>
/// Verified launcher item definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 34 exports under <c>/Game/Pioneer/Items/Launchers/</c>
/// (12 <c>DA_Persistence_*</c>, 5 <c>DA_UIMetaData_*</c> with 9 inner <c>UIGameplayItemMetaDataItem_*</c>,
/// 3 <c>DA_Upgrade_*</c>, 4 other decoded, 1 undecoded <c>DA_ItemAnimationContainer_Launcher_AntiArc_Medium_01</c>).
/// </summary>
public static class ItemsLaunchersBatchOneCatalog
{
    /// <summary>All twelve extracted <c>DA_Persistence_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<ItemLauncherPersistenceDefinition> PersistenceAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_01/DA_Persistence_Launcher_01",
            AssetName: "DA_Persistence_Launcher_01",
            IdentifierTag: "Online.Item.Weapon.Launcher.Launcher_01",
            AssetId: 466965728),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_02/DA_Persistence_Launcher_02",
            AssetName: "DA_Persistence_Launcher_02",
            IdentifierTag: "Online.Item.Weapon.Launcher.Launcher_02",
            AssetId: 1653111808),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_03/DA_Persistence_Launcher_03",
            AssetName: "DA_Persistence_Launcher_03",
            IdentifierTag: "Online.Item.Weapon.Launcher.Launcher_03",
            AssetId: -1795231942),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/DA_Persistence_Launcher_AntiArc_Medium_01_Ascended",
            AssetName: "DA_Persistence_Launcher_AntiArc_Medium_01_Ascended",
            IdentifierTag: "Online.Item.Weapon.Launcher.AntiARC_01.Ascended",
            AssetId: 1544051420),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_Medium_01_IncendiaryRounds",
            AssetName: "DA_Persistence_Launcher_AntiArc_Medium_01_IncendiaryRounds",
            IdentifierTag: "Online.Item.Weapon.Launcher.AntiARC_01.Ascended.IncendiaryRounds",
            AssetId: 1320478108),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_Medium_01_IncendiaryRounds_MagReload",
            AssetName: "DA_Persistence_Launcher_AntiArc_Medium_01_IncendiaryRounds_MagReload",
            IdentifierTag: "Online.Item.Weapon.Launcher.AntiARC_01.Ascended.IncendiaryRounds_MagReload",
            AssetId: 2082313613),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_Medium_01_MagReload",
            AssetName: "DA_Persistence_Launcher_AntiArc_Medium_01_MagReload",
            IdentifierTag: "Online.Item.Weapon.Launcher.AntiARC_01.Ascended.MagReload",
            AssetId: -856566460),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_Persistence_ItemSkinSlot_LauncherAntiArcMedium01",
            AssetName: "DA_Persistence_ItemSkinSlot_LauncherAntiArcMedium01",
            IdentifierTag: "Online.Item.ItemSkinSlot.LauncherAntiArcMedium01",
            AssetId: 1556487611),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_Persistence_Launcher_AntiArc_Medium_01",
            AssetName: "DA_Persistence_Launcher_AntiArc_Medium_01",
            IdentifierTag: "Online.Item.Weapon.Launcher.AntiARC_01",
            AssetId: -1247702575),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Qualities/DA_Persistence_Launcher_AntiArc_Medium_01_T0",
            AssetName: "DA_Persistence_Launcher_AntiArc_Medium_01_T0",
            IdentifierTag: "Online.Item.Weapon.Launcher.AntiARC_01.T0",
            AssetId: -1868876009),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Qualities/DA_Persistence_Launcher_AntiArc_Medium_01_T1",
            AssetName: "DA_Persistence_Launcher_AntiArc_Medium_01_T1",
            IdentifierTag: "Online.Item.Weapon.Launcher.AntiARC_01.T1",
            AssetId: -1858367047),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Qualities/DA_Persistence_Launcher_AntiArc_Medium_01_T2",
            AssetName: "DA_Persistence_Launcher_AntiArc_Medium_01_T2",
            IdentifierTag: "Online.Item.Weapon.Launcher.AntiARC_01.T2",
            AssetId: -1390078682),
    ];

    /// <summary>All five extracted <c>DA_UIMetaData_*</c> packages (9 inner exports) in batch 1.</summary>
    public static ImmutableArray<ItemLauncherUiMetaDataPackageDefinition> UiMetaDataPackages { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/DA_UIMetaData_Launcher_AntiArc_Medium_01_Ascended",
            AssetName: "DA_UIMetaData_Launcher_AntiArc_Medium_01_Ascended",
            OuterPayload: null,
            Items: [
                new(
                    ExportName: "UIGameplayItemMetaDataItem_16",
                    PersistenceDataAsset: null,
                    ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended",
                    ItemNameKey: "ST_ITEMNAME_FIREARM_ASCENDED_LAUNCHER_ANTIARC_MEDIUM_01",
                    DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended",
                    DescriptionKey: "ID_ITEMDESC_ASCENDED_LAUNCHER_ANTIARC_MEDIUM_01",
                    QualityLevel: 6,
                    UpgradeLevel: 5,
                    DisplayTags: ["UI.ItemClassification.Category.Firearm.Special"],
                    IconPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/T_UI_Icon_Launcher_AntiArc_Medium_01_Ascended_T0.T_UI_Icon_Launcher_AntiArc_Medium_01_Ascended_T0",
                    FireRateModifierValue: 53),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_Medium_01_IncendiaryRounds",
            AssetName: "DA_UIMetaData_Launcher_AntiArc_Medium_01_IncendiaryRounds",
            OuterPayload: null,
            Items: [
                new(
                    ExportName: "UIGameplayItemMetaDataItem_16",
                    PersistenceDataAsset: null,
                    ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended",
                    ItemNameKey: "ST_ITEMNAME_FIREARM_ASCENDED_LAUNCHER_ANTIARC_MEDIUM_01",
                    DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended",
                    DescriptionKey: "ID_ITEMDESC_ASCENDED_LAUNCHER_ANTIARC_MEDIUM_01",
                    QualityLevel: 6,
                    UpgradeLevel: 5,
                    DisplayTags: ["UI.ItemClassification.Category.Firearm.Special"],
                    IconPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/T_UI_Icon_Launcher_AntiArc_Medium_01_Ascended_T0.T_UI_Icon_Launcher_AntiArc_Medium_01_Ascended_T0",
                    FireRateModifierValue: 53),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_Medium_01_IncendiaryRounds_MagReload",
            AssetName: "DA_UIMetaData_Launcher_AntiArc_Medium_01_IncendiaryRounds_MagReload",
            OuterPayload: null,
            Items: [
                new(
                    ExportName: "UIGameplayItemMetaDataItem_16",
                    PersistenceDataAsset: null,
                    ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended",
                    ItemNameKey: "ST_ITEMNAME_FIREARM_ASCENDED_LAUNCHER_ANTIARC_MEDIUM_01",
                    DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended",
                    DescriptionKey: "ID_ITEMDESC_ASCENDED_LAUNCHER_ANTIARC_MEDIUM_01",
                    QualityLevel: 6,
                    UpgradeLevel: 5,
                    DisplayTags: ["UI.ItemClassification.Category.Firearm.Special"],
                    IconPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/T_UI_Icon_Launcher_AntiArc_Medium_01_Ascended_T0.T_UI_Icon_Launcher_AntiArc_Medium_01_Ascended_T0",
                    FireRateModifierValue: 53),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_Medium_01_MagReload",
            AssetName: "DA_UIMetaData_Launcher_AntiArc_Medium_01_MagReload",
            OuterPayload: null,
            Items: [
                new(
                    ExportName: "UIGameplayItemMetaDataItem_16",
                    PersistenceDataAsset: null,
                    ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended",
                    ItemNameKey: "ST_ITEMNAME_FIREARM_ASCENDED_LAUNCHER_ANTIARC_MEDIUM_01",
                    DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended",
                    DescriptionKey: "ID_ITEMDESC_ASCENDED_LAUNCHER_ANTIARC_MEDIUM_01",
                    QualityLevel: 6,
                    UpgradeLevel: 5,
                    DisplayTags: ["UI.ItemClassification.Category.Firearm.Special"],
                    IconPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/T_UI_Icon_Launcher_AntiArc_Medium_01_Ascended_T0.T_UI_Icon_Launcher_AntiArc_Medium_01_Ascended_T0",
                    FireRateModifierValue: 53),
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_UIMetaData_Launcher_AntiArc_Medium_01",
            AssetName: "DA_UIMetaData_Launcher_AntiArc_Medium_01",
            OuterPayload: null,
            Items: [
                new(
                    ExportName: "UIGameplayItemMetaDataItem_0",
                    PersistenceDataAsset: null,
                    ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
                    ItemNameKey: "ST_ITEMNAME_FIREARM_SPECIAL_GRENADELAUNCHER_ANTIARCLAUNCHER",
                    DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
                    DescriptionKey: "ID_ITEMDESC_LAUNCHER_ANTIARC_MEDIUM_01_SHORT",
                    QualityLevel: 4,
                    UpgradeLevel: 1,
                    DisplayTags: ["UI.ItemClassification.Category.Firearm.Special"],
                    IconPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/T_UI_Icon_Launcher_AntiArc_Medium_01_T0.T_UI_Icon_Launcher_AntiArc_Medium_01_T0",
                    FireRateModifierValue: null),
                new(
                    ExportName: "UIGameplayItemMetaDataItem_1",
                    PersistenceDataAsset: null,
                    ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
                    ItemNameKey: "ST_ITEMNAME_FIREARM_SPECIAL_GRENADELAUNCHER_ANTIARCLAUNCHER",
                    DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
                    DescriptionKey: "ID_ITEMDESC_LAUNCHER_ANTIARC_MEDIUM_01_SHORT",
                    QualityLevel: 4,
                    UpgradeLevel: 2,
                    DisplayTags: ["UI.ItemClassification.Category.Firearm.Special"],
                    IconPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/T_UI_Icon_Launcher_AntiArc_Medium_01_T1.T_UI_Icon_Launcher_AntiArc_Medium_01_T1",
                    FireRateModifierValue: 18),
                new(
                    ExportName: "UIGameplayItemMetaDataItem_16",
                    PersistenceDataAsset: null,
                    ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
                    ItemNameKey: "ST_ITEMNAME_FIREARM_SPECIAL_GRENADELAUNCHER_ANTIARCLAUNCHER",
                    DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
                    DescriptionKey: "ID_ITEMDESC_LAUNCHER_ANTIARC_MEDIUM_01_SHORT",
                    QualityLevel: 4,
                    UpgradeLevel: null,
                    DisplayTags: ["UI.ItemClassification.Category.Firearm.Special"],
                    IconPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/T_UI_Icon_Launcher_AntiArc_Medium_01_T3.T_UI_Icon_Launcher_AntiArc_Medium_01_T3",
                    FireRateModifierValue: null),
                new(
                    ExportName: "UIGameplayItemMetaDataItem_2",
                    PersistenceDataAsset: null,
                    ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
                    ItemNameKey: "ST_ITEMNAME_FIREARM_SPECIAL_GRENADELAUNCHER_ANTIARCLAUNCHER",
                    DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
                    DescriptionKey: "ID_ITEMDESC_LAUNCHER_ANTIARC_MEDIUM_01_SHORT",
                    QualityLevel: 4,
                    UpgradeLevel: 3,
                    DisplayTags: ["UI.ItemClassification.Category.Firearm.Special"],
                    IconPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/T_UI_Icon_Launcher_AntiArc_Medium_01_T2.T_UI_Icon_Launcher_AntiArc_Medium_01_T2",
                    FireRateModifierValue: 35),
                new(
                    ExportName: "UIGameplayItemMetaDataItem_3",
                    PersistenceDataAsset: null,
                    ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms",
                    ItemNameKey: "ST_ITEMNAME_FIREARM_SPECIAL_GRENADELAUNCHER_ANTIARCLAUNCHER",
                    DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms",
                    DescriptionKey: "ID_ITEMDESC_LAUNCHER_ANTIARC_MEDIUM_01_SHORT",
                    QualityLevel: 4,
                    UpgradeLevel: 4,
                    DisplayTags: ["UI.ItemClassification.Category.Firearm.Special"],
                    IconPath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/T_UI_Icon_Launcher_AntiArc_Medium_01_T3.T_UI_Icon_Launcher_AntiArc_Medium_01_T3",
                    FireRateModifierValue: 53),
            ]),
    ];

    /// <summary>All three extracted <c>DA_Upgrade_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<ItemLauncherUpgradeDefinition> UpgradeAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_Medium_01_Ascended",
            AssetName: "DA_Upgrade_Launcher_AntiArc_Medium_01_Ascended",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            DisplayNameKey: "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
            DescriptionKey: "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO",
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified",
            IsAscensionNode: true,
            ChildPackagePaths: [
                "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_Medium_01_IncendiaryRounds",
                "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_Medium_01_MagReload",
            ]),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_Medium_01_IncendiaryRounds",
            AssetName: "DA_Upgrade_Launcher_AntiArc_Medium_01_IncendiaryRounds",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades",
            DisplayNameKey: "ST_ITEMNAME_ACSENDEDUPGRADE_INCENDIARYGRENADES",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades",
            DescriptionKey: "ST_ITEMDESC_ACSENDEDUPGRADE_INCENDIARYGRENADES",
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncendiaryGranadeAmmo.T_UI_Icon_Upgrade_IncendiaryGranadeAmmo",
            IsAscensionNode: null,
            ChildPackagePaths: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_Medium_01_MagReload",
            AssetName: "DA_Upgrade_Launcher_AntiArc_Medium_01_MagReload",
            DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades",
            DisplayNameKey: "ST_ITEMNAME_ACSENDEDUPGRADE_MAGRELOAD",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades",
            DescriptionKey: "ST_ITEMDESC_ACSENDEDUPGRADE_MAGRELOAD",
            IconPath: "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_MagReload_00.T_UI_Icon_Upgrade_MagReload_00",
            IsAscensionNode: null,
            ChildPackagePaths: null),
    ];

    /// <summary>Decoded <c>DA_DispersionState_Launcher_AntiArc_Medium_01</c> summary.</summary>
    public static ItemLauncherDispersionStateDefinition DispersionState { get; } = new(
        PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_DispersionState_Launcher_AntiArc_Medium_01",
        AssetName: "DA_DispersionState_Launcher_AntiArc_Medium_01",
        FireDispersionMax: 1,
        MaxDispersion: 3,
        MinDispersion: 0.05,
        RecoverySpeed: 1.5,
        ZoomDispersionScale: 0.5,
        ZoomDuration: 0.4,
        VelocityDispersionRecovery: 4,
        DispersionPopMax: 0.2);

    /// <summary>Decoded <c>DA_RecoilProfile_Launcher_AntiArc_Medium_01</c> summary.</summary>
    public static ItemLauncherRecoilProfileDefinition RecoilProfile { get; } = new(
        PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_RecoilProfile_Launcher_AntiArc_Medium_01",
        AssetName: "DA_RecoilProfile_Launcher_AntiArc_Medium_01",
        RecoverySpeed: 4,
        AdsGainMultiplier: 0.8,
        LerpSpeed: 0.15000000596046448,
        SampleCount: 3);

    /// <summary>Decoded <c>DA_ItemSkinSlot_LauncherAntiArcMedium01</c> summary.</summary>
    public static ItemLauncherSkinSlotDefinition SkinSlot { get; } = new(
        PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_ItemSkinSlot_LauncherAntiArcMedium01",
        AssetName: "DA_ItemSkinSlot_LauncherAntiArcMedium01",
        PersistenceDataAsset: null,
        Tags: [
            "ItemSkin.ItemType.Slot",
            "ItemSkin.SkinnableItem.LauncherAntiArcMedium01",
            "Online.Release.2.0",
        ],
        DevelopmentAvailability: 2);

    /// <summary>Decoded <c>DA_WeaponAnimations_Launcher_AntiArc_Medium_01</c> summary.</summary>
    public static ItemLauncherWeaponAnimationsDefinition WeaponAnimations { get; } = new(
        PackagePath: "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_WeaponAnimations_Launcher_AntiArc_Medium_01",
        AssetName: "DA_WeaponAnimations_Launcher_AntiArc_Medium_01",
        ReloadBlendOutPoint: 5,
        ReloadActionTriggerTime: 5,
        FireActionCount: 3,
        AdsFireActionCount: 3,
        UseCustomOneHandedFireAction: true,
        UseCustomAdsOneHandedFireAction: true);

    /// <summary>
    /// Package path for <c>DA_ItemAnimationContainer_Launcher_AntiArc_Medium_01</c>, whose payload is
    /// undecoded because <c>BWABlendSettings</c> has no known layout.
    /// </summary>
    public const string UndecodedAnimationContainerPackage =
        "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_ItemAnimationContainer_Launcher_AntiArc_Medium_01";

    /// <summary>
    /// Undecoded payload for <see cref="UndecodedAnimationContainerPackage"/> (explicitly <see langword="null"/>).
    /// </summary>
    public static string? UndecodedAnimationContainerPayload { get; }
}
