namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted salvage item definition from <c>DA_Item_Salvage_*</c> in <c>next-batch-salvage-4.json</c>.
/// Any property absent from the extracted data asset remains explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Folder/item identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of the item blueprint.</param>
/// <param name="ItemActorClass">Full class path of the item actor blueprint, or <see langword="null"/> when absent.</param>
/// <param name="DefaultPickupMesh">Object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag from <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count (<c>MaxStackCount</c>), or <see langword="null"/> when omitted.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="ItemCategory">Raw <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Raw <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Raw <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="DropTags">Drop tags from <c>DropTags</c>.</param>
/// <param name="Tags">Asset tags from <c>Tags</c>.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags.</param>
/// <param name="StaticLootAvoidGroups">Static loot avoid group tags, or <see langword="null"/> when omitted.</param>
public sealed record SalvageBatchFourEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string? ItemActorClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    double? Weight,
    int? MaxStackCount,
    bool? CanDrop,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string>? StaticLootAvoidGroups);

/// <summary>
/// Catalog of 10 extracted <c>DA_Item_Salvage_*</c> definitions from <c>next-batch-salvage-4.json</c>.
/// </summary>
public static class SalvageBatchFourCatalog
{
    /// <summary>Buried City Hospital Key (<c>BuriedCityUtilityKey1</c>).</summary>
    public static SalvageBatchFourEntry BuriedCityUtilityKey1 { get; } = new SalvageBatchFourEntry(
        AssetKey: "BuriedCityUtilityKey1",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey1/DA_Item_Salvage_BuriedCityUtilityKey1",
        ItemClass: "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey1/BP_Item_Salvage_BuriedCityUtilityKey1.BP_Item_Salvage_BuriedCityUtilityKey1_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.BuriedCityHospitalKey",
        Weight: null,
        MaxStackCount: null,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Salvage.Material.UtilityKey", "Item.Drop.Type.Salvage.Key.BuriedCity", "Item.Drop.Rarity.03Rare"],
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Key", "Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"]);

    /// <summary>Buried City JKV Employee Access Card (<c>BuriedCityUtilityKey2</c>).</summary>
    public static SalvageBatchFourEntry BuriedCityUtilityKey2 { get; } = new SalvageBatchFourEntry(
        AssetKey: "BuriedCityUtilityKey2",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey2/DA_Item_Salvage_BuriedCityUtilityKey2",
        ItemClass: "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey2/BP_Item_Salvage_BuriedCityUtilityKey2.BP_Item_Salvage_BuriedCityUtilityKey2_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.BuriedCityJKVEmployeeAccessCard",
        Weight: null,
        MaxStackCount: null,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Salvage.Material.UtilityKey", "Item.Drop.Type.Salvage.Key.BuriedCity", "Item.Drop.Rarity.02Uncommon"],
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Key", "Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"]);

    /// <summary>Buried City Town Hall Key (<c>BuriedCityUtilityKey3</c>).</summary>
    public static SalvageBatchFourEntry BuriedCityUtilityKey3 { get; } = new SalvageBatchFourEntry(
        AssetKey: "BuriedCityUtilityKey3",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey3/DA_Item_Salvage_BuriedCityUtilityKey3",
        ItemClass: "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey3/BP_Item_Salvage_BuriedCityUtilityKey3.BP_Item_Salvage_BuriedCityUtilityKey3_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.BuriedCityTownHallKey",
        Weight: null,
        MaxStackCount: null,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Salvage.Material.UtilityKey", "Item.Drop.Type.Salvage.Key.BuriedCity", "Item.Drop.Rarity.04Epic"],
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Key", "Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"]);

    /// <summary>Buried City Residential Master Key (<c>BuriedCityUtilityKey4</c>).</summary>
    public static SalvageBatchFourEntry BuriedCityUtilityKey4 { get; } = new SalvageBatchFourEntry(
        AssetKey: "BuriedCityUtilityKey4",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey4/DA_Item_Salvage_BuriedCityUtilityKey4",
        ItemClass: "/Game/Pioneer/Items/Salvage/BuriedCityUtilityKey4/BP_Item_Salvage_BuriedCityUtilityKey4.BP_Item_Salvage_BuriedCityUtilityKey4_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.BuriedCityResidentialMasterKey",
        Weight: null,
        MaxStackCount: null,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Salvage.Material.UtilityKey", "Item.Drop.Type.Salvage.Key.BuriedCity", "Item.Drop.Rarity.02Uncommon"],
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Key", "Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"]);

    /// <summary>Camera Lens (<c>CameraLens_01</c>).</summary>
    public static SalvageBatchFourEntry CameraLens01 { get; } = new SalvageBatchFourEntry(
        AssetKey: "CameraLens_01",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/CameraLens_01/DA_Item_Salvage_CameraLens_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/CameraLens_01/BP_Item_Salvage_CameraLens_01.BP_Item_Salvage_CameraLens_01_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/CameraLens_01/SM_CameraLens_01_A.SM_CameraLens_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.CameraLens",
        Weight: 0.8,
        MaxStackCount: 5,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Security", "Item.Drop.Type.QuestItem", "Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Low"],
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"]);

    /// <summary>Candle Holder (<c>CandleHolder</c>).</summary>
    public static SalvageBatchFourEntry CandleHolder { get; } = new SalvageBatchFourEntry(
        AssetKey: "CandleHolder",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/CandleHolder_01/DA_Item_Salvage_CandleHolder",
        ItemClass: "/Game/Pioneer/Items/Salvage/CandleHolder_01/BP_Item_Salvage_CandleHolder.BP_Item_Salvage_CandleHolder_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/CandleHolder_01/SM_CandleHolder_01_A.SM_CandleHolder_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.CandleHolder",
        Weight: 2.0,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Low"],
        Tags: ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"]);

    /// <summary>Canister (<c>Canister</c>).</summary>
    public static SalvageBatchFourEntry Canister { get; } = new SalvageBatchFourEntry(
        AssetKey: "Canister",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/Canister/DA_Item_Salvage_Canister",
        ItemClass: "/Game/Pioneer/Items/Salvage/Canister/BP_Item_Salvage_Canister.BP_Item_Salvage_Canister_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Canister/SM_Canister_01_A.SM_Canister_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Canister",
        Weight: 0.25,
        MaxStackCount: 15,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Category.Area.Commercial", "Item.Drop.Type.Salvage.Material.Uncommon"],
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        StaticLootAvoidGroups: null);

    /// <summary>Cat Bed (<c>CatBed_01</c>).</summary>
    public static SalvageBatchFourEntry CatBed01 { get; } = new SalvageBatchFourEntry(
        AssetKey: "CatBed_01",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/CatBed_01/DA_Item_Salvage_CatBed_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/CatBed_01/BP_Item_Salvage_CatBed_01.BP_Item_Salvage_CatBed_01_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/CatBed_01/SM_CatBed_01_A.SM_CatBed_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.CatBed",
        Weight: 0.5,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Type.Salvage.Trinket", "Item.Drop.Tier.High", "Item.Drop.Category.Area.Residential", "Item.Drop.Type.Salvage.UpgradeItems"],
        Tags: ["FE.Actors.RaiderDen.Item.Floor", "Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Trinket"]);

    /// <summary>Chemicals (<c>Chemicals</c>).</summary>
    public static SalvageBatchFourEntry Chemicals { get; } = new SalvageBatchFourEntry(
        AssetKey: "Chemicals",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/Chemicals/DA_Item_Salvage_Chemicals",
        ItemClass: "/Game/Pioneer/Items/Salvage/Chemicals/BP_Item_Salvage_Chemicals.BP_Item_Salvage_Chemicals_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Chemicals/SM_Chemical_01_A.SM_Chemical_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Chemicals",
        Weight: 0.1,
        MaxStackCount: 50,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Category.Area.Medical", "Item.Drop.Category.Area.Mechanical", "Item.Drop.Category.Area.Residential", "Item.Drop.Type.Salvage.Material.Common"],
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.BasicMaterial"]);

    /// <summary>Bastion Part (<c>Chonk_Part</c>).</summary>
    public static SalvageBatchFourEntry ChonkPart { get; } = new SalvageBatchFourEntry(
        AssetKey: "Chonk_Part",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/Chonk_Part/DA_Item_Salvage_Chonk_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Chonk_Part/BP_Item_Salvage_Chonk_Part.BP_Item_Salvage_Chonk_Part_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Chonk_Part/SM_ChonkBotPart_01_A.SM_ChonkBotPart_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.BastionPart",
        Weight: 1.0,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        DropTags: ["Item.Drop.Category.Area.ARC", "Item.Drop.Tier.High", "Item.Drop.Enemy.Chonk"],
        Tags: ["Online.Release.Base"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        StaticLootAvoidGroups: null);

    /// <summary>All 10 salvage items in this batch.</summary>
    public static IReadOnlyList<SalvageBatchFourEntry> All { get; } =
    [
        BuriedCityUtilityKey1,
        BuriedCityUtilityKey2,
        BuriedCityUtilityKey3,
        BuriedCityUtilityKey4,
        CameraLens01,
        CandleHolder,
        Canister,
        CatBed01,
        Chemicals,
        ChonkPart
    ];
}
