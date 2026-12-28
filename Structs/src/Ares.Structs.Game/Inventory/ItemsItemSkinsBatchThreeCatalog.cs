using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_ItemSkin_*</c> asset extracted from
/// <c>/Game/Pioneer/Items/ItemSkins/</c> in final batch 3.
/// </summary>
public sealed record ItemSkinBatchThreePersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_ItemSkin_*</c> asset extracted from
/// <c>/Game/Pioneer/Items/ItemSkins/</c> in final batch 3. Unresolved <c>PersistenceDataAsset</c>
/// references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemSkinBatchThreeDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    ImmutableArray<string> VisualAssetPackages,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIItemSkinMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_ItemSkin_*</c> package in final batch 3. Undecoded outer exports, unresolved
/// references, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemSkinBatchThreeMetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string IconMaterialPath,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Final batch (batch 3, 13 packages / 17 exports) of <c>/Game/Pioneer/Items/ItemSkins/</c> definitions
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets: 5 <c>DA_Persistence_ItemSkin_*</c>,
/// 4 <c>DA_ItemSkin_*</c>, and 4 <c>DA_UIMetaData_ItemSkin_*</c> nested <c>UIItemSkinMetaDataItem_0</c> exports.
/// Absent (<c>Fulgurite</c> <c>DA_ItemSkin_*</c> and <c>Outlander</c> <c>DA_UIMetaData_*</c>), undecoded outer
/// <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> refs, and empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsItemSkinsBatchThreeCatalog
{
    private const string SharedDisplayNameNamespace = "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils";

    /// <summary><c>DA_Persistence_ItemSkin_Fulgurite</c>.</summary>
    public static ItemSkinBatchThreePersistenceDefinition PersistenceFulgurite { get; } = new(
        Name: "DA_Persistence_ItemSkin_Fulgurite",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/Fulgurite/DA_Persistence_ItemSkin_Fulgurite",
        IdentifierTag: "Online.Item.ItemSkin.Fulgurite",
        AssetId: 1311825285);

    /// <summary><c>DA_Persistence_ItemSkin_GreasedIndex</c>.</summary>
    public static ItemSkinBatchThreePersistenceDefinition PersistenceGreasedIndex { get; } = new(
        Name: "DA_Persistence_ItemSkin_GreasedIndex",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/GreasedIndex/DA_Persistence_ItemSkin_GreasedIndex",
        IdentifierTag: "Online.Item.ItemSkin.GreasedIndex",
        AssetId: 673413428);

    /// <summary><c>DA_Persistence_ItemSkin_MuralTree</c>.</summary>
    public static ItemSkinBatchThreePersistenceDefinition PersistenceMuralTree { get; } = new(
        Name: "DA_Persistence_ItemSkin_MuralTree",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/MuralTree/DA_Persistence_ItemSkin_MuralTree",
        IdentifierTag: "Online.Item.ItemSkin.MuralTree",
        AssetId: -842559056);

    /// <summary><c>DA_Persistence_ItemSkin_OrganicIsland</c>.</summary>
    public static ItemSkinBatchThreePersistenceDefinition PersistenceOrganicIsland { get; } = new(
        Name: "DA_Persistence_ItemSkin_OrganicIsland",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/OrganicIsland/DA_Persistence_ItemSkin_OrganicIsland",
        IdentifierTag: "Online.Item.ItemSkin.OrganicIsland",
        AssetId: 794012045);

    /// <summary><c>DA_Persistence_ItemSkin_Outlander</c>.</summary>
    public static ItemSkinBatchThreePersistenceDefinition PersistenceOutlander { get; } = new(
        Name: "DA_Persistence_ItemSkin_Outlander",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/Outlander/DA_Persistence_ItemSkin_Outlander",
        IdentifierTag: "Online.Item.ItemSkin.Outlander",
        AssetId: 118780215);

    /// <summary><c>DA_ItemSkin_GreasedIndex</c>.</summary>
    public static ItemSkinBatchThreeDefinition SkinGreasedIndex { get; } = new(
        Name: "DA_ItemSkin_GreasedIndex",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/GreasedIndex/DA_ItemSkin_GreasedIndex",
        DevelopmentAvailability: 2,
        Tags:
        [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.GreasedIndex",
            "Online.Release.2.6",
            "ItemSkin.SkinnableItem.AssaultRifleBullpup01",
        ],
        VisualAssetPackages:
        [
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Skins/GreasedIndex/DA_WeaponVisuals_AssaultRifle_Bullpup_01_GreasedIndex",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_ItemSkin_MuralTree</c>.</summary>
    public static ItemSkinBatchThreeDefinition SkinMuralTree { get; } = new(
        Name: "DA_ItemSkin_MuralTree",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/MuralTree/DA_ItemSkin_MuralTree",
        DevelopmentAvailability: 2,
        Tags:
        [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.MuralTree",
            "Online.Release.2.0",
            "ItemSkin.SkinnableItem.AssaultRifleBurst01",
            "ItemSkin.SkinnableItem.AssaultRifleHeavy01",
            "ItemSkin.SkinnableItem.HandCannonSingleAction01",
            "ItemSkin.SkinnableItem.HandCannonDoubleActionSnubnose01",
            "ItemSkin.SkinnableItem.PistolHighPower01",
            "ItemSkin.SkinnableItem.SMG01",
            "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01",
            "ItemSkin.SkinnableItem.ShotgunSemiAuto01",
        ],
        VisualAssetPackages:
        [
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Skins/MuralTree/DA_WeaponVisuals_AssaultRifle_Burst_01_MuralTree",
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Skins/MuralTree/DA_WeaponVisuals_AssaultRifle_Heavy_01_MuralTree",
            "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Skins/MuralTree/DA_WeaponVisuals_HandCannon_SingleAction_01_MuralTree",
            "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Skins/MuralTree/DA_WeaponVisuals_HandCannon_DoubleAction_Snubnose_01_MuralTree",
            "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Skins/MuralTree/DA_WeaponVisuals_Pistol_HighPower_01_MuralTree",
            "/Game/Pioneer/Items/Firearms/SMG_01/Skins/MuralTree/DA_WeaponVisuals_SMG_01_MuralTree",
            "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Skins/MuralTree/DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_MuralTree",
            "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Skins/MuralTree/DA_WeaponVisuals_Shotgun_SemiAuto_01_MuralTree",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_ItemSkin_OrganicIsland</c>.</summary>
    public static ItemSkinBatchThreeDefinition SkinOrganicIsland { get; } = new(
        Name: "DA_ItemSkin_OrganicIsland",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/OrganicIsland/DA_ItemSkin_OrganicIsland",
        DevelopmentAvailability: 2,
        Tags:
        [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.OrganicIsland",
            "Online.Release.2.0",
            "ItemSkin.SkinnableItem.AssaultRifleBullpup01",
            "ItemSkin.SkinnableItem.AssaultRifleLowTier01",
            "ItemSkin.SkinnableItem.BattleRifleSemiAutoLight01",
            "ItemSkin.SkinnableItem.LMGMedium01",
            "ItemSkin.SkinnableItem.Pistol01",
            "ItemSkin.SkinnableItem.ShotgunPumpAction01",
        ],
        VisualAssetPackages:
        [
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Skins/OrganicIsland/DA_WeaponVisuals_AssaultRifle_Bullpup_01_OrganicIsland",
            "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Skins/OrganicIsland/DA_WeaponVisuals_AssaultRifle_LowTier_01_OrganicIsland",
            "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Skins/OrganicIsland/DA_WeaponVisuals_BattleRifle_SemiAuto_Light_01_OrganicIsland",
            "/Game/Pioneer/Items/Firearms/LMG_Medium_01/Skins/OrganicIsland/DA_WeaponVisuals_LMG_Medium_01_OrganicIsland",
            "/Game/Pioneer/Items/Firearms/Pistol_01/Skins/OrganicIsland/DA_WeaponVisuals_Pistol_01_OrganicIsland",
            "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Skins/OrganicIsland/DA_WeaponVisuals_Shotgun_PumpAction_01_OrganicIsland",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_ItemSkin_Outlander</c>.</summary>
    public static ItemSkinBatchThreeDefinition SkinOutlander { get; } = new(
        Name: "DA_ItemSkin_Outlander",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/Outlander/DA_ItemSkin_Outlander",
        DevelopmentAvailability: 2,
        Tags:
        [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.Outlander",
            "Online.Release.2.0",
            "ItemSkin.SkinnableItem.LauncherAntiArcMedium01",
        ],
        VisualAssetPackages:
        [
            "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/Outlander/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_A_Outlander",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_UIMetaData_ItemSkin_Fulgurite</c> (no <c>DA_ItemSkin_*</c> in batch 3).</summary>
    public static ItemSkinBatchThreeMetaDataDefinition UiFulgurite { get; } = new(
        Name: "DA_UIMetaData_ItemSkin_Fulgurite",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/Fulgurite/DA_UIMetaData_ItemSkin_Fulgurite",
        DisplayNameNamespace: SharedDisplayNameNamespace,
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_FULGURITE",
        DisplayNameSource: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/Fulgurite/MI_Fulgurite_Icon.MI_Fulgurite_Icon",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_ItemSkin_GreasedIndex</c> (verbatim key <c>ID_CUSTOMIZATION_STENCIL_TAURUS</c>).</summary>
    public static ItemSkinBatchThreeMetaDataDefinition UiGreasedIndex { get; } = new(
        Name: "DA_UIMetaData_ItemSkin_GreasedIndex",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/GreasedIndex/DA_UIMetaData_ItemSkin_GreasedIndex",
        DisplayNameNamespace: SharedDisplayNameNamespace,
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_TAURUS",
        DisplayNameSource: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/GreasedIndex/MI_GreasedIndex_Icon.MI_GreasedIndex_Icon",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_ItemSkin_MuralTree</c>.</summary>
    public static ItemSkinBatchThreeMetaDataDefinition UiMuralTree { get; } = new(
        Name: "DA_UIMetaData_ItemSkin_MuralTree",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/MuralTree/DA_UIMetaData_ItemSkin_MuralTree",
        DisplayNameNamespace: SharedDisplayNameNamespace,
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_MURAL_TREE",
        DisplayNameSource: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/MuralTree/MI_MuralTree_Icon.MI_MuralTree_Icon",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_ItemSkin_OrganicIsland</c> (verbatim plural key <c>ID_CUSTOMIZATION_STENCIL_ORGANIC_ISLANDS</c>).</summary>
    public static ItemSkinBatchThreeMetaDataDefinition UiOrganicIsland { get; } = new(
        Name: "DA_UIMetaData_ItemSkin_OrganicIsland",
        DataAssetPackage: "/Game/Pioneer/Items/ItemSkins/OrganicIsland/DA_UIMetaData_ItemSkin_OrganicIsland",
        DisplayNameNamespace: SharedDisplayNameNamespace,
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_ORGANIC_ISLANDS",
        DisplayNameSource: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/OrganicIsland/MI_OrganicIsland_Icon.MI_OrganicIsland_Icon",
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 5 extracted <c>DA_Persistence_ItemSkin_*</c> definitions in final batch 3.</summary>
    public static ImmutableArray<ItemSkinBatchThreePersistenceDefinition> PersistenceEntries { get; } =
    [
        PersistenceFulgurite,
        PersistenceGreasedIndex,
        PersistenceMuralTree,
        PersistenceOrganicIsland,
        PersistenceOutlander,
    ];

    /// <summary>All 4 extracted <c>DA_ItemSkin_*</c> definitions in final batch 3.</summary>
    public static ImmutableArray<ItemSkinBatchThreeDefinition> SkinEntries { get; } =
    [
        SkinGreasedIndex,
        SkinMuralTree,
        SkinOrganicIsland,
        SkinOutlander,
    ];

    /// <summary>All 4 extracted <c>DA_UIMetaData_ItemSkin_*</c> definitions in final batch 3.</summary>
    public static ImmutableArray<ItemSkinBatchThreeMetaDataDefinition> MetaDataEntries { get; } =
    [
        UiFulgurite,
        UiGreasedIndex,
        UiMuralTree,
        UiOrganicIsland,
    ];
}
