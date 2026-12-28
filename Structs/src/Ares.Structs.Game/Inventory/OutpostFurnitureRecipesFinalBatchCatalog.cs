namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a final-batch outpost furniture recipe item
/// (<c>DA_Item_OutpostFurnitureRecipe_*</c>). Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record OutpostFurnitureRecipeFinalBatchItemDefinition(
    string TechnicalName,
    string ItemClass,
    double? Weight,
    int? MaxStackCount,
    int ItemCategory,
    int Purpose,
    bool? CanDrop,
    string DialogueObjectTag,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string>? DropTags,
    int DevelopmentAvailability);

/// <summary>
/// Catalog of the final 13 extracted outpost furniture recipe item definitions sourced from
/// <c>next-batch-outpost-10.json</c>.
/// </summary>
public static class OutpostFurnitureRecipesFinalBatchCatalog
{
    public static IReadOnlyList<OutpostFurnitureRecipeFinalBatchItemDefinition> Items { get; } =
    [
        new(
            TechnicalName: "Stash_01_C",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_C/BP_Item_OutpostFurnitureRecipe_Stash_01_C.BP_Item_OutpostFurnitureRecipe_Stash_01_C_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PolishedStash",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Stash_01_D",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Stash_01_D/BP_Item_OutpostFurnitureRecipe_Stash_01_D.BP_Item_OutpostFurnitureRecipe_Stash_01_D_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.OrnateStash",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "VenetianDresser_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/VenetianDresser_01_A/BP_Item_OutpostFurnitureRecipe_VenetianDresser_01_A.BP_Item_OutpostFurnitureRecipe_VenetianDresser_01_A_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.VenetianDresser",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.FurnitureDesigns",
                "Item.Drop.Rarity.04Epic",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Wardrobe_01_B",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wardrobe_01_B/BP_Item_OutpostFurnitureRecipe_Wardrobe_01_B.BP_Item_OutpostFurnitureRecipe_Wardrobe_01_B_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyWardrobe",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.FurnitureDesigns",
                "Item.Drop.Rarity.01Common",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Wardrobe_01_C",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wardrobe_01_C/BP_Item_OutpostFurnitureRecipe_Wardrobe_01_C.BP_Item_OutpostFurnitureRecipe_Wardrobe_01_C_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PolishedWardrobe",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.FurnitureDesigns",
                "Item.Drop.Rarity.03Rare",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Wardrobe_01_D",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wardrobe_01_D/BP_Item_OutpostFurnitureRecipe_Wardrobe_01_D.BP_Item_OutpostFurnitureRecipe_Wardrobe_01_D_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.OrnateWardrobe",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.FurnitureDesigns",
                "Item.Drop.Rarity.04Epic",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "WeaponDisplay_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeaponDisplay_01_A/BP_Item_OutpostFurnitureRecipe_WeaponDisplay_01_A.BP_Item_OutpostFurnitureRecipe_WeaponDisplay_01_A_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.BatteredWeaponRack",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "WeaponDisplay_01_B",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeaponDisplay_01_B/BP_Item_OutpostFurnitureRecipe_WeaponDisplay_01_B.BP_Item_OutpostFurnitureRecipe_WeaponDisplay_01_B_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.SturdyWeaponRack",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "WeaponDisplay_01_C",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeaponDisplay_01_C/BP_Item_OutpostFurnitureRecipe_WeaponDisplay_01_C.BP_Item_OutpostFurnitureRecipe_WeaponDisplay_01_C_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.PolishedWeaponRack",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "WeatherMonitor_01_Chair",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeatherMonitor_01_Chair/BP_Item_OutpostFurnitureRecipe_WeatherMonitor_01_Chair.BP_Item_OutpostFurnitureRecipe_WeatherMonitor_01_Chair_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.WeatherStationChair",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.FurnitureDesigns",
                "Item.Drop.Rarity.01Common",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "WeatherMonitor_01_Table",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/WeatherMonitor_01_Table/BP_Item_OutpostFurnitureRecipe_WeatherMonitor_01_Table.BP_Item_OutpostFurnitureRecipe_WeatherMonitor_01_Table_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.WeatherStationTable",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.FurnitureDesigns",
                "Item.Drop.Rarity.02Uncommon",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Wrh_Chair_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wrh_Chair_01_A/BP_Item_OutpostFurnitureRecipe_Wrh_Chair_01_A.BP_Item_OutpostFurnitureRecipe_Wrh_Chair_01_A_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.WarehouseChair",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.FurnitureDesigns",
                "Item.Drop.Rarity.01Common",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Wrh_Drawers_01_A",
            ItemClass: "/Game/Pioneer/Items/Outpost/FurnitureRecipes/Wrh_Drawers_01_A/BP_Item_OutpostFurnitureRecipe_Wrh_Drawers_01_A.BP_Item_OutpostFurnitureRecipe_Wrh_Drawers_01_A_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 18,
            Purpose: 6,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Recipe.Furniture.WarehouseDresser",
            InventoryItemTypeTags: ["Inventory.ItemType.Recipe.OutpostFurniture"],
            Tags: ["Online.Release.2.0"],
            DropTags:
            [
                "Item.Drop.Type.FurnitureDesigns",
                "Item.Drop.Rarity.02Uncommon",
            ],
            DevelopmentAvailability: 2),
    ];

    public static IReadOnlyDictionary<string, OutpostFurnitureRecipeFinalBatchItemDefinition> ByTechnicalName { get; } =
        Items.ToDictionary(item => item.TechnicalName, StringComparer.Ordinal);
}
