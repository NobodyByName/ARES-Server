using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack attachment outfit item in batch 7.
/// </summary>
public sealed record ItemsCharactersBatchSevenQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackAttachment_*</c> outfit item definition extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 7.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchSevenOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchSevenQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 7.
/// </summary>
public sealed record ItemsCharactersBatchSevenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 7.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchSevenUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 7
/// (<c>next-batch-items-characters-7.json</c>: 25 packages / 34 exports,
/// 25 complete [8 outfit items + 8 persistence + 9 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 9 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,319 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchSevenCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 9;
    public const int RemainingUnextractedCount = 8319;

    public static ImmutableArray<ItemsCharactersBatchSevenOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RocketShip/DA_OI_BackpackAttachment_RocketShip",
            "DA_OI_BackpackAttachment_RocketShip",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/SpaceShip/DA_VP_SpaceShip_Ship.DA_VP_SpaceShip_Ship"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.RocketShip",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.ItemType.Skin",
                "Character.Archetype.Character_01",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.RocketShip",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SampleBox_01_A/DA_OI_BackpackAttachment_SampleBox_01_A",
            "DA_OI_BackpackAttachment_SampleBox_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/SampleBox/DA_VP_BackpackAttachment_SampleBox_01_A.DA_VP_BackpackAttachment_SampleBox_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.SampleBox01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.SampleBox01A",
                "Online.Release.1.2",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Scrolls_01_A/DA_OI_BackpackAttachment_Scrolls_01_A",
            "DA_OI_BackpackAttachment_Scrolls_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Scrolls_01/DA_VP_BackpackAttachment_Scrolls_01_A.DA_VP_BackpackAttachment_Scrolls_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Scrolls01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Scrolls01A",
                "Online.Release.1.2",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/ShipBell_01_A/DA_OI_BackpackAttachment_ShipBell_01_A",
            "DA_OI_BackpackAttachment_ShipBell_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/ShipBell_01/DA_VP_BackpackAttachment_ShipBell_01_A.DA_VP_BackpackAttachment_ShipBell_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.ShipBell01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.ShipBell01A",
                "Online.Release.1.26",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Shoes_01_A/DA_OI_BackpackAttachment_Shoes_01_A",
            "DA_OI_BackpackAttachment_Shoes_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Shoes/DA_VP_BackpackAttachment_Shoes_01_A.DA_VP_BackpackAttachment_Shoes_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Shoes01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Shoes01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SnowRescueKit/DA_OI_BackpackAttachment_SnowRescueKit",
            "DA_OI_BackpackAttachment_SnowRescueKit",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/SnowRescueKit_01/DA_VP_BackpackAttachment_SnowRescueKit.DA_VP_BackpackAttachment_SnowRescueKit"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.SnowRescueKit",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.SnowRescueKit",
                "Online.Release.1.13",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SpacecraftModule_01_A/DA_OI_BackpackAttachment_SpacecraftModule_01_A",
            "DA_OI_BackpackAttachment_SpacecraftModule_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/SpacecraftModule_01/DA_VP_BackpackAttachment_SpacecraftModule_01_A.DA_VP_BackpackAttachment_SpacecraftModule_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "None",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Online.Release.2.0",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Spinning_Top_01_A/DA_OI_BackpackAttachment_Spinning_Top_01_A",
            "DA_OI_BackpackAttachment_Spinning_Top_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Spinning_Top_01/DA_VP_BackpackAttachment_Spinning_Top_01_A.DA_VP_BackpackAttachment_Spinning_Top_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.SpinningTop01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.SpinningTop01A",
                "Online.Release.1.29",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchSevenPersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RocketShip/DA_OI_BackpackAttachment_RocketShip_Persistence",
            "DA_OI_BackpackAttachment_RocketShip_Persistence",
            "Online.Character.BackpackAttachment.RocketShip",
            -1539991902),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SampleBox_01_A/DA_Persistence_BackpackAttachment_SampleBox_01_A",
            "DA_Persistence_BackpackAttachment_SampleBox_01_A",
            "Online.Character.BackpackAttachment.SampleBox_01_A",
            1735710050),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Scrolls_01_A/DA_Persistence_BackpackAttachment_Scrolls_01_A",
            "DA_Persistence_BackpackAttachment_Scrolls_01_A",
            "Online.Character.BackpackAttachment.Scrolls_01_A",
            596513427),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/ShipBell_01_A/DA_Persistence_BackpackAttachment_ShipBell_01_A",
            "DA_Persistence_BackpackAttachment_ShipBell_01_A",
            "Online.Character.BackpackAttachment.ShipBell_01_A",
            876798988),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Shoes_01_A/DA_Persistence_BackpackAttachment_Shoes_01_A",
            "DA_Persistence_BackpackAttachment_Shoes_01_A",
            "Online.Character.BackpackAttachment.Shoes_01_A",
            1079596485),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SnowRescueKit/DA_Persistence_BackpackAttachment_SnowRescueKit",
            "DA_Persistence_BackpackAttachment_SnowRescueKit",
            "Online.Character.BackpackAttachment.SnowRescueKit",
            -924349790),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SpacecraftModule_01_A/DA_Persistence_BackpackAttachment_SpacecraftModule_01_A",
            "DA_Persistence_BackpackAttachment_SpacecraftModule_01_A",
            "Online.Character.BackpackAttachment.SpacecraftModule_01_A",
            -821344439),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Spinning_Top_01_A/DA_Persistence_BackpackAttachment_Spinning_Top_01_A",
            "DA_Persistence_BackpackAttachment_Spinning_Top_01_A",
            "Online.Character.BackpackAttachment.Spinning_Top_01_A",
            828500010),
    ];

    public static ImmutableArray<ItemsCharactersBatchSevenUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RenegadeCenser_01_A/DA_UIMetaData_BackpackAttachment_RenegadeCenser_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_RENEGADECENSER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RenegadeCenser_01_A/T_UI_Icon_BackpackAttachment_RenegadeCenser_01_A.T_UI_Icon_BackpackAttachment_RenegadeCenser_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RocketShip/DA_UIMetaData_BackpackAttachment_RocketShip",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_SPACESHIP",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RocketShip/T_UI_Icon_BackpackAttachment_RocketShip.T_UI_Icon_BackpackAttachment_RocketShip",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SampleBox_01_A/DA_UIMetaData_BackpackAttachment_SampleBox_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_AIRTIGHTCONTAINER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SampleBox_01_A/T_UI_Icon_BackpackAttachment_SampleBox_01_A.T_UI_Icon_BackpackAttachment_SampleBox_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Scrolls_01_A/DA_UIMetaData_BackpackAttachment_Scrolls_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_SCROLLS01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Scrolls_01_A/T_UI_Icon_BackpackAttachment_Scrolls_01_A.T_UI_Icon_BackpackAttachment_Scrolls_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/ShipBell_01_A/DA_UIMetaData_BackpackAttachment_ShipBell_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_SHIPBELL",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/ShipBell_01_A/T_UI_Icon_BackpackAttachment_ShipBell_01_A.T_UI_Icon_BackpackAttachment_ShipBell_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Shoes_01_A/DA_UIMetaData_BackpackAttachment_Shoes_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_SHOES01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Shoes_01_A/T_UI_Icon_BackpackAttachment_Shoes_01_A.T_UI_Icon_BackpackAttachment_Shoes_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SnowRescueKit/DA_UIMetaData_BackpackAttachment_SnowRescueKit",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_SNOWRESCUEKIT",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SnowRescueKit/T_UI_Icon_BackpackAttachment_SnowRescueKit.T_UI_Icon_BackpackAttachment_SnowRescueKit",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SpacecraftModule_01_A/DA_UIMetaData_BackpackAttachment_SpacecraftModule_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENTS_SPACECRAFTMODULE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/SpacecraftModule_01_A/T_UI_Icon_BackpackAttachment_SpacecraftModule_01_A.T_UI_Icon_BackpackAttachment_SpacecraftModule_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Spinning_Top_01_A/DA_UIMetaData_BackpackAttachment_Spinning_Top_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "SPINNINGTOP",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Spinning_Top_01_A/T_UI_Icon_BackpackAttachment_Spinning_Top_01_A.T_UI_Icon_BackpackAttachment_Spinning_Top_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
    ];
}
