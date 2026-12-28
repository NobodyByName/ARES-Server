using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_WeaponMod_*</c> asset in items weaponmod batch 6.</summary>
public sealed record ItemsWeaponModBatch6PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_Visual_WeaponMod_*</c> asset in items weaponmod batch 6.
/// Unresolved mesh/layer refs and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsWeaponModBatch6VisualDefinition(
    string Name,
    string DataAssetPackage,
    bool Audio,
    bool? DisableRemoteAudio,
    double Suppressed,
    double? MuzzlePitch,
    bool VisualPart,
    string AttachmentSocket,
    int? MuzzleVfxType,
    string? MeshPath,
    string? AudioLayerPath);

/// <summary>Verified cooked modifier effect entry inside a weapon mod UI metadata export.</summary>
public sealed record ItemsWeaponModBatch6UiEffectDefinition(
    bool UseStaticTitle,
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    bool AlwaysShowSign,
    int EffectType);

/// <summary>
/// Verified cooked properties for a nested <c>UIGameplayItemMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_WeaponMod_*</c> package in items weaponmod batch 6. Undecoded outer
/// <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports, and empty
/// localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsWeaponModBatch6MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    int QualityLevel,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    string BigIconPath,
    ImmutableArray<ItemsWeaponModBatch6UiEffectDefinition> ItemEffectData,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Final batch of weapon mod definitions (batch 6, 13 packages / 17 exports) extracted from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/WeaponMod/</c>.
/// Undecoded, absent, unresolved, or empty fields remain explicitly <c>null</c>.
/// </summary>
public static class ItemsWeaponModBatchSixCatalog
{
    private const string NsNamesFirearmMods = "/Game/Pioneer/UI/Localization/ST_ItemNames_FirearmMods.ST_ItemNames_FirearmMods";
    private const string NsDescFirearmMods = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_FirearmMods.ST_ItemDescriptions_FirearmMods";
    private const string NsStatsModifiers = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";

    /// <summary><c>DA_Persistence_WeaponMod_Muzzle_Gatler_01</c>.</summary>
    public static ItemsWeaponModBatch6PersistenceDefinition PersistenceMuzzleGatler01 { get; } = new(
        Name: "DA_Persistence_WeaponMod_Muzzle_Gatler_01",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Gatler_01/DA_Persistence_WeaponMod_Muzzle_Gatler_01",
        IdentifierTag: "Online.Item.WeaponMod.Muzzle_Gatler_01",
        AssetId: 1770709752);

    /// <summary><c>DA_Persistence_WeaponMod_Muzzle_Silencer_02</c>.</summary>
    public static ItemsWeaponModBatch6PersistenceDefinition PersistenceMuzzleSilencer02 { get; } = new(
        Name: "DA_Persistence_WeaponMod_Muzzle_Silencer_02",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_02/DA_Persistence_WeaponMod_Muzzle_Silencer_02",
        IdentifierTag: "Online.Item.WeaponMod.Muzzle_Silencer_02",
        AssetId: 1921518029);

    /// <summary><c>DA_Persistence_WeaponMod_Muzzle_Silencer_03</c>.</summary>
    public static ItemsWeaponModBatch6PersistenceDefinition PersistenceMuzzleSilencer03 { get; } = new(
        Name: "DA_Persistence_WeaponMod_Muzzle_Silencer_03",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_03/DA_Persistence_WeaponMod_Muzzle_Silencer_03",
        IdentifierTag: "Online.Item.WeaponMod.Muzzle_Silencer_03",
        AssetId: -621597590);

    /// <summary><c>DA_Persistence_WeaponMod_ShotgunMuzzle_Choke_01</c>.</summary>
    public static ItemsWeaponModBatch6PersistenceDefinition PersistenceShotgunMuzzleChoke01 { get; } = new(
        Name: "DA_Persistence_WeaponMod_ShotgunMuzzle_Choke_01",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_01/DA_Persistence_WeaponMod_ShotgunMuzzle_Choke_01",
        IdentifierTag: "Online.Item.WeaponMod.ShotgunMuzzle_Choke_01",
        AssetId: -1570319542);

    /// <summary><c>DA_Persistence_WeaponMod_ShotgunMuzzle_Choke_02</c>.</summary>
    public static ItemsWeaponModBatch6PersistenceDefinition PersistenceShotgunMuzzleChoke02 { get; } = new(
        Name: "DA_Persistence_WeaponMod_ShotgunMuzzle_Choke_02",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_02/DA_Persistence_WeaponMod_ShotgunMuzzle_Choke_02",
        IdentifierTag: "Online.Item.WeaponMod.ShotgunMuzzle_Choke_02",
        AssetId: -1682300422);

