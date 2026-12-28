namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted data-asset properties for a salvage item (<c>DA_Item_Salvage_*</c>)
/// sourced from <c>next-batch-salvage-12.json</c>.
/// Absent or undecoded properties remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="TechnicalName">Folder/item identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset.</param>
/// <param name="ItemClass">Full class path of the item blueprint.</param>
/// <param name="DefaultPickupMesh">Object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag from <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count (<c>MaxStackCount</c>), or <see langword="null"/> when omitted.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>), or <see langword="null"/> when omitted.</param>
/// <param name="ItemCategory">Raw <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Raw <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Raw <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags.</param>
/// <param name="Tags">Asset tags from <c>Tags</c>.</param>
/// <param name="DropTags">Drop tags from <c>DropTags</c>.</param>
/// <param name="StaticLootAvoidGroups">Static loot avoid group tags, or <see langword="null"/> when omitted.</param>
/// <param name="QuestTags">Quest tags from <c>QuestTags</c>, or <see langword="null"/> when omitted.</param>
public sealed record SalvageBatchTwelveItemDefinition(
    string TechnicalName,
    string DataAssetPath,
    string ItemClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    double? Weight,
    int? MaxStackCount,
    bool? CanDrop,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string>? StaticLootAvoidGroups,
    IReadOnlyList<string>? QuestTags);

/// <summary>
/// Catalog of the 10 extracted <c>DA_Item_Salvage_*</c> definitions sourced from
/// <c>next-batch-salvage-12.json</c>.
/// </summary>
public static class SalvageBatchTwelveCatalog
{
    /// <summary><c>DA_Item_Salvage_Headphones</c>.</summary>
    public static SalvageBatchTwelveItemDefinition Headphones { get; } = new(
        TechnicalName: "Headphones",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/Headphones/DA_Item_Salvage_Headphones",
        ItemClass: "/Game/Pioneer/Items/Salvage/Headphones/BP_Item_Salvage_Headphones.BP_Item_Salvage_Headphones_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Headphones/SM_Headphones_01_A.SM_Headphones_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Headphones",
        Weight: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"],
        QuestTags: null);

    /// <summary><c>DA_Item_Salvage_HouseholdCleaner</c>.</summary>
    public static SalvageBatchTwelveItemDefinition HouseholdCleaner { get; } = new(
        TechnicalName: "HouseholdCleaner",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/HouseholdCleaner/DA_Item_Salvage_HouseholdCleaner",
        ItemClass: "/Game/Pioneer/Items/Salvage/HouseholdCleaner/BP_Item_Salvage_HouseholdCleaner.BP_Item_Salvage_HouseholdCleaner_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/HouseholdCleaner/SM_Chemical_04_A.SM_Chemical_04_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.HouseholdCleaner",
        Weight: 0.8,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"],
        QuestTags: null);

    /// <summary><c>DA_Item_Salvage_Humidifier_01</c>.</summary>
    public static SalvageBatchTwelveItemDefinition Humidifier01 { get; } = new(
        TechnicalName: "Humidifier_01",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/Humidifier_01/DA_Item_Salvage_Humidifier_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/Humidifier_01/BP_Item_Salvage_Humidifier_01.BP_Item_Salvage_Humidifier_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Humidifier_01/SM_Humidifier_01_A.SM_Humidifier_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Humidifier",
        Weight: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Type.QuestItem",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: null,
        QuestTags: null);

    /// <summary><c>DA_Item_Salvage_IndustrialBattery</c>.</summary>
    public static SalvageBatchTwelveItemDefinition IndustrialBattery { get; } = new(
        TechnicalName: "IndustrialBattery",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/IndustrialBattery/DA_Item_Salvage_IndustrialBattery",
        ItemClass: "/Game/Pioneer/Items/Salvage/IndustrialBattery/BP_Item_Salvage_IndustrialBattery.BP_Item_Salvage_IndustrialBattery_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_IndustrialBattery/SM_Battey_01_A.SM_Battey_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.IndustrialBattery",
        Weight: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"],
        QuestTags: null);

    /// <summary><c>DA_Item_Salvage_IndustrialCharger</c>.</summary>
    public static SalvageBatchTwelveItemDefinition IndustrialCharger { get; } = new(
        TechnicalName: "IndustrialCharger",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/IndustrialCharger/DA_Item_Salvage_IndustrialCharger",
        ItemClass: "/Game/Pioneer/Items/Salvage/IndustrialCharger/BP_Item_Salvage_IndustrialCharger.BP_Item_Salvage_IndustrialCharger_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/IndustrialCharger/SM_IndustrialCharger_01_A.SM_IndustrialCharger_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.IndustrialCharger",
        Weight: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Category.Area.Mechanical",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.Salvage.UpgradeItems",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"],
        QuestTags: null);

