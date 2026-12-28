namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch22LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted gameplay tag query block.
/// </summary>
public sealed record ItemsOutpostBatch22TagQuery(
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? AutoDescription);

/// <summary>
/// Extracted rotator range for outpost slot placement.
/// </summary>
public sealed record ItemsOutpostBatch22Rotator(
    double Pitch,
    double Yaw,
    double Roll);

/// <summary>
/// Extracted vector range for outpost slot placement.
/// </summary>
public sealed record ItemsOutpostBatch22Vector(
    double X,
    double Y,
    double Z);

/// <summary>
/// Extracted <c>PersistenceDataAsset</c> export from <c>/Game/Pioneer/Items/Outpost/</c>.
/// </summary>
public sealed record ItemsOutpostBatch22PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_OutpostSlot_*</c> export preserving unresolved persistence refs and absent optional fields as <see langword="null"/>.
/// </summary>
public sealed record ItemsOutpostBatch22SlotEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int? DevelopmentAvailability,
    ItemsOutpostBatch22TagQuery? AllowedItemsQuery,
    bool? SupportsSize,
    ItemsOutpostBatch22Rotator? RandomRotationRange,
    ItemsOutpostBatch22Vector? RandomTranslationRange);

/// <summary>
/// Extracted <c>DA_OutpostRoom_*</c> export.
/// </summary>
public sealed record ItemsOutpostBatch22RoomEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int? DevelopmentAvailability,
    string? WorldAssetPath);

/// <summary>
/// Extracted <c>UIOutpostItemMetaDataItem_0</c> export.
/// </summary>
public sealed record ItemsOutpostBatch22RoomUiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? IconPath,
    ItemsOutpostBatch22LocalizationEntry? DisplayName);

/// <summary>
/// Extracted mannequin outpost slot item export.
/// </summary>
public sealed record ItemsOutpostBatch22MannequinItemEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    IReadOnlyList<string> Tags,
    int? DevelopmentAvailability,
    string? AttachToSocket,
    ItemsOutpostBatch22TagQuery? ItemsQuery,
    ItemsOutpostBatch22TagQuery? DefaultItemQuery);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsOutpostBatch22UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 22 from <c>/Game/Pioneer/Items/Outpost/</c> (25 packages / 30 exports).
