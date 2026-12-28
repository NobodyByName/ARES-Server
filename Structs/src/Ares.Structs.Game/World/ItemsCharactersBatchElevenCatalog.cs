using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>ItemsQuery</c> payload from a backpack charm outfit item in batch 11.
/// </summary>
public sealed record ItemsCharactersBatchElevenQueryDefinition(
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream);

/// <summary>
/// Verified cooked <c>DA_OI_BackpackCharm_*</c> outfit item definitions extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 11.
/// Unresolved import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchElevenOutfitItemDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Parts,
    ItemsCharactersBatchElevenQueryDefinition ItemsQuery,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked persistence entry extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 11.
/// </summary>
public sealed record ItemsCharactersBatchElevenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked inner <c>UICharacterVisualSkinMetaDataItem_0</c> export extracted from
/// <c>/Game/Pioneer/Items/Characters/Skins/BackpackCharm/</c> in batch 11.
/// Undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, empty <c>Source</c>
/// strings, and unresolved <c>PersistenceDataAsset</c> import references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemsCharactersBatchElevenUiMetaDataDefinition(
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
/// <c>/Game/Pioneer/Items/Characters/</c> in batch 11
/// (<c>next-batch-items-characters-11.json</c>: 25 packages / 33 exports,
/// 25 complete [9 outfit items + 8 persistence + 8 inner <c>UICharacterVisualSkinMetaDataItem_0</c>],
/// 8 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <see langword="null"/>,
/// 8,219 remaining of 8,494).
/// </summary>
public static class ItemsCharactersBatchElevenCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedOuterUIMetaDataAssetCount = 8;
    public const int RemainingUnextractedCount = 8219;

    public static ImmutableArray<ItemsCharactersBatchElevenOutfitItemDefinition> OutfitItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CoffeePot_01_A/DA_OI_BackpackCharm_CoffeePot_01_A",
            "DA_OI_BackpackCharm_CoffeePot_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/CoffeePot_01/DA_VP_BackpackCharm_CoffeePot_01_A.DA_VP_BackpackCharm_CoffeePot_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.CoffeePot01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.CoffeePot01A",
                "Online.Release.Base",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ComputerMouseDark_01_A/DA_OI_BackpackCharm_ComputerMouseDark_01_A",
            "DA_OI_BackpackCharm_ComputerMouseDark_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/ComputerMouseDark_01/DA_VP_BackpackCharm_ComputerMouseDark_01_A.DA_VP_BackpackCharm_ComputerMouseDark_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.ComputerMouseDark01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.ComputerMouseDark01A",
                "Online.Release.2.3",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ComputerMouse_01_A/DA_OI_BackpackCharm_ComputerMouse_01_A",
            "DA_OI_BackpackCharm_ComputerMouse_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/ComputerMouse_01/DA_VP_BackpackCharm_ComputerMouse_01_A.DA_VP_BackpackCharm_ComputerMouse_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.ComputerMouse01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.ComputerMouse01A",
                "Online.Release.1.39",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ConchShell_01_A/DA_OI_BackpackCharm_ConchShell_01_A",
            "DA_OI_BackpackCharm_ConchShell_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/ConchShell/DA_VP_BackpackCharm_ConchShell_01_A.DA_VP_BackpackCharm_ConchShell_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.ConchShell01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.ConchShell01A",
                "Online.Release.1.26",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CowBell_01_A/DA_OI_BackpackCharm_CowBell_01_A",
            "DA_OI_BackpackCharm_CowBell_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/CowBell_01/DA_VP_BackpackCharm_CowBell_01_A.DA_VP_BackpackCharm_CowBell_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.CowBell01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.CowBell01A",
                "Online.Release.2.0",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DeerSkull_01_A/DA_OI_BackpackCharm_DeerSkull_01_A",
            "DA_OI_BackpackCharm_DeerSkull_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/DeerSkull_01/DA_VP_BackpackCharm_DeerSkull_01_A.DA_VP_BackpackCharm_DeerSkull_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.DeerSkull01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.DeerSkull01A",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DepthGauge/DA_OI_BackpackCharm_DepthGauge",
            "DA_OI_BackpackCharm_DepthGauge",
            ["/Game/Pioneer/Characters/Backpacks/Charms/DepthGauge_01/DA_VP_BackpackCharm_DepthGauge.DA_VP_BackpackCharm_DepthGauge", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.DepthGauge",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.DepthGauge",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DivingGoggles/DA_OI_BackpackCharm_DivingGoggles",
            "DA_OI_BackpackCharm_DivingGoggles",
            ["/Game/Pioneer/Characters/Backpacks/Charms/DivingGoggles_01/DA_VP_BackpackCharm_DivingGoggles.DA_VP_BackpackCharm_DivingGoggles", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.DivingGoggles",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.DivingGoggles",
                "Online.Release.1.7",
            ],
            2),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/Enamel_01_A/DA_OI_BackpackCharm_Enamel_01_A",
            "DA_OI_BackpackCharm_Enamel_01_A",
            ["/Game/Pioneer/Characters/Backpacks/Charms/Enamel_01/DA_VP_BackpackCharm_Enamel_01_A.DA_VP_BackpackCharm_Enamel_01_A", "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner.DA_VP_BackpackCharm_Karabiner"],
            new(
                [
                    "Character.ItemType.Setting",
                    "Character.Archetype.Character_01",
                    "Character.Slot.BackpackCharm",
                    "Item.Flag.Unique",
                    "Character.Skin.Enamel01A",
                ],
                [0, 1, 2, 5, 0, 1, 2, 3, 4]),
            null,
            [
                "Character.Archetype.Character_01",
                "Character.ItemType.Skin",
                "Character.Slot.BackpackCharm",
                "Item.Flag.Unique",
                "Character.Skin.Enamel01A",
                "Online.Release.Base",
            ],
            2),
    ];

    public static ImmutableArray<ItemsCharactersBatchElevenPersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CoffeePot_01_A/DA_Persistence_BackpackCharm_CoffeePot_01_A",
            "DA_Persistence_BackpackCharm_CoffeePot_01_A",
            "Online.Character.BackpackCharm.CoffeePot_01_A",
            1543288288),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ComputerMouseDark_01_A/DA_Persistence_BackpackCharm_ComputerMouseDark_01_A",
            "DA_Persistence_BackpackCharm_ComputerMouseDark_01_A",
            "Online.Character.BackpackCharm.ComputerMouseDark_01_A",
            1396198742),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ComputerMouse_01_A/DA_Persistence_BackpackCharm_ComputerMouse_01_A",
            "DA_Persistence_BackpackCharm_ComputerMouse_01_A",
            "Online.Character.BackpackCharm.ComputerMouse_01_A",
            1613216690),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ConchShell_01_A/DA_Persistence_BackpackCharm_ConchShell_01_A",
            "DA_Persistence_BackpackCharm_ConchShell_01_A",
            "Online.Character.BackpackCharm.ConchShell_01_A",
            -1719394577),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CowBell_01_A/DA_Persistence_BackpackCharm_CowBell_01_A",
            "DA_Persistence_BackpackCharm_CowBell_01_A",
            "Online.Character.BackpackCharm.CowBell_01_A",
            1886103198),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DeerSkull_01_A/DA_Persistence_BackpackCharm_DeerSkull_01_A",
            "DA_Persistence_BackpackCharm_DeerSkull_01_A",
            "Online.Character.BackpackCharm.DeerSkull_01_A",
            -1490908444),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DepthGauge/DA_Persistence_BackpackCharm_DepthGauge",
            "DA_Persistence_BackpackCharm_DepthGauge",
            "Online.Character.BackpackCharm.DepthGauge",
            2141318844),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DivingGoggles/DA_Persistence_BackpackCharm_DivingGoggles",
            "DA_Persistence_BackpackCharm_DivingGoggles",
            "Online.Character.BackpackCharm.DivingGoggles",
            -566533135),
    ];

    public static ImmutableArray<ItemsCharactersBatchElevenUiMetaDataDefinition> UiMetaDataItems { get; } =
    [
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CoffeePot_01_A/DA_UIMetaData_BackpackCharm_CoffeePot_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_COFFEEPOT",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CoffeePot_01_A/T_UI_Icon_BackpackCharm_CoffeePot_01_A.T_UI_Icon_BackpackCharm_CoffeePot_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ComputerMouseDark_01_A/DA_UIMetaData_BackpackCharm_ComputerMouseDark_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_COMPUTERMOUSEBLACKYELLOW",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ComputerMouseDark_01_A/T_UI_Icon_BackpackCharm_ComputerMouseDark_01_A.T_UI_Icon_BackpackCharm_ComputerMouseDark_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ComputerMouse_01_A/DA_UIMetaData_BackpackCharm_ComputerMouse_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_COMPUTERMOUSE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ComputerMouse_01_A/T_UI_Icon_BackpackCharm_ComputerMouse_01_A.T_UI_Icon_BackpackCharm_ComputerMouse_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ConchShell_01_A/DA_UIMetaData_BackpackCharm_ConchShell_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARMS_CONCHSHELL",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/ConchShell_01_A/T_UI_Icon_BackpackCharm_ConchShell_01_A.T_UI_Icon_BackpackCharm_ConchShell_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CowBell_01_A/DA_UIMetaData_BackpackCharm_CowBell_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_COWBELL",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/CowBell_01_A/T_UI_Icon_BackpackCharm_CowBell_01_A.T_UI_Icon_BackpackCharm_CowBell_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DeerSkull_01_A/DA_UIMetaData_BackpackCharm_DeerSkull_01_A",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_DEERSKULL",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DeerSkull_01_A/T_UI_Icon_BackpackCharm_DeerSkull_01_A.T_UI_Icon_BackpackCharm_DeerSkull_01_A",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DepthGauge/DA_UIMetaData_BackpackCharm_DepthGauge",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_DEPTHGAUGE",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DepthGauge/T_UI_Icon_BackpackCharm_DepthGauge.T_UI_Icon_BackpackCharm_DepthGauge",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
        new(
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DivingGoggles/DA_UIMetaData_BackpackCharm_DivingGoggles",
            "UICharacterVisualSkinMetaDataItem_0",
            null,
            null,
            "/Game/Pioneer/UI/Localization/ST_Customization_Charms.ST_Customization_Charms",
            "ID_CUSTOMIZATION_CHARM_MASTERYMEDAL_DIVINGGOGGLES",
            null,
            "/Game/Pioneer/Items/Characters/Skins/BackpackCharm/DivingGoggles/T_UI_Icon_BackpackCharm_DivingGoggles.T_UI_Icon_BackpackCharm_DivingGoggles",
            "UI.CharacterCustomization.SkinType.Backpack.Charm"),
    ];
}
