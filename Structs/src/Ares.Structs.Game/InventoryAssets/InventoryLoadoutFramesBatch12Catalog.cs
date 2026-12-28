using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-12.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch12Entry(
    string Name,
    string PackagePath,
    string ClassId,
    string? IdentifierTagName,
    int? AssetId,
    int? NumSlots,
    int? ContainerCount,
    int? PersistenceDataAssetImport,
    int? ContentSlotAssetImport,
    int? DefaultContainerImport,
    int? DevelopmentAvailability,
    string? TagsCsv);

/// <summary>
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-12.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c> (11 <c>Looting_T1</c> persistence, 1 <c>Looting_T2</c> frame, 8 <c>ContainerItem</c>, 5 <c>ContainerSlot</c>; 618 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch12Catalog
{
    /// <summary>All 25 loadout frame entries in batch 12.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch12Entry> Entries { get; } =
    [
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.Container.Melee", -1989158897, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.Container.SafePocket", 634916076, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.Container.Weapon1", -1449979565, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerItem_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.Container.Weapon2", 1833604446, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.ContainerSlot.Armor", 2135242484, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.ContainerSlot.Backpack", -1351184816, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.ContainerSlot.Belt", 411623810, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.ContainerSlot.Melee", -206583984, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.ContainerSlot.SafePocket", 591271901, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.ContainerSlot.Weapon1", 1638597279, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T1/DA_Persistence_Inventory_LF_Looting_T1_ContainerSlot_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T1.ContainerSlot.Weapon2", 713048728, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Looting_T2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2", "ScriptImport:2d424f56313d27ae", null, null, null, 8, -25, null, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerItem_Auxiliary", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerItem_Auxiliary", "ScriptImport:25d3f0d36bf08132", null, null, 3, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base,Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary"),
        new("DA_Inventory_LF_Looting_T2_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 22, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 4, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 2, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerItem_Weapon1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerItem_Weapon2", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerSlot_Auxiliary", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerSlot_Auxiliary", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base,Inventory.Structure.LoadoutFrame.ContainerSlot.Auxiliary"),
        new("DA_Inventory_LF_Looting_T2_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerSlot_Melee", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Melee,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
    ];
}
