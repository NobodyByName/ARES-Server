using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_Recipe_*</c> asset in items recipes batch 3.
/// </summary>
public sealed record ItemsRecipesBatch3PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_UIMetaData_Recipe_*</c> asset in items recipes batch 3.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports,
/// and absent description/source fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsRecipesBatch3UiMetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? OuterMetaData,
    string? PersistenceDataAssetPath,
    string ItemNameNamespace,
    string ItemNameKey,
    string? DescriptionNamespace,
    string? DescriptionKey,
    int? QualityLevel,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Items recipes definitions (batch 3, 25 packages / 37 exports: 25 <c>complete</c>, 12 undecoded
/// outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left <c>null</c>) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Recipes/</c>.
/// </summary>
public static class ItemsRecipesBatchThreeCatalog
{
    /// <summary>All 13 <c>DA_Persistence_Recipe_*</c> definitions in items recipes batch 3.</summary>
    public static ImmutableArray<ItemsRecipesBatch3PersistenceDefinition> PersistenceEntries { get; } =
    [
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_Corto01",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Corto01/DA_Persistence_Recipe_ItemSkin_Corto01",
            IdentifierTag: "Online.Item.Recipe.ItemSkin_Corto01",
            AssetId: -184462684),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_DustStrokeCamo",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_DustStrokeCamo/DA_Persistence_Recipe_ItemSkin_DustStrokeCamo",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.DustStrokeCamo",
            AssetId: 934978758),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_Fulgurite",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Fulgurite/DA_Persistence_Recipe_ItemSkin_Fulgurite",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.Fulgurite",
            AssetId: 413324784),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_GreasedIndex",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_GreasedIndex/DA_Persistence_Recipe_ItemSkin_GreasedIndex",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.GreasedIndex",
            AssetId: 1724651144),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_MuralTree",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_MuralTree/DA_Persistence_Recipe_ItemSkin_MuralTree",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.MuralTree",
            AssetId: -1402996741),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_OrganicIsland",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_OrganicIsland/DA_Persistence_Recipe_ItemSkin_OrganicIsland",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.OrganicIsland",
            AssetId: 1079420612),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_Outlander",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Outlander/DA_Persistence_Recipe_ItemSkin_Outlander",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.Outlander",
            AssetId: -500829351),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_RelicTerracotta",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_RelicTerracotta/DA_Persistence_Recipe_ItemSkin_RelicTerracotta",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.RelicTerracotta",
            AssetId: 813099665),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_Renzo",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Renzo/DA_Persistence_Recipe_ItemSkin_Renzo",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.Renzo",
            AssetId: 824459810),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_RustScrape",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_RustScrape/DA_Persistence_Recipe_ItemSkin_RustScrape",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.RustScrape",
            AssetId: 1464100535),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_ShrineViridian",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_ShrineViridian/DA_Persistence_Recipe_ItemSkin_ShrineViridian",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.ShrineViridian",
            AssetId: -492555625),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_StationMaster",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_StationMaster/DA_Persistence_Recipe_ItemSkin_StationMaster",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.StationMaster",
            AssetId: 638038388),
        new(
            Name: "DA_Persistence_Recipe_ItemSkin_Theraphosa",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Theraphosa/DA_Persistence_Recipe_ItemSkin_Theraphosa",
            IdentifierTag: "Online.Item.Recipe.ItemSkin.Theraphosa",
            AssetId: -720862347),
    ];

    /// <summary>All 12 <c>DA_UIMetaData_Recipe_*</c> definitions in items recipes batch 3.</summary>
    public static ImmutableArray<ItemsRecipesBatch3UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_Corto01",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Corto01/DA_UIMetaData_Recipe_ItemSkin_Corto01",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_CORTO",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_Corto01/T_UI_Icon_Recipe_ItemSkin_Corto01.T_UI_Icon_Recipe_ItemSkin_Corto01",
            BigIconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_Corto01/T_UI_Icon_Recipe_ItemSkin_Corto01.T_UI_Icon_Recipe_ItemSkin_Corto01"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_DustStrokeCamo",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_DustStrokeCamo/DA_UIMetaData_Recipe_ItemSkin_DustStrokeCamo",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_DUST_STROKE_CAMO",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_DustStrokeCamo/T_UI_Icon_Recipe_ItemSkin_DustStrokeCamo.T_UI_Icon_Recipe_ItemSkin_DustStrokeCamo",
            BigIconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_DustStrokeCamo/T_UI_Icon_Recipe_ItemSkin_DustStrokeCamo.T_UI_Icon_Recipe_ItemSkin_DustStrokeCamo"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_Fulgurite",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Fulgurite/DA_UIMetaData_Recipe_ItemSkin_Fulgurite",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_FULGURITE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_GreasedIndex",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_GreasedIndex/DA_UIMetaData_Recipe_ItemSkin_GreasedIndex",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
            ItemNameKey: "ID_ITEMSKINS_GREASEDINDEX",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_MuralTree",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_MuralTree/DA_UIMetaData_Recipe_ItemSkin_MuralTree",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_MURAL_TREE",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_MuralTree/T_UI_Icon_Recipe_ItemSkin_MuralTree.T_UI_Icon_Recipe_ItemSkin_MuralTree",
            BigIconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_MuralTree/T_UI_Icon_Recipe_ItemSkin_MuralTree.T_UI_Icon_Recipe_ItemSkin_MuralTree"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_OrganicIsland",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_OrganicIsland/DA_UIMetaData_Recipe_ItemSkin_OrganicIsland",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_ORGANIC_ISLANDS",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_OrganicIsland/T_UI_Icon_Recipe_ItemSkin_OrganicIsland.T_UI_Icon_Recipe_ItemSkin_OrganicIsland",
            BigIconPath: "/Game/Pioneer/Items/Recipes/ItemSkin_OrganicIsland/T_UI_Icon_Recipe_ItemSkin_OrganicIsland.T_UI_Icon_Recipe_ItemSkin_OrganicIsland"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_Outlander",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Outlander/DA_UIMetaData_Recipe_ItemSkin_Outlander",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_OUTLANDER",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 5,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_RelicTerracotta",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_RelicTerracotta/DA_UIMetaData_Recipe_ItemSkin_RelicTerracotta",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
            ItemNameKey: "ID_ITEMSKINS_RELICTERRACOTTA",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 5,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_Renzo",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_Renzo/DA_UIMetaData_Recipe_ItemSkin_Renzo",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_DRAGON",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 5,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_RustScrape",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_RustScrape/DA_UIMetaData_Recipe_ItemSkin_RustScrape",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_TIGERIRON",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_ShrineViridian",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_ShrineViridian/DA_UIMetaData_Recipe_ItemSkin_ShrineViridian",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
            ItemNameKey: "ID_ITEMSKINS_SHRINEVIRIDIAN",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
        new(
            Name: "DA_UIMetaData_Recipe_ItemSkin_StationMaster",
            DataAssetPackage: "/Game/Pioneer/Items/Recipes/ItemSkin_StationMaster/DA_UIMetaData_Recipe_ItemSkin_StationMaster",
            OuterMetaData: null,
            PersistenceDataAssetPath: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
            ItemNameKey: "ID_CUSTOMIZATION_STENCIL_FORTUNA",
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: 4,
            DisplayTags: ["UI.ItemClassification.Category.Recipe.ItemSkin"],
            IconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe",
            BigIconPath: "/Game/Pioneer/Items/Shared/T_UI_Icon_Recipe.T_UI_Icon_Recipe"),
    ];
}
