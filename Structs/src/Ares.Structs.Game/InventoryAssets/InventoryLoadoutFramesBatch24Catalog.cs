using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-24.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch24Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-24.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/</c> and <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/</c> (318 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch24Catalog
{
    /// <summary>All 25 loadout frame entries in batch 24.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch24Entry> Entries { get; } =
    [
        new("DA_Inventory_LF_Rookie_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerSlot_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerSlot_Gadget", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Gadget,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerSlot_Melee", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Melee,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerSlot_SafePocket", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerSlot_Weapon1", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon1,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Inventory_LF_Rookie_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Inventory_LF_Rookie_ContainerSlot_Weapon2", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerSlot.Weapon2,Inventory.Structure.LoadoutFrame.Type.Rookie,Online.Release.Base"),
        new("DA_Persistence_Inventory_LF_Rookie", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.Item", 1524465805, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerItem_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.Container.Armor", 848476837, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerItem_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.Container.Backpack", -1738331839, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerItem_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.Container.Belt", -774039738, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerItem_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerItem_Gadget", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.Container.Gadget", 552633086, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerItem_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerItem_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.Container.Melee", 2061864078, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerItem_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.Container.SafePocket", -1714382640, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerItem_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerItem_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.Container.Weapon1", 1455287433, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerItem_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerItem_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.Container.Weapon2", -527650128, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.ContainerSlot.Armor", -75777223, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.ContainerSlot.Backpack", -1328409862, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.ContainerSlot.Belt", 2068130183, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Gadget", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.ContainerSlot.Gadget", 2146070025, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Melee", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Melee", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.ContainerSlot.Melee", -2076001543, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerSlot_SafePocket", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.ContainerSlot.SafePocket", 513462606, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Weapon1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Weapon1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.ContainerSlot.Weapon1", 239815824, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Weapon2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Rookie/DA_Persistence_Inventory_LF_Rookie_ContainerSlot_Weapon2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Rookie.ContainerSlot.Weapon2", 150477168, null, null, null, null, null, null, null),
        new("DA_Inventory_LF_Standard", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard", "ScriptImport:2d424f56313d27ae", null, null, null, 7, -23, null, null, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.Item,Inventory.Structure.LoadoutFrame.Type.Standard,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerItem_Armor", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.ContainerItem.Armor,Inventory.Structure.LoadoutFrame.Type.Standard,Online.Release.Base"),
    ];
}
