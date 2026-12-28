using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry for salvage batch 32.
/// </summary>
public sealed record SalvageBatchThirtyTwoLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_Trinket_*</c>) in batch 32.
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchThirtyTwoItemDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string? ItemActorClass,
    ImmutableArray<string>? MaterialOverrides,
    string DefaultPickupMesh,
    bool? CanDrop,
    bool? ConsumedOnUse,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int MaxStackCount,
    string DialogueObjectTag,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<SalvageBatchThirtyTwoLootPlacement>? StaticLootPlacement,
    ImmutableArray<string>? DisplayTags,
    string? OnUseSecondaryEffectPath,
    string? OnUseSecondaryEndedEffectPath,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? ItemAnimationContainerPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified salvage trinket item definitions (batch 32) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchThirtyTwoCatalog
{
    /// <summary><c>DA_Item_Salvage_Trinket_FadedPictureFrame</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketFadedPictureFrame { get; } = new(
        Name: "Trinket_FadedPictureFrame",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_FadedPictureFrame/DA_Item_Salvage_Trinket_FadedPictureFrame",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_FadedPictureFrame/BP_Item_Salvage_Trinket_FadedPictureFrame.BP_Item_Salvage_Trinket_FadedPictureFrame_C",
        ItemActorClass: null,
        MaterialOverrides: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_FadedPictureFrame/SM_FadedPictureFrame_01_A.SM_FadedPictureFrame_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        DialogueObjectTag: "DialogueBucketParameter.Item.FadedPhotograph",
        DropTags: [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.Low",
            "Item.Drop.Type.QuestItem",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Console",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Security",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        OnUseSecondaryEffectPath: null,
        OnUseSecondaryEndedEffectPath: null,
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

    /// <summary><c>DA_Item_Salvage_Trinket_FoodWrapper</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketFoodWrapper { get; } = new(
        Name: "Trinket_FoodWrapper",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_FoodWrapper/DA_Item_Salvage_Trinket_FoodWrapper",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_FoodWrapper/BP_Item_Salvage_Trinket_FoodWrapper.BP_Item_Salvage_Trinket_FoodWrapper_C",
        ItemActorClass: null,
        MaterialOverrides: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_FoodWrapper/SM_FoodWrapper_01_A.SM_FoodWrapper_01_A",
        CanDrop: false,
        ConsumedOnUse: null,
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        DialogueObjectTag: "DialogueBucketParameter.Item.FoodWrapper",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: [
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Closet",
                    "Socket.LootContainer.Residential.Drawer",
                    "Socket.LootContainer.Residential.DrawerMedical",
                    "Socket.LootContainer.Residential.TVUnit",
                    "Socket.LootContainer.Residential.Wrh",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Wrh",
                    "Socket.LootContainer.Commercial.Shelf03",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Cabinet",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
        ],
        DisplayTags: null,
        OnUseSecondaryEffectPath: null,
        OnUseSecondaryEndedEffectPath: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Floor",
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

    /// <summary><c>DA_Item_Salvage_Trinket_GarlicPress</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketGarlicPress { get; } = new(
        Name: "Trinket_GarlicPress",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_GarlicPress/DA_Item_Salvage_Trinket_GarlicPress",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_GarlicPress/BP_Item_Salvage_Trinket_GarlicPress.BP_Item_Salvage_Trinket_GarlicPress_C",
        ItemActorClass: null,
        MaterialOverrides: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_GarlicPress/SM_GarlicPress_01_A.SM_GarlicPress_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.GarlicPress",
        DropTags: [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Tier.Low",
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Closet",
                    "Socket.LootContainer.Residential.Drawer",
                    "Socket.LootContainer.Residential.DrawerMedical",
                    "Socket.LootContainer.Residential.TVUnit",
                    "Socket.LootContainer.Residential.Wrh",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Centerbench",
                    "Socket.LootContainer.Commercial.GvtDesk",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Shelf03",
                    "Socket.LootContainer.Commercial.Wrh",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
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
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.Desk",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        OnUseSecondaryEffectPath: null,
        OnUseSecondaryEndedEffectPath: null,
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

    /// <summary><c>DA_Item_Salvage_Trinket_HuskLily</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketHuskLily { get; } = new(
        Name: "Trinket_HuskLily",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_HuskLily/DA_Item_Salvage_Trinket_HuskLily",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_HuskLily/BP_Item_Salvage_Trinket_HuskLily.BP_Item_Salvage_Trinket_HuskLily_C",
        ItemActorClass: null,
        MaterialOverrides: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_HuskLily/SM_HuskLily_01.SM_HuskLily_01",
        CanDrop: false,
        ConsumedOnUse: null,
        Weight: 0.1,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.HuskLily",
        DropTags: [
            "Item.Drop.Category.Area.Nature",
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        DisplayTags: null,
        OnUseSecondaryEffectPath: null,
        OnUseSecondaryEndedEffectPath: null,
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

    /// <summary><c>DA_Item_Salvage_Trinket_IceCreamScooper</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketIceCreamScooper { get; } = new(
        Name: "Trinket_IceCreamScooper",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_IceCreamScooper/DA_Item_Salvage_Trinket_IceCreamScooper",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_IceCreamScooper/BP_Item_Salvage_Trinket_IceCreamScooper.BP_Item_Salvage_Trinket_IceCreamScooper_C",
        ItemActorClass: null,
        MaterialOverrides: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_IceCreamScooper/SM_IceCreamScoop_01.SM_IceCreamScoop_01",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.IceCreamScooper",
        DropTags: [
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Tier.Low",
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Closet",
                    "Socket.LootContainer.Residential.Drawer",
                    "Socket.LootContainer.Residential.DrawerMedical",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.TVUnit",
                    "Socket.LootContainer.Residential.Wrh",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Centerbench",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.GvtDesk",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Wrh",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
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
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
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
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        OnUseSecondaryEffectPath: null,
        OnUseSecondaryEndedEffectPath: null,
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

    /// <summary><c>DA_Item_Salvage_Trinket_LanceMixTape</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketLanceMixTape { get; } = new(
        Name: "Trinket_LanceMixTape",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_LanceMixTape/DA_Item_Salvage_Trinket_LanceMixTape",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_LanceMixTape/BP_Item_Salvage_Trinket_LanceMixTape.BP_Item_Salvage_Trinket_LanceMixTape_C",
        ItemActorClass: null,
        MaterialOverrides: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_LanceMixTape/SM_MixtapeLance_01.SM_MixtapeLance_01",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.LancesMixtape5thEdition",
        DropTags: [
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.High",
            "Item.Drop.Type.Salvage.Trinket.Birdnest",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyTwoLootPlacement(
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
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootCOntainer.Medical.RsrCartShelf", []),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Trashbin",
                ]),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootContainer.OldWorld", []),
        ],
        DisplayTags: null,
        OnUseSecondaryEffectPath: null,
        OnUseSecondaryEndedEffectPath: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "ItemSize.Small",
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

    /// <summary><c>DA_Item_Salvage_Trinket_LightBulb</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketLightBulb { get; } = new(
        Name: "Trinket_LightBulb",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_LightBulb/DA_Item_Salvage_Trinket_LightBulb",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_LightBulb/BP_Item_Salvage_Trinket_LightBulb.BP_Item_Salvage_Trinket_LightBulb_C",
        ItemActorClass: null,
        MaterialOverrides: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_LightBulb/SM_LightBulb_01_A.SM_LightBulb_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.LightBulb",
        DropTags: [
            "Item.Drop.Category.Area.Electrical",
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Tier.Mid",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Mechanical",
                [
                    "Socket.LootContainer.Mechanical.Bus",
                    "Socket.LootContainer.Mechanical.CompressorTrailer",
                    "Socket.LootContainer.Mechanical.PatrolCar",
                    "Socket.LootContainer.Mechanical.PressureMonitor",
                    "Socket.LootContainer.Mechanical.UtilityTruck",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Centerbench",
                    "Socket.LootContainer.Commercial.CupboardCafe",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.GvtDesk",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Shelf03",
                    "Socket.LootContainer.Commercial.Wrh",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Closet",
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        OnUseSecondaryEffectPath: null,
        OnUseSecondaryEndedEffectPath: null,
        Tags: [
            "FE.Actors.RaiderDen.Item.Shelf",
            "ItemSize.Small",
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

    /// <summary><c>DA_Item_Salvage_Trinket_PlayingCards</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketPlayingCards { get; } = new(
        Name: "Trinket_PlayingCards",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_PlayingCards/DA_Item_Salvage_Trinket_PlayingCards",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_PlayingCards/BP_Item_Salvage_Trinket_PlayingCards.BP_Item_Salvage_Trinket_PlayingCards_C",
        ItemActorClass: null,
        MaterialOverrides: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_PlayingCards/SM_PlayingCards_01_A.SM_PlayingCards_01_A",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.2,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.PlayingCards",
        DropTags: [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Tier.High",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Trinket",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyTwoLootPlacement(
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
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Electrical.CoffeeMachine01",
                ]),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootContainer.Medical", []),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootCOntainer.Medical.RsrCartShelf", []),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Trashbin",
                ]),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        OnUseSecondaryEffectPath: null,
        OnUseSecondaryEndedEffectPath: null,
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

    /// <summary><c>DA_Item_Salvage_Trinket_RippedSafetyVest</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketRippedSafetyVest { get; } = new(
        Name: "Trinket_RippedSafetyVest",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RippedSafetyVest/DA_Item_Salvage_Trinket_RippedSafetyVest",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RippedSafetyVest/BP_Item_Salvage_Trinket_RippedSafetyVest.BP_Item_Salvage_Trinket_RippedSafetyVest_C",
        ItemActorClass: null,
        MaterialOverrides: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_RippedSafetyVest/SM_RippedSafetyVest_01.SM_RippedSafetyVest_01",
        CanDrop: null,
        ConsumedOnUse: null,
        Weight: 0.8,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.RippedSafetyVest",
        DropTags: [
            "Item.Drop.Category.Area.Industrial",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.QuestItem",
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootAvoidGroups: [
            "Item.Drop.Type.Salvage.Recyclables",
        ],
        StaticLootPlacement: [
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley.Tray",
                ]),
            new SalvageBatchThirtyTwoLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.CheckoutConveyor",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Counter",
                    "Socket.Loot.KitchenModules",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Shelves",
                    "Socket.Loot.Sofa",
                ]),
            new SalvageBatchThirtyTwoLootPlacement("Socket.LootContainer.Generic", []),
        ],
        DisplayTags: null,
        OnUseSecondaryEffectPath: null,
        OnUseSecondaryEndedEffectPath: null,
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

    /// <summary><c>DA_Item_Salvage_Trinket_RubberDuck_Alien</c>.</summary>
    public static SalvageBatchThirtyTwoItemDefinition TrinketRubberDuckAlien { get; } = new(
        Name: "Trinket_RubberDuck_Alien",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Alien/DA_Item_Salvage_Trinket_RubberDuck_Alien",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Alien/BP_Item_Salvage_Trinket_RubberDuck_Alien.BP_Item_Salvage_Trinket_RubberDuck_Alien_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Alien/BP_ItemActor_Salvage_Trinket_RubberDuck_Alien.BP_ItemActor_Salvage_Trinket_RubberDuck_Alien_C",
        MaterialOverrides: [
            "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Alien/MI_ToyRubber_01_Alien.MI_ToyRubber_01_Alien",
        ],
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/Shared/SM_ToyRubber_01_A.SM_ToyRubber_01_A",
        CanDrop: null,
        ConsumedOnUse: true,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        DialogueObjectTag: "DialogueBucketParameter.Item.AlienDuck",
        DropTags: [
            "Item.Drop.Type.Salvage.RubberDuck",
            "Item.Drop.Tier.Low",
        ],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        DisplayTags: [
            "UI.HUD.Throwable",
        ],
        OnUseSecondaryEffectPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Use_RubberDuck_SqueezeIn.DA_Use_RubberDuck_SqueezeIn",
        OnUseSecondaryEndedEffectPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Use_RubberDuck_SqueezeOut.DA_Use_RubberDuck_SqueezeOut",
        Tags: [
            "ItemSize.Small",
            "FE.Actors.RaiderDen.Item.Shelf.Overflow",
            "Online.Release.1.13",
        ],
        InventoryItemTypeTags: [
            "Inventory.ItemType.Throwable",
            "Inventory.ItemType.Improvised",
            "Inventory.ItemType.Misc.Trinket",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted salvage trinket item definitions in batch 32.</summary>
    public static ImmutableArray<SalvageBatchThirtyTwoItemDefinition> All { get; } = [
        TrinketFadedPictureFrame,
        TrinketFoodWrapper,
        TrinketGarlicPress,
        TrinketHuskLily,
        TrinketIceCreamScooper,
        TrinketLanceMixTape,
        TrinketLightBulb,
        TrinketPlayingCards,
        TrinketRippedSafetyVest,
        TrinketRubberDuckAlien,
    ];
}
