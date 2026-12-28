using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack attachment outfit item in batch 2.
/// </summary>
public sealed record ItemsCharactersBatchTwoQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackAttachment_*</c> outfit item definition extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 2.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchTwoOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchTwoQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 2.
/// </summary>
public sealed record ItemsCharactersBatchTwoPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/</c> in batch 2.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchTwoUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 2
/// (<c>next-batch-items-characters-2.json</c>: 25 packages / 33 exports,
/// 25 complete [9 outfit items + 8 persistence + 8 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,444 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchTwoCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 8;
    public const int RemainingUnextractedCount = 8444;

    public static ImmutableArray<ItemsCharactersBatchTwoOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CanSixPack_01_A/DA_OI_BackpackAttachment_CanSixPack_01_A",
            "DA_OI_BackpackAttachment_CanSixPack_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/CanSixPack/DA_VP_BackpackAttachment_CanSixPack_01_A.DA_VP_BackpackAttachment_CanSixPack_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.CanSixPack01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.CanSixPack01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Canteen_01_A/DA_OI_BackpackAttachment_Canteen_01_A",
            "DA_OI_BackpackAttachment_Canteen_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Canteen/DA_VP_BackpackAttachment_Canteen_01_A.DA_VP_BackpackAttachment_Canteen_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Canteen01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Canteen01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CarbideLamp_01_A/DA_OI_BackpackAttachment_CarbideLamp_01_A",
            "DA_OI_BackpackAttachment_CarbideLamp_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/CarbideLamp_01/DA_VP_BackpackAttachment_CarbideLamp_01_A.DA_VP_BackpackAttachment_CarbideLamp_01_A"],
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
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Cauldron_01_A/DA_OI_BackpackAttachment_Cauldron_01_A",
            "DA_OI_BackpackAttachment_Cauldron_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Cauldron/DA_VP_BackpackAttachment_Cauldron_01_A.DA_VP_BackpackAttachment_Cauldron_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Cauldron01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Cauldron01A",
                "Online.Release.1.2",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CeramicVase_01_A/DA_OI_BackpackAttachment_CeramicVase_01_A",
            "DA_OI_BackpackAttachment_CeramicVase_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/CeramicVase_01/DA_VP_BackpackAttachment_CeramicVase_01_A.DA_VP_BackpackAttachment_CeramicVase_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.CeramicVase01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.CeramicVase01A",
                "Online.Release.1.36",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CircularSaw_01_A/DA_OI_BackpackAttachment_CircularSaw_01_A",
            "DA_OI_BackpackAttachment_CircularSaw_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/CircularSaw_01/DA_VP_BackpackAttachment_CircularSaw_01_A.DA_VP_BackpackAttachment_CircularSaw_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.CircularSaw01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.CircularSaw01A",
                "Online.Release.2.3",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/DivingFins/DA_OI_BackpackAttachment_DivingFins",
            "DA_OI_BackpackAttachment_DivingFins",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/DivingFins/DA_VP_BackpackAttachment_DivingFins.DA_VP_BackpackAttachment_DivingFins"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.DivingFins",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.DivingFins",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Drum/DA_OI_BackpackAttachment_Drum",
            "DA_OI_BackpackAttachment_Drum",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Drum/DA_VP_Drum.DA_VP_Drum"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Drum",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.ItemType.Skin",
                "Character.Archetype.Character_01",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Drum",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/FaxMachineDark_01_A/DA_OI_BackpackAttachment_FaxMachineDark_01_A",
            "DA_OI_BackpackAttachment_FaxMachineDark_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/FaxMachineDark_01/DA_VP_BackpackAttachment_FaxMachineDark_01_A.DA_VP_BackpackAttachment_FaxMachineDark_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.FaxMachineDark01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.FaxMachineDark01A",
                "Online.Release.2.3",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchTwoPersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CanSixPack_01_A/DA_Persistence_BackpackAttachment_CanSixPack_01_A",
            "DA_Persistence_BackpackAttachment_CanSixPack_01_A",
            "Online.Character.BackpackAttachment.CanSixPack_01_A",
            1705800065),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Canteen_01_A/DA_Persistence_BackpackAttachment_Canteen_01_A",
            "DA_Persistence_BackpackAttachment_Canteen_01_A",
            "Online.Character.BackpackAttachment.Canteen_01_A",
            378128788),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CarbideLamp_01_A/DA_Persistence_BackpackAttachment_CarbideLamp_01_A",
            "DA_Persistence_BackpackAttachment_CarbideLamp_01_A",
            "Online.Character.BackpackAttachment.CarbideLamp_01_A",
            -588218864),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Cauldron_01_A/DA_Persistence_BackpackAttachment_Cauldron_01_A",
            "DA_Persistence_BackpackAttachment_Cauldron_01_A",
            "Online.Character.BackpackAttachment.Cauldron_01_A",
            7092746),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CeramicVase_01_A/DA_Persistence_BackpackAttachment_CeramicVase_01_A",
            "DA_Persistence_BackpackAttachment_CeramicVase_01_A",
            "Online.Character.BackpackAttachment.CeramicVase_01_A",
            806183617),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CircularSaw_01_A/DA_Persistence_BackpackAttachment_CircularSaw_01_A",
            "DA_Persistence_BackpackAttachment_CircularSaw_01_A",
            "Online.Character.BackpackAttachment.CircularSaw_01_A",
            1086659396),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/DivingFins/DA_Persistence_BackpackAttachment_DivingFins",
            "DA_Persistence_BackpackAttachment_DivingFins",
            "Online.Character.BackpackAttachment.DivingFins",
            280071240),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Drum/DA_OI_BackpackAttachment_Drum_Persistence",
            "DA_OI_BackpackAttachment_Drum_Persistence",
            "Online.Character.BackpackAttachment.Drum",
            -1848363791),
    ];

    public static ImmutableArray<ItemsCharactersBatchTwoUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CanSixPack_01_A/DA_UIMetaData_BackpackAttachment_CanSixPack_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_CANSIXPACK01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CanSixPack_01_A/T_UI_Icon_BackpackAttachment_CanSixPack_01_A.T_UI_Icon_BackpackAttachment_CanSixPack_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Canteen_01_A/DA_UIMetaData_BackpackAttachment_Canteen_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_CANTEEN01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Canteen_01_A/T_UI_Icon_BackpackAttachment_Canteen_01_A.T_UI_Icon_BackpackAttachment_Canteen_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CarbideLamp_01_A/DA_UIMetaData_BackpackAttachment_CarbideLamp_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENTS_CARBIDELAMP",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CarbideLamp_01_A/T_UI_Icon_BackpackAttachment_CarbideLamp_01_A.T_UI_Icon_BackpackAttachment_CarbideLamp_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Cauldron_01_A/DA_UIMetaData_BackpackAttachment_Cauldron_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_CAULDRON",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Cauldron_01_A/T_UI_Icon_BackpackAttachment_Cauldron_01_A.T_UI_Icon_BackpackAttachment_Cauldron_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CeramicVase_01_A/DA_UIMetaData_BackpackAttachment_CeramicVase_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_CERAMICVASE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CeramicVase_01_A/T_UI_Icon_BackpackAttachment_CeramicVase_01_A.T_UI_Icon_BackpackAttachment_CeramicVase_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CircularSaw_01_A/DA_UIMetaData_BackpackAttachment_CircularSaw_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_CIRCULARSAW",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/CircularSaw_01_A/T_UI_Icon_BackpackAttachment_CircularSaw_01_A.T_UI_Icon_BackpackAttachment_CircularSaw_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/DivingFins/DA_UIMetaData_BackpackAttachment_DivingFins",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_OutfitToggles.ST_Customization_OutfitToggles",
            "ID_OUTFITTOGGLE_FLIPPERS",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/DivingFins/T_UI_Icon_BackpackAttachment_DivingFins.T_UI_Icon_BackpackAttachment_DivingFins",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Drum/DA_UIMetaData_BackpackAttachment_Drum",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_DRUM",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Drum/T_UI_Icon_BackpackAttachment_Drum.T_UI_Icon_BackpackAttachment_Drum",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
    ];
}
