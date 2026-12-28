using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-32.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch32Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-32.json</c>
/// spanning <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/</c> and <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/</c> (118 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch32Catalog
{
    /// <summary>All 25 loadout frame entries in batch 32.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch32Entry> Entries { get; } =
    [
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.Container.Melee", 56420823, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.Container.SafePocket", 1442945311, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.Container.Weapon1", -1711433724, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerItem_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.Container.Weapon2", 1360021217, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.ContainerSlot.Armor", -402660824, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.ContainerSlot.Backpack", -1088427979, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.ContainerSlot.Belt", 974676317, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.ContainerSlot.Melee", 1413630316, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.ContainerSlot.SafePocket", 260494636, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.ContainerSlot.Weapon1", -2142772724, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T1/DA_Persistence_Inventory_LF_Utility_T1_ContainerSlot_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Utility_T1.ContainerSlot.Weapon2", -2114213383, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Utility_T2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2", "ScriptImport:2d424f56313d27ae", null, null, null, 8, -25, null, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerItem_Auxiliary", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerItem_Auxiliary", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base,Inventory.Structure.LoadoutFrame.ContainerItem.Auxiliary"),
        new("DA_Inventory_LF_Utility_T2_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 17, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 5, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerItem_Melee", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Melee,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerItem_Weapon1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon1,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerItem_Weapon2", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Weapon2,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerSlot_Auxiliary", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerSlot_Auxiliary", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base,Inventory.Structure.LoadoutFrame.ContainerSlot.Auxiliary"),
        new("DA_Inventory_LF_Utility_T2_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
        new("DA_Inventory_LF_Utility_T2_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Utility/Utility_T2/DA_Inventory_LF_Utility_T2_ContainerSlot_Melee", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Melee,Inventory.Structure.LoadoutFrame.Type.Utility_T2,Online.Release.Base"),
    ];
}
