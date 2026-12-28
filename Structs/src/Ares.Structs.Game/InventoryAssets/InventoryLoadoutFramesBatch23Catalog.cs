using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-23.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch23Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-23.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/</c> and <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/</c> (343 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch23Catalog
{
    /// <summary>All 25 loadout frame entries in batch 23.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch23Entry> Entries { get; } =
    [
        new("DA_Persistence_Inventory_LF_Raider04_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerItem_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.Container.Armor", -1509746014, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerItem_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.Container.Backpack", 1607578113, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerItem_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.Container.Belt", -1188582677, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.Container.Melee", -554598184, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.Container.SafePocket", -855189248, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.Container.Weapon1", -1719992727, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerItem_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.Container.Weapon2", -1554681840, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.ContainerSlot.Armor", -664777054, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.ContainerSlot.Backpack", -250309798, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.ContainerSlot.Belt", 1837781043, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.ContainerSlot.Melee", -1231864196, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.ContainerSlot.SafePocket", 1356345166, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.ContainerSlot.Weapon1", 1333258560, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04_ContainerSlot_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.ContainerSlot.Weapon2", 374660481, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Rookie", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie", "ScriptImport:2d424f56313d27ae", null, null, null, 6, -21, null, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 12, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 4, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerItem_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerItem_Gadget", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Gadget,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 3, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerItem_Weapon1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerItem_Weapon2", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
    ];
}
