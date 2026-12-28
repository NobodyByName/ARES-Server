using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack attachment outfit item in batch 4.
/// </summary>
public sealed record ItemsCharactersBatchFourQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackAttachment_*</c> outfit item definition extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 4.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchFourOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchFourQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 4.
/// </summary>
public sealed record ItemsCharactersBatchFourPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 4.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Namespace</c>
/// / <c>Source</c> strings, and unresolved <c>PersistenceDataAsset</c> import references
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchFourUiMetaDataDefinition(
    string PackagePath,
    string ExportName,
    string? OuterUIMetaDataAsset,
    string? PersistenceDataAsset,
    string? DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string ImagePath,
    string TypeTag);

/// <summary>
/// Exact cooked items/characters catalog entries extracted from
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 4
/// (<c>next-batch-items-characters-4.json</c>: 25 packages / 34 exports,
/// 25 complete [8 outfit items + 8 persistence + 9 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 9 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,394 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchFourCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 9;
    public const int RemainingUnextractedCount = 8394;

    public static ImmutableArray<ItemsCharactersBatchFourOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasCanister_01_A/DA_OI_BackpackAttachment_GasCanister_01_A",
            "DA_OI_BackpackAttachment_GasCanister_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/GasCanister/DA_VP_BackpackAttachment_GasCanister_01_A.DA_VP_BackpackAttachment_GasCanister_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.GasCanister01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.GasCanister01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasCanister_02_A/DA_OI_BackpackAttachment_GasCanister_02_A",
            "DA_OI_BackpackAttachment_GasCanister_02_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/GasCanister_02/DA_VP_BackpackAttachment_GasCanister_02_A.DA_VP_BackpackAttachment_GasCanister_02_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.GasCanister02A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.GasCanister02A",
                "Online.Release.1.2",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasolineCan_01_A/DA_OI_BackpackAttachment_GasolineCan_01_A",
            "DA_OI_BackpackAttachment_GasolineCan_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/GasolineCan_01/DA_VP_BackpackAttachment_GasolineCan_01_A.DA_VP_BackpackAttachment_GasolineCan_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.GasolineCan01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.GasolineCan01A",
                "Online.Release.1.36",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GaugeBox_01_A/DA_OI_BackpackAttachment_GaugeBox_01_A",
            "DA_OI_BackpackAttachment_GaugeBox_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/GaugeBox/DA_VP_BackpackAttachment_GaugeBox_01_A.DA_VP_BackpackAttachment_GaugeBox_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.GaugeBox01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.GaugeBox01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Globe_01_A/DA_OI_BackpackAttachment_Globe_01_A",
            "DA_OI_BackpackAttachment_Globe_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Globe_01/DA_VP_BackpackAttachment_Globe_01_A.DA_VP_BackpackAttachment_Globe_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Globe01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Globe01A",
                "Online.Release.1.17",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GrainSack_01_A/DA_OI_BackpackAttachment_GrainSack_01_A",
            "DA_OI_BackpackAttachment_GrainSack_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/GrainSack/DA_VP_BackpackAttachment_GrainSack_01_A.DA_VP_BackpackAttachment_GrainSack_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.GrainSack01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.GrainSack01A",
                "Online.Release.1.2",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Hookah/DA_OI_BackpackAttachment_Hookah",
            "DA_OI_BackpackAttachment_Hookah",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Hookah/DA_VP_Hookah_Hookah.DA_VP_Hookah_Hookah"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Hookah",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.ItemType.Skin",
                "Character.Archetype.Character_01",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Hookah",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/HoseBundle/DA_OI_BackpackAttachment_HoseBundle",
            "DA_OI_BackpackAttachment_HoseBundle",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/HoseBunde_01/DA_VP_BackpackAttachment_HoseBundle.DA_VP_BackpackAttachment_HoseBundle"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.HoseBundle",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.HoseBundle",
                "Online.Release.1.7",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchFourPersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasCanister_01_A/DA_Persistence_BackpackAttachment_GasCanister_01_A",
            "DA_Persistence_BackpackAttachment_GasCanister_01_A",
            "Online.Character.BackpackAttachment.GasCanister_01_A",
            -568636219),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasCanister_02_A/DA_Persistence_BackpackAttachment_GasCanister_02_A",
            "DA_Persistence_BackpackAttachment_GasCanister_02_A",
            "Online.Character.BackpackAttachment.GasCanister_02_A",
            -2041569455),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasolineCan_01_A/DA_Persistence_BackpackAttachment_GasolineCan_01_A",
            "DA_Persistence_BackpackAttachment_GasolineCan_01_A",
            "Online.Character.BackpackAttachment.GasolineCan_01_A",
            365018688),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GaugeBox_01_A/DA_Persistence_BackpackAttachment_GaugeBox_01_A",
            "DA_Persistence_BackpackAttachment_GaugeBox_01_A",
            "Online.Character.BackpackAttachment.GaugeBox_01_A",
            1800014709),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Globe_01_A/DA_Persistence_BackpackAttachment_Globe_01_A",
            "DA_Persistence_BackpackAttachment_Globe_01_A",
            "Online.Character.BackpackAttachment.Globe_01_A",
            1462643127),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GrainSack_01_A/DA_Persistence_BackpackAttachment_GrainSack_01_A",
            "DA_Persistence_BackpackAttachment_GrainSack_01_A",
            "Online.Character.BackpackAttachment.GrainSack_01_A",
            -523619343),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Hookah/DA_OI_BackpackAttachment_Hookah_Persistence",
            "DA_OI_BackpackAttachment_Hookah_Persistence",
            "Online.Character.BackpackAttachment.Hookah",
            -1744266696),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/HoseBundle/DA_Persistence_BackpackAttachment_HoseBundle",
            "DA_Persistence_BackpackAttachment_HoseBundle",
            "Online.Character.BackpackAttachment.HoseBundle",
            159531742),
    ];

    public static ImmutableArray<ItemsCharactersBatchFourUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GameConsole_01_A/DA_UIMetaData_BackpackAttachment_GameConsole_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_GAMECONSOLE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GameConsole_01_A/T_UI_Icon_BackpackAttachment_GameConsole_01_A.T_UI_Icon_BackpackAttachment_GameConsole_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasCanister_01_A/DA_UIMetaData_BackpackAttachment_GasCanister_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_GASCANISTER01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasCanister_01_A/T_UI_Icon_BackpackAttachment_GasCanister_01_A.T_UI_Icon_BackpackAttachment_GasCanister_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasCanister_02_A/DA_UIMetaData_BackpackAttachment_GasCanister_02_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_GASCANISTER02A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasCanister_02_A/T_UI_Icon_BackpackAttachment_GasCanister_02_A.T_UI_Icon_BackpackAttachment_GasCanister_02_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasolineCan_01_A/DA_UIMetaData_BackpackAttachment_GasolineCan_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            null,
            "15F65D75434F95BA09ED63899CF845D5",
            "GasolineCan_01_A",
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GasolineCan_01_A/T_UI_Icon_BackpackAttachment_GasolineCan_01_A.T_UI_Icon_BackpackAttachment_GasolineCan_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GaugeBox_01_A/DA_UIMetaData_BackpackAttachment_GaugeBox_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_GAUGEBOX01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GaugeBox_01_A/T_UI_Icon_BackpackAttachment_GaugeBox_01_A.T_UI_Icon_BackpackAttachment_GaugeBox_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Globe_01_A/DA_UIMetaData_BackpackAttachment_Globe_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENTS_GLOBE_01_A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Globe_01_A/T_UI_Icon_BackpackAttachment_Globe_01_A.T_UI_Icon_BackpackAttachment_Globe_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GrainSack_01_A/DA_UIMetaData_BackpackAttachment_GrainSack_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_GRAINSACK",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/GrainSack_01_A/T_UI_Icon_BackpackAttachment_GrainSack_01_A.T_UI_Icon_BackpackAttachment_GrainSack_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Hookah/DA_UIMetaData_BackpackAttachment_Hookah",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_HOOKAH",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Hookah/T_UI_Icon_BackpackAttachment_Hookah.T_UI_Icon_BackpackAttachment_Hookah",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/HoseBundle/DA_UIMetaData_BackpackAttachment_HoseBundle",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_CharacterCustomizationOptions.ST_CharacterCustomizationOptions",
            "ID_CHARACTERCUSTOMIZATIONOPTIONS_HOSE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/HoseBundle/T_UI_Icon_BackpackAttachment_HoseBundle.T_UI_Icon_BackpackAttachment_HoseBundle",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
    ];
}
