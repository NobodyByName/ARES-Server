using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a <c>DA_Inventory_*StashContainer_*</c> asset in inventory stash
/// batch 1. Unresolved <c>ContentSlotAsset</c> / <c>PersistenceDataAsset</c> imports and absent
/// <c>NumSlots</c> fields (on <c>T0</c>) remain explicitly <c>null</c>.
/// </summary>
public sealed record InventoryAssetsStashBatch1Definition(
    string Name,
    string DataAssetPackage,
    int? NumSlots,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability,
    string? ContentSlotAssetPath,
    string? PersistenceDataAssetPath);

/// <summary>
/// Inventory stash container definitions (batch 1, 25 packages / 25 <c>complete</c> exports)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/InventoryAssets/Stash/</c>. Unresolved imports and absent fields remain
/// explicitly <c>null</c>.
/// </summary>
public static class InventoryAssetsStashBatchOneCatalog
{
    /// <summary><c>DA_Inventory_BonusStashContainer_T0</c>.</summary>
    public static InventoryAssetsStashBatch1Definition BonusStashT0 { get; } = new(
        Name: "DA_Inventory_BonusStashContainer_T0",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_BonusStashContainer_T0",
        NumSlots: null,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Bonus",
            "Online.Release.1.26",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_BonusStashContainer_T1</c>.</summary>
    public static InventoryAssetsStashBatch1Definition BonusStashT1 { get; } = new(
        Name: "DA_Inventory_BonusStashContainer_T1",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_BonusStashContainer_T1",
        NumSlots: 12,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Bonus",
            "Online.Release.1.26",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_BonusStashContainer_T2</c> (verbatim tag order from cooked asset).</summary>
    public static InventoryAssetsStashBatch1Definition BonusStashT2 { get; } = new(
        Name: "DA_Inventory_BonusStashContainer_T2",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_BonusStashContainer_T2",
        NumSlots: 24,
        Tags: [
            "Item.Flag.Unique",
            "Online.Release.1.26",
            "Inventory.Structure.StashContainer.Bonus",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_BonusStashContainer_T3</c>.</summary>
    public static InventoryAssetsStashBatch1Definition BonusStashT3 { get; } = new(
        Name: "DA_Inventory_BonusStashContainer_T3",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_BonusStashContainer_T3",
        NumSlots: 36,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Bonus",
            "Online.Release.1.26",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_BonusStashContainer_T4</c>.</summary>
    public static InventoryAssetsStashBatch1Definition BonusStashT4 { get; } = new(
        Name: "DA_Inventory_BonusStashContainer_T4",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_BonusStashContainer_T4",
        NumSlots: 48,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Bonus",
            "Online.Release.1.26",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_BonusStashContainer_T5</c>.</summary>
    public static InventoryAssetsStashBatch1Definition BonusStashT5 { get; } = new(
        Name: "DA_Inventory_BonusStashContainer_T5",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_BonusStashContainer_T5",
        NumSlots: 60,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Bonus",
            "Online.Release.1.26",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_ExpeditionStashContainer_T01</c>.</summary>
    public static InventoryAssetsStashBatch1Definition ExpeditionStashT01 { get; } = new(
        Name: "DA_Inventory_ExpeditionStashContainer_T01",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_ExpeditionStashContainer_T01",
        NumSlots: 12,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Expedition",
            "Online.Release.1.7",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_ExpeditionStashContainer_T02</c>.</summary>
    public static InventoryAssetsStashBatch1Definition ExpeditionStashT02 { get; } = new(
        Name: "DA_Inventory_ExpeditionStashContainer_T02",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_ExpeditionStashContainer_T02",
        NumSlots: 24,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Expedition",
            "Online.Release.1.7",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_ExpeditionStashContainer_T03</c>.</summary>
    public static InventoryAssetsStashBatch1Definition ExpeditionStashT03 { get; } = new(
        Name: "DA_Inventory_ExpeditionStashContainer_T03",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_ExpeditionStashContainer_T03",
        NumSlots: 36,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Expedition",
            "Online.Release.1.7",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_ExpeditionStashContainer_T04</c>.</summary>
    public static InventoryAssetsStashBatch1Definition ExpeditionStashT04 { get; } = new(
        Name: "DA_Inventory_ExpeditionStashContainer_T04",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_ExpeditionStashContainer_T04",
        NumSlots: 48,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Expedition",
            "Online.Release.1.7",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Inventory_ExpeditionStashContainer_T05</c>.</summary>
    public static InventoryAssetsStashBatch1Definition ExpeditionStashT05 { get; } = new(
        Name: "DA_Inventory_ExpeditionStashContainer_T05",
        DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_ExpeditionStashContainer_T05",
        NumSlots: 60,
        Tags: [
            "Item.Flag.Unique",
            "Inventory.Structure.StashContainer.Expedition",
            "Online.Release.1.7",
        ],
        DevelopmentAvailability: 2,
        ContentSlotAssetPath: null,
        PersistenceDataAssetPath: null);

    private static readonly ImmutableArray<string> s_secretStashTags =
    [
        "Item.Flag.Unique",
        "Online.Release.1.26",
        "Inventory.Structure.StashContainer.Secret",
    ];

    /// <summary>All 6 <c>BonusStashContainer</c> definitions in inventory stash batch 1.</summary>
    public static ImmutableArray<InventoryAssetsStashBatch1Definition> BonusStashContainers { get; } =
    [
        BonusStashT0,
        BonusStashT1,
        BonusStashT2,
        BonusStashT3,
        BonusStashT4,
        BonusStashT5,
    ];

    /// <summary>All 5 <c>ExpeditionStashContainer</c> definitions in inventory stash batch 1.</summary>
    public static ImmutableArray<InventoryAssetsStashBatch1Definition> ExpeditionStashContainers { get; } =
    [
        ExpeditionStashT01,
        ExpeditionStashT02,
        ExpeditionStashT03,
        ExpeditionStashT04,
        ExpeditionStashT05,
    ];

    /// <summary>All 11 <c>SecretStashContainer</c> definitions (<c>T0</c>–<c>T10</c>) in inventory stash batch 1.</summary>
    public static ImmutableArray<InventoryAssetsStashBatch1Definition> SecretStashContainers { get; } =
    [
        new("DA_Inventory_SecretStashContainer_T0", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T0", null, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T1", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T1", 1, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T10", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T10", 10, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T2", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T2", 2, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T3", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T3", 3, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T4", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T4", 4, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T5", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T5", 5, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T6", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T6", 6, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T7", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T7", 7, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T8", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T8", 8, s_secretStashTags, 2, null, null),
        new("DA_Inventory_SecretStashContainer_T9", "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_SecretStashContainer_T9", 9, s_secretStashTags, 2, null, null),
    ];

    /// <summary>All 3 <c>StashContainer</c> definitions (<c>T01</c>–<c>T03</c>) in inventory stash batch 1.</summary>
    public static ImmutableArray<InventoryAssetsStashBatch1Definition> StashContainers { get; } =
    [
        new(
            Name: "DA_Inventory_StashContainer_T01",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T01",
            NumSlots: 64,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T02",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T02",
            NumSlots: 88,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
        new(
            Name: "DA_Inventory_StashContainer_T03",
            DataAssetPackage: "/Game/Pioneer/InventoryAssets/Stash/DA_Inventory_StashContainer_T03",
            NumSlots: 112,
            Tags: ["Item.Flag.Unique", "Inventory.Structure.StashContainer", "Online.Release.Base"],
            DevelopmentAvailability: 2,
            ContentSlotAssetPath: null,
            PersistenceDataAssetPath: null),
    ];
}
