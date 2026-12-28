using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Static loot socket placement entry extracted from a salvage item's <c>StaticLootPlacement</c> array.</summary>
/// <param name="SocketTag">Primary socket tag (<c>SocketTag.TagName</c>).</param>
/// <param name="ExcludeTags">Excluded socket tags (<c>ExcludeTags</c>).</param>
public sealed record SalvageBatchThirteenLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>Context action entry extracted from <c>ContextActions</c> (e.g., <c>Mat_ARC_Core</c>).</summary>
/// <param name="ActionName">Action identifier (<c>ActionName</c>).</param>
/// <param name="Modifier">Numeric modifier (<c>Modifier</c>).</param>
/// <param name="ActionStringTableNamespace">String table namespace from <c>ActionLiteral.Namespace</c>.</param>
/// <param name="ActionStringTableKey">String table key from <c>ActionLiteral.Key</c>.</param>
/// <param name="Toggleable">Value of <c>bToggleable</c>.</param>
/// <param name="EnhancedInputActionPath">Resolved asset path of <c>EnhancedInputAction</c>, or <see langword="null"/> when null/unresolved.</param>
public sealed record SalvageBatchThirteenContextAction(
    string ActionName,
    int Modifier,
    string ActionStringTableNamespace,
    string ActionStringTableKey,
    bool Toggleable,
    string? EnhancedInputActionPath);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_Salvage_*</c> item data asset in batch 13.
/// Absent fields and unresolved import asset paths remain explicitly <see langword="null"/>.
/// </summary>
public sealed record SalvageBatchThirteenEntry(
    string AssetName,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int MaxStackCount,
    int SerialSize,
    ImmutableArray<string> DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchThirteenLootPlacement>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    int PickupEffectsImportIndex,
    int DropEffectsImportIndex,
    int PersistenceDataAssetImportIndex,
    int? ItemAnimationContainerImportIndex,
    string? ItemActorClass,
    int? InputReleasedEndUseReason,
    double? PickupMeshUniformScale,
    bool? ConsumedOnUse,
    bool? ConsumedOnUseSecondary,
    ImmutableArray<SalvageBatchThirteenContextAction>? ContextActions,
    string? OnUseEffectAsset,
    string? OnUseSecondaryEffectAsset,
    bool? CanDrop,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? ItemAnimationContainerPath);

/// <summary>
/// Verified batch 13 catalog of 10 extracted <c>DA_Item_Salvage_*</c> assets from
/// <c>next-batch-salvage-13.json</c> (Arc Raiders 2.3.0, UE 5.7.4, CL1438640).
/// </summary>
public static class SalvageBatchThirteenCatalog
{
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_miscTypeTags = ["Inventory.ItemType.Misc"];
    private static readonly ImmutableArray<string> s_arcLidPlacementExclude = [];
    private static readonly ImmutableArray<SalvageBatchThirteenLootPlacement> s_arcParasiticLidPlacement =
    [
        new("Socket.LootContainer.ARC.Parasitic.Lid", s_arcLidPlacementExclude),
    ];

    private static readonly ImmutableArray<SalvageBatchThirteenLootPlacement> s_exodusMagnetPlacement =
    [
        new("Socket.LootContainer.Industrial", ["Socket.LootContainer.Industrial.RsrMachineM01.Door"]),
        new("Socket.Loot", ["Socket.Loot.Nature", "Socket.Loot.Armchair", "Socket.Loot.Chair", "Socket.Loot.Sofa", "Socket.Loot.Medical"]),
        new("Socket.LootContainer.Exodus", []),
    ];

