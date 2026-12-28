using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked <c>AllowedContainersQuery</c> definition from
/// <c>next-batch-inventory-loadoutframes-4.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch4TagQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string? AutoDescription);

/// <summary>
/// Verified cooked loadout frame item data asset extracted from
/// <c>next-batch-inventory-loadoutframes-4.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch4FrameDefinition(
    string Name,
    string DataAssetPackage,
    int ContainersCount,
    ImmutableArray<string?> Containers,
    int? PersistenceDataAssetRef,
    string? PersistenceDataAssetPath,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags);

/// <summary>
/// Verified cooked inventory container item data asset extracted from
/// <c>next-batch-inventory-loadoutframes-4.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch4ContainerItemDefinition(
    string Name,
    string DataAssetPackage,
    int NumSlots,
    int? ContentSlotAssetRef,
    string? ContentSlotAssetPath,
    int? PersistenceDataAssetRef,
    string? PersistenceDataAssetPath,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags);

/// <summary>
/// Verified cooked inventory container slot data asset extracted from
/// <c>next-batch-inventory-loadoutframes-4.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch4ContainerSlotDefinition(
    string Name,
    string DataAssetPackage,
    InventoryLoadoutFramesBatch4TagQueryDefinition AllowedContainersQuery,
    int? DefaultContainerRef,
    string? DefaultContainerPath,
    int? PersistenceDataAssetRef,
    string? PersistenceDataAssetPath,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags);

/// <summary>
/// Verified cooked persistence data asset extracted from
/// <c>next-batch-inventory-loadoutframes-4.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch4PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Inventory loadout frames batch 4 (25 packages / 25 complete exports from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_T2/</c>: 1 loadout
/// frame, 8 container items, 8 container slots, and 8 persistence assets) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640). Unresolved import references and absent fields remain
/// explicitly <c>null</c>.
/// </summary>
public static class InventoryLoadoutFramesBatchFourCatalog
{
    private const string BasePath = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_T2/";

    /// <summary>The loadout frame data asset in batch 4 (1 entry).</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch4FrameDefinition> Frames { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T2",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2",
            ContainersCount: 8,
            Containers: [null, null, null, null, null, null, null, null],
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.Item",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 8 container item data assets in batch 4.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch4ContainerItemDefinition> ContainerItems { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerItem_Armor",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerItem_Armor",
            NumSlots: 1,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Armor",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerItem_Auxiliary",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerItem_Auxiliary",
            NumSlots: 1,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerItem_Backpack",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerItem_Backpack",
            NumSlots: 18,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Backpack",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerItem_Belt",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerItem_Belt",
            NumSlots: 4,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Belt",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerItem_Melee",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerItem_Melee",
            NumSlots: 1,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Melee",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerItem_SafePocket",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerItem_SafePocket",
            NumSlots: 1,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerItem_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerItem_Weapon1",
            NumSlots: 1,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerItem_Weapon2",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerItem_Weapon2",
            NumSlots: 1,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 8 container slot data assets in batch 4.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch4ContainerSlotDefinition> ContainerSlots { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerSlot_Armor",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerSlot_Armor",
            AllowedContainersQuery: new InventoryLoadoutFramesBatch4TagQueryDefinition(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Armor",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: null),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.Armor",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerSlot_Auxiliary",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerSlot_Auxiliary",
            AllowedContainersQuery: new InventoryLoadoutFramesBatch4TagQueryDefinition(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: " ALL( Inventory.Structure.LoadoutFrame.Type.Combat_T2,\n Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary )"),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.Auxiliary",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerSlot_Backpack",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerSlot_Backpack",
            AllowedContainersQuery: new InventoryLoadoutFramesBatch4TagQueryDefinition(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Backpack",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: null),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerSlot_Belt",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerSlot_Belt",
            AllowedContainersQuery: new InventoryLoadoutFramesBatch4TagQueryDefinition(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Belt",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: null),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.Belt",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerSlot_Melee",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerSlot_Melee",
            AllowedContainersQuery: new InventoryLoadoutFramesBatch4TagQueryDefinition(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Melee",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: null),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.Melee",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerSlot_SafePocket",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerSlot_SafePocket",
            AllowedContainersQuery: new InventoryLoadoutFramesBatch4TagQueryDefinition(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: null),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerSlot_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerSlot_Weapon1",
            AllowedContainersQuery: new InventoryLoadoutFramesBatch4TagQueryDefinition(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: null),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T2_ContainerSlot_Weapon2",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T2_ContainerSlot_Weapon2",
            AllowedContainersQuery: new InventoryLoadoutFramesBatch4TagQueryDefinition(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: null),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon2",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T2",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 8 persistence data assets in batch 4.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch4PersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T2",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.Item",
            AssetId: -509905146),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Armor",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Armor",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.Container.Armor",
            AssetId: -1419234392),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Auxiliary",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Auxiliary",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.Container.Auxiliary",
            AssetId: -1040353317),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Backpack",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Backpack",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.Container.Backpack",
            AssetId: 1409280010),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Belt",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Belt",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.Container.Belt",
            AssetId: -306087719),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Melee",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Melee",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.Container.Melee",
            AssetId: -36502079),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_SafePocket",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_SafePocket",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.Container.SafePocket",
            AssetId: -655883216),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Weapon1",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.Container.Weapon1",
            AssetId: 753492342),
    ];
}
