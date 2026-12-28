using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack charm outfit item in batch 14.
/// </summary>
public sealed record ItemsCharactersBatchFourteenQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackCharm_*</c> outfit item definitions extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 14.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchFourteenOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchFourteenQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 14.
/// </summary>
public sealed record ItemsCharactersBatchFourteenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 14.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchFourteenUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 14
/// (<c>next-batch-items-characters-14.json</c>: 25 packages / 33 exports,
/// 25 complete [8 outfit items + 9 persistence + 8 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,144 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchFourteenCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 8;
    public const int RemainingUnextractedCount = 8144;

    public static ImmutableArray<ItemsCharactersBatchFourteenOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/KillCounter_01_A/DA_OI_BackpackCharm_KillCounter_01_A",
            "DA_OI_BackpackCharm_KillCounter_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/KillCounter_01/DA_VP_BackpackCharm_KillCounter_01_A.DA_VP_BackpackCharm_KillCounter_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.KillCounter01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.KillCounter01A",
                "Online.Release.2.0",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/LanceKeyChain_01_A/DA_OI_BackpackCharm_LanceKeyChain_01_A",
            "DA_OI_BackpackCharm_LanceKeyChain_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/LanceKeyChain_01/DA_VP_BackpackCharm_LanceKeyChain_01_A.DA_VP_BackpackCharm_LanceKeyChain_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.LanceKeyChain01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.LanceKeyChain01A",
                "Online.Release.1.29",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Lemons_01_A/DA_OI_BackpackCharm_Lemons_01_A",
            "DA_OI_BackpackCharm_Lemons_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Lemons_01/DA_VP_BackpackCharm_Lemons_01_A.DA_VP_BackpackCharm_Lemons_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Lemons01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Lemons01A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Lizzie_01_A/DA_OI_BackpackCharm_Lizzie_01_A",
            "DA_OI_BackpackCharm_Lizzie_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Lizzie_01/DA_VP_BackpackCharm_Lizzie_01_A.DA_VP_BackpackCharm_Lizzie_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Lizzie01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Lizzie01A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Medal_01_A/DA_OI_BackpackCharm_Medal_01_A",
            "DA_OI_BackpackCharm_Medal_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Medal_01/DA_VP_BackpackCharm_Medal_01_A.DA_VP_BackpackCharm_Medal_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Medal01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Medal01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Medal_02_A/DA_OI_BackpackCharm_Medal_02_A",
            "DA_OI_BackpackCharm_Medal_02_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Medal_02/DA_VP_BackpackCharm_Medal_02_A.DA_VP_BackpackCharm_Medal_02_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Medal02A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Medal02A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/MiniRemote_01_A/DA_OI_BackpackCharm_MiniRemote_01_A",
            "DA_OI_BackpackCharm_MiniRemote_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/MiniRemote_01/DA_VP_BackpackCharm_MiniRemote_01_A.DA_VP_BackpackCharm_MiniRemote_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.MiniRemote01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.MiniRemote01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/MoonLander_01_A/DA_OI_BackpackCharm_MoonLander_01_A",
            "DA_OI_BackpackCharm_MoonLander_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/MoonLander_01/DA_VP_BackpackCharm_MoonLander_01_A.DA_VP_BackpackCharm_MoonLander_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.MoonLander01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.MoonLander01A",
                "Online.Release.1.29",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchFourteenPersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/KillCounter_01_A/DA_Persistence_BackpackCharm_KillCounter_01_A",
            "DA_Persistence_BackpackCharm_KillCounter_01_A",
            "Online.Character.BackpackCharm.KillCounter_01_A",
            1102351528),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/LanceKeyChain_01_A/DA_Persistence_BackpackCharm_LanceKeyChain_01_A",
            "DA_Persistence_BackpackCharm_LanceKeyChain_01_A",
            "Online.Character.BackpackCharm.LanceKeyChain_01_A",
            -1257736152),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Lemons_01_A/DA_Persistence_BackpackCharm_Lemons_01_A",
            "DA_Persistence_BackpackCharm_Lemons_01_A",
            "Online.Character.BackpackCharm.Lemons_01_A",
            -2118959779),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Lizzie_01_A/DA_Persistence_BackpackCharm_Lizzie_01_A",
            "DA_Persistence_BackpackCharm_Lizzie_01_A",
            "Online.Character.BackpackCharm.Lizzie_01_A",
            1040748031),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/MatryoshkaDolls/DA_Persistence_BackpackCharm_MatryoshkaDolls",
            "DA_Persistence_BackpackCharm_MatryoshkaDolls",
            "Online.Character.BackpackCharm.MatryoshkaDolls",
            1369985880),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Medal_01_A/DA_Persistence_BackpackCharm_Medal_01_A",
            "DA_Persistence_BackpackCharm_Medal_01_A",
            "Online.Character.BackpackCharm.Medal_01_A",
            -252628780),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Medal_02_A/DA_Persistence_BackpackCharm_Medal_02_A",
            "DA_Persistence_BackpackCharm_Medal_02_A",
            "Online.Character.BackpackCharm.Medal_02_A",
            1667060404),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/MiniRemote_01_A/DA_Persistence_BackpackCharm_MiniRemote_01_A",
            "DA_Persistence_BackpackCharm_MiniRemote_01_A",
            "Online.Character.BackpackCharm.MiniRemote_01_A",
            1950873150),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/MoonLander_01_A/DA_Persistence_BackpackCharm_MoonLander_01_A",
            "DA_Persistence_BackpackCharm_MoonLander_01_A",
            "Online.Character.BackpackCharm.MoonLander_01_A",
            1612998293),
    ];

    public static ImmutableArray<ItemsCharactersBatchFourteenUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/KillCounter_01_A/DA_UIMetaData_BackpackCharm_KillCounter_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CHARACTER_BACKPACKATTACHMENT_KILLCOUNTER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/KillCounter_01_A/T_UI_Icon_BackpackCharm_KillCounter_01_A.T_UI_Icon_BackpackCharm_KillCounter_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/LanceKeyChain_01_A/DA_UIMetaData_BackpackCharm_LanceKeyChain_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Character_BackpackAttachments.ST_Character_BackpackAttachments",
            "ID_CHARACTER_BACKPACKATTACHMENT_LANCEKEYCHAIN",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/LanceKeyChain_01_A/T_UI_Icon_BackpackCharm_LanceKeyChain_01_A.T_UI_Icon_BackpackCharm_LanceKeyChain_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Lemons_01_A/DA_UIMetaData_BackpackCharm_Lemons_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_LEMONS",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Lemons_01_A/T_UI_Icon_BackpackCharm_Lemons_01_A.T_UI_Icon_BackpackCharm_Lemons_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Lizzie_01_A/DA_UIMetaData_BackpackCharm_Lizzie_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_TOYLIZARD",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Lizzie_01_A/T_UI_Icon_BackpackCharm_Lizzie_01_A.T_UI_Icon_BackpackCharm_Lizzie_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Medal_01_A/DA_UIMetaData_BackpackCharm_Medal_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_MASTERYMEDAL",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Medal_01_A/T_UI_Icon_BackpackCharm_Medal_01_A.T_UI_Icon_BackpackCharm_Medal_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Medal_02_A/DA_UIMetaData_BackpackCharm_Medal_02_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_MASTERYMEDAL",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Medal_02_A/T_UI_Icon_BackpackCharm_Medal_02_A.T_UI_Icon_BackpackCharm_Medal_02_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/MiniRemote_01_A/DA_UIMetaData_BackpackCharm_MiniRemote_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_TRAPCONTROLLER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/MiniRemote_01_A/T_UI_Icon_BackpackCharm_MiniRemote_01_A.T_UI_Icon_BackpackCharm_MiniRemote_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/MoonLander_01_A/DA_UIMetaData_BackpackCharm_MoonLander_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_MOONLANDER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/MoonLander_01_A/T_UI_Icon_BackpackCharm_MoonLander_01_A.T_UI_Icon_BackpackCharm_MoonLander_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
    ];
}
