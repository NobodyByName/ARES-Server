using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack attachment outfit item in batch 5.
/// </summary>
public sealed record ItemsCharactersBatchFiveQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackAttachment_*</c> outfit item definition extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 5.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchFiveOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchFiveQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 5.
/// </summary>
public sealed record ItemsCharactersBatchFivePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 5.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchFiveUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 5
/// (<c>next-batch-items-characters-5.json</c>: 25 packages / 33 exports,
/// 25 complete [9 outfit items + 8 persistence + 8 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,369 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchFiveCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 8;
    public const int RemainingUnextractedCount = 8369;

    public static ImmutableArray<ItemsCharactersBatchFiveOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/HydraulicPump_01_A/DA_OI_BackpackAttachment_HydraulicPump_01_A",
            "DA_OI_BackpackAttachment_HydraulicPump_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/HydraulicPump_01/DA_VP_BackpackAttachment_HydraulicPump_01_A.DA_VP_BackpackAttachment_HydraulicPump_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.HydraulicPump01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.HydraulicPump01A",
                "Online.Release.1.36",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/InfraredTransmitter_01_A/DA_OI_BackpackAttachment_InfraredTransmitter_01_A",
            "DA_OI_BackpackAttachment_InfraredTransmitter_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/InfraredTransmitter_01/DA_VP_BackpackAttachment_InfraredTransmitter_01_A.DA_VP_BackpackAttachment_InfraredTransmitter_01_A"],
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
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Keyboard_01_A/DA_OI_BackpackAttachment_Keyboard_01_A",
            "DA_OI_BackpackAttachment_Keyboard_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Keyboard_01/DA_VP_BackpackAttachment_Keyboard_01_A.DA_VP_BackpackAttachment_Keyboard_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Keyboard01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Keyboard01A",
                "Online.Release.2.3",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/LithiumPack_01_A/DA_OI_BackpackAttachment_LithiumPack_01_A",
            "DA_OI_BackpackAttachment_LithiumPack_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/LithiumPack_01/DA_VP_BackpackAttachment_LithiumPack_01_A.DA_VP_BackpackAttachment_LithiumPack_01_A"],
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
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Mailbox_01_A/DA_OI_BackpackAttachment_Mailbox_01_A",
            "DA_OI_BackpackAttachment_Mailbox_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Mailbox_01/DA_VP_BackpackAttachment_Mailbox_01_A.DA_VP_BackpackAttachment_Mailbox_01_A"],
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
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Maps_01_A/DA_OI_BackpackAttachment_Maps_01_A",
            "DA_OI_BackpackAttachment_Maps_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Maps_01/DA_VP_BackpackAttachment_Maps_01_A.DA_VP_BackpackAttachment_Maps_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Maps01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Maps01A",
                "Online.Release.1.17",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Mine/DA_OI_BackpackAttachment_Mine",
            "DA_OI_BackpackAttachment_Mine",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Mine/DA_VP_Mine_Mine.DA_VP_Mine_Mine"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Mine",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.ItemType.Skin",
                "Character.Archetype.Character_01",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Mine",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/NomadJug_01_A/DA_OI_BackpackAttachment_NomadJug_01_A",
            "DA_OI_BackpackAttachment_NomadJug_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/NomadJug_01/DA_VP_BackpackAttachment_NomadJug_01_A.DA_VP_BackpackAttachment_NomadJug_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.NomadJug01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.NomadJug01A",
                "Online.Release.1.33",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/None/DA_OI_BackpackAttachment_None",
            "DA_OI_BackpackAttachment_None",
            [],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.None",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.ItemType.Skin",
                "Character.Archetype.Character_01",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.None",
                "Online.Release.Base",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchFivePersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/HydraulicPump_01_A/DA_Persistence_BackpackAttachment_HydraulicPump_01_A",
            "DA_Persistence_BackpackAttachment_HydraulicPump_01_A",
            "Online.Character.BackpackAttachment.HydraulicPump_01_A",
            -1710927261),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/InfraredTransmitter_01_A/DA_Persistence_BackpackAttachment_InfraredTransmitter_01_A",
            "DA_Persistence_BackpackAttachment_InfraredTransmitter_01_A",
            "Online.Character.BackpackAttachment.InfraredTransmitter_01_A",
            432301255),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Keyboard_01_A/DA_Persistence_BackpackAttachment_Keyboard_01_A",
            "DA_Persistence_BackpackAttachment_Keyboard_01_A",
            "Online.Character.BackpackAttachment.Keyboard_01_A",
            520532739),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/LithiumPack_01_A/DA_Persistence_BackpackAttachment_LithiumPack_01_A",
            "DA_Persistence_BackpackAttachment_LithiumPack_01_A",
            "Online.Character.BackpackAttachment.LithiumPack_01_A",
            -2004334392),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Mailbox_01_A/DA_Persistence_BackpackAttachment_Mailbox_01_A",
            "DA_Persistence_BackpackAttachment_Mailbox_01_A",
            "Online.Character.BackpackAttachment.Mailbox_01_A",
            -627496112),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Maps_01_A/DA_Persistence_BackpackAttachment_Maps_01_A",
            "DA_Persistence_BackpackAttachment_Maps_01_A",
            "Online.Character.BackpackAttachment.Maps_01_A",
            -2096955525),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Mine/DA_OI_BackpackAttachment_Mine_Persistence",
            "DA_OI_BackpackAttachment_Mine_Persistence",
            "Online.Character.BackpackAttachment.Mine",
            1601220944),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/NomadJug_01_A/DA_Persistence_BackpackAttachment_NomadJug_01_A",
            "DA_Persistence_BackpackAttachment_NomadJug_01_A",
            "Online.Character.BackpackAttachment.NomadJug_01_A",
            152824312),
    ];

    public static ImmutableArray<ItemsCharactersBatchFiveUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/HydraulicPump_01_A/DA_UIMetaData_BackpackAttachment_HydraulicPump_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_HYDRAULICPUMP",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/HydraulicPump_01_A/T_UI_Icon_BackpackAttachment_HydraulicPump_01_A.T_UI_Icon_BackpackAttachment_HydraulicPump_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/InfraredTransmitter_01_A/DA_UIMetaData_BackpackAttachment_InfraredTransmitter_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENTS_INFRAREDTRANSMITTER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/InfraredTransmitter_01_A/T_UI_Icon_BackpackAttachment_InfraredTransmitter_01_A.T_UI_Icon_BackpackAttachment_InfraredTransmitter_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Keyboard_01_A/DA_UIMetaData_BackpackAttachment_Keyboard_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_KEYBOARDCORSAIR",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Keyboard_01_A/T_UI_Icon_BackpackAttachment_Keyboard_01_A.T_UI_Icon_BackpackAttachment_Keyboard_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/LithiumPack_01_A/DA_UIMetaData_BackpackAttachment_LithiumPack_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_LITHIUMPACK",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/LithiumPack_01_A/T_UI_Icon_BackpackAttachment_LithiumPack_01_A.T_UI_Icon_BackpackAttachment_LithiumPack_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Mailbox_01_A/DA_UIMetaData_BackpackAttachment_Mailbox_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENTS_MAILBOX",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Mailbox_01_A/T_UI_Icon_BackpackAttachment_Mailbox_01_A.T_UI_Icon_BackpackAttachment_Mailbox_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Maps_01_A/DA_UIMetaData_BackpackAttachment_Maps_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENTS_MAPS",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Maps_01_A/T_UI_Icon_BackpackAttachment_Maps_01_A.T_UI_Icon_BackpackAttachment_Maps_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Mine/DA_UIMetaData_BackpackAttachment_Mine",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_MINE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Mine/T_UI_Icon_BackpackAttachment_Mine.T_UI_Icon_BackpackAttachment_Mine",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/NomadJug_01_A/DA_UIMetaData_BackpackAttachment_NomadJug_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_NOMADJUG",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/NomadJug_01_A/T_UI_Icon_BackpackAttachment_NomadJug_01_A.T_UI_Icon_BackpackAttachment_NomadJug_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
    ];
}