/// </summary>
public static class ItemsOutpostBatch22Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 30;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 5;

    public static IReadOnlyList<ItemsOutpostBatch22PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_OI_Mannequin_BackpackContainer_Persistence", "/Game/Pioneer/Items/Outpost/Mannequin/Slots/DA_OI_Mannequin_BackpackContainer_Persistence", "DA_OI_Mannequin_BackpackContainer_Persistence", "Online.Item.OutpostMannequin.BackpackContainer", -1780868966),
        new("DA_OI_Mannequin_Outfit_Persistence", "/Game/Pioneer/Items/Outpost/Mannequin/Slots/DA_OI_Mannequin_Outfit_Persistence", "DA_OI_Mannequin_Outfit_Persistence", "Online.Item.OutpostMannequin.Outfit", -272766786),
        new("DA_Persistence_OutpostRoom_Base", "/Game/Pioneer/Items/Outpost/Rooms/Base/DA_Persistence_OutpostRoom_Base", "DA_Persistence_OutpostRoom_Base", "Online.Item.OutpostRoom.Base", 61587001),
        new("DA_Persistence_OutpostRoom_Module_01_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_01_B/DA_Persistence_OutpostRoom_Module_01_B", "DA_Persistence_OutpostRoom_Module_01_B", "Online.Item.OutpostRoom.Module_01_B", 767696737),
        new("DA_Persistence_OutpostRoom_Module_01_C", "/Game/Pioneer/Items/Outpost/Rooms/Module_01_C/DA_Persistence_OutpostRoom_Module_01_C", "DA_Persistence_OutpostRoom_Module_01_C", "Online.Item.OutpostRoom.Module_01_C", -78542304),
        new("DA_Persistence_OutpostRoom_Module_02_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_02_B/DA_Persistence_OutpostRoom_Module_02_B", "DA_Persistence_OutpostRoom_Module_02_B", "Online.Item.OutpostRoom.Module_02_B", 1500502224),
        new("DA_Persistence_OutpostRoom_Module_03_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_03_B/DA_Persistence_OutpostRoom_Module_03_B", "DA_Persistence_OutpostRoom_Module_03_B", "Online.Item.OutpostRoom.Module_03_B", 1734409822),
    ];

    public static IReadOnlyList<ItemsOutpostBatch22SlotEntry> SlotEntries { get; } =
    [
        new("DA_OutpostSlot_Decoration_Item", "/Game/Pioneer/Items/Outpost/Slots/DA_OutpostSlot_Decoration_Item", "DA_OutpostSlot_Decoration_Item", null, ["Item.Flag.Persistent", "Online.Release.2.0"], 2, new(["FE.Actors.RaiderDen.Item.Shelf", "FE.Actors.RaiderDen.Item.Floor", "FE.Actors.RaiderDen.Item.Bed", "Inventory.ItemType.Misc.Trinket", "Item.Flag.QuestSpecific"], [0, 1, 5, 2, 1, 4, 0, 1, 2, 3, 3, 1, 4], " ALL(  ANY( FE.Actors.RaiderDen.Item.Shelf,\n FE.Actors.RaiderDen.Item.Floor,\n FE.Actors.RaiderDen.Item.Bed,\n Inventory.ItemType.Misc.Trinket ),\n  NONE( Item.Flag.QuestSpecific ) )"), null, new(0, 90, 0), new(8, 8, 0)),
        new("DA_OutpostSlot_Decoration_Pillow", "/Game/Pioneer/Items/Outpost/Slots/DA_OutpostSlot_Decoration_Pillow", "DA_OutpostSlot_Decoration_Pillow", null, ["Item.Flag.Persistent", "Online.Release.2.0"], 2, new(["FE.Actors.RaiderDen.Item.Bed.Pillow"], [0, 1, 1, 1, 0], " ANY( FE.Actors.RaiderDen.Item.Bed.Pillow )"), null, new(0, 5, 0), new(4, 4, 0)),
        new("DA_OutpostSlot_Decoration_Weapon", "/Game/Pioneer/Items/Outpost/Slots/DA_OutpostSlot_Decoration_Weapon", "DA_OutpostSlot_Decoration_Weapon", null, ["Item.Flag.Persistent", "Online.Release.2.0"], 2, new(["Inventory.ItemType.Weapon"], [0, 1, 1, 1, 0], " ANY( Inventory.ItemType.Weapon )"), null, null, null),
        new("DA_OutpostSlot_Furniture_Ceiling_X100_Y100", "/Game/Pioneer/Items/Outpost/Slots/DA_OutpostSlot_Furniture_Ceiling_X100_Y100", "DA_OutpostSlot_Furniture_Ceiling_X100_Y100", null, ["Item.Flag.Persistent", "Online.Release.2.0"], 2, new(["Outpost.ItemType.Furniture.Ceiling", "Outpost.ItemSize.X.50", "Outpost.ItemSize.X.100", "Outpost.ItemSize.Y.50", "Outpost.ItemSize.Y.100"], [0, 1, 5, 3, 1, 1, 0, 1, 2, 1, 2, 1, 2, 3, 4], " ALL(  ANY( Outpost.ItemType.Furniture.Ceiling ),\n  ANY( Outpost.ItemSize.X.50,\n Outpost.ItemSize.X.100 ),\n  ANY( Outpost.ItemSize.Y.50,\n Outpost.ItemSize.Y.100 ) )"), true, null, null),
        new("DA_OutpostSlot_Furniture_Ceiling_X300_Y100", "/Game/Pioneer/Items/Outpost/Slots/DA_OutpostSlot_Furniture_Ceiling_X300_Y100", "DA_OutpostSlot_Furniture_Ceiling_X300_Y100", null, ["Item.Flag.Persistent", "Online.Release.2.0"], 2, new(["Outpost.ItemType.Furniture.Ceiling", "Outpost.ItemSize.X.50", "Outpost.ItemSize.X.100", "Outpost.ItemSize.X.200", "Outpost.ItemSize.X.300", "Outpost.ItemSize.Y.50", "Outpost.ItemSize.Y.100"], [0, 1, 5, 3, 1, 1, 0, 1, 4, 1, 2, 3, 4, 1, 2, 5, 6], " ALL(  ANY( Outpost.ItemType.Furniture.Ceiling ),\n  ANY( Outpost.ItemSize.X.50,\n Outpost.ItemSize.X.100,\n Outpost.ItemSize.X.200,\n Outpost.ItemSize.X.300 ),\n  ANY( Outpost.ItemSize.Y.50,\n Outpost.ItemSize.Y.100 ) )"), true, null, null),
        new("DA_OutpostSlot_Furniture_Floor_Chair_X50_Y50", "/Game/Pioneer/Items/Outpost/Slots/DA_OutpostSlot_Furniture_Floor_Chair_X50_Y50", "DA_OutpostSlot_Furniture_Floor_Chair_X50_Y50", null, ["Item.Flag.Persistent", "Online.Release.2.0"], 2, new(["Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50", "Outpost.Furniture.Chair"], [0, 1, 5, 4, 1, 1, 0, 1, 1, 1, 1, 1, 2, 1, 1, 3], null), true, null, null),
    ];

    public static IReadOnlyList<ItemsOutpostBatch22RoomEntry> RoomEntries { get; } =
    [
        new("DA_OutpostRoom_Base", "/Game/Pioneer/Items/Outpost/Rooms/Base/DA_OutpostRoom_Base", "DA_OutpostRoom_Base", null, ["Outpost.ItemType.Room", "Online.Release.2.0"], 2, "/Game/Pioneer/Items/Outpost/Rooms/Base/Level_OutpostRoom_Base.Level_OutpostRoom_Base"),
        new("DA_OutpostRoom_Module_01_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_01_B/DA_OutpostRoom_Module_01_B", "DA_OutpostRoom_Module_01_B", null, ["Outpost.ItemType.Room", "Online.Release.2.0"], 2, "/Game/Pioneer/Items/Outpost/Rooms/Module_01_B/LI_OutpostRoom_Module_01_B.LI_OutpostRoom_Module_01_B"),
        new("DA_OutpostRoom_Module_01_C", "/Game/Pioneer/Items/Outpost/Rooms/Module_01_C/DA_OutpostRoom_Module_01_C", "DA_OutpostRoom_Module_01_C", null, ["Outpost.ItemType.Room", "Online.Release.2.0"], 2, "/Game/Pioneer/Items/Outpost/Rooms/Module_01_C/LI_OutpostRoom_Module_01_C.LI_OutpostRoom_Module_01_C"),
        new("DA_OutpostRoom_Module_02_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_02_B/DA_OutpostRoom_Module_02_B", "DA_OutpostRoom_Module_02_B", null, ["Outpost.ItemType.Room", "Online.Release.2.0"], 2, "/Game/Pioneer/Items/Outpost/Rooms/Module_02_B/LI_OutpostRoom_Module_02_B.LI_OutpostRoom_Module_02_B"),
        new("DA_OutpostRoom_Module_03_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_03_B/DA_OutpostRoom_Module_03_B", "DA_OutpostRoom_Module_03_B", null, ["Outpost.ItemType.Room", "Online.Release.2.0"], 2, "/Game/Pioneer/Items/Outpost/Rooms/Module_03_B/LI_OutpostRoom_Module_03_B.LI_OutpostRoom_Module_03_B"),
    ];

    public static IReadOnlyList<ItemsOutpostBatch22RoomUiMetadataEntry> RoomUiMetadataEntries { get; } =
    [
        new("DA_UIMetaData_OutpostRoom_Base", "/Game/Pioneer/Items/Outpost/Rooms/Base/DA_UIMetaData_OutpostRoom_Base", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/Items/Outpost/Rooms/Base/T_UI_Icon_OutpostRoom_Base.T_UI_Icon_OutpostRoom_Base", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_ROOM_BASE", null)),
        new("DA_UIMetaData_OutpostRoom_Module_01_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_01_B/DA_UIMetaData_OutpostRoom_Module_01_B", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/UI/Assets/Images/Outpost/T_UI_Outpost_Modules1.T_UI_Outpost_Modules1", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_MODULE_B", null)),
        new("DA_UIMetaData_OutpostRoom_Module_01_C", "/Game/Pioneer/Items/Outpost/Rooms/Module_01_C/DA_UIMetaData_OutpostRoom_Module_01_C", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/UI/Assets/Images/Outpost/T_UI_Outpost_Modules2.T_UI_Outpost_Modules2", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_MODULE_C", null)),
        new("DA_UIMetaData_OutpostRoom_Module_02_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_02_B/DA_UIMetaData_OutpostRoom_Module_02_B", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/UI/Assets/Images/Outpost/T_UI_Outpost_Modules3.T_UI_Outpost_Modules3", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_MODULE_E", null)),
        new("DA_UIMetaData_OutpostRoom_Module_03_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_03_B/DA_UIMetaData_OutpostRoom_Module_03_B", "UIOutpostItemMetaDataItem_0", null, "/Game/Pioneer/UI/Assets/Images/Outpost/T_UI_Outpost_Modules4.T_UI_Outpost_Modules4", new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost", "ID_OUTPOST_MODULE_F", null)),
    ];

    public static IReadOnlyList<ItemsOutpostBatch22MannequinItemEntry> MannequinEntries { get; } =
    [
        new("DA_OI_Mannequin_BackpackContainer", "/Game/Pioneer/Items/Outpost/Mannequin/Slots/DA_OI_Mannequin_BackpackContainer", "DA_OI_Mannequin_BackpackContainer", null, ["Character.Archetype.Mannequin", "Character.ItemType.Slot", "Character.Slot.BackpackContainer", "Online.Release.Base"], 2, "slot_container", new(["Character.ItemType.Skin", "Character.Slot.BackpackContainer", "Character.Archetype.Character_01", "Character.Archetype.Mannequin"], [0, 1, 5, 2, 2, 2, 0, 1, 1, 2, 2, 3], null), new(["Character.ItemType.Skin", "Character.Archetype.Mannequin", "Character.Slot.BackpackContainer", "Character.Skin.None"], [0, 1, 2, 4, 0, 1, 2, 3], null)),
        new("DA_OI_Mannequin_Outfit", "/Game/Pioneer/Items/Outpost/Mannequin/Slots/DA_OI_Mannequin_Outfit", "DA_OI_Mannequin_Outfit", null, ["Character.Archetype.Mannequin", "Character.ItemType.Slot", "Character.Slot.Outfit", "Online.Release.Base"], 2, null, new(["Character.ItemType.Skin", "Character.Slot.Outfit", "Character.Archetype.Character_01", "Character.Archetype.Mannequin"], [0, 1, 5, 2, 2, 2, 0, 1, 1, 2, 2, 3], null), new(["Character.ItemType.Skin", "Character.Archetype.Mannequin", "Character.Slot.Outfit", "Character.Skin.None"], [0, 1, 2, 4, 0, 1, 2, 3], null)),
    ];

    public static IReadOnlyList<ItemsOutpostBatch22UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_OutpostRoom_Base", "/Game/Pioneer/Items/Outpost/Rooms/Base/DA_UIMetaData_OutpostRoom_Base", "DA_UIMetaData_OutpostRoom_Base", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostRoom_Module_01_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_01_B/DA_UIMetaData_OutpostRoom_Module_01_B", "DA_UIMetaData_OutpostRoom_Module_01_B", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostRoom_Module_01_C", "/Game/Pioneer/Items/Outpost/Rooms/Module_01_C/DA_UIMetaData_OutpostRoom_Module_01_C", "DA_UIMetaData_OutpostRoom_Module_01_C", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostRoom_Module_02_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_02_B/DA_UIMetaData_OutpostRoom_Module_02_B", "DA_UIMetaData_OutpostRoom_Module_02_B", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_OutpostRoom_Module_03_B", "/Game/Pioneer/Items/Outpost/Rooms/Module_03_B/DA_UIMetaData_OutpostRoom_Module_03_B", "DA_UIMetaData_OutpostRoom_Module_03_B", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
