using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked <c>AllowedContainersQuery</c> definition from
/// <c>next-batch-inventory-loadoutframes-6.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch6TagQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string? AutoDescription);

/// <summary>
/// Verified cooked loadout frame item data asset extracted from
/// <c>next-batch-inventory-loadoutframes-6.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch6FrameDefinition(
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
/// <c>next-batch-inventory-loadoutframes-6.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch6ContainerItemDefinition(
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
/// <c>next-batch-inventory-loadoutframes-6.json</c>. Unresolved import references remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch6ContainerSlotDefinition(
    string Name,
    string DataAssetPackage,
    InventoryLoadoutFramesBatch6TagQueryDefinition AllowedContainersQuery,
    int? DefaultContainerRef,
    string? DefaultContainerPath,
    int? PersistenceDataAssetRef,
    string? PersistenceDataAssetPath,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags);

/// <summary>
/// Verified cooked persistence data asset extracted from
/// <c>next-batch-inventory-loadoutframes-6.json</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch6PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Inventory loadout frames batch 6 (25 packages / 25 complete exports: 18
/// <c>Combat_T3_Aggressive</c> assets — 1 container slot and 17 persistence assets — and 7
/// <c>Combat_T3_Flanking</c> assets — 1 loadout frame and 6 container items) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) under <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c>.
/// Unresolved import references and absent fields remain explicitly <c>null</c>.
/// </summary>
public static class InventoryLoadoutFramesBatchSixCatalog
{
    private const string CombatT3AggressiveBasePath = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_T3_Aggressive/";
    private const string CombatT3FlankingBasePath = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Combat/Combat_T3_Flanking/";

    /// <summary>The <c>Combat_T3_Flanking</c> loadout frame data asset in batch 6 (1 entry).</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch6FrameDefinition> Frames { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking",
            DataAssetPackage: $"{CombatT3FlankingBasePath}DA_Inventory_LF_Combat_T3_Flanking",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 6 <c>Combat_T3_Flanking</c> container item data assets in batch 6.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch6ContainerItemDefinition> ContainerItems { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Armor",
            DataAssetPackage: $"{CombatT3FlankingBasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Armor",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Auxiliary",
            DataAssetPackage: $"{CombatT3FlankingBasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Auxiliary",
            NumSlots: 3,
            ContentSlotAssetRef: null,
            ContentSlotAssetPath: null,
            PersistenceDataAssetRef: null,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            Tags:
            [
                "Item.Flag.Unique",
                "Item.Flag.Persistent",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
                "Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Backpack",
            DataAssetPackage: $"{CombatT3FlankingBasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Backpack",
            NumSlots: 20,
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Belt",
            DataAssetPackage: $"{CombatT3FlankingBasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Belt",
            NumSlots: 5,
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Melee",
            DataAssetPackage: $"{CombatT3FlankingBasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_Melee",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
        new(
            Name: "DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_SafePocket",
            DataAssetPackage: $"{CombatT3FlankingBasePath}DA_Inventory_LF_Combat_T3_Flanking_ContainerItem_SafePocket",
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
                "Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket",
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Flanking",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>The <c>Combat_T3_Aggressive</c> container slot data asset in batch 6 (1 entry).</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch6ContainerSlotDefinition> ContainerSlots { get; } =
    [
        new(
            Name: "DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Weapon2",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Weapon2",
            AllowedContainersQuery: new(
                TagDictionary:
                [
                    "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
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
                "Inventory.Structure.LoadoutFrame.Type.Combat_T3_Aggressive",
                "Online.Release.Base",
            ]),
    ];

    /// <summary>All 17 <c>Combat_T3_Aggressive</c> persistence data assets in batch 6.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch6PersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.Item",
            AssetId: -89981619),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Armor",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Armor",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.Container.Armor",
            AssetId: -1071655990),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Auxiliary",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Auxiliary",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.Container.Auxiliary",
            AssetId: 1583304067),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Backpack",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Backpack",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.Container.Backpack",
            AssetId: 1694398732),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Belt",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Belt",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.Container.Belt",
            AssetId: 1033916320),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Melee",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Melee",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.Container.Melee",
            AssetId: -1324415871),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_SafePocket",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_SafePocket",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.Container.SafePocket",
            AssetId: -431519544),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Weapon1",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Weapon1",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.Container.Weapon1",
            AssetId: -602102392),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Weapon2",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerItem_Weapon2",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.Container.Weapon2",
            AssetId: 969393157),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Armor",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Armor",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.ContainerSlot.Armor",
            AssetId: -1043144034),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Auxiliary",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Auxiliary",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.ContainerSlot.Auxiliary",
            AssetId: 327584912),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Backpack",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Backpack",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.ContainerSlot.Backpack",
            AssetId: 890005505),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Belt",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Belt",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.ContainerSlot.Belt",
            AssetId: 1966717441),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Melee",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Melee",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.ContainerSlot.Melee",
            AssetId: -1772888028),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_SafePocket",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_SafePocket",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.ContainerSlot.SafePocket",
            AssetId: 1381051701),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Weapon1",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Weapon1",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.ContainerSlot.Weapon1",
            AssetId: -502457539),
        new(
            Name: "DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Weapon2",
            DataAssetPackage: $"{CombatT3AggressiveBasePath}DA_Persistence_Inventory_LF_Combat_T3_Aggressive_ContainerSlot_Weapon2",
            IdentifierTag: "Online.Item.Loadout.Combat_T3_Aggressive.ContainerSlot.Weapon2",
            AssetId: -427223281),
    ];
}
