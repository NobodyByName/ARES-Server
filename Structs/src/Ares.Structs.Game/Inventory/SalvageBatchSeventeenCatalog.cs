namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a salvage item (<c>DA_Item_Salvage_*</c>).
/// Absent or undecoded properties remain <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchSeventeenItemDefinition(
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
    IReadOnlyList<string> DropTags,
    int DevelopmentAvailability);

/// <summary>
/// Catalog of the 10 extracted salvage item definitions sourced from
/// <c>next-batch-salvage-17.json</c>.
/// </summary>
public static class SalvageBatchSeventeenCatalog
{
    public static IReadOnlyList<SalvageBatchSeventeenItemDefinition> Items { get; } =
    [
        new(
            TechnicalName: "ModComponents",
            ItemClass: "/Game/Pioneer/Items/Salvage/ModComponents/BP_Item_Salvage_ModComponents.BP_Item_Salvage_ModComponents_C",
            Weight: 1,
            MaxStackCount: 5,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.ModComponents",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.Security",
                "Item.Drop.Type.Salvage.Material.Rare",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "MonkPart",
            ItemClass: "/Game/Pioneer/Items/Salvage/MonkPart/BP_Item_Salvage_MonkPart.BP_Item_Salvage_MonkPart_C",
            Weight: 1,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.BombardierCell",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Category.Area.ARC",
                "Item.Drop.Tier.High",
                "Item.Drop.Enemy.Monk",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Monolith_Part",
            ItemClass: "/Game/Pioneer/Items/Salvage/Monolith_Part/BP_Item_Salvage_Monolith_Part.BP_Item_Salvage_Monolith_Part_C",
            Weight: 0.5,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.TurbineCompressor",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.1.26"],
            DropTags:
            [
                "Item.Drop.Category.Area.ARC",
                "Item.Drop.Tier.High",
                "Item.Drop.Enemy.Monolith",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "Motor",
            ItemClass: "/Game/Pioneer/Items/Salvage/Motor/BP_Item_Salvage_Motor.BP_Item_Salvage_Motor_C",
            Weight: 3,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Motor",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.Base"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Recyclables",
                "Item.Drop.Category.Area.Mechanical",
                "Item.Drop.Tier.High",
                "Item.Drop.Type.Salvage.UpgradeItems",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "MountainCompound_UtilityKey1",
            ItemClass: "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey1/BP_Item_Salvage_MountainCompound_UtilityKey1.BP_Item_Salvage_MountainCompound_UtilityKey1_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.StellaMontisSecurityTowerKey",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.1.1"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Type.Salvage.Key.MountainCompound",
                "Item.Drop.Rarity.03Rare",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "MountainCompound_UtilityKey3",
            ItemClass: "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey3/BP_Item_Salvage_MountainCompound_UtilityKey3.BP_Item_Salvage_MountainCompound_UtilityKey3_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.StellaMontisArchivesKey",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.1.1"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Key.MountainCompound",
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Rarity.04Epic",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "MountainCompound_UtilityKey4",
            ItemClass: "/Game/Pioneer/Items/Salvage/MountainCompound_UtilityKey4/BP_Item_Salvage_MountainCompound_UtilityKey4.BP_Item_Salvage_MountainCompound_UtilityKey4_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.StellaMontisAssemblyAdminKey",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.1.1"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Key.MountainCompound",
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Rarity.02Uncommon",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "MountainCompound_Utilitykey2",
            ItemClass: "/Game/Pioneer/Items/Salvage/MountainCompound_Utilitykey2/BP_Item_Salvage_MountainCompound_Utilitykey2.BP_Item_Salvage_MountainCompound_Utilitykey2_C",
            Weight: null,
            MaxStackCount: null,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.StellaMontisMedicalStorageKey",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
            Tags: ["Online.Release.1.1"],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Material.UtilityKey",
                "Item.Drop.Type.Salvage.Key.MountainCompound",
                "Item.Drop.Rarity.02Uncommon",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "MusicAlbum_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/MusicAlbum_01/BP_Item_Salvage_MusicAlbum_01.BP_Item_Salvage_MusicAlbum_01_C",
            Weight: 0.3,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.MusicAlbum",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "Online.Release.Base",
                "Online.Item.Salvage.MusicAlbum_01",
            ],
            DropTags:
            [
                "Item.Drop.Type.Salvage.Trinket",
                "Item.Drop.Tier.High",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Category.Area.Commercial",
            ],
            DevelopmentAvailability: 2),
        new(
            TechnicalName: "MusicBox_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/MusicBox_01/BP_Item_Salvage_MusicBox_01.BP_Item_Salvage_MusicBox_01_C",
            Weight: 0.4,
            MaxStackCount: 3,
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.MusicBox",
            InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
            Tags:
            [
                "FE.Actors.RaiderDen.Item.Shelf",
                "Online.Release.Base",
            ],
            DropTags:
            [
                "Item.Drop.Type.QuestItem",
                "Item.Drop.Category.Area.OldWorld",
                "Item.Drop.Category.Area.Residential",
                "Item.Drop.Tier.High",
                "Item.Drop.Type.Salvage.Trinket.Birdnest",
            ],
            DevelopmentAvailability: 2),
    ];

    public static IReadOnlyDictionary<string, SalvageBatchSeventeenItemDefinition> ByTechnicalName { get; } =
        Items.ToDictionary(item => item.TechnicalName, StringComparer.Ordinal);
}
