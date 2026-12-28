using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-17.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch17Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-17.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/</c> and <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/</c> (493 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch17Catalog
{
    /// <summary>All 25 loadout frame entries in batch 17.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch17Entry> Entries { get; } =
    [
        new("DA_Persistence_Inventory_LF_Medic_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerItem_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.Container.Armor", 79414042, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerItem_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.Container.Backpack", -894400556, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerItem_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.Container.Belt", -248857798, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerItem_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerItem_Gadget", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.Container.Gadget", 1435250577, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.Container.Melee", -428021115, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.Container.SafePocket", 667102115, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.Container.Weapon1", -2075359538, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.ContainerSlot.Armor", 1772514935, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.ContainerSlot.Backpack", 253259076, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.ContainerSlot.Belt", -949153946, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerSlot_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerSlot_Gadget", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.ContainerSlot.Gadget", 288053018, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.ContainerSlot.Melee", 1606341178, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.ContainerSlot.SafePocket", -1976323623, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Medic_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.ContainerSlot.Weapon1", 1349034416, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Mobility", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility", "ScriptImport:2d424f56313d27ae", null, null, null, 6, -21, null, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 9, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 4, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerItem_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerItem_Gadget", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Gadget,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerItem_Weapon1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
        new("DA_Inventory_LF_Mobility_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Mobility/DA_Inventory_LF_Mobility_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Mobility,Online.Release.Base"),
    ];
}
