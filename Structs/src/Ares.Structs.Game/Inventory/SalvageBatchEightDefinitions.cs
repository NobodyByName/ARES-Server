namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a salvage item (<c>DA_Item_Salvage_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchEightItemDefinition(
    string TechnicalName,
    string ItemClass,
    double? Weight,
    int? MaxStackCount,
    int ItemCategory,
    int? Purpose,
    bool? CanDrop,
    string DialogueObjectTag,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string>? DropTags,
    int DevelopmentAvailability);

/// <summary>
/// Catalog of the 10 extracted salvage item definitions sourced from
/// <c>next-batch-salvage-8.json</c>.
/// </summary>
public static class SalvageBatchEightDefinitions
{
    public static IReadOnlyList<SalvageBatchEightItemDefinition> Items { get; } =
    [
        new(
            TechnicalName: "ExodusBook",
            ItemClass: "/Game/Pioneer/Items/Salvage/ExodusBook/BP_Item_Salvage_ExodusBook.BP_Item_Salvage_ExodusBook_C",
            Weight: 0.5,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ExodusTechnicalHandbook",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags:
            [
                "Online.Release.2.0",
                "Research.ItemType.Study",
            ],
            DropTags:
            [
                "Item.Drop.Category.Area.Exodus",
                "Item.Drop.Type.Salvage.Material.Rare",
                "Item.Drop.Type.Salvage.ResearchItems",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "ExodusPrototype",
            ItemClass: "/Game/Pioneer/Items/Salvage/ExodusPrototype/BP_Item_Salvage_ExodusPrototype.BP_Item_Salvage_ExodusPrototype_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ExodusPrototype",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Exodus",
                "Item.Drop.Type.Salvage.Material.Epic",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "ExpiredSecurityCode",
            ItemClass: "/Game/Pioneer/Items/Salvage/ExpiredSecurityCode/BP_Item_Salvage_ExpiredSecurityCode.BP_Item_Salvage_ExpiredSecurityCode_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: false,
            DialogueObjectTag: "DialogueBucketParameter.Item.ExpiredSecurityCode",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.1.17"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "ExplosiveMixture",
            ItemClass: "/Game/Pioneer/Items/Salvage/ExplosiveMixture/BP_Item_Salvage_ExplosiveMixture.BP_Item_Salvage_ExplosiveMixture_C",
            Weight: 0.5,
            MaxStackCount: 10,
            ItemCategory: 6,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ExplosiveMixture",
            InventoryItemTypeTags:
            [
                "Inventory.ItemType.Throwable",
                "Inventory.ItemType.Improvised",
            ],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Industrial",
                "Item.Drop.Category.Area.Security",
                "Item.Drop.Type.QuestItem",
                "Item.Drop.Type.Salvage.Material.Uncommon",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Extractor_Part",
            ItemClass: "/Game/Pioneer/Items/Salvage/ExtractorPart_01/BP_Item_Salvage_Extractor_Part.BP_Item_Salvage_Extractor_Part_C",
            Weight: 0.5,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.AssessorMatrix",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.1.22"],
            DropTags: null,
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Fabric",
            ItemClass: "/Game/Pioneer/Items/Salvage/Fabric/BP_Item_Salvage_Fabric.BP_Item_Salvage_Fabric_C",
            Weight: 0.1,
            MaxStackCount: 50,
            ItemCategory: 2,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Fabric",
            InventoryItemTypeTags:
            [
                "Inventory.ItemType.Improvised",
                "Inventory.ItemType.Consumable",
            ],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Medical",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Category.Area.Commercial",
                "Item.Drop.Type.Salvage.Material.Common",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Fertilizer",
            ItemClass: "/Game/Pioneer/Items/Salvage/Fertilizer/BP_Item_Salvage_Fertilizer.BP_Item_Salvage_Fertilizer_C",
            Weight: 0.4,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Fertilizer",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Nature",
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.Mid",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FilmReel_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/FilmReel_01/BP_Item_Salvage_FilmReel_01.BP_Item_Salvage_FilmReel_01_C",
            Weight: 0.2,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.FilmReel",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "Online.Release.Base",
            ],
            DropTags:
            [
                "Item.Drop.Type.QuestItem",
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Category.Area.OldWorld",
                "Item.Drop.Tier.Mid",
                "Item.Drop.Category.Area.Residential",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FineWristwatch_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/FineWristwatch_01/BP_Item_Salvage_FineWristwatch_01.BP_Item_Salvage_FineWristwatch_01_C",
            Weight: 0.2,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.FineWristwatch",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "ItemSize.Small",
                "Online.Release.Base",
            ],
            DropTags:
            [
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Tier.High",
                "Item.Drop.Category.Area.Commercial",
                "Item.Drop.Type.Salvage.Trinket.Birdnest",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "FireballPart",
            ItemClass: "/Game/Pioneer/Items/Salvage/FireballPart_01/BP_Item_Salvage_FireballPart.BP_Item_Salvage_FireballPart_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 6,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.FireballBurner",
            InventoryItemTypeTags:
            [
                "Inventory.ItemType.Throwable",
                "Inventory.ItemType.Improvised",
            ],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.ARC",
                "Item.Drop.Enemy.Fireball",
                "Item.Drop.Tier.High",
            ],
            DevelopmentAvailability: 2),
    ];

    public static IReadOnlyDictionary<string, SalvageBatchEightItemDefinition> ByTechnicalName { get; } =
        Items.ToDictionary(item => item.TechnicalName, StringComparer.Ordinal);
}