    /// <summary><c>DA_Visual_WeaponMod_Muzzle_Silencer_01</c>.</summary>
    public static ItemsWeaponModBatch6VisualDefinition VisualMuzzleSilencer01 { get; } = new(
        Name: "DA_Visual_WeaponMod_Muzzle_Silencer_01",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_01/DA_Visual_WeaponMod_Muzzle_Silencer_01",
        Audio: true,
        DisableRemoteAudio: null,
        Suppressed: 0.78,
        MuzzlePitch: null,
        VisualPart: true,
        AttachmentSocket: "Muzzle",
        MuzzleVfxType: 2,
        MeshPath: null,
        AudioLayerPath: null);

    /// <summary><c>DA_Visual_WeaponMod_Muzzle_Silencer_02</c>.</summary>
    public static ItemsWeaponModBatch6VisualDefinition VisualMuzzleSilencer02 { get; } = new(
        Name: "DA_Visual_WeaponMod_Muzzle_Silencer_02",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_02/DA_Visual_WeaponMod_Muzzle_Silencer_02",
        Audio: true,
        DisableRemoteAudio: null,
        Suppressed: 0.9,
        MuzzlePitch: null,
        VisualPart: true,
        AttachmentSocket: "Muzzle",
        MuzzleVfxType: 2,
        MeshPath: null,
        AudioLayerPath: null);

    /// <summary><c>DA_Visual_WeaponMod_Muzzle_Silencer_03</c>.</summary>
    public static ItemsWeaponModBatch6VisualDefinition VisualMuzzleSilencer03 { get; } = new(
        Name: "DA_Visual_WeaponMod_Muzzle_Silencer_03",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_03/DA_Visual_WeaponMod_Muzzle_Silencer_03",
        Audio: true,
        DisableRemoteAudio: null,
        Suppressed: 1.0,
        MuzzlePitch: null,
        VisualPart: true,
        AttachmentSocket: "Muzzle",
        MuzzleVfxType: 2,
        MeshPath: null,
        AudioLayerPath: null);

    /// <summary><c>DA_Visual_WeaponMod_ShotgunMuzzle_Choke_01</c>.</summary>
    public static ItemsWeaponModBatch6VisualDefinition VisualShotgunMuzzleChoke01 { get; } = new(
        Name: "DA_Visual_WeaponMod_ShotgunMuzzle_Choke_01",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_01/DA_Visual_WeaponMod_ShotgunMuzzle_Choke_01",
        Audio: true,
        DisableRemoteAudio: true,
        Suppressed: 0.15,
        MuzzlePitch: 1.0,
        VisualPart: true,
        AttachmentSocket: "Muzzle",
        MuzzleVfxType: null,
        MeshPath: null,
        AudioLayerPath: null);

