using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked <c>AllowedContainersQuery</c> definition from
/// <c>next-batch-inventory-loadoutframes-7.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch7TagQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string? AutoDescription);

/// <summary>
/// Verified cooked inventory container item data asset extracted from
/// <c>next-batch-inventory-loadoutframes-7.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch7ContainerItemDefinition(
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
/// <c>next-batch-inventory-loadoutframes-7.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch7ContainerSlotDefinition(
    string Name,
    string DataAssetPackage,
    InventoryLoadoutFramesBatch7TagQueryDefinition AllowedContainersQuery,
    int? DefaultContainerRef,
    string? DefaultContainerPath,
    int? PersistenceDataAssetRef,
    string? PersistenceDataAssetPath,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags);

/// <summary>
/// Verified cooked persistence data asset extracted from
/// <c>next-batch-inventory-loadoutframes-7.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch7PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Inventory loadout frames batch 7 (25 packages / 25 complete exports under
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_T3_Flanking/</c>: 2 container
/// items, 8 container slots, and 15 persistence assets) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640). Unresolved import references and absent fields remain explicitly
/// <c>null</c>.
/// </summary>
public static class InventoryLoadoutFramesBatchSevenCatalog
{
    private const string BasePath = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_T3_Flanking/";

    /// <summary>All 2 container item data assets in batch 7.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch7ContainerItemDefinition> ContainerItems { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon1",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon2",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon2",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 8 container slot data assets in batch 7.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch7ContainerSlotDefinition> ContainerSlots { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Armor",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Armor",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Auxiliary",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Auxiliary",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                    "Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary",
                ],
                QueryTokenStream: [0, 1, 2, 2, 0, 1],
                AutoDescription: " ALL( Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking,\n Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary )"),
            DefaultContainerRef: null,
            DefaultContainerPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
                "Inventory.Structure.LoadoutFrame.ContainerSlot.Auxiliary",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Backpack",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Backpack",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Belt",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Belt",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Melee",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Melee",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_SafePocket",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_SafePocket",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Weapon1",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Weapon2",
            DataAssetPackage: $"{BasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Weapon2",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 15 persistence data assets in batch 7.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch7PersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.Item",
            AssetId: 12511734),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Armor",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Armor",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.Container.Armor",
            AssetId: -1234136827),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Auxiliary",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Auxiliary",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.Container.Auxiliary",
            AssetId: 997098278),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Backpack",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Backpack",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.Container.Backpack",
            AssetId: -778848173),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Belt",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Belt",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.Container.Belt",
            AssetId: -477387041),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Melee",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Melee",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.Container.Melee",
            AssetId: -61772393),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_SafePocket",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_SafePocket",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.Container.SafePocket",
            AssetId: 622605322),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon1",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon1",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.Container.Weapon1",
            AssetId: -682383645),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon2",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerItem_Weapon2",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.Container.Weapon2",
            AssetId: -481313555),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Armor",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Armor",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.ContainerSlot.Armor",
            AssetId: -1442723526),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Auxiliary",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Auxiliary",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.ContainerSlot.Auxiliary",
            AssetId: -88948473),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Backpack",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Backpack",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.ContainerSlot.Backpack",
            AssetId: 563889130),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Belt",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Belt",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.ContainerSlot.Belt",
            AssetId: -385432610),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Melee",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_Melee",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.ContainerSlot.Melee",
            AssetId: 1387650648),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_SafePocket",
            DataAssetPackage: $"{BasePath}DA_Persistence_Inventory_LF_Combat_T3_Flanking_ContainerSlot_SafePocket",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Flanking.ContainerSlot.SafePocket",
            AssetId: -92123513),
    ];
}
