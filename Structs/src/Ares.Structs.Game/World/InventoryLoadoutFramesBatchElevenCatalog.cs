using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked container reference entry inside <c>DA_Inventory_LF_Looting_T1</c> in batch 11.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record LoadoutFrameBatchElevenContainerRefDefinition(
    int Type,
    string? ContainerSlotDataAsset);

/// <summary>
/// Verified cooked loadout frame item definition extracted from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c> in batch 11.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record LoadoutFrameBatchElevenFrameDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<LoadoutFrameBatchElevenContainerRefDefinition> Containers,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked container item definition extracted from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c> in batch 11.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record LoadoutFrameBatchElevenContainerItemDefinition(
    string PackagePath,
    string AssetName,
    int NumSlots,
    string? ContentSlotAsset,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked <c>AllowedContainersQuery</c> payload from a container slot asset in batch 11.
/// </summary>
public sealed record LoadoutFrameBatchElevenContainerQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked container slot definition extracted from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c> in batch 11.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record LoadoutFrameBatchElevenContainerSlotDefinition(
    string PackagePath,
    string AssetName,
    LoadoutFrameBatchElevenContainerQueryDefinition AllowedContainersQuery,
    string? DefaultContainer,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence data for a loadout frame asset extracted from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c> in batch 11.
/// </summary>
public sealed record LoadoutFrameBatchElevenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified inventory loadout frame definitions (batch 11) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 25 <c>complete</c> exports under
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c>. Unresolved import references
/// remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatchElevenCatalog
{
    /// <summary>All 1 extracted loadout frame definition in batch 11.</summary>
    public static ImmutableArray<LoadoutFrameBatchElevenFrameDefinition> Frames { get; } = [
        new(
            "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1",
            "DA_Inventory_LF_Looting_T1",
            [
                new(2, null),
                new(3, null),
                new(4, null),
                new(6, null),
                new(7, null),
                new(9, null),
                new(8, null),
            ],
            null,
            ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.Item", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"],
            2),
    ];

    /// <summary>All 7 extracted container item definitions in batch 11.</summary>
    public static ImmutableArray<LoadoutFrameBatchElevenContainerItemDefinition> ContainerItems { get; } = [
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerItem_Armor", "DA_Inventory_LF_Looting_T1_ContainerItem_Armor", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Armor", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerItem_Backpack", "DA_Inventory_LF_Looting_T1_ContainerItem_Backpack", 18, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Backpack", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerItem_Belt", "DA_Inventory_LF_Looting_T1_ContainerItem_Belt", 4, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Belt", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerItem_Melee", "DA_Inventory_LF_Looting_T1_ContainerItem_Melee", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Melee", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerItem_SafePocket", "DA_Inventory_LF_Looting_T1_ContainerItem_SafePocket", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerItem_Weapon1", "DA_Inventory_LF_Looting_T1_ContainerItem_Weapon1", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerItem_Weapon2", "DA_Inventory_LF_Looting_T1_ContainerItem_Weapon2", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
    ];

    /// <summary>All 7 extracted container slot definitions in batch 11.</summary>
    public static ImmutableArray<LoadoutFrameBatchElevenContainerSlotDefinition> ContainerSlots { get; } = [
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerSlot_Armor", "DA_Inventory_LF_Looting_T1_ContainerSlot_Armor", new(["Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Inventory.Structure.LoadoutFrame.ContainerItem.Armor"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Armor", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerSlot_Backpack", "DA_Inventory_LF_Looting_T1_ContainerSlot_Backpack", new(["Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Inventory.Structure.LoadoutFrame.ContainerItem.Backpack"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerSlot_Belt", "DA_Inventory_LF_Looting_T1_ContainerSlot_Belt", new(["Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Inventory.Structure.LoadoutFrame.ContainerItem.Belt"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Belt", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerSlot_Melee", "DA_Inventory_LF_Looting_T1_ContainerSlot_Melee", new(["Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Inventory.Structure.LoadoutFrame.ContainerItem.Melee"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Melee", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerSlot_SafePocket", "DA_Inventory_LF_Looting_T1_ContainerSlot_SafePocket", new(["Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerSlot_Weapon1", "DA_Inventory_LF_Looting_T1_ContainerSlot_Weapon1", new(["Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Inventory_LF_Looting_T1_ContainerSlot_Weapon2", "DA_Inventory_LF_Looting_T1_ContainerSlot_Weapon2", new(["Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon2", "Inventory.Structure.LoadoutFrame.Type.Looting_T1", "Online.Release.Base"], 2),
    ];

    /// <summary>All 10 extracted persistence definitions in batch 11.</summary>
    public static ImmutableArray<LoadoutFrameBatchElevenPersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_FreeLoadout/DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Armor", "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Armor", "Online.Item.Loadout.Looting_FreeLoadout.ContainerSlot.Armor", 2040446547),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_FreeLoadout/DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Backpack", "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Backpack", "Online.Item.Loadout.Looting_FreeLoadout.ContainerSlot.Backpack", -958796171),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_FreeLoadout/DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Belt", "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Belt", "Online.Item.Loadout.Looting_FreeLoadout.ContainerSlot.Belt", 1126817659),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_FreeLoadout/DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Melee", "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Melee", "Online.Item.Loadout.Looting_FreeLoadout.ContainerSlot.Melee", -1134924405),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_FreeLoadout/DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Weapon1", "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Weapon1", "Online.Item.Loadout.Looting_FreeLoadout.ContainerSlot.Weapon1", -1990983588),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_FreeLoadout/DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Weapon2", "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Weapon2", "Online.Item.Loadout.Looting_FreeLoadout.ContainerSlot.Weapon2", 1789913677),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1", "DA_Persistence_Inventory_LF_Looting_T1", "Online.Item.Loadout.Looting_T1.Item", -448345380),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Armor", "DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Armor", "Online.Item.Loadout.Looting_T1.Container.Armor", 184018578),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Backpack", "DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Backpack", "Online.Item.Loadout.Looting_T1.Container.Backpack", 202906145),
        new("/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Belt", "DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Belt", "Online.Item.Loadout.Looting_T1.Container.Belt", 1454995512),
    ];
}