    /// <summary><c>DA_UIMetaData_WeaponMod_Muzzle_Silencer_01</c>.</summary>
    public static ItemsWeaponModBatch6MetaDataDefinition UiMuzzleSilencer01 { get; } = new(
        Name: "DA_UIMetaData_WeaponMod_Muzzle_Silencer_01",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_01/DA_UIMetaData_WeaponMod_Muzzle_Silencer_01",
        ItemNameNamespace: NsNamesFirearmMods,
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_SILENCER_I",
        ItemNameSource: null,
        DescriptionNamespace: NsDescFirearmMods,
        DescriptionKey: "ID_ITEMDESC_MUZZLE_SILENCER_01",
        DescriptionSource: null,
        QualityLevel: 2,
        DisplayTags: [
            "Item.Drop.Tier.Low",
            "UI.ItemClassification.Category.Modification.Firearm.Muzzle",
        ],
        IconPath: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_01/T_UI_Icon_WeaponMod_Muzzle_Silencer_01.T_UI_Icon_WeaponMod_Muzzle_Silencer_01",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_01/T_UI_Icon_WeaponMod_Muzzle_Silencer_01.T_UI_Icon_WeaponMod_Muzzle_Silencer_01",
        ItemEffectData: [
            new ItemsWeaponModBatch6UiEffectDefinition(false, NsStatsModifiers, "ID_ITEMSTATS_MODIFIERS_STEALTH_POSITIVE", null, 20.0, false, 0),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_WeaponMod_Muzzle_Silencer_02</c>.</summary>
    public static ItemsWeaponModBatch6MetaDataDefinition UiMuzzleSilencer02 { get; } = new(
        Name: "DA_UIMetaData_WeaponMod_Muzzle_Silencer_02",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_02/DA_UIMetaData_WeaponMod_Muzzle_Silencer_02",
        ItemNameNamespace: NsNamesFirearmMods,
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_SILENCER_II",
        ItemNameSource: null,
        DescriptionNamespace: NsDescFirearmMods,
        DescriptionKey: "ID_ITEMDESC_MUZZLE_SILENCER_02",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: [
            "Item.Drop.Tier.Mid",
            "UI.ItemClassification.Category.Modification.Firearm.Muzzle",
        ],
        IconPath: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_02/T_UI_Icon_WeaponMod_Muzzle_Silencer_02.T_UI_Icon_WeaponMod_Muzzle_Silencer_02",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_02/T_UI_Icon_WeaponMod_Muzzle_Silencer_02.T_UI_Icon_WeaponMod_Muzzle_Silencer_02",
        ItemEffectData: [
            new ItemsWeaponModBatch6UiEffectDefinition(false, NsStatsModifiers, "ID_ITEMSTATS_MODIFIERS_STEALTH_POSITIVE", null, 40.0, false, 0),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_WeaponMod_Muzzle_Silencer_03</c>.</summary>
    public static ItemsWeaponModBatch6MetaDataDefinition UiMuzzleSilencer03 { get; } = new(
        Name: "DA_UIMetaData_WeaponMod_Muzzle_Silencer_03",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_03/DA_UIMetaData_WeaponMod_Muzzle_Silencer_03",
        ItemNameNamespace: NsNamesFirearmMods,
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_SILENCER_III",
        ItemNameSource: null,
        DescriptionNamespace: NsDescFirearmMods,
        DescriptionKey: "ID_ITEMDESC_MUZZLE_SILENCER_03",
        DescriptionSource: null,
        QualityLevel: 4,
        DisplayTags: [
            "Item.Drop.Tier.High",
            "UI.ItemClassification.Category.Modification.Firearm.Muzzle",
        ],
        IconPath: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_03/T_UI_Icon_WeaponMod_Muzzle_Silencer_03.T_UI_Icon_WeaponMod_Muzzle_Silencer_03",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/Muzzle_Silencer_03/T_UI_Icon_WeaponMod_Muzzle_Silencer_03.T_UI_Icon_WeaponMod_Muzzle_Silencer_03",
        ItemEffectData: [
            new ItemsWeaponModBatch6UiEffectDefinition(false, NsStatsModifiers, "ID_ITEMSTATS_MODIFIERS_STEALTH_POSITIVE", null, 60.0, false, 0),
            new ItemsWeaponModBatch6UiEffectDefinition(false, NsStatsModifiers, "ID_ITEMSTATS_MODIFIERS_DURABILITYBURNRATE_NEGATIVE", null, 20.0, false, 1),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_WeaponMod_ShotgunMuzzle_Choke_01</c>.</summary>
    public static ItemsWeaponModBatch6MetaDataDefinition UiShotgunMuzzleChoke01 { get; } = new(
        Name: "DA_UIMetaData_WeaponMod_ShotgunMuzzle_Choke_01",
        DataAssetPackage: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_01/DA_UIMetaData_WeaponMod_ShotgunMuzzle_Choke_01",
        ItemNameNamespace: NsNamesFirearmMods,
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_SHOTGUN_CHOKE_I",
        ItemNameSource: null,
        DescriptionNamespace: NsDescFirearmMods,
        DescriptionKey: "ID_ITEMDESC_SHOTGUNMUZZLE_CHOKE_01",
        DescriptionSource: null,
        QualityLevel: 1,
        DisplayTags: [
            "Item.Drop.Tier.Low",
            "UI.ItemClassification.Category.Modification.Firearm.ShotgunMuzzle",
        ],
        IconPath: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_01/T_UI_Icon_WeaponMod_ShotgunMuzzle_Choke_01.T_UI_Icon_WeaponMod_ShotgunMuzzle_Choke_01",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/ShotgunMuzzle_Choke_01/T_UI_Icon_WeaponMod_ShotgunMuzzle_Choke_01.T_UI_Icon_WeaponMod_ShotgunMuzzle_Choke_01",
        ItemEffectData: [
            new ItemsWeaponModBatch6UiEffectDefinition(false, NsStatsModifiers, "ID_ITEMSTATS_MODIFIERS_BASEDISPERSION_POSITIVE", null, 10.0, false, 0),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 5 extracted <c>DA_Persistence_WeaponMod_*</c> definitions in items weaponmod batch 6.</summary>
    public static ImmutableArray<ItemsWeaponModBatch6PersistenceDefinition> AllPersistence { get; } =
    [
        PersistenceMuzzleGatler01,
        PersistenceMuzzleSilencer02,
        PersistenceMuzzleSilencer03,
        PersistenceShotgunMuzzleChoke01,
        PersistenceShotgunMuzzleChoke02,
    ];

    /// <summary>All 4 extracted <c>DA_Visual_WeaponMod_*</c> definitions in items weaponmod batch 6.</summary>
    public static ImmutableArray<ItemsWeaponModBatch6VisualDefinition> AllVisuals { get; } =
    [
        VisualMuzzleSilencer01,
        VisualMuzzleSilencer02,
        VisualMuzzleSilencer03,
        VisualShotgunMuzzleChoke01,
    ];

    /// <summary>All 4 extracted <c>DA_UIMetaData_WeaponMod_*</c> definitions in items weaponmod batch 6.</summary>
    public static ImmutableArray<ItemsWeaponModBatch6MetaDataDefinition> AllMetaData { get; } =
    [
        UiMuzzleSilencer01,
        UiMuzzleSilencer02,
        UiMuzzleSilencer03,
        UiShotgunMuzzleChoke01,
    ];
}
