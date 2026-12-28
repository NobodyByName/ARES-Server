using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-16.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch16Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-16.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/</c> and <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/</c> (518 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch16Catalog
{
    /// <summary>All 25 loadout frame entries in batch 16.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch16Entry> Entries { get; } =
    [
        new("DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerItem_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T3_DBNO.Container.Weapon2", -1193825975, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T3_DBNO.ContainerSlot.Armor", -587167077, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Auxiliary", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Auxiliary", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T3_DBNO.ContainerSlot.Auxiliary", -1236777016, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T3_DBNO.ContainerSlot.Backpack", 1326799221, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T3_DBNO.ContainerSlot.Belt", -1291005066, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T3_DBNO.ContainerSlot.Melee", -477910135, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T3_DBNO.ContainerSlot.SafePocket", -446262057, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T3_DBNO.ContainerSlot.Weapon1", -720305360, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_DBNO/DA_Persistence_Inventory_LF_Looting_T3_DBNO_ContainerSlot_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T3_DBNO.ContainerSlot.Weapon2", -1462218276, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Medic", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic", "ScriptImport:2d424f56313d27ae", null, null, null, 6, -21, null, null, 2, "Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 12, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 8, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerItem_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerItem_Gadget", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Gadget,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerItem_Weapon1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerSlot_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerSlot_Gadget", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Gadget,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerSlot_Melee", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Melee,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerSlot_SafePocket", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Inventory_LF_Medic_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Inventory_LF_Medic_ContainerSlot_Weapon1", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1,Inventory.Structure.LoadoutFrame.Type.Medic,Online.Release.Base"),
        new("DA_Persistence_Inventory_LF_Medic", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Medic/DA_Persistence_Inventory_LF_Medic", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Medic.Item", -750977077, null, null, null, null, null, null, null),
    ];
}
