using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked container reference entry inside <c>DA_Inventory_LF_Defensive</c> in batch 9.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record LoadoutFrameBatchNineContainerRefDefinition(
    int Type,
    string? ContainerSlotDataAsset);

/// <summary>
/// Verified cooked loadout frame item definition extracted from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Defensive/</c> in batch 9.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record LoadoutFrameBatchNineFrameDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<LoadoutFrameBatchNineContainerRefDefinition> Containers,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked container item definition extracted from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Defensive/</c> in batch 9.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record LoadoutFrameBatchNineContainerItemDefinition(
    string PackagePath,
    string AssetName,
    int NumSlots,
    string? ContentSlotAsset,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked <c>AllowedContainersQuery</c> payload from a container slot asset in batch 9.
/// </summary>
public sealed record LoadoutFrameBatchNineContainerQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked container slot definition extracted from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Defensive/</c> in batch 9.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record LoadoutFrameBatchNineContainerSlotDefinition(
    string PackagePath,
    string AssetName,
    LoadoutFrameBatchNineContainerQueryDefinition AllowedContainersQuery,
    string? DefaultContainer,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence data for a loadout frame asset extracted from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Defensive/</c> in batch 9.
/// </summary>
public sealed record LoadoutFrameBatchNinePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified inventory loadout frame definitions (batch 9) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 25 <c>complete</c> exports under
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Defensive/</c>. Unresolved import references
/// remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatchNineCatalog
{
    private const string DefensiveBase = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Defensive/";
    private const string DefensiveTypeTag = "Inventory.Structure.LoadoutFrame.Type.Defensive";

    /// <summary>All 1 extracted loadout frame definition in batch 9.</summary>
    public static ImmutableArray<LoadoutFrameBatchNineFrameDefinition> Frames { get; } = [
        new(
            DefensiveBase + "DA_Inventory_LF_Defensive",
            "DA_Inventory_LF_Defensive",
            [
                new(2, null),
                new(3, null),
                new(6, null),
                new(7, null),
                new(8, null),
                new(9, null),
            ],
            null,
            ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.Item", DefensiveTypeTag, "Online.Release.Base"],
            2),
    ];

    /// <summary>All 7 extracted container item definitions in batch 9.</summary>
    public static ImmutableArray<LoadoutFrameBatchNineContainerItemDefinition> ContainerItems { get; } = [
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerItem_Armor", "DA_Inventory_LF_Defensive_ContainerItem_Armor", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Armor", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerItem_Backpack", "DA_Inventory_LF_Defensive_ContainerItem_Backpack", 12, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Backpack", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerItem_Belt", "DA_Inventory_LF_Defensive_ContainerItem_Belt", 6, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Belt", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerItem_Gadget", "DA_Inventory_LF_Defensive_ContainerItem_Gadget", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Gadget", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerItem_Melee", "DA_Inventory_LF_Defensive_ContainerItem_Melee", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Melee", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerItem_SafePocket", "DA_Inventory_LF_Defensive_ContainerItem_SafePocket", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerItem_Weapon1", "DA_Inventory_LF_Defensive_ContainerItem_Weapon1", 1, null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1", DefensiveTypeTag, "Online.Release.Base"], 2),
    ];

    /// <summary>All 7 extracted container slot definitions in batch 9.</summary>
    public static ImmutableArray<LoadoutFrameBatchNineContainerSlotDefinition> ContainerSlots { get; } = [
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerSlot_Armor", "DA_Inventory_LF_Defensive_ContainerSlot_Armor", new([DefensiveTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Armor"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Armor", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerSlot_Backpack", "DA_Inventory_LF_Defensive_ContainerSlot_Backpack", new([DefensiveTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Backpack"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerSlot_Belt", "DA_Inventory_LF_Defensive_ContainerSlot_Belt", new([DefensiveTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Belt"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Belt", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerSlot_Gadget", "DA_Inventory_LF_Defensive_ContainerSlot_Gadget", new([DefensiveTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Gadget"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Gadget", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerSlot_Melee", "DA_Inventory_LF_Defensive_ContainerSlot_Melee", new([DefensiveTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Melee"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Melee", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerSlot_SafePocket", "DA_Inventory_LF_Defensive_ContainerSlot_SafePocket", new([DefensiveTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket", DefensiveTypeTag, "Online.Release.Base"], 2),
        new(DefensiveBase + "DA_Inventory_LF_Defensive_ContainerSlot_Weapon1", "DA_Inventory_LF_Defensive_ContainerSlot_Weapon1", new([DefensiveTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1"], [0, 1, 2, 2, 0, 1]), null, null, ["Item.Flag.Unique", "Item.Flag.Persistent", "Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1", DefensiveTypeTag, "Online.Release.Base"], 2),
    ];

    /// <summary>All 10 extracted persistence definitions in batch 9.</summary>
    public static ImmutableArray<LoadoutFrameBatchNinePersistenceDefinition> PersistenceAssets { get; } = [
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive", "DA_Persistence_Inventory_LF_Defensive", "Online.Item.Loadout.Defensive.Item", -960125620),
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Armor", "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Armor", "Online.Item.Loadout.Defensive.Container.Armor", 372389825),
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Backpack", "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Backpack", "Online.Item.Loadout.Defensive.Container.Backpack", 997787584),
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Belt", "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Belt", "Online.Item.Loadout.Defensive.Container.Belt", 1514558783),
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Gadget", "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Gadget", "Online.Item.Loadout.Defensive.Container.Gadget", 927728497),
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Melee", "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Melee", "Online.Item.Loadout.Defensive.Container.Melee", 347232696),
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive_ContainerItem_SafePocket", "DA_Persistence_Inventory_LF_Defensive_ContainerItem_SafePocket", "Online.Item.Loadout.Defensive.Container.SafePocket", 521178632),
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Weapon1", "DA_Persistence_Inventory_LF_Defensive_ContainerItem_Weapon1", "Online.Item.Loadout.Defensive.Container.Weapon1", 1594334574),
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Armor", "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Armor", "Online.Item.Loadout.Defensive.ContainerSlot.Armor", -349718283),
        new(DefensiveBase + "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Backpack", "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Backpack", "Online.Item.Loadout.Defensive.ContainerSlot.Backpack", 1490539827),
    ];
}