    /// <summary><c>DA_Item_Salvage_Magnet</c>.</summary>
    public static SalvageBatchThirteenEntry Magnet { get; } = new(
        AssetName: "DA_Item_Salvage_Magnet",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Magnet/DA_Item_Salvage_Magnet",
        ItemClass: "/Game/Pioneer/Items/Salvage/Magnet/BP_Item_Salvage_Magnet.BP_Item_Salvage_Magnet_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Magnet/SM_Magnet_01_A.SM_Magnet_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Magnet",
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        SerialSize: 239,
        DropTags: ["Item.Drop.Category.Area.Exodus", "Item.Drop.Type.Salvage.Material.Uncommon"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: s_exodusMagnetPlacement,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        ItemAnimationContainerImportIndex: null,
        ItemActorClass: null,
        InputReleasedEndUseReason: null,
        PickupMeshUniformScale: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        ContextActions: null,
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary><c>DA_Item_Salvage_MagneticAccelerator</c>.</summary>
    public static SalvageBatchThirteenEntry MagneticAccelerator { get; } = new(
        AssetName: "DA_Item_Salvage_MagneticAccelerator",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/MagneticAccelerator/DA_Item_Salvage_MagneticAccelerator",
        ItemClass: "/Game/Pioneer/Items/Salvage/MagneticAccelerator/BP_Item_Salvage_MagneticAccelerator.BP_Item_Salvage_MagneticAccelerator_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/MagneticAccelerator/SM_MagneticAccelerator_A.SM_MagneticAccelerator_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.MagneticAccelerator",
        Weight: 1,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        SerialSize: 239,
        DropTags: ["Item.Drop.Category.Area.Exodus", "Item.Drop.Type.Salvage.Material.Epic"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: s_exodusMagnetPlacement,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        ItemAnimationContainerImportIndex: null,
        ItemActorClass: null,
        InputReleasedEndUseReason: null,
        PickupMeshUniformScale: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        ContextActions: null,
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary><c>DA_Item_Salvage_Magnetron</c>.</summary>
    public static SalvageBatchThirteenEntry Magnetron { get; } = new(
        AssetName: "DA_Item_Salvage_Magnetron",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Magnetron/DA_Item_Salvage_Magnetron",
        ItemClass: "/Game/Pioneer/Items/Salvage/Magnetron/BP_Item_Salvage_Magnetron.BP_Item_Salvage_Magnetron_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Magnetron/SM_Magnetron_01_A.SM_Magnetron_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.Magnetron",
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        SerialSize: 331,
        DropTags: ["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Exodus", "Item.Drop.Tier.High"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Exodus"],
        StaticLootPlacement:
        [
            new SalvageBatchThirteenLootPlacement("Socket.Loot", ["Socket.Loot.Bus", "Socket.Loot.Car01", "Socket.Loot.Car02", "Socket.Loot.Car03", "Socket.Loot.CheckoutConveyor", "Socket.Loot.KitchenModules", "Socket.Loot.Nature", "Socket.Loot.Security"]),
            new SalvageBatchThirteenLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchThirteenLootPlacement("Socket.LootContainer.Commercial.GvtDesk", []),
            new SalvageBatchThirteenLootPlacement("Socket.LootContainer.Security", ["Socket.LootContainer.Security.LockerMedical01", "Socket.LootContainer.Security.SecurityCamera01", "Socket.LootContainer.Security.TruckScannerLeft01", "Socket.LootContainer.Security.TruckScannerRight01"]),
        ],
        Tags: ["Online.Release.1.2"],
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        ItemAnimationContainerImportIndex: null,
        ItemActorClass: null,
        InputReleasedEndUseReason: null,
        PickupMeshUniformScale: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        ContextActions: null,
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary><c>DA_Item_Salvage_MajolicaTazza_01</c>.</summary>
    public static SalvageBatchThirteenEntry MajolicaTazza01 { get; } = new(
        AssetName: "DA_Item_Salvage_MajolicaTazza_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/MajolicaTazza_01/DA_Item_Salvage_MajolicaTazza_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/MajolicaTazza_01/BP_Item_Salvage_MajolicaTazza_01.BP_Item_Salvage_MajolicaTazza_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/MajolicaTazza_01/SM_MajolicaTazza_01.SM_MajolicaTazza_01",
        DialogueObjectTag: "DialogueBucketParameter.Item.FancyPlate",
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        SerialSize: 407,
        DropTags:
        [
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Category.Area.Household",
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new SalvageBatchThirteenLootPlacement("Socket.Loot", ["Socket.Loot.Car01", "Socket.Loot.Car02", "Socket.Loot.Car03", "Socket.Loot.CartSupplies", "Socket.Loot.Console", "Socket.Loot.Medical", "Socket.Loot.Nature", "Socket.Loot.StorageRack", "Socket.Loot.TrolleyCargo", "Socket.Loot.TrolleyTools", "Socket.Loot.TruckUtility_02", "Socket.Loot.Workstation", "Socket.Loot.WrhShelf01"]),
            new SalvageBatchThirteenLootPlacement("Socket.LootContainer.Commercial", ["Socket.LootContainer.Commercial.Freezer", "Socket.LootContainer.Commercial.InformationTerminal", "Socket.LootContainer.Commercial.SosBooth01", "Socket.LootContainer.Commercial.Fridge"]),
            new SalvageBatchThirteenLootPlacement("Socket.LootContainer.Residential", ["Socket.LootContainer.Residential.Trashbin"]),
            new SalvageBatchThirteenLootPlacement("Socket.LootContainer.OldWorld", []),
        ],
        Tags: ["FE.Actors.RaiderDen.Item.Shelf.Overflow", "FE.Actors.RaiderDen.Item", "Online.Release.2.3", "ItemSize.Medium"],
        InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        ItemAnimationContainerImportIndex: null,
        ItemActorClass: null,
        InputReleasedEndUseReason: null,
        PickupMeshUniformScale: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        ContextActions: null,
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary><c>DA_Item_Salvage_Mat_ARC_Core</c>.</summary>
    public static SalvageBatchThirteenEntry MatArcCore { get; } = new(
        AssetName: "DA_Item_Salvage_Mat_ARC_Core",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_ARC_Core/DA_Item_Salvage_Mat_ARC_Core",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_ARC_Core/BP_Item_Salvage_Mat_ARC_Core.BP_Item_Salvage_Mat_ARC_Core_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_ARC_Core/SM_PowerCell_01_A.SM_PowerCell_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.ARCPowercell",
        Weight: 0.5,
        ItemCategory: 2,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        SerialSize: 446,
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Type.Consumable", "Item.Drop.Category.Area.ARC.PowerCell"],
        StaticLootAvoidGroups: ["Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"],
        StaticLootPlacement: s_arcParasiticLidPlacement,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: ["Inventory.ItemType.Improvised", "Inventory.ItemType.Consumable"],
        PickupEffectsImportIndex: -6,
        DropEffectsImportIndex: -5,
        PersistenceDataAssetImportIndex: -18,
        ItemAnimationContainerImportIndex: -8,
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Mat_ARC_Core/BP_ItemActor_Salvage_Mat_ARC_Core.BP_ItemActor_Salvage_Mat_ARC_Core_C",
        InputReleasedEndUseReason: 1,
        PickupMeshUniformScale: 1.5,
        ConsumedOnUse: true,
        ConsumedOnUseSecondary: true,
        ContextActions:
        [
            new SalvageBatchThirteenContextAction("Fire", 1, "/Game/Pioneer/UI/Localization/ST_IngameInteractions.ST_IngameInteractions", "ID_INGAMEINTERACTIONS_REPAIR_OWN_ARMOR", false, null),
            new SalvageBatchThirteenContextAction("FireSecondary", 1, "/Game/Pioneer/UI/Localization/ST_IngameInteractions.ST_IngameInteractions", "ID_INGAMEINTERACTIONS_REPAIR_OTHER_ARMOR", false, null),
        ],
        OnUseEffectAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_Use.DA_ArmourPatcher_Use",
        OnUseSecondaryEffectAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_ArmourPatcher_Use.DA_ArmourPatcher_Use",
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary><c>DA_Item_Salvage_Mat_ARC_Metal</c>.</summary>
    public static SalvageBatchThirteenEntry MatArcMetal { get; } = new(
        AssetName: "DA_Item_Salvage_Mat_ARC_Metal",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_ARC_Metal/DA_Item_Salvage_Mat_ARC_Metal",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_ARC_Metal/BP_Item_Salvage_Mat_ARC_Metal.BP_Item_Salvage_Mat_ARC_Metal_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_ARC_Metal/SM_ArcAlloy_01_A.SM_ArcAlloy_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.ARCAlloy",
        Weight: 0.25,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        SerialSize: 139,
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Category.Area.ARC.Alloy"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        ItemAnimationContainerImportIndex: null,
        ItemActorClass: null,
        InputReleasedEndUseReason: null,
        PickupMeshUniformScale: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        ContextActions: null,
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary><c>DA_Item_Salvage_Mat_ArcCircuitBoard</c>.</summary>
    public static SalvageBatchThirteenEntry MatArcCircuitBoard { get; } = new(
        AssetName: "DA_Item_Salvage_Mat_ArcCircuitBoard",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_ArcCircuitBoard/DA_Item_Salvage_Mat_ArcCircuitBoard",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_ArcCircuitBoard/BP_Item_Salvage_Mat_ArcCircuitBoard.BP_Item_Salvage_Mat_ArcCircuitBoard_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_ArcCircuitBoard/SM_ArcCircuitry_01_A.SM_ArcCircuitry_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.ARCCircuitry",
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        SerialSize: 159,
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Category.Area.ARC.Circuitry"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: s_arcParasiticLidPlacement,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        ItemAnimationContainerImportIndex: null,
        ItemActorClass: null,
        InputReleasedEndUseReason: null,
        PickupMeshUniformScale: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        ContextActions: null,
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary><c>DA_Item_Salvage_Mat_ArcMechanism</c>.</summary>
    public static SalvageBatchThirteenEntry MatArcMechanism { get; } = new(
        AssetName: "DA_Item_Salvage_Mat_ArcMechanism",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_ArcMechanism/DA_Item_Salvage_Mat_ArcMechanism",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_ArcMechanism/BP_Item_Salvage_Mat_ArcMechanism.BP_Item_Salvage_Mat_ArcMechanism_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_ArcMechanism/SM_ArcMechanism_01_A.SM_ArcMechanism_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.ARCMotionCore",
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        SerialSize: 159,
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Category.Area.ARC.MotionCore"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: s_arcParasiticLidPlacement,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        ItemAnimationContainerImportIndex: null,
        ItemActorClass: null,
        InputReleasedEndUseReason: null,
        PickupMeshUniformScale: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        ContextActions: null,
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary><c>DA_Item_Salvage_Mat_Baron_Cloth</c>.</summary>
    public static SalvageBatchThirteenEntry MatBaronCloth { get; } = new(
        AssetName: "DA_Item_Salvage_Mat_Baron_Cloth",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Baron_Cloth/DA_Item_Salvage_Mat_Baron_Cloth",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Baron_Cloth/BP_Item_Salvage_Mat_Baron_Cloth.BP_Item_Salvage_Mat_Baron_Cloth_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Baron_Cloth/SM_ArcLiningDamaged_01.SM_ArcLiningDamaged_01",
        DialogueObjectTag: "DialogueBucketParameter.Item.TatteredARCLining",
        Weight: 1,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        SerialSize: 167,
        DropTags: ["Item.Drop.Category.Activity.Husk", "Item.Drop.Tier.Low", "Item.Drop.Category.Area.ARC"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: s_arcParasiticLidPlacement,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        ItemAnimationContainerImportIndex: null,
        ItemActorClass: null,
        InputReleasedEndUseReason: null,
        PickupMeshUniformScale: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        ContextActions: null,
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary><c>DA_Item_Salvage_Mat_Baron_Ingot</c>.</summary>
    public static SalvageBatchThirteenEntry MatBaronIngot { get; } = new(
        AssetName: "DA_Item_Salvage_Mat_Baron_Ingot",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Mat_Baron_Ingot/DA_Item_Salvage_Mat_Baron_Ingot",
        ItemClass: "/Game/Pioneer/Items/Salvage/Mat_Baron_Ingot/BP_Item_Salvage_Mat_Baron_Ingot.BP_Item_Salvage_Mat_Baron_Ingot_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Mat_Baron_Ingot/SM_ArcSteelRusty_01.SM_ArcSteelRusty_01",
        DialogueObjectTag: "DialogueBucketParameter.Item.RustyARCSteel",
        Weight: 1,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        SerialSize: 167,
        DropTags: ["Item.Drop.Category.Activity.Husk", "Item.Drop.Tier.Low", "Item.Drop.Category.Area.ARC"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: s_arcParasiticLidPlacement,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsImportIndex: -5,
        DropEffectsImportIndex: -4,
        PersistenceDataAssetImportIndex: -13,
        ItemAnimationContainerImportIndex: null,
        ItemActorClass: null,
        InputReleasedEndUseReason: null,
        PickupMeshUniformScale: null,
        ConsumedOnUse: null,
        ConsumedOnUseSecondary: null,
        ContextActions: null,
        OnUseEffectAsset: null,
        OnUseSecondaryEffectAsset: null,
        CanDrop: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ItemAnimationContainerPath: null);

    /// <summary>All ten extracted salvage item definitions in batch 13.</summary>
    public static ImmutableArray<SalvageBatchThirteenEntry> All { get; } =
    [
        Magnet,
        MagneticAccelerator,
        Magnetron,
        MajolicaTazza01,
        MatArcCore,
        MatArcMetal,
        MatArcCircuitBoard,
        MatArcMechanism,
        MatBaronCloth,
        MatBaronIngot,
    ];
}
