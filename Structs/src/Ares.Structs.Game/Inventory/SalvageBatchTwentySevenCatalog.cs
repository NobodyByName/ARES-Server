namespace Ares.Structs.Game.Inventory;

public sealed record SalvageBatchTwentySevenEntry(
    string PackageName,
    string AssetPath,
    int ItemCategory,
    int DevelopmentAvailability,
    int? Rarity,
    int? Purpose,
    bool? CanDrop,
    int? MaxStackCount,
    double? Weight,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string>? DropTags);

public static class SalvageBatchTwentySevenCatalog
{
    public static SalvageBatchTwentySevenEntry RustedTools { get; } = new(
        PackageName: "DA_Item_Salvage_RustedTools",
        AssetPath: "/Game/Pioneer/Items/Salvage/RustedTools_01/DA_Item_Salvage_RustedTools",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: null,
        MaxStackCount: 3,
        Weight: 2.0,
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.Salvage.UpgradeItems",
            "Item.Drop.Category.Area.Industrial",
        ]);

    public static SalvageBatchTwentySevenEntry RustedWeapon { get; } = new(
        PackageName: "DA_Item_Salvage_RustedWeapon",
        AssetPath: "/Game/Pioneer/Items/Salvage/RustedWeapon/DA_Item_Salvage_RustedWeapon",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: null,
        MaxStackCount: 3,
        Weight: 3.0,
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Tier.High",
        ]);

    public static SalvageBatchTwentySevenEntry SampleCleaner { get; } = new(
        PackageName: "DA_Item_Salvage_SampleCleaner",
        AssetPath: "/Game/Pioneer/Items/Salvage/SampleCleaner/DA_Item_Salvage_SampleCleaner",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: null,
        MaxStackCount: 3,
        Weight: 1.5,
        Tags: ["Online.Release.1.2"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Tier.High",
        ]);

    public static SalvageBatchTwentySevenEntry ScrapMetal { get; } = new(
        PackageName: "DA_Item_Salvage_ScrapMetal",
        AssetPath: "/Game/Pioneer/Items/Salvage/ScrapMetal/DA_Item_Salvage_ScrapMetal",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: null,
        MaxStackCount: 50,
        Weight: 0.1,
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        DropTags:
        [
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Type.Salvage.Material.Common",
        ]);

    public static SalvageBatchTwentySevenEntry SecurityCode { get; } = new(
        PackageName: "DA_Item_Salvage_SecurityCode",
        AssetPath: "/Game/Pioneer/Items/Salvage/SecurityCode/DA_Item_Salvage_SecurityCode",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: null,
        MaxStackCount: null,
        Weight: null,
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc.KeyCode"],
        DropTags: null);

    public static SalvageBatchTwentySevenEntry Seeds { get; } = new(
        PackageName: "DA_Item_Salvage_Seeds",
        AssetPath: "/Game/Pioneer/Items/Salvage/Seeds/DA_Item_Salvage_Seeds",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: null,
        MaxStackCount: 100,
        Weight: 0.05,
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        DropTags:
        [
            "Item.Drop.Category.Area.Nature",
            "Item.Drop.Type.Salvage.Material.Common",
        ]);

    public static SalvageBatchTwentySevenEntry Sensors { get; } = new(
        PackageName: "DA_Item_Salvage_Sensors",
        AssetPath: "/Game/Pioneer/Items/Salvage/Sensors/DA_Item_Salvage_Sensors",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: null,
        MaxStackCount: 5,
        Weight: 0.3,
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        DropTags:
        [
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Type.QuestItem",
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Type.Salvage.Material.Rare",
        ]);

    public static SalvageBatchTwentySevenEntry Sextant { get; } = new(
        PackageName: "DA_Item_Salvage_Sextant",
        AssetPath: "/Game/Pioneer/Items/Salvage/Sextant/DA_Item_Salvage_Sextant",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: null,
        MaxStackCount: 5,
        Weight: 0.5,
        Tags: ["Online.Release.1.33"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
        DropTags:
        [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Category.Area.OldWorld",
        ]);

    public static SalvageBatchTwentySevenEntry SheetMetal { get; } = new(
        PackageName: "DA_Item_Salvage_SheetMetal",
        AssetPath: "/Game/Pioneer/Items/Salvage/SheetMetal/DA_Item_Salvage_SheetMetal",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: null,
        MaxStackCount: 50,
        Weight: 0.1,
        Tags: ["Online.Release.2.0"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        DropTags:
        [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Type.Salvage.Material.OutpostMaterial",
        ]);

    public static SalvageBatchTwentySevenEntry ShotgunParts { get; } = new(
        PackageName: "DA_Item_Salvage_ShotgunParts",
        AssetPath: "/Game/Pioneer/Items/Salvage/ShotgunParts/DA_Item_Salvage_ShotgunParts",
        ItemCategory: 14,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 12,
        CanDrop: false,
        MaxStackCount: 5,
        Weight: 0.4,
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        DropTags: null);

    public static IReadOnlyList<SalvageBatchTwentySevenEntry> All { get; } =
    [
        RustedTools,
        RustedWeapon,
        SampleCleaner,
        ScrapMetal,
        SecurityCode,
        Seeds,
        Sensors,
        Sextant,
        SheetMetal,
        ShotgunParts,
    ];
}
