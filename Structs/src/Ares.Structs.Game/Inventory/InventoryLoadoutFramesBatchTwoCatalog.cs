using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked <c>AllowedContainersQuery</c> definition from
/// <c>next-batch-inventory-loadoutframes-2.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch2TagQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked loadout frame item data asset extracted from
/// <c>next-batch-inventory-loadoutframes-2.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch2FrameDefinition(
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
/// <c>next-batch-inventory-loadoutframes-2.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch2ContainerItemDefinition(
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
/// <c>next-batch-inventory-loadoutframes-2.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch2ContainerSlotDefinition(
    string Name,
    string DataAssetPackage,
    InventoryLoadoutFramesBatch2TagQueryDefinition AllowedContainersQuery,
    int? DefaultContainerRef,
    string? DefaultContainerPath,
    int? PersistenceDataAssetRef,
    string? PersistenceDataAssetPath,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags);

/// <summary>
/// Verified cooked persistence data asset extracted from
/// <c>next-batch-inventory-loadoutframes-2.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch2PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Inventory loadout frames batch 2 (25 packages / 25 complete exports from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_FreeLoadout/</c>: 1 loadout
/// frame, 6 container items, 6 container slots, and 12 persistence assets) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640). Unresolved import references and absent fields remain
/// explicitly <c>null</c>.
/// </summary>
public static class InventoryLoadoutFramesBatchTwoCatalog
{
    private const string BasePath = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_FreeLoadout/";

    /// <summary>The loadout frame data asset in batch 2 (1 entry).</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch2FrameDefinition> Frames { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout",
            ContainersCount: 6,
            Containers: [null, null, null, null, null, null],
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.Item",
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 6 container item data assets in batch 2.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch2ContainerItemDefinition> ContainerItems { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Armor",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Armor",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Backpack",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Backpack",
            NumSlots: 12,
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Belt",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Belt",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Melee",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Melee",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon1",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon2",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon2",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 6 container slot data assets in batch 2.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch2ContainerSlotDefinition> ContainerSlots { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Armor",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Armor",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Armor",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1]),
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Backpack",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Backpack",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Backpack",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1]),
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Belt",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Belt",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Belt",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1]),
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Melee",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Melee",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Melee",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1]),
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Weapon1",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1]),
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Weapon2",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Weapon2",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1]),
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_FreeLoadout",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 12 persistence data assets in batch 2.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch2PersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.Item",
            AssetId: -511039215),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Armor",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Armor",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.Container.Armor",
            AssetId: -883535668),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Backpack",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Backpack",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.Container.Backpack",
            AssetId: 1258778631),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Belt",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Belt",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.Container.Belt",
            AssetId: -140402977),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Melee",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Melee",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.Container.Melee",
            AssetId: -2052547103),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon1",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.Container.Weapon1",
            AssetId: -668596565),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon2",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerItem_Weapon2",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.Container.Weapon2",
            AssetId: -1090245720),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Armor",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Armor",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.ContainerSlot.Armor",
            AssetId: 421044591),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Backpack",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Backpack",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.ContainerSlot.Backpack",
            AssetId: 805875451),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Belt",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Belt",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.ContainerSlot.Belt",
            AssetId: 1552042079),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Melee",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Melee",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.ContainerSlot.Melee",
            AssetId: 1544130241),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_FreeLoadout_ContainerSlot_Weapon1",
            IdentifierTag: "Online.Item.Loadout.Combat_FreeLoadout.ContainerSlot.Weapon1",
            AssetId: -1397350467),
    ];
}