    /// <summary><c>DA_Item_Salvage_IndustrialMagnet</c>.</summary>
    public static SalvageBatchTwelveItemDefinition IndustrialMagnet { get; } = new(
        TechnicalName: "IndustrialMagnet",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/IndustrialMagnet/DA_Item_Salvage_IndustrialMagnet",
        ItemClass: "/Game/Pioneer/Items/Salvage/IndustrialMagnet/BP_Item_Salvage_IndustrialMagnet.BP_Item_Salvage_IndustrialMagnet_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Magnet_01/SM_Magnet_01_A.SM_Magnet_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.IndustrialMagnet",
        Weight: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"],
        QuestTags: null);

    /// <summary><c>DA_Item_Salvage_IonSputter</c>.</summary>
    public static SalvageBatchTwelveItemDefinition IonSputter { get; } = new(
        TechnicalName: "IonSputter",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/IonSputter/DA_Item_Salvage_IonSputter",
        ItemClass: "/Game/Pioneer/Items/Salvage/IonSputter/BP_Item_Salvage_IonSputter.BP_Item_Salvage_IonSputter_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/IonSputter/SM_IonSputter_01_A.SM_IonSputter_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.IonSputter",
        Weight: 1.5,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["Online.Release.1.2"],
        DropTags:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups:
        [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Exodus",
        ],
        QuestTags: null);

    /// <summary><c>DA_Item_Salvage_LaboratoryReagents</c>.</summary>
    public static SalvageBatchTwelveItemDefinition LaboratoryReagents { get; } = new(
        TechnicalName: "LaboratoryReagents",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/LaboratoryReagents/DA_Item_Salvage_LaboratoryReagents",
        ItemClass: "/Game/Pioneer/Items/Salvage/LaboratoryReagents/BP_Item_Salvage_LaboratoryReagents.BP_Item_Salvage_LaboratoryReagents_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/LaboratoryReagents/SM_Chemical_03_A.SM_Chemical_03_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.LaboratoryReagents",
        Weight: 3,
        MaxStackCount: 3,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Category.Area.Medical",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Tier.High",
            "Item.Drop.Type.Salvage.UpgradeItems",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables"],
        QuestTags: null);

    /// <summary><c>DA_Item_Salvage_LegendaryAscensionModule</c>.</summary>
    public static SalvageBatchTwelveItemDefinition LegendaryAscensionModule { get; } = new(
        TechnicalName: "LegendaryAscensionModule",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/LegendaryAscensionModule/DA_Item_Salvage_LegendaryAscensionModule",
        ItemClass: "/Game/Pioneer/Items/Salvage/LegendaryAscensionModule/BP_Item_Salvage_LegendaryAscensionModule.BP_Item_Salvage_LegendaryAscensionModule_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/AscensionModule_01/SM_AscensionModule_05.SM_AscensionModule_05",
        DialogueObjectTag: "DialogueBucketParameter.Item.AmplificationModuleMKV",
        Weight: 0.5,
        MaxStackCount: null,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["Online.Release.2.0"],
        DropTags:
        [
            "Item.Drop.Category.Area.Frigate",
            "Item.Drop.Category.Area.Collector",
            "Item.Drop.Type.Salvage.Ascension.Module",
            "Item.Drop.Rarity.05Legendary",
        ],
        StaticLootAvoidGroups: null,
        QuestTags: ["Quest.Groups.Items.AscensionModules"]);

    /// <summary><c>DA_Item_Salvage_LightGunParts</c>.</summary>
    public static SalvageBatchTwelveItemDefinition LightGunParts { get; } = new(
        TechnicalName: "LightGunParts",
        DataAssetPath: "/Game/Pioneer/Items/Salvage/LightGunParts/DA_Item_Salvage_LightGunParts",
        ItemClass: "/Game/Pioneer/Items/Salvage/LightGunParts/BP_Item_Salvage_LightGunParts.BP_Item_Salvage_LightGunParts_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/LightGunParts_01/SM_LightGunParts_01_A.SM_LightGunParts_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.LightGunParts",
        Weight: 0.3,
        MaxStackCount: 5,
        CanDrop: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc"],
        Tags: ["Online.Release.Base"],
        DropTags:
        [
            "Item.Drop.Category.Area.Security",
            "Item.Drop.Type.Salvage.GunParts",
            "Item.Drop.Type.Salvage.Material.Rare",
        ],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.GunParts"],
        QuestTags: null);

    /// <summary>All 10 extracted salvage item definitions in batch 12.</summary>
    public static IReadOnlyList<SalvageBatchTwelveItemDefinition> Items { get; } =
    [
        Headphones,
        HouseholdCleaner,
        Humidifier01,
        IndustrialBattery,
        IndustrialCharger,
        IndustrialMagnet,
        IonSputter,
        LaboratoryReagents,
        LegendaryAscensionModule,
        LightGunParts,
    ];
}
