using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked <c>AllowedContainersQuery</c> definition from
/// <c>next-batch-inventory-loadoutframes-5.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch5TagQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string? AutoDescription);

/// <summary>
/// Verified cooked loadout frame item data asset extracted from
/// <c>next-batch-inventory-loadoutframes-5.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch5FrameDefinition(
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
/// <c>next-batch-inventory-loadoutframes-5.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch5ContainerItemDefinition(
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
/// <c>next-batch-inventory-loadoutframes-5.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch5ContainerSlotDefinition(
    string Name,
    string DataAssetPackage,
    InventoryLoadoutFramesBatch5TagQueryDefinition AllowedContainersQuery,
    int? DefaultContainerRef,
    string? DefaultContainerPath,
    int? PersistenceDataAssetRef,
    string? PersistenceDataAssetPath,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags);

/// <summary>
/// Verified cooked persistence data asset extracted from
/// <c>next-batch-inventory-loadoutframes-5.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch5PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Inventory loadout frames batch 5 (25 packages / 25 complete exports: 9 <c>Combat_T2</c>
/// persistence assets and 16 <c>Combat_T3_Aggressive</c> assets — 1 loadout frame, 8 container
/// items, and 7 container slots) extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640)
/// under <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c>. Unresolved import references and
/// absent fields remain explicitly <c>null</c>.
/// </summary>
public static class InventoryLoadoutFramesBatchFiveCatalog
{
    private const string CombatT2BasePath = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_T2/";
    private const string CombatT3AggressiveBasePath = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_T3_Aggressive/";

    /// <summary>The loadout frame data asset in batch 5 (1 entry).</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch5FrameDefinition> Frames { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 8 container item data assets in batch 5.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch5ContainerItemDefinition> ContainerItems { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Armor",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Armor",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Auxiliary",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Auxiliary",
            NumSlots: 2,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Backpack",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Backpack",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Belt",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Belt",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Melee",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Melee",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_SafePocket",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_SafePocket",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Weapon1",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Weapon1",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Weapon2",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Weapon2",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 7 container slot data assets in batch 5.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch5ContainerSlotDefinition> ContainerSlots { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Armor",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Armor",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Auxiliary",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Auxiliary",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: " ALL( Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive,\n Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary )"),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.Auxiliary",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Backpack",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Backpack",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Belt",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Belt",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Melee",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Melee",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_SafePocket",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_SafePocket",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Weapon1",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Weapon1",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 9 <c>Combat_T2</c> persistence data assets in batch 5.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch5PersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Weapon2",
            DataAssetPackage: $"{CombatT2BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerItem_Weapon2",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.Container.Weapon2",
            AssetId: 874940549),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Armor",
            DataAssetPackage: $"{CombatT2BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Armor",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.ContainerSlot.Armor",
            AssetId: -452616269),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Auxiliary",
            DataAssetPackage: $"{CombatT2BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Auxiliary",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.ContainerSlot.Auxiliary",
            AssetId: -1399416027),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Backpack",
            DataAssetPackage: $"{CombatT2BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Backpack",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.ContainerSlot.Backpack",
            AssetId: 1723187391),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Belt",
            DataAssetPackage: $"{CombatT2BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Belt",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.ContainerSlot.Belt",
            AssetId: 1459766980),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Melee",
            DataAssetPackage: $"{CombatT2BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Melee",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.ContainerSlot.Melee",
            AssetId: 213461731),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_SafePocket",
            DataAssetPackage: $"{CombatT2BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_SafePocket",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.ContainerSlot.SafePocket",
            AssetId: 1488174973),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Weapon1",
            DataAssetPackage: $"{CombatT2BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Weapon1",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.ContainerSlot.Weapon1",
            AssetId: -964635257),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Weapon2",
            DataAssetPackage: $"{CombatT2BasePath}DA_Persistence_Inventory_LF_Combat_T2_ContainerSlot_Weapon2",
            IdentifierTag: "Online.Item.Loadout.Combat_T2.ContainerSlot.Weapon2",
            AssetId: -531431256),
    ];
}
