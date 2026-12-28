using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-19.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch19Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-19.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/</c> and <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/</c> (443 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch19Catalog
{
    /// <summary>All 25 loadout frame entries in batch 19.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch19Entry> Entries { get; } =
    [
        new("DA_Inventory_LF_Raider01_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Inventory_LF_Raider01_ContainerItem_Weapon2", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2,Inventory.Structure.LoadoutFrame.Type.Raider01,Online.Release.Base"),
        new("DA_Inventory_LF_Raider01_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Inventory_LF_Raider01_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Raider01,Online.Release.Base"),
        new("DA_Inventory_LF_Raider01_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Inventory_LF_Raider01_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Raider01,Online.Release.Base"),
        new("DA_Inventory_LF_Raider01_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Inventory_LF_Raider01_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Raider01,Online.Release.Base"),
        new("DA_Inventory_LF_Raider01_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Inventory_LF_Raider01_ContainerSlot_Melee", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Melee,Inventory.Structure.LoadoutFrame.Type.Raider01,Online.Release.Base"),
        new("DA_Inventory_LF_Raider01_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Inventory_LF_Raider01_ContainerSlot_SafePocket", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket,Inventory.Structure.LoadoutFrame.Type.Raider01,Online.Release.Base"),
        new("DA_Inventory_LF_Raider01_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Inventory_LF_Raider01_ContainerSlot_Weapon1", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1,Inventory.Structure.LoadoutFrame.Type.Raider01,Online.Release.Base"),
        new("DA_Inventory_LF_Raider01_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Inventory_LF_Raider01_ContainerSlot_Weapon2", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon2,Inventory.Structure.LoadoutFrame.Type.Raider01,Online.Release.Base"),
        new("DA_Inventory_LF_Raider_01", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Inventory_LF_Raider_01", "ScriptImport:2d424f56313d27ae", null, null, null, 7, -23, null, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Raider01,Online.Release.Base"),
        new("DA_Persistence_Inventory_LF_Raider01", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.Item", 1566232021, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerItem_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.Container.Armor", 1862864628, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerItem_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.Container.Backpack", 707085701, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerItem_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.Container.Belt", 48591233, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.Container.Melee", 1621193574, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.Container.SafePocket", 1090010970, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.Container.Weapon1", -726767961, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerItem_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.Container.Weapon2", -461470305, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.ContainerSlot.Armor", 135833769, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.ContainerSlot.Backpack", -451505170, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.ContainerSlot.Belt", -1779768591, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.ContainerSlot.Melee", 44376610, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.ContainerSlot.SafePocket", 457412718, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.ContainerSlot.Weapon1", 1868802276, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_01/DA_Persistence_Inventory_LF_Raider01_ContainerSlot_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider01.ContainerSlot.Weapon2", 530062629, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Raider02_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Inventory_LF_Raider02_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Raider02,Online.Release.Base"),
    ];
}
