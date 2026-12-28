using System.Collections.Immutable;

namespace Ares.Structs.Game.Experience;

/// <summary>
/// Decoded string table reference for online XP metadata.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineXpBatch1StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified XP event category persistence entry extracted from <c>DA_XPEventCategory_*</c> in batch 1.
/// </summary>
public sealed record OnlineXpBatch1CategoryEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified XP event category UI metadata export extracted from <c>DA_UIMetaData_XPEventCategory_*</c> in batch 1.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, empty <c>Source</c> strings, and unresolved
/// <c>XPEventCategoryDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineXpBatch1CategoryUiMetaDataEntry(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ExportName,
    int SerialSize,
    string? XpEventCategoryDataAsset,
    OnlineXpBatch1StringRef XpEventCategoryName);

/// <summary>
/// Verified XP points persistence entry extracted from <c>DA_Persistence_XP_Points</c> in batch 1.
/// </summary>
public sealed record OnlineXpBatch1PointsPersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified XP points UI metadata export extracted from <c>DA_UIMetaData_XP_Points</c> in batch 1.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, empty <c>Source</c> strings, absent <c>QualityLevel</c>,
/// and unresolved <c>PersistenceDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineXpBatch1PointsUiMetaDataEntry(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ExportName,
    int SerialSize,
    string? PersistenceDataAsset,
    OnlineXpBatch1StringRef ItemName,
    OnlineXpBatch1StringRef Description,
    int? QualityLevel,
    ImmutableArray<string> DisplayTags,
    string TinyIconPath,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Extracted online XP definitions (batch 1: all 24 remaining unextracted packages / 36 exports from
/// <c>/Game/Pioneer/Online/XP/</c>; 0 remaining of 25) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded outer exports, empty <c>Source</c> strings, absent fields, and unresolved import refs remain explicitly <c>null</c>.
/// </summary>
public static class OnlineXpBatch1Catalog
{
    private const string XpScoreActionsNamespace = "/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions";
    private const string CurrencyNamespace = "/Game/Pioneer/UI/Localization/ST_Currency.ST_Currency";
    private const string XpIconPath = "/Game/Pioneer/UI/Assets/Generic/T_UI_Currency_XP.T_UI_Currency_XP";

    /// <summary>All 11 decoded XP event category entries in batch 1.</summary>
    public static ImmutableArray<OnlineXpBatch1CategoryEntry> CategoryEntries { get; } = ImmutableArray.Create<OnlineXpBatch1CategoryEntry>(
        new("DA_XPEventCategory_DamageARC", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_DamageARC", 24, "Online.XP.Category.DamageARC", 855087851),
        new("DA_XPEventCategory_DamageRaider", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_DamageRaider", 24, "Online.XP.Category.DamageRaider", 1140118489),
        new("DA_XPEventCategory_Explore", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_Explore", 24, "Online.XP.Category.Explore", 697961490),
        new("DA_XPEventCategory_Extract", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_Extract", 24, "Online.XP.Category.Extract", 547312144),
        new("DA_XPEventCategory_KillARC", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_KillARC", 24, "Online.XP.Category.KillARC", 1416318030),
        new("DA_XPEventCategory_KillAssistARC", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_KillAssistARC", 24, "Online.XP.Category.KillAssistARC", 1561021028),
        new("DA_XPEventCategory_KillAssistRaider", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_KillAssistRaider", 24, "Online.XP.Category.KillAssistRaider", -223802250),
        new("DA_XPEventCategory_KillRaider", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_KillRaider", 24, "Online.XP.Category.KillRaider", -318222809),
        new("DA_XPEventCategory_QuestObjective", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_QuestObjective", 24, "Online.XP.Category.QuestObjective", 1401999579),
        new("DA_XPEventCategory_Scavenge", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_Scavenge", 24, "Online.XP.Category.Scavenge", -242733869),
        new("DA_XPEventCategory_TimeOnSurface", "/Game/Pioneer/Online/XP/Categories/DA_XPEventCategory_TimeOnSurface", 24, "Online.XP.Category.TimeOnSurface", -1572594887)
    );

    /// <summary>All 11 decoded XP event category UI metadata exports in batch 1.</summary>
    public static ImmutableArray<OnlineXpBatch1CategoryUiMetaDataEntry> CategoryUiMetaDataEntries { get; } = ImmutableArray.Create<OnlineXpBatch1CategoryUiMetaDataEntry>(
        new("DA_UIMetaData_XPEventCategory_DamageARC", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_DamageARC", null, "UIXPEventCategoryMetaDataItem_2", 56, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_DAMAGE_ARC", null)),
        new("DA_UIMetaData_XPEventCategory_DamageRaider", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_DamageRaider", null, "UIXPEventCategoryMetaDataItem_2", 59, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_DAMAGE_RAIDER", null)),
        new("DA_UIMetaData_XPEventCategory_Explore", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_Explore", null, "UIXPEventCategoryMetaDataItem_2", 53, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_EXPLORE", null)),
        new("DA_UIMetaData_XPEventCategory_Extract", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_Extract", null, "UIXPEventCategoryMetaDataItem_2", 53, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_EXTRACT", null)),
        new("DA_UIMetaData_XPEventCategory_KillARC", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_KillARC", null, "UIXPEventCategoryMetaDataItem_2", 54, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_KILL_ARC", null)),
        new("DA_UIMetaData_XPEventCategory_KillAssistARC", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_KillAssistARC", null, "UIXPEventCategoryMetaDataItem_2", 61, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_KILL_ASSIST_ARC", null)),
        new("DA_UIMetaData_XPEventCategory_KillAssistRaider", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_KillAssistRaider", null, "UIXPEventCategoryMetaDataItem_2", 64, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_KILL_ASSIST_RAIDER", null)),
        new("DA_UIMetaData_XPEventCategory_KillRaider", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_KillRaider", null, "UIXPEventCategoryMetaDataItem_2", 57, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_KILL_RAIDER", null)),
        new("DA_UIMetaData_XPEventCategory_QuestObjective", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_QuestObjective", null, "UIXPEventCategoryMetaDataItem_0", 61, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_QUEST_OBJECTIVE", null)),
        new("DA_UIMetaData_XPEventCategory_Scavenge", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_Scavenge", null, "UIXPEventCategoryMetaDataItem_2", 54, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_SCAVENGE", null)),
        new("DA_UIMetaData_XPEventCategory_TimeOnSurface", "/Game/Pioneer/Online/XP/Categories/DA_UIMetaData_XPEventCategory_TimeOnSurface", null, "UIXPEventCategoryMetaDataItem_2", 61, null, new(XpScoreActionsNamespace, "ID_XPSCOREACTIONS_TIME_ON_SURFACE", null))
    );

    /// <summary>The decoded XP points persistence entry in batch 1.</summary>
    public static ImmutableArray<OnlineXpBatch1PointsPersistenceEntry> PointsPersistenceEntries { get; } = ImmutableArray.Create<OnlineXpBatch1PointsPersistenceEntry>(
        item: new("DA_Persistence_XP_Points", "/Game/Pioneer/Online/XP/Points/DA_Persistence_XP_Points", 24, "Online.Item.CraftingPart.Currency.XP", 1672558715));

    /// <summary>The decoded XP points UI metadata export in batch 1.</summary>
    public static ImmutableArray<OnlineXpBatch1PointsUiMetaDataEntry> PointsUiMetaDataEntries { get; } = ImmutableArray.Create<OnlineXpBatch1PointsUiMetaDataEntry>(
        item: new(
            "DA_UIMetaData_XP_Points",
            "/Game/Pioneer/Online/XP/Points/DA_UIMetaData_XP_Points",
            null,
            "UIGameplayItemMetaDataItem_0",
            155,
            null,
            new(CurrencyNamespace, "ID_CURRENCY_XP", null),
            new(CurrencyNamespace, "ID_CURRENCY_XP_LONG", null),
            null,
            ImmutableArray.Create(item: "UI.ItemClassification.Category.Currency"),
            XpIconPath,
            XpIconPath,
            XpIconPath));
}
