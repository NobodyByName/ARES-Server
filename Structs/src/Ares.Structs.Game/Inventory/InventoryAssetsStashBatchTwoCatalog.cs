using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Inventory_StashContainer_*</c> asset in inventory stash
/// batch 2. Unresolved <c>ContentSlotAsset</c> and <c>PersistenceDataAsset</c> import references
/// remain explicitly <c>null</c>.
/// </summary>
public sealed record InventoryAssetsStashBatch2ContainerDefinition(
    string Name,
    string DataAssetPackage,
    int? NumSlots,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability,
    string? ContentSlotAssetPath,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a <c>DA_Persistence_*StashContainer_*</c> asset in inventory stash
/// batch 2.
/// </summary>
public sealed record InventoryAssetsStashBatch2PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Inventory stash container and persistence definitions (batch 2, 25 packages / 25 <c>complete</c>
/// exports) extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/InventoryAssets/Stash/</c>. Unresolved imports remain explicitly <c>null</c>.
/// </summary>
public static class InventoryAssetsStashBatchTwoCatalog
{
    /// <summary>All 9 <c>StashContainer</c> definitions (<c>T04</c>–<c>T12</c>) in inventory stash batch 2.</summary>
    public static ImmutableArray<InventoryAssetsStashBatch2ContainerDefinition> StashContainers { get; } =
    [
        new(
            Name: "DA_Inventory_StashContainer_T04",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T04",
            NumSlots: 136,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T05",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T05",
            NumSlots: 160,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T06",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T06",
            NumSlots: 184,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T07",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T07",
            NumSlots: 208,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T08",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T08",
            NumSlots: 232,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T09",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T09",
            NumSlots: 256,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T10",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T10",
            NumSlots: 280,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T11",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T11",
            NumSlots: 304,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T12",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T12",
            NumSlots: 328,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
    ];

    /// <summary>All 6 <c>BonusStashContainer</c> persistence definitions (<c>T0</c>–<c>T5</c>) in inventory stash batch 2.</summary>
    public static ImmutableArray<InventoryAssetsStashBatch2PersistenceDefinition> BonusStashPersistence { get; } =
    [
        new(
            Name: "DA_Persistence_BonusStashContainer_T0",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_BonusStashContainer_T0",
            IdentifierTag: "Online.Item.Inventory.BonusStashContainer.T0",
            AssetId: 54581186),
        new(
            Name: "DA_Persistence_BonusStashContainer_T1",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_BonusStashContainer_T1",
            IdentifierTag: "Online.Item.Inventory.BonusStashContainer.T1",
            AssetId: -379442490),
        new(
            Name: "DA_Persistence_BonusStashContainer_T2",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_BonusStashContainer_T2",
            IdentifierTag: "Online.Item.Inventory.BonusStashContainer.T2",
            AssetId: -1966427791),
        new(
            Name: "DA_Persistence_BonusStashContainer_T3",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_BonusStashContainer_T3",
            IdentifierTag: "Online.Item.Inventory.BonusStashContainer.T3",
            AssetId: 935293732),
        new(
            Name: "DA_Persistence_BonusStashContainer_T4",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_BonusStashContainer_T4",
            IdentifierTag: "Online.Item.Inventory.BonusStashContainer.T4",
            AssetId: -1773924766),
        new(
            Name: "DA_Persistence_BonusStashContainer_T5",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_BonusStashContainer_T5",
            IdentifierTag: "Online.Item.Inventory.BonusStashContainer.T5",
            AssetId: 282172005),
    ];

    /// <summary>All 5 <c>ExpeditionStashContainer</c> persistence definitions (<c>T01</c>–<c>T05</c>) in inventory stash batch 2.</summary>
    public static ImmutableArray<InventoryAssetsStashBatch2PersistenceDefinition> ExpeditionStashPersistence { get; } =
    [
        new(
            Name: "DA_Persistence_ExpeditionStashContainer_T01",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_ExpeditionStashContainer_T01",
            IdentifierTag: "Online.Item.Inventory.ExpeditionStashContainer.T1",
            AssetId: -2018598597),
        new(
            Name: "DA_Persistence_ExpeditionStashContainer_T02",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_ExpeditionStashContainer_T02",
            IdentifierTag: "Online.Item.Inventory.ExpeditionStashContainer.T2",
            AssetId: -1314674456),
        new(
            Name: "DA_Persistence_ExpeditionStashContainer_T03",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_ExpeditionStashContainer_T03",
            IdentifierTag: "Online.Item.Inventory.ExpeditionStashContainer.T3",
            AssetId: 365599956),
        new(
            Name: "DA_Persistence_ExpeditionStashContainer_T04",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_ExpeditionStashContainer_T04",
            IdentifierTag: "Online.Item.Inventory.ExpeditionStashContainer.T4",
            AssetId: -250016123),
        new(
            Name: "DA_Persistence_ExpeditionStashContainer_T05",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_ExpeditionStashContainer_T05",
            IdentifierTag: "Online.Item.Inventory.ExpeditionStashContainer.T5",
            AssetId: 678297130),
    ];

    /// <summary>All 5 <c>SecretStashContainer</c> persistence definitions (<c>T0</c>, <c>T1</c>, <c>T10</c>, <c>T2</c>, <c>T3</c>) in inventory stash batch 2.</summary>
    public static ImmutableArray<InventoryAssetsStashBatch2PersistenceDefinition> SecretStashPersistence { get; } =
    [
        new(
            Name: "DA_Persistence_SecretStashContainer_T0",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T0",
            IdentifierTag: "Online.Item.Inventory.SecretStashContainer.T0",
            AssetId: -627920101),
        new(
            Name: "DA_Persistence_SecretStashContainer_T1",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T1",
            IdentifierTag: "Online.Item.Inventory.SecretStashContainer.T1",
            AssetId: 546658969),
        new(
            Name: "DA_Persistence_SecretStashContainer_T10",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T10",
            IdentifierTag: "Online.Item.Inventory.SecretStashContainer.T10",
            AssetId: -515738777),
        new(
            Name: "DA_Persistence_SecretStashContainer_T2",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T2",
            IdentifierTag: "Online.Item.Inventory.SecretStashContainer.T2",
            AssetId: -669280345),
        new(
            Name: "DA_Persistence_SecretStashContainer_T3",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T3",
            IdentifierTag: "Online.Item.Inventory.SecretStashContainer.T3",
            AssetId: 151269142),
    ];
}
