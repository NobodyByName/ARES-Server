using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-21.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch21Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-21.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/</c> and <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/</c> (393 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch21Catalog
{
    /// <summary>All 25 loadout frame entries in batch 21.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch21Entry> Entries { get; } =
    [
        new("DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.ContainerSlot.Melee", 1557183276, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.ContainerSlot.SafePocket", -1808818063, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.ContainerSlot.Weapon1", 1364293158, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_02/DA_Persistence_Inventory_LF_Raider02_ContainerSlot_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider02.ContainerSlot.Weapon2", 505681848, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Raider03_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 20, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 6, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 2, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerItem_Weapon1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerItem_Weapon2", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerSlot_Melee", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Melee,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerSlot_SafePocket", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerSlot_Weapon1", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider03_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider03_ContainerSlot_Weapon2", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon2,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Inventory_LF_Raider_03", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Inventory_LF_Raider_03", "ScriptImport:2d424f56313d27ae", null, null, null, 7, -23, null, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Raider03,Online.Release.Base"),
        new("DA_Persistence_Inventory_LF_Raider03", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.Item", 1076082116, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerItem_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.Container.Armor", 520155642, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerItem_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.Container.Backpack", 1744401859, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerItem_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.Container.Belt", -1036236112, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.Container.Melee", 1756036395, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Raider03_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Raider_03/DA_Persistence_Inventory_LF_Raider03_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Raider03.Container.SafePocket", 1178465550, null, null, null, null, null, null, null),
    ];
}
