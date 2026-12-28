using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 19.
/// </summary>
public sealed record SalvageBatchNineteenLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>) in batch 19.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchNineteenItemDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string? ItemActorClass,
    string DefaultPickupMesh,
    bool? CanDrop,
    bool? ConsumedOnUse,
    int? InputReleasedEndUseReason,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    string DialogueObjectTag,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchNineteenLootPlacement>? StaticLootPlacement,
    ImmutableArray<string>? DisplayTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? ItemAnimationContainerPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified salvage item definitions (batch 19) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchNineteenCatalog
{
    /// <summary><c>DA_Item_Salvage_Plastic</c>.</summary>
    public static SalvageBatchNineteenItemDefinition Plastic { get; } = new(
        Name: "Plastic",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Plastic/DA_Item_Salvage_Plastic",
        ItemClass: "/Game/Pioneer/Items/Salvage/Plastic/BP_Item_Salvage_Plastic.BP_Item_Salvage_Plastic_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Plastic/SM_PlasticParts_01_A.SM_PlasticParts_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        InputReleasedEndUseReason: null,
        Weight: 0.1,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 50,
        DialogueObjectTag: "DialogueBucketParameter.Item.Plastic",
        DropTags: [
            "Item.Drop.Category.Area.Technological",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Type.Salvage.Material.Common",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.BasicMaterial",
        ],
        StaticLootPlacement: [
            new SalvageBatchNineteenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Sofa",
                ]),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Residential", []),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Commercial", []),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Tech", []),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Security", []),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.OldWorld", []),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Nature.Seedvault.Console_01.Lid_01", []),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Nature.Seedbox_01.Drawer_01", []),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_PlasticTrash</c>.</summary>
    public static SalvageBatchNineteenItemDefinition PlasticTrash { get; } = new(
        Name: "PlasticTrash",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PlasticTrash/DA_Item_Salvage_PlasticTrash",
        ItemClass: "/Game/Pioneer/Items/Salvage/PlasticTrash/BP_Item_Salvage_PlasticTrash.BP_Item_Salvage_PlasticTrash_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PlasticTrash/SM_PlasticTrash_01.SM_PlasticTrash_01",
        CanDrop: false,
        ConsumedOnUse: null,
        InputReleasedEndUseReason: null,
        Weight: 0.2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.PlasticTrash",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Closet",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.TVUnit",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Shelf03",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.TrolleyTools",
                ]),
        ],
        DisplayTags: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Floor",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_PollutedAirFilter</c>.</summary>
    public static SalvageBatchNineteenItemDefinition PollutedAirFilter { get; } = new(
        Name: "PollutedAirFilter",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PollutedAirFilter/DA_Item_Salvage_PollutedAirFilter",
        ItemClass: "/Game/Pioneer/Items/Salvage/PollutedAirFilter/BP_Item_Salvage_PollutedAirFilter.BP_Item_Salvage_PollutedAirFilter_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PollutedAirFilter/SM_PollutedAirFilter_01.SM_PollutedAirFilter_01",
        CanDrop: null,
        ConsumedOnUse: null,
        InputReleasedEndUseReason: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.PollutedAirFilter",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Bus",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Desk",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.Table",
                    "Socket.Loot.TruckUtility_02",
                ]),
        ],
        DisplayTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_PopPart</c>.</summary>
    public static SalvageBatchNineteenItemDefinition PopPart { get; } = new(
        Name: "PopPart",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PopPart/DA_Item_Salvage_PopPart",
        ItemClass: "/Game/Pioneer/Items/Salvage/PopPart/BP_Item_Salvage_PopPart.BP_Item_Salvage_PopPart_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/PopPart/BP_ItemActor_Salvage_PopPart.BP_ItemActor_Salvage_PopPart_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PopPart/SM_PopPart_A.SM_PopPart_A",
        CanDrop: null,
        ConsumedOnUse: true,
        InputReleasedEndUseReason: 1,
        Weight: 0.5,
        ItemCategory: 7,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.PopTrigger",
        DropTags: [
            "Item.Drop.Category.Area.ARC",
            "Item.Drop.Tier.High",
            "Item.Drop.Enemy.Pop",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        DisplayTags: [
            "UI.HUD.SimpleItemWithContextAndCount",
        ],
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Deployable",
            "Inventory.ItemType.Improvised",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_PortableTV</c>.</summary>
    public static SalvageBatchNineteenItemDefinition PortableTv { get; } = new(
        Name: "PortableTV",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PortableTV/DA_Item_Salvage_PortableTV",
        ItemClass: "/Game/Pioneer/Items/Salvage/PortableTV/BP_Item_Salvage_PortableTV.BP_Item_Salvage_PortableTV_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PortableTV/SM_PortableTV_01_A.SM_PortableTV_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        InputReleasedEndUseReason: null,
        Weight: 3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.PortableTV",
        DropTags: [
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.CupboardCafe",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.Gvt.Trashbin",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Shelf03",
                    "Socket.LootContainer.Commercial.StackingBox",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
        ],
        DisplayTags: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_PosterNature_01</c>.</summary>
    public static SalvageBatchNineteenItemDefinition PosterNature01 { get; } = new(
        Name: "PosterNature_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PosterNature_01/DA_Item_Salvage_PosterNature_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/PosterNature_01/BP_Item_Salvage_PosterNature_01.BP_Item_Salvage_PosterNature_01_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PosterNature_01/SM_PosterNature_01_A.SM_PosterNature_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        InputReleasedEndUseReason: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.PosterofNaturalWonders",
        DropTags: [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.High",
            "Item.Drop.Category.Area.Residential",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchNineteenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Console",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchNineteenLootPlacement("Socket.LootCOntainer.Medical.RsrCartShelf", []),
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Trashbin",
                ]),
        ],
        DisplayTags: null,
        Tags: [
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_PottedPlant</c>.</summary>
    public static SalvageBatchNineteenItemDefinition PottedPlant { get; } = new(
        Name: "PottedPlant",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PottedPlant/DA_Item_Salvage_PottedPlant",
        ItemClass: "/Game/Pioneer/Items/Salvage/PottedPlant/BP_Item_Salvage_PottedPlant.BP_Item_Salvage_PottedPlant_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PottedPlant/SM_PottedPlant.SM_PottedPlant",
        CanDrop: null,
        ConsumedOnUse: null,
        InputReleasedEndUseReason: null,
        Weight: 0.4,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 2,
        DialogueObjectTag: "DialogueBucketParameter.Item.PottedPlant",
        DropTags: [
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchNineteenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.Counter",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
        ],
        DisplayTags: null,
        Tags: [
            "Online.Release.2.0",
            "FE.Actors.RaiderDen.Item.Shelf.Overflow",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Pottery_01</c>.</summary>
    public static SalvageBatchNineteenItemDefinition Pottery01 { get; } = new(
        Name: "Pottery_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Pottery_01/DA_Item_Salvage_Pottery_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/Pottery_01/BP_Item_Salvage_Pottery_01.BP_Item_Salvage_Pottery_01_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Pottery_01/SM_Pottery_01_A.SM_Pottery_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        InputReleasedEndUseReason: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.Pottery",
        DropTags: [
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.Salvage.Trinket.Birdnest",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchNineteenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Bus",
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Chair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.OldWorld", []),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_PowerBank</c>.</summary>
    public static SalvageBatchNineteenItemDefinition PowerBank { get; } = new(
        Name: "PowerBank",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PowerBank/DA_Item_Salvage_PowerBank",
        ItemClass: "/Game/Pioneer/Items/Salvage/PowerBank/BP_Item_Salvage_PowerBank.BP_Item_Salvage_PowerBank_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PowerBank/SM_PowerBank_01_A.SM_PowerBank_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        InputReleasedEndUseReason: null,
        Weight: 2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.PowerBank",
        DropTags: [
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.StackingBox",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley",
                ]),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "ItemSize.Small",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_PowerCable</c>.</summary>
    public static SalvageBatchNineteenItemDefinition PowerCable { get; } = new(
        Name: "PowerCable",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/PowerCable/DA_Item_Salvage_PowerCable",
        ItemClass: "/Game/Pioneer/Items/Salvage/PowerCable/BP_Item_Salvage_PowerCable.BP_Item_Salvage_PowerCable_C",
        ItemActorClass: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/PowerCable/SM_PowerCable_01_A.SM_PowerCable_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        InputReleasedEndUseReason: null,
        Weight: 2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.PowerCable",
        DropTags: [
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Type.Salvage.Recyclables",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.Salvage.UpgradeItems",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.StackingBox",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                ]),
            new SalvageBatchNineteenLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley",
                ]),
            new SalvageBatchNineteenLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "Online.Release.Base",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Misc",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted salvage item definitions in batch 19.</summary>
    public static ImmutableArray<SalvageBatchNineteenItemDefinition> All { get; } = [
        Plastic,
        PlasticTrash,
        PollutedAirFilter,
        PopPart,
        PortableTv,
        PosterNature01,
        PottedPlant,
        Pottery01,
        PowerBank,
        PowerCable,
    ];
}
