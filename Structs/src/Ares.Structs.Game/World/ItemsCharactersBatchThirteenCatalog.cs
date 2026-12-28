using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack charm outfit item in batch 13.
/// </summary>
public sealed record ItemsCharactersBatchThirteenQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackCharm_*</c> outfit item definitions extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 13.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchThirteenOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchThirteenQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 13.
/// </summary>
public sealed record ItemsCharactersBatchThirteenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 13.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchThirteenUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 13
/// (<c>next-batch-items-characters-13.json</c>: 25 packages / 34 exports,
/// 25 complete [8 outfit items + 8 persistence + 9 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 9 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,169 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchThirteenCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 9;
    public const int RemainingUnextractedCount = 8169;

    public static ImmutableArray<ItemsCharactersBatchThirteenOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HandheldLamp_01/DA_OI_BackpackCharm_HandheldLamp_01",
            "DA_OI_BackpackCharm_HandheldLamp_01",
            ["/Game/Pioneer/Characters/Backpacks/Charms/HandheldLamp_01/DA_VP_BackpackCharm_HandheldLamp_01.DA_VP_BackpackCharm_HandheldLamp_01", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.HandheldLamp01",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.HandheldLamp01",
                "Online.Release.2.0",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Harmonica_01_A/DA_OI_BackpackCharm_Harmonica_01_A",
            "DA_OI_BackpackCharm_Harmonica_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Harmonica_01/DA_VP_BackpackCharm_Harmonica_01_A.DA_VP_BackpackCharm_Harmonica_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Harmonica01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Harmonica01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Hatchlingchick/DA_OI_BackpackCharm_Hatchlingchick",
            "DA_OI_BackpackCharm_Hatchlingchick",
            ["/Game/Pioneer/Characters/Backpacks/Charms/ChickPendant_01/DA_VP_BackpackCharm_Hatchlingchick.DA_VP_BackpackCharm_Hatchlingchick", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Hatchlingchick",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Hatchlingchick",
                "Online.Release.1.22",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HighwayTorch/DA_OI_BackpackCharm_HighwayTorch",
            "DA_OI_BackpackCharm_HighwayTorch",
            ["/Game/Pioneer/Characters/Backpacks/Charms/HighwayTorch_01/DA_VP_BackpackCharm_HighwayTorch.DA_VP_BackpackCharm_HighwayTorch", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.HighwayTorch",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.HighwayTorch",
                "Online.Release.1.13",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Horse_01/DA_OI_BackpackCharm_Horse_01",
            "DA_OI_BackpackCharm_Horse_01",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Horse_01/DA_VP_BackpackCharm_Horse_01.DA_VP_BackpackCharm_Horse_01", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Horse01",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Horse01",
                "Online.Release.1.17",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HotAirBalloon_01_A/DA_OI_BackpackCharm_HotAirBalloon_01_A",
            "DA_OI_BackpackCharm_HotAirBalloon_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/HotAirBalloon_01/DA_VP_BackpackCharm_HotAirBalloon_01_A.DA_VP_BackpackCharm_HotAirBalloon_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.HotAirBalloon01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.HotAirBalloon01A",
                "Online.Release.1.45",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/IceScrewsBundle_01_A/DA_OI_BackpackCharm_IceScrewsBundle_01_A",
            "DA_OI_BackpackCharm_IceScrewsBundle_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/IceScrewsBundle_01/DA_VP_BackpackCharm_IceScrewsBundle_01_A.DA_VP_BackpackCharm_IceScrewsBundle_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.IceScrewsBundle01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.IceScrewsBundle01A",
                "Online.Release.2.0",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Joystick_01_A/DA_OI_BackpackCharm_Joystick_01_A",
            "DA_OI_BackpackCharm_Joystick_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Joystick_01/DA_VP_BackpackCharm_Joystick_01_A.DA_VP_BackpackCharm_Joystick_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Joystick01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Joystick01A",
                "Online.Release.2.3",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchThirteenPersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HandheldLamp_01/DA_Persistence_BackpackCharm_HandheldLamp_01",
            "DA_Persistence_BackpackCharm_HandheldLamp_01",
            "Online.Character.BackpackCharm.HandheldLamp_01",
            655704445),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Harmonica_01_A/DA_Persistence_BackpackCharm_Harmonica_01_A",
            "DA_Persistence_BackpackCharm_Harmonica_01_A",
            "Online.Character.BackpackCharm.Harmonica_01_A",
            729080409),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Hatchlingchick/DA_Persistence_BackpackCharm_Hatchlingchick",
            "DA_Persistence_BackpackCharm_Hatchlingchick",
            "Online.Character.BackpackCharm.Hatchlingchick",
            -1816511586),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HighwayTorch/DA_Persistence_BackpackCharm_HighwayTorch",
            "DA_Persistence_BackpackCharm_HighwayTorch",
            "Online.Character.BackpackCharm.HighwayTorch",
            1350246447),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Horse_01/DA_Persistence_BackpackCharm_Horse_01",
            "DA_Persistence_BackpackCharm_Horse_01",
            "Online.Character.BackpackCharm.Horse_01",
            778850628),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HotAirBalloon_01_A/DA_Persistence_BackpackCharm_HotAirBalloon_01_A",
            "DA_Persistence_BackpackCharm_HotAirBalloon_01_A",
            "Online.Character.BackpackCharm.HotAirBalloon_01_A",
            -343262090),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/IceScrewsBundle_01_A/DA_Persistence_BackpackCharm_IceScrewsBundle_01_A",
            "DA_Persistence_BackpackCharm_IceScrewsBundle_01_A",
            "Online.Character.BackpackCharm.IceScrewsBundle_01_A",
            345628122),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Joystick_01_A/DA_Persistence_BackpackCharm_Joystick_01_A",
            "DA_Persistence_BackpackCharm_Joystick_01_A",
            "Online.Character.BackpackCharm.Joystick_01_A",
            274025131),
    ];

    public static ImmutableArray<ItemsCharactersBatchThirteenUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Gourd_01_A/DA_UIMetaData_BackpackCharm_Gourd_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_JAPANESEGOURD",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Gourd_01_A/T_UI_Icon_BackpackCharm_Gourd_01_A.T_UI_Icon_BackpackCharm_Gourd_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HandheldLamp_01/DA_UIMetaData_BackpackCharm_HandheldLamp_01",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CHARACTER_BACKPACKATTACHMENT_HANDHELDLAMP",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HandheldLamp_01/T_UI_Icon_BackpackCharm_HandheldLamp_01.T_UI_Icon_BackpackCharm_HandheldLamp_01",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Harmonica_01_A/DA_UIMetaData_BackpackCharm_Harmonica_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_HARMONICA",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Harmonica_01_A/T_UI_Icon_BackpackCharm_Harmonica_01_A.T_UI_Icon_BackpackCharm_Harmonica_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Hatchlingchick/DA_UIMetaData_BackpackCharm_Hatchlingchick",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_CHICKPENDANT",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Hatchlingchick/T_UI_Icon_BackpackCharm_HatchlingChick_01.T_UI_Icon_BackpackCharm_HatchlingChick_01",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HighwayTorch/DA_UIMetaData_BackpackCharm_HighwayTorch",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_HIGHWAYTORCH",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HighwayTorch/T_UI_Icon_BackpackCharm_HighwayTorch.T_UI_Icon_BackpackCharm_HighwayTorch",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Horse_01/DA_UIMetaData_BackpackCharm_Horse_01",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_ROYALSTEED",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Horse_01/T_UI_Icon_BackpackCharm_Horse_01.T_UI_Icon_BackpackCharm_Horse_01",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HotAirBalloon_01_A/DA_UIMetaData_BackpackCharm_HotAirBalloon_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_HOTAIRBALLOON",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/HotAirBalloon_01_A/T_UI_Icon_BackpackCharm_HotAirBalloon_01_A.T_UI_Icon_BackpackCharm_HotAirBalloon_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/IceScrewsBundle_01_A/DA_UIMetaData_BackpackCharm_IceScrewsBundle_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CHARACTER_BACKPACKATTACHMENT_ICESCREWS",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/IceScrewsBundle_01_A/T_UI_Icon_BackpackCharm_IceScrewsBundle_01_A.T_UI_Icon_BackpackCharm_IceScrewsBundle_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Joystick_01_A/DA_UIMetaData_BackpackCharm_Joystick_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_JOYSTICKCORSAIR",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Joystick_01_A/T_UI_Icon_BackpackCharm_Joystick_01_A.T_UI_Icon_BackpackCharm_Joystick_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
    ];
}
