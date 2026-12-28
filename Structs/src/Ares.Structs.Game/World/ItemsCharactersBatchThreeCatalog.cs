using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack attachment outfit item in batch 3.
/// </summary>
public sealed record ItemsCharactersBatchThreeQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackAttachment_*</c> outfit item definition extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 3.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchThreeOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchThreeQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 3.
/// </summary>
public sealed record ItemsCharactersBatchThreePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 3.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchThreeUiMetaDataDefinition(
    string PackagePath,
    string ExportName,
    string? OuterUIMetaDataAsset,
    string? PersistenceDataAsset,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string ImagePath,
    string TypeTag);

/// <summary>
/// Exact cooked items/characters catalog entries extracted from
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 3
/// (<c>next-batch-items-characters-3.json</c>: 25 packages / 33 exports,
/// 25 complete [8 outfit items + 9 persistence + 8 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,419 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchThreeCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 8;
    public const int RemainingUnextractedCount = 8419;

    public static ImmutableArray<ItemsCharactersBatchThreeOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FaxMachine_01_A/DA_OI_BackpackAttachment_FaxMachine_01_A",
            "DA_OI_BackpackAttachment_FaxMachine_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/FaxMachine/DA_VP_BackpackAttachment_FaxMachine_01_A.DA_VP_BackpackAttachment_FaxMachine_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.FaxMachine01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.FaxMachine01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FieldKitchen_01_A/DA_OI_BackpackAttachment_FieldKitchen_01_A",
            "DA_OI_BackpackAttachment_FieldKitchen_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/FieldKitchen/DA_VP_BackpackAttachment_FieldKitchen_01_A.DA_VP_BackpackAttachment_FieldKitchen_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.FieldKitchen01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.FieldKitchen01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FirstAidKit/DA_OI_BackpackAttachment_FirstAidKit",
            "DA_OI_BackpackAttachment_FirstAidKit",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/FirstAidKit/DA_VP_BackpackAttachment_FirstAidKit.DA_VP_BackpackAttachment_FirstAidKit"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.FirstAidKit",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.FirstAidKit",
                "Online.Release.1.17",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FishTrap_01_A/DA_OI_BackpackAttachment_FishTrap_01_A",
            "DA_OI_BackpackAttachment_FishTrap_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/FishTrap_01/DA_VP_BackpackAttachment_FishTrap_01_A.DA_VP_BackpackAttachment_FishTrap_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.FishTrap01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.FishTrap01A",
                "Online.Release.1.26",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FlightRecorder_01_A/DA_OI_BackpackAttachment_FlightRecorder_01_A",
            "DA_OI_BackpackAttachment_FlightRecorder_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/FlightRecorder_01/DA_VP_BackpackAttachment_FlightRecorder_01_A.DA_VP_BackpackAttachment_FlightRecorder_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.FlightRecorder01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.FlightRecorder01A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Football_01_A/DA_OI_BackpackAttachment_Football_01_A",
            "DA_OI_BackpackAttachment_Football_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Football/DA_VP_BackpackAttachment_Football_01_A.DA_VP_BackpackAttachment_Football_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Football01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Football01A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FuelCanister_01_A/DA_OI_BackpackAttachment_FuelCanister_01_A",
            "DA_OI_BackpackAttachment_FuelCanister_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/FuelCanister/DA_VP_BackpackAttachment_FuelCanister_01_A.DA_VP_BackpackAttachment_FuelCanister_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.FuelCanister01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.FuelCanister01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GameConsole_01_A/DA_OI_BackpackAttachment_GameConsole_01_A",
            "DA_OI_BackpackAttachment_GameConsole_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/GameConsole_01/DA_VP_BackpackAttachment_GameConsole_01_A.DA_VP_BackpackAttachment_GameConsole_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.GameConsole01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.GameConsole01A",
                "Online.Release.1.36",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchThreePersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FaxMachineDark_01_A/DA_Persistence_BackpackAttachment_FaxMachineDark_01_A",
            "DA_Persistence_BackpackAttachment_FaxMachineDark_01_A",
            "Online.Character.BackpackAttachment.FaxMachineDark_01_A",
            -1174882066),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FaxMachine_01_A/DA_Persistence_BackpackAttachment_FaxMachine_01_A",
            "DA_Persistence_BackpackAttachment_FaxMachine_01_A",
            "Online.Character.BackpackAttachment.FaxMachine_01_A",
            -79868038),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FieldKitchen_01_A/DA_Persistence_BackpackAttachment_FieldKitchen_01_A",
            "DA_Persistence_BackpackAttachment_FieldKitchen_01_A",
            "Online.Character.BackpackAttachment.FieldKitchen_01_A",
            886197932),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FirstAidKit/DA_Persistence_BackpackAttachment_FirstAidKit",
            "DA_Persistence_BackpackAttachment_FirstAidKit",
            "Online.Character.BackpackAttachment.FirstAidKit",
            -34870170),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FishTrap_01_A/DA_Persistence_BackpackAttachment_FishTrap_01_A",
            "DA_Persistence_BackpackAttachment_FishTrap_01_A",
            "Online.Character.BackpackAttachment.FishTrap_01_A",
            -1523188125),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FlightRecorder_01_A/DA_Persistence_BackpackAttachment_FlightRecorder_01_A",
            "DA_Persistence_BackpackAttachment_FlightRecorder_01_A",
            "Online.Character.BackpackAttachment.FlightRecorder_01_A",
            1353146764),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Football_01_A/DA_Persistence_BackpackAttachment_Football_01_A",
            "DA_Persistence_BackpackAttachment_Football_01_A",
            "Online.Character.BackpackAttachment.Football_01_A",
            597103599),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FuelCanister_01_A/DA_Persistence_BackpackAttachment_FuelCanister_01_A",
            "DA_Persistence_BackpackAttachment_FuelCanister_01_A",
            "Online.Character.BackpackAttachment.FuelCanister_01_A",
            1439174795),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GameConsole_01_A/DA_Persistence_BackpackAttachment_GameConsole_01_A",
            "DA_Persistence_BackpackAttachment_GameConsole_01_A",
            "Online.Character.BackpackAttachment.GameConsole_01_A",
            -1019848832),
    ];

    public static ImmutableArray<ItemsCharactersBatchThreeUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FaxMachineDark_01_A/DA_UIMetaData_BackpackAttachment_FaxMachineDark_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_FAXMACHINECORSAIR",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FaxMachineDark_01_A/T_UI_Icon_BackpackAttachment_FaxMachineDark_01_A.T_UI_Icon_BackpackAttachment_FaxMachineDark_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FaxMachine_01_A/DA_UIMetaData_BackpackAttachment_FaxMachine_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_FAXMACHINE01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FaxMachine_01_A/T_UI_Icon_BackpackAttachment_FaxMachine_01_A.T_UI_Icon_BackpackAttachment_FaxMachine_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FieldKitchen_01_A/DA_UIMetaData_BackpackAttachment_FieldKitchen_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_FIELDKITCHEN01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FieldKitchen_01_A/T_UI_Icon_BackpackAttachment_FieldKitchen_01_A.T_UI_Icon_BackpackAttachment_FieldKitchen_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FirstAidKit/DA_UIMetaData_BackpackAttachment_FirstAidKit",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_FIRSTAIDKIT",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FirstAidKit/T_UI_Icon_BackpackAttachment_FirstAidKit.T_UI_Icon_BackpackAttachment_FirstAidKit",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FishTrap_01_A/DA_UIMetaData_BackpackAttachment_FishTrap_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_FISHTRAP",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FishTrap_01_A/T_UI_Icon_BackpackAttachment_FishTrap_01_A.T_UI_Icon_BackpackAttachment_FishTrap_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FlightRecorder_01_A/DA_UIMetaData_BackpackAttachment_FlightRecorder_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_FLIGHTRECORDER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FlightRecorder_01_A/T_UI_Icon_BackpackAttachment_FlightRecorder_01_A.T_UI_Icon_BackpackAttachment_FlightRecorder_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Football_01_A/DA_UIMetaData_BackpackAttachment_Football_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_FOOTBALL01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Football_01_A/T_UI_Icon_BackpackAttachment_Football_01_A.T_UI_Icon_BackpackAttachment_Football_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FuelCanister_01_A/DA_UIMetaData_BackpackAttachment_FuelCanister_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_FUELCANISTER01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FuelCanister_01_A/T_UI_Icon_BackpackAttachment_FuelCanister_01_A.T_UI_Icon_BackpackAttachment_FuelCanister_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
    ];
}
