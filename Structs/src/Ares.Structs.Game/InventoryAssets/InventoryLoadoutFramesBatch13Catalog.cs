using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-13.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch13Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-13.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/</c> (17 persistence, 1 frame, 4 <c>ContainerItem</c>, 3 <c>ContainerSlot</c>; 593 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch13Catalog
{
    /// <summary>All 25 loadout frame entries in batch 13.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch13Entry> Entries { get; } =
    [
        new("DA_Inventory_LF_Looting_T2_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerSlot_SafePocket", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerSlot_Weapon1", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T2_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Inventory_LF_Looting_T2_ContainerSlot_Weapon2", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon2,Inventory.Structure.LoadoutFrame.Type.Looting_T2,Online.Release.Base"),
        new("DA_Persistence_Inventory_LF_Looting_T2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.Item", 876095175, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.Container.Armor", 1909266089, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Auxiliary", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Auxiliary", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.Container.Auxiliary", 272104212, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.Container.Backpack", 1757735240, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.Container.Belt", 838324696, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.Container.Melee", 691653340, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.Container.SafePocket", -2105475031, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.Container.Weapon1", -1320735319, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerItem_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.Container.Weapon2", 1962848692, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.ContainerSlot.Armor", 1402437787, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Auxiliary", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Auxiliary", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.ContainerSlot.Auxiliary", 1704537990, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.ContainerSlot.Backpack", -1594514317, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.ContainerSlot.Belt", -646163377, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.ContainerSlot.Melee", -1978047578, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.ContainerSlot.SafePocket", -366662263, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.ContainerSlot.Weapon1", -1167511681, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T2/DA_Persistence_Inventory_LF_Looting_T2_ContainerSlot_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Looting_T2.ContainerSlot.Weapon2", 2023518072, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Looting_T3_Cautious", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_Cautious/DA_Inventory_LF_Looting_T3_Cautious", "ScriptImport:2d424f56313d27ae", null, null, null, 7, -23, null, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Looting_T3_Cautious,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T3_Cautious_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_Cautious/DA_Inventory_LF_Looting_T3_Cautious_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Looting_T3_Cautious,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T3_Cautious_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_Cautious/DA_Inventory_LF_Looting_T3_Cautious_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 24, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Looting_T3_Cautious,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T3_Cautious_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_Cautious/DA_Inventory_LF_Looting_T3_Cautious_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 5, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Looting_T3_Cautious,Online.Release.Base"),
        new("DA_Inventory_LF_Looting_T3_Cautious_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Looting/Looting_T3_Cautious/DA_Inventory_LF_Looting_T3_Cautious_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Looting_T3_Cautious,Online.Release.Base"),
    ];
}
