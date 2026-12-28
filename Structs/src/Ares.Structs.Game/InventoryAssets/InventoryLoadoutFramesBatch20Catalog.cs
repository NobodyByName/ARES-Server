using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-20.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch20Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-20.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/</c> (418 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch20Catalog
{
    /// <summary>All 25 loadout frame entries in batch 20.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch20Entry> Entries { get; } =
    [
        new("DA_Inventory_LF_Raider02_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 18, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 6, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 2, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerItem_Weapon1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerItem_Weapon2", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerSlot_Melee", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Melee,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerSlot_SafePocket", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerSlot_Weapon1", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider02_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerSlot_Weapon2", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon2,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Inventory_LF_Raider_02", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider_02", "ScriptImport:2d424f56313d27ae", null, null, null, 7, -23, null, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
        new("DA_Persistence_Inventory_LF_Raider02", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.Item", -140762359, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerItem_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.Container.Armor", -441538728, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerItem_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.Container.Backpack", -1787034734, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerItem_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.Container.Belt", -92162265, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.Container.Melee", -487042564, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.Container.SafePocket", 133015196, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.Container.Weapon1", 63236990, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerItem_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.Container.Weapon2", 708676214, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.ContainerSlot.Armor", -2144802109, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.ContainerSlot.Backpack", 554150035, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.ContainerSlot.Belt", -372950412, null, null, null, null, null, null, null),
    ];
}
