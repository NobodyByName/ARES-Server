using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack charm outfit item in batch 9.
/// </summary>
public sealed record ItemsCharactersBatchNineQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackCharm_*</c> outfit item definitions extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 9.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchNineOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchNineQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 9.
/// </summary>
public sealed record ItemsCharactersBatchNinePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 9.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchNineUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 9
/// (<c>next-batch-items-characters-9.json</c>: 25 packages / 33 exports,
/// 25 complete [8 outfit items + 9 persistence + 8 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,269 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchNineCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 8;
    public const int RemainingUnextractedCount = 8269;

    public static ImmutableArray<ItemsCharactersBatchNineOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/AntlerTalisman_01_A/DA_OI_BackpackCharm_AntlerTalisman_01_A",
            "DA_OI_BackpackCharm_AntlerTalisman_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/AntlerTalisman_01/DA_VP_BackpackCharm_AntlerTalisman_01_A.DA_VP_BackpackCharm_AntlerTalisman_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.AntlerTalisman01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.AntlerTalisman01A",
                "Online.Release.1.33",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Banana_01_A/DA_OI_BackpackCharm_Banana_01_A",
            "DA_OI_BackpackCharm_Banana_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Banana_01_A/DA_VP_BackpackCharm_Banana_01_A.DA_VP_BackpackCharm_Banana_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Banana01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Banana01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Baseball_01/DA_OI_BackpackCharm_Baseball_01",
            "DA_OI_BackpackCharm_Baseball_01",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Baseball_01/DA_VP_BackpackCharm_Baseball_01.DA_VP_BackpackCharm_Baseball_01", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Baseball01",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Baseball01",
                "Online.Release.1.13",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Binoculars_01_A/DA_OI_BackpackCharm_Binoculars_01_A",
            "DA_OI_BackpackCharm_Binoculars_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Binoculars_01/DA_VP_BackpackCharm_Binoculars_01_A.DA_VP_BackpackCharm_Binoculars_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Binoculars01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Binoculars01A",
                "Online.Release.1.17",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BobbleHead_01_A/DA_OI_BackpackCharm_BobbleHead_01_A",
            "DA_OI_BackpackCharm_BobbleHead_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/BobbleHead_01/DA_VP_BackpackCharm_BobbleHead_01_A.DA_VP_BackpackCharm_BobbleHead_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.BobbleHead01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.BobbleHead01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BoltBuddies_01/DA_OI_BackpackCharm_BoltBuddies_01",
            "DA_OI_BackpackCharm_BoltBuddies_01",
            ["/Game/Pioneer/Characters/Backpacks/Charms/BoltBuddies_01/DA_VP_BackpackCharm_BoltBuddies_01.DA_VP_BackpackCharm_BoltBuddies_01", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.BoltBuddies01",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.BoltBuddies01",
                "Online.Release.1.13",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BoneSaw_01/DA_OI_BackpackCharm_BoneSaw_01",
            "DA_OI_BackpackCharm_BoneSaw_01",
            ["/Game/Pioneer/Characters/Backpacks/Charms/BoneSaw_01/DA_VP_BackpackCharm_BoneSaw_01.DA_VP_BackpackCharm_BoneSaw_01", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.BoneSaw01",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.BoneSaw01",
                "Online.Release.1.17",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BrassTap_01/DA_OI_BackpackCharm_BrassTap_01",
            "DA_OI_BackpackCharm_BrassTap_01",
            ["/Game/Pioneer/Characters/Backpacks/Charms/BrassTap_01/DA_VP_BackpackCharm_BrassTap_01.DA_VP_BackpackCharm_BrassTap_01", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.BrassTap01",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.BrassTap01",
                "Online.Release.1.7",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchNinePersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Anemometer_01/DA_Persistence_BackpackCharm_Anemometer_01",
            "DA_Persistence_BackpackCharm_Anemometer_01",
            "Online.Character.BackpackCharm.Anemometer_01",
            824767767),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/AntlerTalisman_01_A/DA_Persistence_BackpackCharm_AntlerTalisman_01_A",
            "DA_Persistence_BackpackCharm_AntlerTalisman_01_A",
            "Online.Character.BackpackCharm.AntlerTalisman_01_A",
            -8843796),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Banana_01_A/DA_Persistence_BackpackCharm_Banana_01_A",
            "DA_Persistence_BackpackCharm_Banana_01_A",
            "Online.Character.BackpackCharm.Banana_01_A",
            -1568515446),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Baseball_01/DA_Persistence_BackpackCharm_Baseball_01",
            "DA_Persistence_BackpackCharm_Baseball_01",
            "Online.Character.BackpackCharm.Baseball_01",
            -1662541338),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Binoculars_01_A/DA_Persistence_BackpackCharm_Binoculars_01_A",
            "DA_Persistence_BackpackCharm_Binoculars_01_A",
            "Online.Character.BackpackCharm.Binoculars_01_A",
            1218474767),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BobbleHead_01_A/DA_Persistence_BackpackCharm_BobbleHead_01_A",
            "DA_Persistence_BackpackCharm_BobbleHead_01_A",
            "Online.Character.BackpackCharm.BobbleHead_01_A",
            369175091),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BoltBuddies_01/DA_Persistence_BackpackCharm_BoltBuddies_01",
            "DA_Persistence_BackpackCharm_BoltBuddies_01",
            "Online.Character.BackpackCharm.BoltBuddies_01",
            1736796603),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BoneSaw_01/DA_Persistence_BackpackCharm_BoneSaw_01",
            "DA_Persistence_BackpackCharm_BoneSaw_01",
            "Online.Character.BackpackCharm.BoneSaw_01",
            -177288755),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BrassTap_01/DA_Persistence_BackpackCharm_BrassTap_01",
            "DA_Persistence_BackpackCharm_BrassTap_01",
            "Online.Character.BackpackCharm.BrassTap_01",
            -1031551887),
    ];

    public static ImmutableArray<ItemsCharactersBatchNineUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Anemometer_01/DA_UIMetaData_BackpackCharm_Anemometer_01",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_ANEMOMETER",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Anemometer_01/T_UI_Icon_BackpackCharm_Anemometer_01.T_UI_Icon_BackpackCharm_Anemometer_01",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/AntlerTalisman_01_A/DA_UIMetaData_BackpackCharm_AntlerTalisman_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CHARACTER_BACKPACKATTACHMENT_ANTLERTALISMAN",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/AntlerTalisman_01_A/T_UI_Icon_BackpackCharm_AntlerTalisman_01_A.T_UI_Icon_BackpackCharm_AntlerTalisman_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Banana_01_A/DA_UIMetaData_BackpackCharm_Banana_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_BANANA",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Banana_01_A/T_UI_Icon_BackpackCharm_Banana_01_A.T_UI_Icon_BackpackCharm_Banana_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Baseball_01/DA_UIMetaData_BackpackCharm_Baseball_01",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_BASEBALL",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Baseball_01/T_UI_Icon_BackpackCharm_Baseball_01.T_UI_Icon_BackpackCharm_Baseball_01",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Binoculars_01_A/DA_UIMetaData_BackpackCharm_Binoculars_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_OutfitToggles.ST_Customization_OutfitToggles",
            "ID_OUTFITTOGGLE_BINOCULARS",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Binoculars_01_A/T_UI_Icon_BackpackCharm_Binoculars_01_A.T_UI_Icon_BackpackCharm_Binoculars_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BobbleHead_01_A/DA_UIMetaData_BackpackCharm_BobbleHead_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_BOBBLEHEAD",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BobbleHead_01_A/T_UI_Icon_BackpackCharm_BobbleHead_01_A.T_UI_Icon_BackpackCharm_BobbleHead_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BoltBuddies_01/DA_UIMetaData_BackpackCharm_BoltBuddies_01",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_BONDEDBOLTS",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BoltBuddies_01/T_UI_Icon_BackpackCharm_BoltBuddies_01.T_UI_Icon_BackpackCharm_BoltBuddies_01",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BoneSaw_01/DA_UIMetaData_BackpackCharm_BoneSaw_01",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_BONESAW",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/BoneSaw_01/T_UI_Icon_BackpackCharm_BoneSaw_01.T_UI_Icon_BackpackCharm_BoneSaw_01",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
    ];
}
