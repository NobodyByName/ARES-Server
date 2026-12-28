using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack attachment outfit item in batch 6.
/// </summary>
public sealed record ItemsCharactersBatchSixQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackAttachment_*</c> outfit item definition extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 6.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchSixOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchSixQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 6.
/// </summary>
public sealed record ItemsCharactersBatchSixPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 6.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, absent optional fields, and unresolved <c>PersistenceDataAsset</c> import
/// references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchSixUiMetaDataDefinition(
    string PackagePath,
    string ExportName,
    string? OuterUIMetaDataAsset,
    string? PersistenceDataAsset,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string ImagePath,
    string TypeTag,
    bool? TextureRequiresContrastColorOnBrightBackgrounds,
    int? SortingPriority);

/// <summary>
/// Exact cooked items/characters catalog entries extracted from
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 6
/// (<c>next-batch-items-characters-6.json</c>: 25 packages / 33 exports,
/// 25 complete [8 outfit items + 9 persistence + 8 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,344 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchSixCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 8;
    public const int RemainingUnextractedCount = 8344;

    public static ImmutableArray<ItemsCharactersBatchSixOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/OxygenRespirator_01_A/DA_OI_BackpackAttachment_OxygenRespirator_01_A",
            "DA_OI_BackpackAttachment_OxygenRespirator_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/OxygenRespirator_01/DA_VP_BackpackAttachment_OxygenRespirator_01_A.DA_VP_BackpackAttachment_OxygenRespirator_01_A"],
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
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Panettone_01_A/DA_OI_BackpackAttachment_Panettone_01_A",
            "DA_OI_BackpackAttachment_Panettone_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Panettone_01/DA_VP_BackpackAttachment_Panettone_01_A.DA_VP_BackpackAttachment_Panettone_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Panettone01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Panettone01A",
                "Online.Release.2.3",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/PicnicBasket_01_A/DA_OI_BackpackAttachment_PicnicBasket_01_A",
            "DA_OI_BackpackAttachment_PicnicBasket_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/PicnicBasket_01/DA_VP_BackpackAttachment_PicnicBasket_01_A.DA_VP_BackpackAttachment_PicnicBasket_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.PicnicBasket01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.PicnicBasket01A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/PocketExtinguisher_01_A/DA_OI_BackpackAttachment_PocketExtinguisher_01_A",
            "DA_OI_BackpackAttachment_PocketExtinguisher_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/PocketExtinguisher_01/DA_VP_BackpackAttachment_PocketExtinguisher_01_A.DA_VP_BackpackAttachment_PocketExtinguisher_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.PocketExtinguisher01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.PocketExtinguisher01A",
                "Online.Release.1.36",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Radiopack_01_A/DA_OI_BackpackAttachment_Radiopack_01_A",
            "DA_OI_BackpackAttachment_Radiopack_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Radiopack/DA_VP_BackpackAttachment_Radiopack_01_A.DA_VP_BackpackAttachment_Radiopack_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Radiopack01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Radiopack01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Radiopack_02_A/DA_OI_BackpackAttachment_Radiopack_02_A",
            "DA_OI_BackpackAttachment_Radiopack_02_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Radiopack/DA_VP_BackpackAttachment_Radiopack_02_A.DA_VP_BackpackAttachment_Radiopack_02_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Radiopack02A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Radiopack02A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RecordPlayer_01/DA_OI_BackpackAttachment_RecordPlayer_01",
            "DA_OI_BackpackAttachment_RecordPlayer_01",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/RecordPlayer_01/DA_VP_BackpackAttachment_RecordPlayer_01.DA_VP_BackpackAttachment_RecordPlayer_01"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Recorder01",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Recorder01",
                "Online.Release.1.17",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RenegadeCenser_01_A/DA_OI_BackpackAttachment_RenegadeCenser_01_A",
            "DA_OI_BackpackAttachment_RenegadeCenser_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/RenegadeCenser_01/DA_VP_BackpackAttachment_RenegadeCenser_01_A.DA_VP_BackpackAttachment_RenegadeCenser_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.RenegadeCenser01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.RenegadeCenser01A",
                "Online.Release.2.0",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchSixPersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/None/DA_OI_BackpackAttachment_None_Persistence",
            "DA_OI_BackpackAttachment_None_Persistence",
            "Online.Character.BackpackAttachment.None",
            338295859),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/OxygenRespirator_01_A/DA_Persistence_BackpackAttachment_OxygenRespirator_01_A",
            "DA_Persistence_BackpackAttachment_OxygenRespirator_01_A",
            "Online.Character.BackpackAttachment.OxygenRespirator_01_A",
            1169782752),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Panettone_01_A/DA_Persistence_BackpackAttachment_Panettone_01_A",
            "DA_Persistence_BackpackAttachment_Panettone_01_A",
            "Online.Character.BackpackAttachment.Panettone_01_A",
            225193390),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/PicnicBasket_01_A/DA_Persistence_BackpackAttachment_PicnicBasket_01_A",
            "DA_Persistence_BackpackAttachment_PicnicBasket_01_A",
            "Online.Character.BackpackAttachment.PicnicBasket_01_A",
            -517869445),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/PocketExtinguisher_01_A/DA_Persistence_BackpackAttachment_PocketExtinguisher_01_A",
            "DA_Persistence_BackpackAttachment_PocketExtinguisher_01_A",
            "Online.Character.BackpackAttachment.PocketExtinguisher_01_A",
            -121809421),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Radiopack_01_A/DA_Persistence_BackpackAttachment_Radiopack_01_A",
            "DA_Persistence_BackpackAttachment_Radiopack_01_A",
            "Online.Character.BackpackAttachment.Radiopack_01_A",
            1259101818),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Radiopack_02_A/DA_Persistence_BackpackAttachment_Radiopack_02_A",
            "DA_Persistence_BackpackAttachment_Radiopack_02_A",
            "Online.Character.BackpackAttachment.Radiopack_02_A",
            -1961476439),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RecordPlayer_01/DA_Persistence_BackpackAttachment_RecordPlayer_01",
            "DA_Persistence_BackpackAttachment_RecordPlayer_01",
            "Online.Character.BackpackAttachment.Recorder_01",
            511677369),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RenegadeCenser_01_A/DA_Persistence_BackpackAttachment_RenegadeCenser_01_A",
            "DA_Persistence_BackpackAttachment_RenegadeCenser_01_A",
            "Online.Character.BackpackAttachment.RenegadeCenser_01_A",
            1801337378),
    ];

    public static ImmutableArray<ItemsCharactersBatchSixUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/None/DA_UIMetaData_BackpackAttachment_None",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_CharacterCustomizationOptions.ST_CharacterCustomizationOptions",
            "ID_CHARACTERCUSTOMIZATIONOPTIONS_NONE",
            null,
            "/Game/Pioneer/UI/Assets/Icons/T_UI_Category_None.T_UI_Category_None",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment",
            true,
            10000),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/OxygenRespirator_01_A/DA_UIMetaData_BackpackAttachment_OxygenRespirator_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENTS_OXYGENRESPIRATOR",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/OxygenRespirator_01_A/T_UI_Icon_BackpackAttachment_OxygenRespirator_01_A.T_UI_Icon_BackpackAttachment_OxygenRespirator_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment",
            null,
            null),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Panettone_01_A/DA_UIMetaData_BackpackAttachment_Panettone_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_PANETTONE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Panettone_01_A/T_UI_Icon_BackpackAttachment_Panettone_01_A.T_UI_Icon_BackpackAttachment_Panettone_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment",
            null,
            null),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/PicnicBasket_01_A/DA_UIMetaData_BackpackAttachment_PicnicBasket_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_PICNICBASKET",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/PicnicBasket_01_A/T_UI_Icon_BackpackAttachment_PicnicBasket_01_A.T_UI_Icon_BackpackAttachment_PicnicBasket_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment",
            null,
            null),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/PocketExtinguisher_01_A/DA_UIMetaData_BackpackAttachment_PocketExtinguisher_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_POCKETEXTINGUISHER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/PocketExtinguisher_01_A/T_UI_Icon_BackpackAttachment_PocketExtinguisher_01_A.T_UI_Icon_BackpackAttachment_PocketExtinguisher_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment",
            null,
            null),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Radiopack_01_A/DA_UIMetaData_BackpackAttachment_Radiopack_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_RADIOPACK02A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Radiopack_01_A/T_UI_Icon_BackpackAttachment_Radiopack_01_A.T_UI_Icon_BackpackAttachment_Radiopack_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment",
            null,
            null),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Radiopack_02_A/DA_UIMetaData_BackpackAttachment_Radiopack_02_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_RADIOPACK01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Radiopack_02_A/T_UI_Icon_BackpackAttachment_Radiopack_02_A.T_UI_Icon_BackpackAttachment_Radiopack_02_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment",
            null,
            null),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RecordPlayer_01/DA_UIMetaData_BackpackAttachment_RecordPlayer_01",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENTS_RECORDEPLAYER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/RecordPlayer_01/T_UI_Icon_BackpackAttachment_RecordPlayer_01.T_UI_Icon_BackpackAttachment_RecordPlayer_01",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment",
            null,
            null),
    ];
}
