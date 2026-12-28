using System.Collections.Immutable;

namespace Ares.Structs.Game.InventoryAssets;

/// <summary>Cooked <c>DA_*</c> loadout frame asset from <c>next-batch-inventory-loadoutframes-25.json</c>. Absent fields and unresolved import paths remain <see langword="null"/>.</summary>
public sealed record InventoryLoadoutFramesBatch25Entry(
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
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-inventory-loadoutframes-25.json</c>
/// from <c>/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/</c> (293 remaining).
/// Preserves exact verbatim asset names, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>NumSlots</c>, <c>ContainerCount</c>, <c>DevelopmentAvailability</c>, tags, and import indices; absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class InventoryLoadoutFramesBatch25Catalog
{
    /// <summary>All 25 loadout frame entries in batch 25.</summary>
    public static ImmutableArray<InventoryLoadoutFramesBatch25Entry> Entries { get; } =
    [
        new("DA_Inventory_LF_Standard_ContainerItem_Augment", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerItem_Augment", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerItem.Augment,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerItem_Backpack", "ScriptImport:25d3f0d36bf08132", null, null, 10, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerItem.Backpack,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerItem_Belt", "ScriptImport:25d3f0d36bf08132", null, null, 4, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerItem.Belt,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerItem_Firearm1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerItem_Firearm1", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerItem.Firearm.Primary,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerItem_Firearm2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerItem_Firearm2", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerItem.Firearm.Secondary,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerItem_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerItem_Gadget", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerItem.Gadget,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerItem_MeleeWeapon", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerItem_MeleeWeapon", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Unique,Item.Flag.Persistent,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerItem.MeleeWeapon,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerItem_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerItem_SafePocket", "ScriptImport:25d3f0d36bf08132", null, null, 1, null, -11, -5, null, 2, "Item.Flag.Persistent,Item.Flag.Unique,Online.Release.Base,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerItem.SafePocket"),
        new("DA_Inventory_LF_Standard_ContainerSlot_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerSlot_Armor", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.ContainerSlot.Armor,Inventory.Structure.LoadoutFrame.Type.Standard,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerSlot_Augment", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerSlot_Augment", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerSlot.Augment,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerSlot_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerSlot_Backpack", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerSlot.Backpack,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerSlot_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerSlot_Belt", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerSlot.Belt,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerSlot_Firearm1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerSlot_Firearm1", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerSlot.Firearm.Primary,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerSlot_Firearm2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerSlot_Firearm2", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerSlot.Firearm.Secondary,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerSlot_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerSlot_Gadget", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerSlot.Gadget,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerSlot_MeleeWeapon", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerSlot_MeleeWeapon", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.Type.Standard,Inventory.Structure.LoadoutFrame.ContainerSlot.MeleeWeapon,Online.Release.Base"),
        new("DA_Inventory_LF_Standard_ContainerSlot_SafePocket", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Inventory_LF_Standard_ContainerSlot_SafePocket", "ScriptImport:1eb1c2e1e6d8bb5b", null, null, null, null, -11, null, -4, 2, "Online.Release.Base,Item.Flag.Persistent,Item.Flag.Unique,Inventory.Structure.LoadoutFrame.ContainerSlot.SafePocket,Inventory.Structure.LoadoutFrame.Type.Standard"),
        new("DA_Persistence_Inventory_LF_Standard", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Persistence_Inventory_LF_Standard", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Standard.Item", -2109745799, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Standard_ContainerItem_Armor", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Persistence_Inventory_LF_Standard_ContainerItem_Armor", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Standard.Container.Armor", 1028949793, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Standard_ContainerItem_Augment", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Persistence_Inventory_LF_Standard_ContainerItem_Augment", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Standard.Container.Augment", -374140647, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Standard_ContainerItem_Backpack", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Persistence_Inventory_LF_Standard_ContainerItem_Backpack", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Standard.Container.Backpack", -900626342, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Standard_ContainerItem_Belt", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Persistence_Inventory_LF_Standard_ContainerItem_Belt", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Standard.Container.Belt", -1657530589, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Standard_ContainerItem_Firearm1", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Persistence_Inventory_LF_Standard_ContainerItem_Firearm1", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Standard.Container.Firearm.Primary", 634463115, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Standard_ContainerItem_Firearm2", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Persistence_Inventory_LF_Standard_ContainerItem_Firearm2", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Standard.Container.Firearm.Secondary", -83808680, null, null, null, null, null, null, null),
        new("DA_Persistence_Inventory_LF_Standard_ContainerItem_Gadget", "/Game/Pioneer/InventoryAssets/LoadoutFrames/Standard/DA_Persistence_Inventory_LF_Standard_ContainerItem_Gadget", "ScriptImport:3a2e3362c240f94b", "Online.Item.Loadout.Standard.Container.Gadget", 1010380638, null, null, null, null, null, null, null),
    ];
}
