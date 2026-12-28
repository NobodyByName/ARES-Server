using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-29.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch29Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-29.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/</c> (193 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch29Catalog
{
    /// <summary>All 25 loadout frame entries in batch 29.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch29Entry> Entries { get; } =
    [
        new("DA_Inventory_LF_Transport", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport", "ScriptImport:2d424f56313d27ae", null, null, null, 6, -21, null, null, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 16, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 4, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerItem_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerItem_Gadget", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Gadget,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 2, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerItem_Weapon1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerSlot_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerSlot_Gadget", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Gadget,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerSlot_Melee", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Melee,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerSlot_SafePocket", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Inventory_LF_Transport_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Inventory_LF_Transport_ContainerSlot_Weapon1", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1,Inventory.Structure.LoadoutFrame.Type.Transport,Online.Release.Base"),
        new("DA_Persistence_Inventory_LF_Transport", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.Item", -591389027, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Transport_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport_ContainerItem_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.Container.Armor", 2129766118, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Transport_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport_ContainerItem_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.Container.Backpack", 164826333, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Transport_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport_ContainerItem_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.Container.Belt", -556335631, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Transport_ContainerItem_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport_ContainerItem_Gadget", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.Container.Gadget", -545241760, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Transport_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.Container.Melee", -1328258283, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Transport_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.Container.SafePocket", 390629643, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Transport_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.Container.Weapon1", -2140017279, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Transport_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.ContainerSlot.Armor", -119691948, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Transport_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Transport/DA_Persistence_Inventory_LF_Transport_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Transport.ContainerSlot.Backpack", 1225596861, null, null, null, null, null, null, null),
    ];
}
