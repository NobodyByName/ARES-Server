using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack charm outfit item in batch 10.
/// </summary>
public sealed record ItemsCharactersBatchTenQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackCharm_*</c> outfit item definitions extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 10.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchTenOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchTenQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 10.
/// </summary>
public sealed record ItemsCharactersBatchTenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 10.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchTenUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 10
/// (<c>next-batch-items-characters-10.json</c>: 25 packages / 34 exports,
/// 25 complete [8 outfit items + 8 persistence + 9 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 9 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,244 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchTenCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 34;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 9;
    public const int RemainingUnextractedCount = 8244;

    public static ImmutableArray<ItemsCharactersBatchTenOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BurgerPlushie_01_A/DA_OI_BackpackCharm_BurgerPlushie_01_A",
            "DA_OI_BackpackCharm_BurgerPlushie_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/BurgerPlushie_01/DA_VP_BackpackCharm_BurgerPlushie_01_A.DA_VP_BackpackCharm_BurgerPlushie_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.BurgerPlushie01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.BurgerPlushie01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CactusPot_01_A/DA_OI_BackpackCharm_CactusPot_01_A",
            "DA_OI_BackpackCharm_CactusPot_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/CactusPot_01/DA_VP_BackpackCharm_CactusPot_01_A.DA_VP_BackpackCharm_CactusPot_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.CactusPot01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.CactusPot01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CannedTomatoes_01_A/DA_OI_BackpackCharm_CannedTomatoes_01_A",
            "DA_OI_BackpackCharm_CannedTomatoes_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/CannedTomatoes_01/DA_VP_BackpackCharm_CannedTomatoes_01_A.DA_VP_BackpackCharm_CannedTomatoes_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.CannedTomatoes01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.CannedTomatoes01A",
                "Online.Release.1.29",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CarFreshner_01_A/DA_OI_BackpackCharm_CarFreshner_01_A",
            "DA_OI_BackpackCharm_CarFreshner_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/CarFreshner_01/DA_VP_BackpackCharm_CarFreshner_01_A.DA_VP_BackpackCharm_CarFreshner_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.CarFreshner01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.CarFreshner01A",
                "Online.Release.1.36",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CasettePlayer_01_A/DA_OI_BackpackCharm_CasettePlayer_01_A",
            "DA_OI_BackpackCharm_CasettePlayer_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Walkman_01/DA_VP_BackpackCharm_CasettePlayer_01_A.DA_VP_BackpackCharm_CasettePlayer_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.CasettePlayer01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.CasettePlayer01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Cassette_01_A/DA_OI_BackpackCharm_Cassette_01_A",
            "DA_OI_BackpackCharm_Cassette_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Cassette_01/DA_VP_BackpackCharm_Cassette_01_A.DA_VP_BackpackCharm_Cassette_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Cassette01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Cassette01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ChatteringTeeth/DA_OI_BackpackCharm_ChatteringTeeth",
            "DA_OI_BackpackCharm_ChatteringTeeth",
            ["/Game/Pioneer/Characters/Backpacks/Charms/TalkingTeeth_01/DA_VP_BackpackCharm_ChatteringTeeth.DA_VP_BackpackCharm_ChatteringTeeth", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.ChatteringTeeth",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.ChatteringTeeth",
                "Online.Release.1.26",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ChristmasHorn_01_A/DA_OI_BackpackCharm_ChristmasHorn_01_A",
            "DA_OI_BackpackCharm_ChristmasHorn_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/ChristmasHorn_01/DA_VP_BackpackCharm_ChristmasHorn_01_A.DA_VP_BackpackCharm_ChristmasHorn_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.ChristmasHorn01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.ChristmasHorn01A",
                "Online.Release.1.7",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchTenPersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BurgerPlushie_01_A/DA_Persistence_BackpackCharm_BurgerPlushie_01_A",
            "DA_Persistence_BackpackCharm_BurgerPlushie_01_A",
            "Online.Character.BackpackCharm.BurgerPlushie_01_A",
            242422773),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CactusPot_01_A/DA_Persistence_BackpackCharm_CactusPot_01_A",
            "DA_Persistence_BackpackCharm_CactusPot_01_A",
            "Online.Character.BackpackCharm.CactusPot_01_A",
            588506701),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CannedTomatoes_01_A/DA_Persistence_BackpackCharm_CannedTomatoes_01_A",
            "DA_Persistence_BackpackCharm_CannedTomatoes_01_A",
            "Online.Character.BackpackCharm.CannedTomatoes_01_A",
            -703890007),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CarFreshner_01_A/DA_Persistence_BackpackCharm_CarFreshner_01_A",
            "DA_Persistence_BackpackCharm_CarFreshner_01_A",
            "Online.Character.BackpackCharm.CarFreshner_01_A",
            1655099382),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CasettePlayer_01_A/DA_Persistence_BackpackCharm_CasettePlayer_01_A",
            "DA_Persistence_BackpackCharm_CasettePlayer_01_A",
            "Online.Character.BackpackCharm.CasettePlayer_01_A",
            985805630),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Cassette_01_A/DA_Persistence_BackpackCharm_Cassette_01_A",
            "DA_Persistence_BackpackCharm_Cassette_01_A",
            "Online.Character.BackpackCharm.Cassette_01_A",
            1798101245),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ChatteringTeeth/DA_Persistence_BackpackCharm_ChatteringTeeth",
            "DA_Persistence_BackpackCharm_ChatteringTeeth",
            "Online.Character.BackpackCharm.ChatteringTeeth",
            116152053),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ChristmasHorn_01_A/DA_Persistence_BackpackCharm_ChristmasHorn_01_A",
            "DA_Persistence_BackpackCharm_ChristmasHorn_01_A",
            "Online.Character.BackpackCharm.ChristmasHorn_01_A",
            1235104166),
    ];

    public static ImmutableArray<ItemsCharactersBatchTenUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BrassTap_01/DA_UIMetaData_BackpackCharm_BrassTap_01",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_BRASSTAP",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BrassTap_01/T_UI_Icon_BackpackCharm_BrassTap_01.T_UI_Icon_BackpackCharm_BrassTap_01",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BurgerPlushie_01_A/DA_UIMetaData_BackpackCharm_BurgerPlushie_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_PLUSHIEBURGER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BurgerPlushie_01_A/T_UI_Icon_BackpackCharm_BurgerPlushie_01_A.T_UI_Icon_BackpackCharm_BurgerPlushie_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CactusPot_01_A/DA_UIMetaData_BackpackCharm_CactusPot_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_POTTEDPLANT",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CactusPot_01_A/T_UI_Icon_BackpackCharm_CactusPot_01_A.T_UI_Icon_BackpackCharm_CactusPot_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CannedTomatoes_01_A/DA_UIMetaData_BackpackCharm_CannedTomatoes_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_CANNEDTOMATOES",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CannedTomatoes_01_A/T_UI_Icon_BackpackCharm_CannedTomatoes_01_A.T_UI_Icon_BackpackCharm_CannedTomatoes_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CarFreshner_01_A/DA_UIMetaData_BackpackCharm_CarFreshner_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CHARACTER_BACKPACKATTACHMENT_CARAIRFRESHENER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CarFreshner_01_A/T_UI_Icon_BackpackCharm_CarFreshner_01_A.T_UI_Icon_BackpackCharm_CarFreshner_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CasettePlayer_01_A/DA_UIMetaData_BackpackCharm_CasettePlayer_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_CASETTE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CasettePlayer_01_A/T_UI_Icon_BackpackCharm_CasettePlayer_01_A.T_UI_Icon_BackpackCharm_CasettePlayer_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Cassette_01_A/DA_UIMetaData_BackpackCharm_Cassette_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_LANCEMIXTAPE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Cassette_01_A/T_UI_Icon_BackpackCharm_Cassette_01_A.T_UI_Icon_BackpackCharm_Cassette_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ChatteringTeeth/DA_UIMetaData_BackpackCharm_ChatteringTeeth",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_CHATTERINGTEETH",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ChatteringTeeth/T_UI_Icon_BackpackCharm_ChatteringTeeth.T_UI_Icon_BackpackCharm_ChatteringTeeth",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ChristmasHorn_01_A/DA_UIMetaData_BackpackCharm_ChristmasHorn_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_CHRISTMASHORN",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ChristmasHorn_01_A/T_UI_Icon_BackpackCharm_ChristmasHorn_01_A.T_UI_Icon_BackpackCharm_ChristmasHorn_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
    ];
}
