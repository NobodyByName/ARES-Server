using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack attachment or charm outfit item in batch 8.
/// </summary>
public sealed record ItemsCharactersBatchEightQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackAttachment_*</c> and <c>DA_OI_BackpackCharm_*</c> outfit item
/// definitions extracted from <c>/Game/Pioneer/Items/Characters/Skins/</c> in batch 8.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchEightOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchEightQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/</c> in batch 8.
/// </summary>
public sealed record ItemsCharactersBatchEightPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/</c> in batch 8.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchEightUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 8
/// (<c>next-batch-items-characters-8.json</c>: 25 packages / 33 exports,
/// 25 complete [9 outfit items + 8 persistence + 8 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,294 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchEightCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 8;
    public const int RemainingUnextractedCount = 8294;

    public static ImmutableArray<ItemsCharactersBatchEightOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/StrawRam_01_A/DA_OI_BackpackAttachment_StrawRam_01_A",
            "DA_OI_BackpackAttachment_StrawRam_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/StrawRam_01/DA_VP_BackpackAttachment_StrawRam_01_A.DA_VP_BackpackAttachment_StrawRam_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.StrawRam01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.StrawRam01A",
                "Online.Release.2.9",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/TickTrophy_01_A/DA_OI_BackpackAttachment_TickTrophy_01_A",
            "DA_OI_BackpackAttachment_TickTrophy_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/TickTrophy_01/DA_VP_BackpackAttachment_TickTrophy_01_A.DA_VP_BackpackAttachment_TickTrophy_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.TickTrophy01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.TickTrophy01A",
                "Online.Release.1.42",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/ToolBag_01_A/DA_OI_BackpackAttachment_ToolBag_01_A",
            "DA_OI_BackpackAttachment_ToolBag_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/ToolBag_01/DA_VP_BackpackAttachment_ToolBag_01_A.DA_VP_BackpackAttachment_ToolBag_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.ToolBag01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.ToolBag01A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/TrainWhistle_01_A/DA_OI_BackpackAttachment_TrainWhistle_01_A",
            "DA_OI_BackpackAttachment_TrainWhistle_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/TrainWhistle_01/DA_VP_BackpackAttachment_TrainWhistle_01_A.DA_VP_BackpackAttachment_TrainWhistle_01_A"],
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
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Waterskin_01_A/DA_OI_BackpackAttachment_Waterskin_01_A",
            "DA_OI_BackpackAttachment_Waterskin_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/Waterskin/DA_VP_BackpackAttachment_Waterskin_01_A.DA_VP_BackpackAttachment_Waterskin_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.Waterskin01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.Waterskin01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/WeaponsCase/DA_OI_BackpackAttachment_WeaponsCase",
            "DA_OI_BackpackAttachment_WeaponsCase",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/WeaponsCase/DA_VP_BackpackAttachment_WeaponsCase.DA_VP_BackpackAttachment_WeaponsCase"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.WeaponsCase",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.WeaponsCase",
                "Online.Release.1.22",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/WickerBasket_01_A/DA_OI_BackpackAttachment_WickerBasket_01_A",
            "DA_OI_BackpackAttachment_WickerBasket_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Attachments/WickerBasket_01/DA_VP_BackpackAttachment_WickerBasket_01_A.DA_VP_BackpackAttachment_WickerBasket_01_A"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackAttachment",
                    "Item.Flag.Unique",
                    "Character.Skin.WickerBasket01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackAttachment",
                "Item.Flag.Unique",
                "Character.Skin.WickerBasket01A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Anchor_01_A/DA_OI_BackpackCharm_Anchor_01_A",
            "DA_OI_BackpackCharm_Anchor_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Anchor_01/DA_VP_BackpackCharm_Anchor_01_A.DA_VP_BackpackCharm_Anchor_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Anchor01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Anchor01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Anemometer_01/DA_OI_BackpackCharm_Anemometer_01",
            "DA_OI_BackpackCharm_Anemometer_01",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Anemometer_01/DA_VP_BackpackCharm_Anemometer_01.DA_VP_BackpackCharm_Anemometer_01", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Anemometer01",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Anemometer01",
                "Online.Release.1.17",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchEightPersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/StrawRam_01_A/DA_Persistence_BackpackAttachment_StrawRam_01_A",
            "DA_Persistence_BackpackAttachment_StrawRam_01_A",
            "Online.Character.BackpackAttachment.StrawRam_01_A",
            1228129980),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/TickTrophy_01_A/DA_Persistence_BackpackAttachment_TickTrophy_01_A",
            "DA_Persistence_BackpackAttachment_TickTrophy_01_A",
            "Online.Character.BackpackAttachment.TickTrophy_01_A",
            2094056094),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/ToolBag_01_A/DA_Persistence_BackpackAttachment_ToolBag_01_A",
            "DA_Persistence_BackpackAttachment_ToolBag_01_A",
            "Online.Character.BackpackAttachment.ToolBag_01_A",
            1995882061),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/TrainWhistle_01_A/DA_Persistence_BackpackAttachment_TrainWhistle_01_A",
            "DA_Persistence_BackpackAttachment_TrainWhistle_01_A",
            "Online.Character.BackpackAttachment.TrainWhistle_01_A",
            -1644638909),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Waterskin_01_A/DA_Persistence_BackpackAttachment_Waterskin_01_A",
            "DA_Persistence_BackpackAttachment_Waterskin_01_A",
            "Online.Character.BackpackAttachment.Waterskin_01_A",
            2060146068),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/WeaponsCase/DA_Persistence_BackpackAttachment_WeaponsCase",
            "DA_Persistence_BackpackAttachment_WeaponsCase",
            "Online.Character.BackpackAttachment.WeaponsCase",
            934588462),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/WickerBasket_01_A/DA_Persistence_BackpackAttachment_WickerBasket_01_A",
            "DA_Persistence_BackpackAttachment_WickerBasket_01_A",
            "Online.Character.BackpackAttachment.WickerBasket_01_A",
            70670259),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Anchor_01_A/DA_Persistence_BackpackCharm_Anchor_01_A",
            "DA_Persistence_BackpackCharm_Anchor_01_A",
            "Online.Character.BackpackCharm.Anchor_01_A",
            872801003),
    ];

    public static ImmutableArray<ItemsCharactersBatchEightUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/StrawRam_01_A/DA_UIMetaData_BackpackAttachment_StrawRam_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_STRAWRAM",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/StrawRam_01_A/T_UI_Icon_BackpackAttachment_StrawRam_01_A.T_UI_Icon_BackpackAttachment_StrawRam_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/TickTrophy_01_A/DA_UIMetaData_BackpackAttachment_TickTrophy_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_TICKTROPHY",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/TickTrophy_01_A/T_UI_Icon_BackpackAttachment_TickTrophy_01_A.T_UI_Icon_BackpackAttachment_TickTrophy_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/ToolBag_01_A/DA_UIMetaData_BackpackAttachment_ToolBag_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_TOOLBAG",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/ToolBag_01_A/T_UI_Icon_BackpackAttachment_ToolBag_01_A.T_UI_Icon_BackpackAttachment_ToolBag_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/TrainWhistle_01_A/DA_UIMetaData_BackpackAttachment_TrainWhistle_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENTS_TRAINWHISTLE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/TrainWhistle_01_A/T_UI_Icon_BackpackAttachment_TrainWhistle_01_A.T_UI_Icon_BackpackAttachment_TrainWhistle_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Waterskin_01_A/DA_UIMetaData_BackpackAttachment_Waterskin_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_WATERSKIN01A",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/Waterskin_01_A/T_UI_Icon_BackpackAttachment_Waterskin_01_A.T_UI_Icon_BackpackAttachment_Waterskin_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/WeaponsCase/DA_UIMetaData_BackpackAttachment_WeaponsCase",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_WEAPONSCASE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/WeaponsCase/T_UI_Icon_BackpackAttachment_WeaponsCase.T_UI_Icon_BackpackAttachment_WeaponsCase",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/WickerBasket_01_A/DA_UIMetaData_BackpackAttachment_WickerBasket_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_WICKERBASKET",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackAttachment/WickerBasket_01_A/T_UI_Icon_BackpackAttachment_WickerBasket_01_A.T_UI_Icon_BackpackAttachment_WickerBasket_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Attachment"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Anchor_01_A/DA_UIMetaData_BackpackCharm_Anchor_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_ANCHOR",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Anchor_01_A/T_UI_Icon_BackpackCharm_Anchor_01_A.T_UI_Icon_BackpackCharm_Anchor_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
    ];
}
