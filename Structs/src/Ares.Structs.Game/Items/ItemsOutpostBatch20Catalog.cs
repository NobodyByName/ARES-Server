using System.Collections.Immutable;

namespace Ares.Structs.Game.Items;

/// <summary>
/// Decoded string table reference for outpost furniture recipe UI metadata.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsOutpostBatch20StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified persistence identifier entry extracted from <c>DA_Persistence_OutpostFurnitureRecipe_*</c> in batch 20.
/// </summary>
public sealed record ItemsOutpostBatch20PersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified gameplay item UI metadata export entry extracted from <c>DA_UIMetaData_OutpostFurnitureRecipe_*</c> in batch 20.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, empty <c>Source</c> strings, absent <c>TinyIcon</c>,
/// and unresolved <c>PersistenceDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsOutpostBatch20UiMetaDataEntry(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ExportName,
    int SerialSize,
    string? PersistenceDataAsset,
    ItemsOutpostBatch20StringRef ItemName,
    int QualityLevel,
    ImmutableArray<string> DisplayTags,
    string? TinyIconPath,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Extracted outpost furniture recipe definitions (batch 20: 25 packages / 37 exports from
/// <c>/Game/Pioneer/Items/Outpost/</c>; 80 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, absent fields, and unresolved import refs remain explicitly <c>null</c>.
/// </summary>
public static class ItemsOutpostBatch20Catalog
{
    private const string FurnitureRecipesNamespace = "/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes";
    private const string FurnitureRecipeTag = "UI.ItemClassification.Category.Recipe.OutpostFurniture";
    private const string SharedIconPath = "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01";

    /// <summary>All 13 decoded persistence entries in batch 20 (<c>WeaponDisplay_01_A</c> is persistence-only in this batch).</summary>
    public static ImmutableArray<ItemsOutpostBatch20PersistenceEntry> PersistenceEntries { get; } = ImmutableArray.Create<ItemsOutpostBatch20PersistenceEntry>(
        new("DA_Persistence_OutpostFurnitureRecipe_Shelves_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shelves_02_A/DA_Persistence_OutpostFurnitureRecipe_Shelves_02_A", 24, "Online.Item.Recipes.OutpostFurniture.Shelves_02_A", -1286522686),
        new("DA_Persistence_OutpostFurnitureRecipe_Shelves_02_B", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shelves_02_B/DA_Persistence_OutpostFurnitureRecipe_Shelves_02_B", 24, "Online.Item.Recipes.OutpostFurniture.Shelves_02_B", 1207683912),
        new("DA_Persistence_OutpostFurnitureRecipe_Sofa_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Sofa_01_A/DA_Persistence_OutpostFurnitureRecipe_Sofa_01_A", 24, "Online.Item.Recipes.OutpostFurniture.Sofa_01_A", -905418227),
        new("DA_Persistence_OutpostFurnitureRecipe_South_Forest_Bush_Holly_01_C", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/South_Forest_Bush_Holly_01_C/DA_Persistence_OutpostFurnitureRecipe_South_Forest_Bush_Holly_01_C", 24, "Online.Item.Recipes.OutpostFurniture.South_Forest_Bush_Holly_01_C", 732670678),
        new("DA_Persistence_OutpostFurnitureRecipe_Stash_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_A/DA_Persistence_OutpostFurnitureRecipe_Stash_01_A", 24, "Online.Item.Recipes.OutpostFurniture.Stash_01_A", -1332317712),
        new("DA_Persistence_OutpostFurnitureRecipe_Stash_01_B", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_B/DA_Persistence_OutpostFurnitureRecipe_Stash_01_B", 24, "Online.Item.Recipes.OutpostFurniture.Stash_01_B", -1704970052),
        new("DA_Persistence_OutpostFurnitureRecipe_Stash_01_C", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_C/DA_Persistence_OutpostFurnitureRecipe_Stash_01_C", 24, "Online.Item.Recipes.OutpostFurniture.Stash_01_C", 1681573463),
        new("DA_Persistence_OutpostFurnitureRecipe_Stash_01_D", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_D/DA_Persistence_OutpostFurnitureRecipe_Stash_01_D", 24, "Online.Item.Recipes.OutpostFurniture.Stash_01_D", -1051786623),
        new("DA_Persistence_OutpostFurnitureRecipe_VenetianDresser_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/VenetianDresser_01_A/DA_Persistence_OutpostFurnitureRecipe_VenetianDresser_01_A", 24, "Online.Item.Recipes.OutpostFurniture.VenetianDresser_01_A", 1126068155),
        new("DA_Persistence_OutpostFurnitureRecipe_Wardrobe_01_B", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wardrobe_01_B/DA_Persistence_OutpostFurnitureRecipe_Wardrobe_01_B", 24, "Online.Item.Recipes.OutpostFurniture.Wardrobe_01_B", -518918363),
        new("DA_Persistence_OutpostFurnitureRecipe_Wardrobe_01_C", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wardrobe_01_C/DA_Persistence_OutpostFurnitureRecipe_Wardrobe_01_C", 24, "Online.Item.Recipes.OutpostFurniture.Wardrobe_01_C", -1950087911),
        new("DA_Persistence_OutpostFurnitureRecipe_Wardrobe_01_D", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wardrobe_01_D/DA_Persistence_OutpostFurnitureRecipe_Wardrobe_01_D", 24, "Online.Item.Recipes.OutpostFurniture.Wardrobe_01_D", -1171747672),
        new("DA_Persistence_OutpostFurnitureRecipe_WeaponDisplay_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeaponDisplay_01_A/DA_Persistence_OutpostFurnitureRecipe_WeaponDisplay_01_A", 24, "Online.Item.Recipes.OutpostFurniture.WeaponDisplay_01_A", -1371890901)
    );

    /// <summary>All 12 decoded UI metadata item exports in batch 20.</summary>
    public static ImmutableArray<ItemsOutpostBatch20UiMetaDataEntry> UiMetaDataEntries { get; } = ImmutableArray.Create<ItemsOutpostBatch20UiMetaDataEntry>(
        new("DA_UIMetaData_OutpostFurnitureRecipe_Shelves_02_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shelves_02_A/DA_UIMetaData_OutpostFurnitureRecipe_Shelves_02_A", null, "UIGameplayItemMetaDataItem_0", 129, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_SHELVES_02_A", null), 2, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Shelves_02_B", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shelves_02_B/DA_UIMetaData_OutpostFurnitureRecipe_Shelves_02_B", null, "UIGameplayItemMetaDataItem_0", 129, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_SHELVES_02_B", null), 2, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Sofa_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Sofa_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Sofa_01_A", null, "UIGameplayItemMetaDataItem_0", 126, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_SOFA_01_A", null), 4, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_South_Forest_Bush_Holly_01_C", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/South_Forest_Bush_Holly_01_C/DA_UIMetaData_OutpostFurnitureRecipe_South_Forest_Bush_Holly_01_C", null, "UIGameplayItemMetaDataItem_0", 145, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_SOUTH_FOREST_BUSH_HOLLY_01_C", null), 4, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_A/DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_A", null, "UIGameplayItemMetaDataItem_0", 127, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_STASH_01_A", null), 1, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_B", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_B/DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_B", null, "UIGameplayItemMetaDataItem_0", 127, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_STASH_01_B", null), 2, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_C", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_C/DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_C", null, "UIGameplayItemMetaDataItem_0", 127, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_STASH_01_C", null), 3, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_D", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_D/DA_UIMetaData_OutpostFurnitureRecipe_Stash_01_D", null, "UIGameplayItemMetaDataItem_0", 127, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_STASH_01_D", null), 4, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_VenetianDresser_01_A", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/VenetianDresser_01_A/DA_UIMetaData_OutpostFurnitureRecipe_VenetianDresser_01_A", null, "UIGameplayItemMetaDataItem_0", 137, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_VENETIANDRESSER_01_A", null), 4, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Wardrobe_01_B", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wardrobe_01_B/DA_UIMetaData_OutpostFurnitureRecipe_Wardrobe_01_B", null, "UIGameplayItemMetaDataItem_0", 130, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_WARDROBE_01_B", null), 1, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Wardrobe_01_C", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wardrobe_01_C/DA_UIMetaData_OutpostFurnitureRecipe_Wardrobe_01_C", null, "UIGameplayItemMetaDataItem_0", 130, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_WARDROBE_01_C", null), 3, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath),
        new("DA_UIMetaData_OutpostFurnitureRecipe_Wardrobe_01_D", "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wardrobe_01_D/DA_UIMetaData_OutpostFurnitureRecipe_Wardrobe_01_D", null, "UIGameplayItemMetaDataItem_0", 130, null, new(FurnitureRecipesNamespace, "ID_OUTPOST_FURNITURE_RECIPE_WARDROBE_01_D", null), 4, ImmutableArray.Create(item: FurnitureRecipeTag), null, SharedIconPath, SharedIconPath)
    );
}
