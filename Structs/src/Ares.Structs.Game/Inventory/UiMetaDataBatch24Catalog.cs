namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch24LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch24PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>DA_PurchasableOffer_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch24OfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int DevelopmentAvailability);

/// <summary>
/// Extracted <c>UIPurchasableOfferMetaDataItem_*</c> export from <c>/Game/Pioneer/UI/MetaData/</c>.
/// </summary>
public sealed record UiMetaDataBatch24UiOfferEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    UiMetaDataBatch24LocalizationEntry? OfferTitle,
    string? OfferImagePath,
    int OfferType);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record UiMetaDataBatch24UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 24 from <c>/Game/Pioneer/UI/MetaData/</c> (25 packages / 33 exports).
/// </summary>
public static class UiMetaDataBatch24Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 33;
    public const int CompleteExportCount = 25;
    public const int UndecodedExportCount = 8;

    public static IReadOnlyList<UiMetaDataBatch24PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_PurchasableOffer_Skin_Enforcer_Red", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Enforcer/DA_Persistence_PurchasableOffer_Skin_Enforcer_Red", "DA_Persistence_PurchasableOffer_Skin_Enforcer_Red", "Online.PurchasableOffer.Skin.Enforcer.Enforcer1", -2128028149),
        new("DA_Persistence_PurchasableOffer_Skin_FighterPilot_Blue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/FighterPilot/DA_Persistence_PurchasableOffer_Skin_FighterPilot_Blue", "DA_Persistence_PurchasableOffer_Skin_FighterPilot_Blue", "Online.PurchasableOffer.Skin.FighterPilot.FighterPilot1", -1248946166),
        new("DA_Persistence_PurchasableOffer_Skin_GWRanger_BrownGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/GWRanger/DA_Persistence_PurchasableOffer_Skin_GWRanger_BrownGreen", "DA_Persistence_PurchasableOffer_Skin_GWRanger_BrownGreen", "Online.PurchasableOffer.Skin.GWRanger.GWRanger1", -761304133),
        new("DA_Persistence_PurchasableOffer_Skin_Mountaineer1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Mountaineer/DA_Persistence_PurchasableOffer_Skin_Mountaineer1", "DA_Persistence_PurchasableOffer_Skin_Mountaineer1", "Online.PurchasableOffer.Skin.Mountaineer.Mountaineer1", -613385798),
        new("DA_Persistence_PurchasableOffer_Skin_SpaceChaps_BlueWhite", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/SpaceChaps/DA_Persistence_PurchasableOffer_Skin_SpaceChaps_BlueWhite", "DA_Persistence_PurchasableOffer_Skin_SpaceChaps_BlueWhite", "Online.PurchasableOffer.Skin.Spacechaps.Spacechaps1", 2070853730),
        new("DA_Persistence_PurchasableOffer_Skin_Wayfarer_Beige", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Wayfarer/DA_Persistence_PurchasableOffer_Skin_Wayfarer_Beige", "DA_Persistence_PurchasableOffer_Skin_Wayfarer_Beige", "Online.PurchasableOffer.Skin.Wayfarer.Wayfarer1", -1369939313),
        new("DA_Persistence_PurchasableOffer_Skin_Welder_Yellow", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Welder/DA_Persistence_PurchasableOffer_Skin_Welder_Yellow", "DA_Persistence_PurchasableOffer_Skin_Welder_Yellow", "Online.PurchasableOffer.Skin.Welder.Welder1", -946007463),
        new("DA_Persistence_PurchasableOffer_StoreBundle_AbyssSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AbyssSet/DA_Persistence_PurchasableOffer_StoreBundle_AbyssSet", "DA_Persistence_PurchasableOffer_StoreBundle_AbyssSet", "Online.PurchasableOffer.StoreBundle.AbyssSet", -1360638530),
    ];

    public static IReadOnlyList<UiMetaDataBatch24OfferEntry> OfferEntries { get; } =
    [
        new("DA_PurchasableOffer_Skin_DeepSeaDiver_Copper", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/DeepSeaDiver/DA_PurchasableOffer_Skin_DeepSeaDiver_Copper", "DA_PurchasableOffer_Skin_DeepSeaDiver_Copper", null, 2),
        new("DA_PurchasableOffer_Skin_Enforcer_Red", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Enforcer/DA_PurchasableOffer_Skin_Enforcer_Red", "DA_PurchasableOffer_Skin_Enforcer_Red", null, 2),
        new("DA_PurchasableOffer_Skin_FighterPilot_Blue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/FighterPilot/DA_PurchasableOffer_Skin_FighterPilot_Blue", "DA_PurchasableOffer_Skin_FighterPilot_Blue", null, 2),
        new("DA_PurchasableOffer_Skin_GWRanger_BrownGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/GWRanger/DA_PurchasableOffer_Skin_GWRanger_BrownGreen", "DA_PurchasableOffer_Skin_GWRanger_BrownGreen", null, 2),
        new("DA_PurchasableOffer_Skin_Mountaineer1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Mountaineer/DA_PurchasableOffer_Skin_Mountaineer1", "DA_PurchasableOffer_Skin_Mountaineer1", null, 2),
        new("DA_PurchasableOffer_Skin_SpaceChaps_BlueWhite", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/SpaceChaps/DA_PurchasableOffer_Skin_SpaceChaps_BlueWhite", "DA_PurchasableOffer_Skin_SpaceChaps_BlueWhite", null, 2),
        new("DA_PurchasableOffer_Skin_Wayfarer_Beige", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Wayfarer/DA_PurchasableOffer_Skin_Wayfarer_Beige", "DA_PurchasableOffer_Skin_Wayfarer_Beige", null, 2),
        new("DA_PurchasableOffer_Skin_Welder_Yellow", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Welder/DA_PurchasableOffer_Skin_Welder_Yellow", "DA_PurchasableOffer_Skin_Welder_Yellow", null, 2),
        new("DA_PurchasableOffer_AbyssSet", "/Game/Pioneer/UI/MetaData/PurchasableOffers/StoreBundle/AbyssSet/DA_PurchasableOffer_AbyssSet", "DA_PurchasableOffer_AbyssSet", null, 2),
    ];

    public static IReadOnlyList<UiMetaDataBatch24UiOfferEntry> UiOfferEntries { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_DeepSeaDiver_Copper", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/DeepSeaDiver/DA_UIMetaData_PurchasableOffer_Skin_DeepSeaDiver_Copper", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_DEEPSEADIVER", null), "/Game/Pioneer/Items/Characters/Skins/Outfit/DeepSeaDiver/T_UI_Outfit_DeepSeaDiver.T_UI_Outfit_DeepSeaDiver", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Enforcer_Red", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Enforcer/DA_UIMetaData_PurchasableOffer_Skin_Enforcer_Red", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_ENFORCER", null), "/Game/Pioneer/Items/Characters/Skins/Outfit/Enforcer/T_UI_Outfit_Enforcer.T_UI_Outfit_Enforcer", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_FighterPilot_Blue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/FighterPilot/DA_UIMetaData_PurchasableOffer_Skin_FighterPilot_Blue", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_FIGHTERPILOT", null), "/Game/Pioneer/Items/Characters/Skins/Outfit/FighterPilot/T_UI_Outfit_FighterPilot.T_UI_Outfit_FighterPilot", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_GWRanger_BrownGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/GWRanger/DA_UIMetaData_PurchasableOffer_Skin_GWRanger_BrownGreen", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_GWRANGER", null), "/Game/Pioneer/Items/Characters/Skins/Outfit/GWRanger/T_UI_Outfit_GWRanger.T_UI_Outfit_GWRanger", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Mountaineer1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Mountaineer/DA_UIMetaData_PurchasableOffer_Skin_Mountaineer1", "UIPurchasableOfferMetaDataItem_0", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_MOUNTAINEER", null), "/Game/Pioneer/Items/Characters/Skins/Outfit/Mountaineer/T_UI_Outfit_Mountaineer.T_UI_Outfit_Mountaineer", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_SpaceChaps_BlueWhite", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/SpaceChaps/DA_UIMetaData_PurchasableOffer_Skin_SpaceChaps_BlueWhite", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_SPACECHAPS", null), "/Game/Pioneer/Items/Characters/Skins/Outfit/SpaceChaps/T_UI_Outfit_SpaceChaps.T_UI_Outfit_SpaceChaps", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Wayfarer_Beige", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Wayfarer/DA_UIMetaData_PurchasableOffer_Skin_Wayfarer_Beige", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_WAYFARER", null), "/Game/Pioneer/Items/Characters/Skins/Outfit/Wayfarer/T_UI_Outfit_Wayfarer.T_UI_Outfit_Wayfarer", 1),
        new("DA_UIMetaData_PurchasableOffer_Skin_Welder_Yellow", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Welder/DA_UIMetaData_PurchasableOffer_Skin_Welder_Yellow", "UIPurchasableOfferMetaDataItem_1", null, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_PurchasableOffers.ST_PurchasableOffers", "ID_PURCHASABLEOFFER_SKIN_WELDER", null), "/Game/Pioneer/UI/Assets/Images/Battlepass/Skins/PurchasableOffer_Voyager_OutfitBasic_1-2.PurchasableOffer_Voyager_OutfitBasic_1-2", 1),
    ];

    public static IReadOnlyList<UiMetaDataBatch24UndecodedExportEntry> UndecodedExports { get; } =
    [
        new("DA_UIMetaData_PurchasableOffer_Skin_DeepSeaDiver_Copper", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/DeepSeaDiver/DA_UIMetaData_PurchasableOffer_Skin_DeepSeaDiver_Copper", "DA_UIMetaData_PurchasableOffer_Skin_DeepSeaDiver_Copper", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Enforcer_Red", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Enforcer/DA_UIMetaData_PurchasableOffer_Skin_Enforcer_Red", "DA_UIMetaData_PurchasableOffer_Skin_Enforcer_Red", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_FighterPilot_Blue", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/FighterPilot/DA_UIMetaData_PurchasableOffer_Skin_FighterPilot_Blue", "DA_UIMetaData_PurchasableOffer_Skin_FighterPilot_Blue", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_GWRanger_BrownGreen", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/GWRanger/DA_UIMetaData_PurchasableOffer_Skin_GWRanger_BrownGreen", "DA_UIMetaData_PurchasableOffer_Skin_GWRanger_BrownGreen", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Mountaineer1", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Mountaineer/DA_UIMetaData_PurchasableOffer_Skin_Mountaineer1", "DA_UIMetaData_PurchasableOffer_Skin_Mountaineer1", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_SpaceChaps_BlueWhite", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/SpaceChaps/DA_UIMetaData_PurchasableOffer_Skin_SpaceChaps_BlueWhite", "DA_UIMetaData_PurchasableOffer_Skin_SpaceChaps_BlueWhite", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Wayfarer_Beige", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Wayfarer/DA_UIMetaData_PurchasableOffer_Skin_Wayfarer_Beige", "DA_UIMetaData_PurchasableOffer_Skin_Wayfarer_Beige", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("DA_UIMetaData_PurchasableOffer_Skin_Welder_Yellow", "/Game/Pioneer/UI/MetaData/PurchasableOffers/Store/Skins/Welder/DA_UIMetaData_PurchasableOffer_Skin_Welder_Yellow", "DA_UIMetaData_PurchasableOffer_Skin_Welder_Yellow", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
