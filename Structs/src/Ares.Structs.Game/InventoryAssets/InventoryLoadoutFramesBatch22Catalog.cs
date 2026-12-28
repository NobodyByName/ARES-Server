using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-22.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch22Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-22.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/</c> and <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/</c> (368 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch22Catalog
{
    /// <summary>All 25 loadout frame entries in batch 22.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch22Entry> Entries { get; } =
    [
        new("DA_Persistence_Inventory_LF_Raider03_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.Container.Weapon1", -926472631, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerItem_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.Container.Weapon2", 771048769, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.ContainerSlot.Armor", 316624680, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.ContainerSlot.Backpack", 1661767536, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.ContainerSlot.Belt", 1860171114, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.ContainerSlot.Melee", 1487115454, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.ContainerSlot.SafePocket", 988684217, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.ContainerSlot.Weapon1", 1284133896, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerSlot_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.ContainerSlot.Weapon2", -916654694, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Raider04_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 24, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 8, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 3, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerItem_Weapon1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerItem_Weapon2", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerSlot_Melee", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Melee,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerSlot_SafePocket", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerSlot_Weapon1", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider04_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider04_ContainerSlot_Weapon2", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon2,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Inventory_LF_Raider_04", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Inventory_LF_Raider_04", "ScriptImport:2d424f56313d27ae", null, null, null, 7, -23, null, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Raider04,Online.Release.Base"),
        new("DA_Persistence_Inventory_LF_Raider04", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_04/DA_Persistence_Inventory_LF_Raider04", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider04.Item", -1551192654, null, null, null, null, null, null, null),
    ];
}
