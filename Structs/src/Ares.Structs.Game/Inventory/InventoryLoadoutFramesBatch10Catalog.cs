using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified persistence identifier entry extracted from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c> in batch 10.
/// </summary>
public sealed record InventoryLoadoutFramesBatch10PersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Container slot binding entry from <c>DA_Inventory_LF_Looting_FreeLoadout</c>.
/// Unresolved <c>ContainerSlotDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch10ContainerBinding(
    int Type,
    string? ContainerSlotDataAsset);

/// <summary>
/// Verified loadout frame item asset extracted from <c>DA_Inventory_LF_Looting_FreeLoadout</c> in batch 10.
/// Unresolved import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch10LoadoutFrameItemEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    ImmutableArray<InventoryLoadoutFramesBatch10ContainerBinding> Containers,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified container item asset extracted from <c>DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_*</c> in batch 10.
/// Unresolved import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch10ContainerItemEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    int NumSlots,
    string? ContentSlotAsset,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Decoded <c>AllowedContainersQuery</c> payload from <c>DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_*</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch10AllowedContainersQuery(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified container slot asset extracted from <c>DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_*</c> in batch 10.
/// Unresolved import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record InventoryLoadoutFramesBatch10ContainerSlotEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    InventoryLoadoutFramesBatch10AllowedContainersQuery AllowedContainersQuery,
    string? DefaultContainer,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Extracted inventory loadout frame definitions (batch 10: 25 packages / 25 <c>complete</c> exports from
/// <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c>; 668 remaining of 940) from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Unresolved import refs and absent fields remain explicitly <c>null</c>.
/// </summary>
public static class InventoryLoadoutFramesBatch10Catalog
{
    private const string FlagUnique = "Item.Flag.Unique";
    private const string FlagPersistent = "Item.Flag.Persistent";
    private const string ReleaseBase = "Online.Release.Base";
    private const string FreeLoadoutTypeTag = "Inventory.Structure.LoadoutFrame.Type.Looting_FreeLoadout";
    private const string FreeLoadoutRoot = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_FreeLoadout/";
    private const string DefensiveRoot = "/Game/Pioneer/InventoryAssets/LoadoutFrames/Defensive/";

    private static readonly ImmutableArray<int> s_sharedQueryTokenStream = ImmutableArray.Create(0, 1, 2, 2, 0, 1);

    /// <summary>All 12 decoded persistence entries in batch 10 (5 Defensive slots + 7 Looting_FreeLoadout assets).</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch10PersistenceEntry> PersistenceEntries { get; } = ImmutableArray.Create<InventoryLoadoutFramesBatch10PersistenceEntry>(
        new("DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Belt", DefensiveRoot + "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Belt", 24, "Online.Item.Loadout.Defensive.ContainerSlot.Belt", 1129923159),
        new("DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Gadget", DefensiveRoot + "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Gadget", 24, "Online.Item.Loadout.Defensive.ContainerSlot.Gadget", -119273512),
        new("DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Melee", DefensiveRoot + "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Melee", 24, "Online.Item.Loadout.Defensive.ContainerSlot.Melee", 1968366773),
        new("DA_Persistence_Inventory_LF_Defensive_ContainerSlot_SafePocket", DefensiveRoot + "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_SafePocket", 24, "Online.Item.Loadout.Defensive.ContainerSlot.SafePocket", -1356651917),
        new("DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Weapon1", DefensiveRoot + "DA_Persistence_Inventory_LF_Defensive_ContainerSlot_Weapon1", 24, "Online.Item.Loadout.Defensive.ContainerSlot.Weapon1", -1129262472),
        new("DA_Persistence_Inventory_LF_Looting_FreeLoadout", FreeLoadoutRoot + "DA_Persistence_Inventory_LF_Looting_FreeLoadout", 24, "Online.Item.Loadout.Looting_FreeLoadout.Item", -344103425),
        new("DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Armor", FreeLoadoutRoot + "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Armor", 24, "Online.Item.Loadout.Looting_FreeLoadout.Container.Armor", -1226397626),
        new("DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Backpack", FreeLoadoutRoot + "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Backpack", 24, "Online.Item.Loadout.Looting_FreeLoadout.Container.Backpack", -248702078),
        new("DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Belt", FreeLoadoutRoot + "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Belt", 24, "Online.Item.Loadout.Looting_FreeLoadout.Container.Belt", -762891989),
        new("DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Melee", FreeLoadoutRoot + "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Melee", 24, "Online.Item.Loadout.Looting_FreeLoadout.Container.Melee", 1182756597),
        new("DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Weapon1", FreeLoadoutRoot + "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Weapon1", 24, "Online.Item.Loadout.Looting_FreeLoadout.Container.Weapon1", 1147042865),
        new("DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Weapon2", FreeLoadoutRoot + "DA_Persistence_Inventory_LF_Looting_FreeLoadout_ContainerItem_Weapon2", 24, "Online.Item.Loadout.Looting_FreeLoadout.Container.Weapon2", -1573505189)
    );

    /// <summary>The 1 decoded loadout frame item entry in batch 10.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch10LoadoutFrameItemEntry> LoadoutFrameItemEntries { get; } = ImmutableArray.Create<InventoryLoadoutFramesBatch10LoadoutFrameItemEntry>(
        item: new(
            "DA_Inventory_LF_Looting_FreeLoadout",
            FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout",
            105,
            ImmutableArray.Create<InventoryLoadoutFramesBatch10ContainerBinding>(
                new(2, null),
                new(3, null),
                new(4, null),
                new(6, null),
                new(7, null),
                new(9, null)),
            null,
            ImmutableArray.Create(
                FlagUnique,
                FlagPersistent,
                "Inventory.Structure.LoadoutFrame.Item",
                FreeLoadoutTypeTag,
                ReleaseBase),
            2));

    /// <summary>All 6 decoded container item entries in batch 10.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch10ContainerItemEntry> ContainerItemEntries { get; } = ImmutableArray.Create<InventoryLoadoutFramesBatch10ContainerItemEntry>(
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Armor", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Armor", 67, 1, null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerItem.Armor", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Backpack", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Backpack", 67, 14, null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerItem.Backpack", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Belt", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Belt", 67, 4, null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerItem.Belt", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Melee", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Melee", 67, 1, null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerItem.Melee", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Weapon1", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Weapon1", 67, 1, null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Weapon2", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerItem_Weapon2", 67, 1, null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2", FreeLoadoutTypeTag, ReleaseBase), 2)
    );

    /// <summary>All 6 decoded container slot entries in batch 10.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch10ContainerSlotEntry> ContainerSlotEntries { get; } = ImmutableArray.Create<InventoryLoadoutFramesBatch10ContainerSlotEntry>(
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Armor", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Armor", 99, new(ImmutableArray.Create(FreeLoadoutTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Armor"), s_sharedQueryTokenStream), null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerSlot.Armor", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Backpack", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Backpack", 99, new(ImmutableArray.Create(FreeLoadoutTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Backpack"), s_sharedQueryTokenStream), null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Belt", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Belt", 99, new(ImmutableArray.Create(FreeLoadoutTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Belt"), s_sharedQueryTokenStream), null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerSlot.Belt", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Melee", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Melee", 99, new(ImmutableArray.Create(FreeLoadoutTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Melee"), s_sharedQueryTokenStream), null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerSlot.Melee", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Weapon1", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Weapon1", 99, new(ImmutableArray.Create(FreeLoadoutTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1"), s_sharedQueryTokenStream), null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1", FreeLoadoutTypeTag, ReleaseBase), 2),
        new("DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Weapon2", FreeLoadoutRoot + "DA_Inventory_LF_Looting_FreeLoadout_ContainerSlot_Weapon2", 99, new(ImmutableArray.Create(FreeLoadoutTypeTag, "Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2"), s_sharedQueryTokenStream), null, null, ImmutableArray.Create(FlagUnique, FlagPersistent, "Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon2", FreeLoadoutTypeTag, ReleaseBase), 2)
    );
}
