using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> from
/// <c>next-batch-salvage-14.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical salvage item name (for example <c>Mat_Baron_Oil</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_Salvage_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="ItemActorClass">Soft class path of <c>ItemActorClass</c>, or <c>null</c> when absent.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="UniformPickupMeshScale">Uniform <c>PickupMeshScale</c> component when present, or <c>null</c> when absent.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="ConsumedOnUse">Serialized <c>bConsumedOnUse</c>, or <c>null</c> when absent.</param>
/// <param name="EquipTime">Serialized <c>EquipTime</c>, or <c>null</c> when absent.</param>
/// <param name="UnequipTime">Serialized <c>UnequipTime</c>, or <c>null</c> when absent.</param>
/// <param name="UnequipTimeToItems">Serialized <c>UnequipTimeToItems</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="DisplayTags">Serialized <c>DisplayTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="QuestTags">Serialized <c>QuestTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="StaticLootPlacementSocketTag">First <c>StaticLootPlacement.SocketTag.TagName</c>, or <c>null</c> when absent.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>.</param>
/// <param name="ItemAnimationContainerImport">Raw import index of <c>ItemAnimationContainer</c>, or <c>null</c> when absent.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record SalvageBatchFourteenDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string? ItemActorClass,
    string DefaultPickupMesh,
    double? UniformPickupMeshScale,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int MaxStackCount,
    bool? CanDrop,
    bool? ConsumedOnUse,
    double? EquipTime,
    double? UnequipTime,
    double? UnequipTimeToItems,
    string DialogueObjectTag,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string>? DisplayTags,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? QuestTags,
    string? StaticLootPlacementSocketTag,
    ImmutableArray<string> Tags,
    int PersistenceDataAssetImport,
    int PickupEffectsImport,
    int DropEffectsImport,
    int? ItemAnimationContainerImport,
    string? PersistenceDataAssetPath,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Batch 14 extracted salvage item definitions from cooked <c>next-batch-salvage-14.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchFourteenCatalog
{
    private const string ArcAreaTag = "Item.Drop.Category.Area.ARC";
    private const string HuskActivityTag = "Item.Drop.Category.Activity.Husk";
    private const string LowTierTag = "Item.Drop.Tier.Low";
    private const string ParasiticLidSocketTag = "Socket.LootContainer.ARC.Parasitic.Lid";

    private static readonly ImmutableArray<string> s_miscItemTypeTags = ["Inventory.ItemType.Misc"];
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_dronePartQuestTags = ["Quest.Groups.Items.DronePart"];
    private static readonly ImmutableArray<string> s_huskLowArcDropTags = [HuskActivityTag, LowTierTag, ArcAreaTag];
    private static readonly ImmutableArray<string> s_arcLowDropTags = [ArcAreaTag, LowTierTag];

    /// <summary>Mat_Baron_Oil — <c>DriedOutARCResin</c>.</summary>
    public static SalvageBatchFourteenDefinition Mat_Baron_Oil { get; } = new(
        Name: "Mat_Baron_Oil",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Baron_Oil/DA_Item_Salvage_Mat_Baron_Oil",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Baron_Oil/BP_Item_Salvage_Mat_Baron_Oil.BP_Item_Salvage_Mat_Baron_Oil_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Baron_Oil/SM_ArcResinDamaged_01.SM_ArcResinDamaged_01",
        UniformPickupMeshScale: null,
        Weight: 1.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ConsumedOnUse: null,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.DriedOutARCResin",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DisplayTags: null,
        DropTags: s_huskLowArcDropTags,
        QuestTags: null,
        StaticLootPlacementSocketTag: ParasiticLidSocketTag,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Mat_Baron_Rubber — <c>DegradedARCRubber</c>.</summary>
    public static SalvageBatchFourteenDefinition Mat_Baron_Rubber { get; } = new(
        Name: "Mat_Baron_Rubber",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Baron_Rubber/DA_Item_Salvage_Mat_Baron_Rubber",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Baron_Rubber/BP_Item_Salvage_Mat_Baron_Rubber.BP_Item_Salvage_Mat_Baron_Rubber_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Baron_Rubber/SM_ArcFlexRubberDamaged_01.SM_ArcFlexRubberDamaged_01",
        UniformPickupMeshScale: null,
        Weight: 1.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ConsumedOnUse: null,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.DegradedARCRubber",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DisplayTags: null,
        DropTags: s_huskLowArcDropTags,
        QuestTags: null,
        StaticLootPlacementSocketTag: ParasiticLidSocketTag,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Mat_Bison_Part — <c>BisonDriver</c> (<c>ItemCategory = 6</c>, throwable).</summary>
    public static SalvageBatchFourteenDefinition Mat_Bison_Part { get; } = new(
        Name: "Mat_Bison_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/DA_Item_Salvage_Mat_Bison_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/BP_Item_Salvage_Mat_Bison_Part.BP_Item_Salvage_Mat_Bison_Part_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/BP_ItemActor_Salvage_Mat_Bison_Part.BP_ItemActor_Salvage_Mat_Bison_Part_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/SM_EnemySalvagePart_05_A.SM_EnemySalvagePart_05_A",
        UniformPickupMeshScale: null,
        Weight: 1.0,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ConsumedOnUse: true,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        DialogueObjectTag: "DialogueBucketParameter.Item.BisonDriver",
        InventoryItemTypeTags: ["Inventory.ItemType.Throwable", "Inventory.ItemType.Improvised"],
        DisplayTags: ["UI.HUD.Throwable"],
        DropTags: null,
        QuestTags: s_dronePartQuestTags,
        StaticLootPlacementSocketTag: null,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -20,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Mat_Burned_ARC_CircuitBoard — <c>BurnedARCCircuitry</c>.</summary>
    public static SalvageBatchFourteenDefinition Mat_Burned_ARC_CircuitBoard { get; } = new(
        Name: "Mat_Burned_ARC_CircuitBoard",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Burned_ARC_CircuitBoard/DA_Item_Salvage_Mat_Burned_ARC_CircuitBoard",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Burned_ARC_CircuitBoard/BP_Item_Salvage_Mat_Burned_ARC_CircuitBoard.BP_Item_Salvage_Mat_Burned_ARC_CircuitBoard_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Burned_ARC_CircuitBoard/SM_ArcCircuitryBroken_01_A.SM_ArcCircuitryBroken_01_A",
        UniformPickupMeshScale: null,
        Weight: 1.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ConsumedOnUse: null,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.BurnedARCCircuitry",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DisplayTags: null,
        DropTags: s_arcLowDropTags,
        QuestTags: null,
        StaticLootPlacementSocketTag: ParasiticLidSocketTag,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Mat_Damage_Rocketeer_Part — <c>DamagedRocketeerPart</c>.</summary>
    public static SalvageBatchFourteenDefinition Mat_Damage_Rocketeer_Part { get; } = new(
        Name: "Mat_Damage_Rocketeer_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Damage_Rocketeer_Part/DA_Item_Salvage_Mat_Damage_Rocketeer_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Damage_Rocketeer_Part/BP_Item_Salvage_Mat_Damage_Rocketeer_Part.BP_Item_Salvage_Mat_Damage_Rocketeer_Part_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Damage_Rocketeer_Part/SM_RocketeerPartDamaged_01_A.SM_RocketeerPartDamaged_01_A",
        UniformPickupMeshScale: null,
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ConsumedOnUse: null,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.DamagedRocketeerPart",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DisplayTags: null,
        DropTags: null,
        QuestTags: s_dronePartQuestTags,
        StaticLootPlacementSocketTag: null,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Mat_Damaged_ARC_Core — <c>DamagedARCPowercell</c> (<c>Weight = null</c>, uniform scale <c>1.5</c>).</summary>
    public static SalvageBatchFourteenDefinition Mat_Damaged_ARC_Core { get; } = new(
        Name: "Mat_Damaged_ARC_Core",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Damaged_ARC_Core/DA_Item_Salvage_Mat_Damaged_ARC_Core",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Damaged_ARC_Core/BP_Item_Salvage_Mat_Damaged_ARC_Core.BP_Item_Salvage_Mat_Damaged_ARC_Core_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Damaged_ARC_Core/SM_PowerCell_Broken_01_A.SM_PowerCell_Broken_01_A",
        UniformPickupMeshScale: 1.5,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        CanDrop: null,
        ConsumedOnUse: null,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.DamagedARCPowercell",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DisplayTags: null,
        DropTags: s_arcLowDropTags,
        QuestTags: null,
        StaticLootPlacementSocketTag: ParasiticLidSocketTag,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Mat_Damaged_Bison_Part — <c>DamagedBisonDriver</c>.</summary>
    public static SalvageBatchFourteenDefinition Mat_Damaged_Bison_Part { get; } = new(
        Name: "Mat_Damaged_Bison_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Bison_Part/DA_Item_Salvage_Mat_Damaged_Bison_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Bison_Part/BP_Item_Salvage_Mat_Damaged_Bison_Part.BP_Item_Salvage_Mat_Damaged_Bison_Part_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Bison_Part/SM_BisonDriverDamaged_01_A.SM_BisonDriverDamaged_01_A",
        UniformPickupMeshScale: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ConsumedOnUse: null,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.DamagedBisonDriver",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DisplayTags: null,
        DropTags: null,
        QuestTags: s_dronePartQuestTags,
        StaticLootPlacementSocketTag: null,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Mat_Damaged_Hornet_Part — <c>DamagedHornetDriver</c>.</summary>
    public static SalvageBatchFourteenDefinition Mat_Damaged_Hornet_Part { get; } = new(
        Name: "Mat_Damaged_Hornet_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Hornet_Part/DA_Item_Salvage_Mat_Damaged_Hornet_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Hornet_Part/BP_Item_Salvage_Mat_Damaged_Hornet_Part.BP_Item_Salvage_Mat_Damaged_Hornet_Part_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Hornet_Part/SM_Mat_Damaged_Hornet_Part_01.SM_Mat_Damaged_Hornet_Part_01",
        UniformPickupMeshScale: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ConsumedOnUse: null,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.DamagedHornetDriver",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DisplayTags: null,
        DropTags: [ArcAreaTag, LowTierTag, "Item.Drop.Enemy.Hornet"],
        QuestTags: s_dronePartQuestTags,
        StaticLootPlacementSocketTag: null,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Mat_Damaged_Snitch_Scanner — <c>DamagedSnitchScanner</c>.</summary>
    public static SalvageBatchFourteenDefinition Mat_Damaged_Snitch_Scanner { get; } = new(
        Name: "Mat_Damaged_Snitch_Scanner",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Snitch_Scanner/DA_Item_Salvage_Mat_Damaged_Snitch_Scanner",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Snitch_Scanner/BP_Item_Salvage_Mat_Damaged_Snitch_Scanner.BP_Item_Salvage_Mat_Damaged_Snitch_Scanner_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Snitch_Scanner/SM_SnitchPartDamaged_03.SM_SnitchPartDamaged_03",
        UniformPickupMeshScale: null,
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ConsumedOnUse: null,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.DamagedSnitchScanner",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DisplayTags: null,
        DropTags: null,
        QuestTags: s_dronePartQuestTags,
        StaticLootPlacementSocketTag: null,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Mat_Damaged_Wasp_Part — <c>DamagedWaspDriver</c>.</summary>
    public static SalvageBatchFourteenDefinition Mat_Damaged_Wasp_Part { get; } = new(
        Name: "Mat_Damaged_Wasp_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Wasp_Part/DA_Item_Salvage_Mat_Damaged_Wasp_Part",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Wasp_Part/BP_Item_Salvage_Mat_Damaged_Wasp_Part.BP_Item_Salvage_Mat_Damaged_Wasp_Part_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Damaged_Wasp_Part/SM_WaspDriverDamaged_01_A.SM_WaspDriverDamaged_01_A",
        UniformPickupMeshScale: null,
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        ConsumedOnUse: null,
        EquipTime: null,
        UnequipTime: null,
        UnequipTimeToItems: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.DamagedWaspDriver",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DisplayTags: null,
        DropTags: [ArcAreaTag, LowTierTag, "Item.Drop.Enemy.Wasp"],
        QuestTags: s_dronePartQuestTags,
        StaticLootPlacementSocketTag: null,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted salvage item definitions in batch 14.</summary>
    public static ImmutableArray<SalvageBatchFourteenDefinition> All { get; } =
    [
        Mat_Baron_Oil,
        Mat_Baron_Rubber,
        Mat_Bison_Part,
        Mat_Burned_ARC_CircuitBoard,
        Mat_Damage_Rocketeer_Part,
        Mat_Damaged_ARC_Core,
        Mat_Damaged_Bison_Part,
        Mat_Damaged_Hornet_Part,
        Mat_Damaged_Snitch_Scanner,
        Mat_Damaged_Wasp_Part,
    ];
}
