using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack charm outfit item in batch 12.
/// </summary>
public sealed record ItemsCharactersBatchTwelveQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackCharm_*</c> outfit item definitions extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 12.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchTwelveOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchTwelveQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 12.
/// </summary>
public sealed record ItemsCharactersBatchTwelvePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 12.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchTwelveUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 12
/// (<c>next-batch-items-characters-12.json</c>: 25 packages / 33 exports,
/// 25 complete [8 outfit items + 9 persistence + 8 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,194 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchTwelveCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 8;
    public const int RemainingUnextractedCount = 8194;

    public static ImmutableArray<ItemsCharactersBatchTwelveOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FieldGlass_01_A/DA_OI_BackpackCharm_FieldGlass_01_A",
            "DA_OI_BackpackCharm_FieldGlass_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/FieldGlass_01/DA_VP_BackpackCharm_FieldGlass_01_A.DA_VP_BackpackCharm_FieldGlass_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.FieldGlass01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.FieldGlass01A",
                "Online.Release.1.17",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FilmReel_01_A/DA_OI_BackpackCharm_FilmReel_01_A",
            "DA_OI_BackpackCharm_FilmReel_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/FilmReel_01/DA_VP_BackpackCharm_FilmReel_01_A.DA_VP_BackpackCharm_FilmReel_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.FilmReel01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.FilmReel01A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Fish_01_A/DA_OI_BackpackCharm_Fish_01_A",
            "DA_OI_BackpackCharm_Fish_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Fish_01/DA_VP_BackpackCharm_Fish_01_A.DA_VP_BackpackCharm_Fish_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Fish01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Fish01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Floater_01_A/DA_OI_BackpackCharm_Floater_01_A",
            "DA_OI_BackpackCharm_Floater_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Floater_01/DA_VP_BackpackCharm_Floater_01_A.DA_VP_BackpackCharm_Floater_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Floater01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Floater01A",
                "Online.Release.1.26",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FloppyDisk_01_A/DA_OI_BackpackCharm_FloppyDisk_01_A",
            "DA_OI_BackpackCharm_FloppyDisk_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/FloppyDisk_01/DA_VP_BackpackCharm_FloppyDisk_01_A.DA_VP_BackpackCharm_FloppyDisk_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.FloppyDisk01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.FloppyDisk01A",
                "Online.Release.1.26",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/GearBracelet_01_A/DA_OI_BackpackCharm_GearBracelet_01_A",
            "DA_OI_BackpackCharm_GearBracelet_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/GearBracelet_01/DA_VP_BackpackCharm_GearBracelet_01_A.DA_VP_BackpackCharm_GearBracelet_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.GearBracelet01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.GearBracelet01A",
                "Online.Release.2.0",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/GlowstickBundle_01_A/DA_OI_BackpackCharm_GlowstickBundle_01_A",
            "DA_OI_BackpackCharm_GlowstickBundle_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/GlowstickBundle_01/DA_VP_BackpackCharm_GlowstickBundle_01_A.DA_VP_BackpackCharm_GlowstickBundle_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.GlowstickBundle01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.GlowstickBundle01A",
                "Online.Release.1.26",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Gourd_01_A/DA_OI_BackpackCharm_Gourd_01_A",
            "DA_OI_BackpackCharm_Gourd_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Gourd_01/DA_VP_BackpackCharm_Gourd_01_A.DA_VP_BackpackCharm_Gourd_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Gourd01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Gourd01A",
                "Online.Release.1.2",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchTwelvePersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Enamel_01_A/DA_Persistence_BackpackCharm_Enamel_01_A",
            "DA_Persistence_BackpackCharm_Enamel_01_A",
            "Online.Character.BackpackCharm.Enamel_01_A",
            -2007993821),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FieldGlass_01_A/DA_Persistence_BackpackCharm_FieldGlass_01_A",
            "DA_Persistence_BackpackCharm_FieldGlass_01_A",
            "Online.Character.BackpackCharm.FieldGlass_01_A",
            -1881410282),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FilmReel_01_A/DA_Persistence_BackpackCharm_FilmReel_01_A",
            "DA_Persistence_BackpackCharm_FilmReel_01_A",
            "Online.Character.BackpackCharm.FilmReel_01_A",
            1018868796),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Fish_01_A/DA_Persistence_BackpackCharm_Fish_01_A",
            "DA_Persistence_BackpackCharm_Fish_01_A",
            "Online.Character.BackpackCharm.Fish_01_A",
            1850185457),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Floater_01_A/DA_Persistence_BackpackCharm_Floater_01_A",
            "DA_Persistence_BackpackCharm_Floater_01_A",
            "Online.Character.BackpackCharm.Floater_01_A",
            -1614697431),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FloppyDisk_01_A/DA_Persistence_BackpackCharm_FloppyDisk_01_A",
            "DA_Persistence_BackpackCharm_FloppyDisk_01_A",
            "Online.Character.BackpackCharm.FloppyDisk_01_A",
            -516654195),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/GearBracelet_01_A/DA_Persistence_BackpackCharm_GearBracelet_01_A",
            "DA_Persistence_BackpackCharm_GearBracelet_01_A",
            "Online.Character.BackpackCharm.GearBracelet_01_A",
            -316545493),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/GlowstickBundle_01_A/DA_Persistence_BackpackCharm_GlowstickBundle_01_A",
            "DA_Persistence_BackpackCharm_GlowstickBundle_01_A",
            "Online.Character.BackpackCharm.GlowstickBundle_01_A",
            545067017),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Gourd_01_A/DA_Persistence_BackpackCharm_Gourd_01_A",
            "DA_Persistence_BackpackCharm_Gourd_01_A",
            "Online.Character.BackpackCharm.Gourd_01_A",
            -1353065171),
    ];

    public static ImmutableArray<ItemsCharactersBatchTwelveUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Enamel_01_A/DA_UIMetaData_BackpackCharm_Enamel_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_SCRAPPYENAMELCHARM",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Enamel_01_A/T_UI_Icon_BackpackCharm_Enamel_01_A.T_UI_Icon_BackpackCharm_Enamel_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FieldGlass_01_A/DA_UIMetaData_BackpackCharm_FieldGlass_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_FIELDGLASS",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FieldGlass_01_A/T_UI_Icon_BackpackCharm_FieldGlass_01_A.T_UI_Icon_BackpackCharm_FieldGlass_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FilmReel_01_A/DA_UIMetaData_BackpackCharm_FilmReel_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_FILMREEL",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FilmReel_01_A/T_UI_Icon_BackpackCharm_FilmReel_01_A.T_UI_Icon_BackpackCharm_FilmReel_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Fish_01_A/DA_UIMetaData_BackpackCharm_Fish_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_FISH",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Fish_01_A/T_UI_Icon_BackpackCharm_Fish_01_A.T_UI_Icon_BackpackCharm_Fish_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Floater_01_A/DA_UIMetaData_BackpackCharm_Floater_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_FLOATER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Floater_01_A/T_UI_Icon_BackpackCharm_Floater_01_A.T_UI_Icon_BackpackCharm_Floater_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FloppyDisk_01_A/DA_UIMetaData_BackpackCharm_FloppyDisk_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_FLOPPYDISK",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/FloppyDisk_01_A/T_UI_Icon_BackpackCharm_FloppyDisk_01_A.T_UI_Icon_BackpackCharm_FloppyDisk_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/GearBracelet_01_A/DA_UIMetaData_BackpackCharm_GearBracelet_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_GEARBRACELET",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/GearBracelet_01_A/T_UI_Icon_BackpackCharm_GearBracelet_01_A.T_UI_Icon_BackpackCharm_GearBracelet_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/GlowstickBundle_01_A/DA_UIMetaData_BackpackCharm_GlowstickBundle_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_GLOWSTICKBUNDLE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/GlowstickBundle_01_A/T_UI_Icon_BackpackCharm_GlowstickBundle_01_A.T_UI_Icon_BackpackCharm_GlowstickBundle_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
    ];
}
