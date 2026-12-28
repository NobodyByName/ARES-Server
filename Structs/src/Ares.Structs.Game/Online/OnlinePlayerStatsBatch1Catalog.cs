namespace Ares.Structs.Game.Online;

/// <summary>
/// Extracted <c>DA_PlayerStatsRaiderTarget_*</c> export from <c>/Game/Pioneer/Online/PlayerStats/RaiderTargets/</c>.
/// </summary>
public sealed record OnlinePlayerStatsRaiderTargetEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string ClassName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>UIPlayerStatsRaiderTargetMetaDataItem</c> export from <c>/Game/Pioneer/Online/PlayerStats/RaiderTargets/</c>.
/// </summary>
public sealed record OnlinePlayerStatsRaiderTargetMetaDataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string ClassName,
    int DataAssetImportIndex,
    string? ResolvedDataAssetPath,
    string? AllegianceHistory,
    string? AllegianceNamespace,
    string? AllegianceKey,
    string? AllegianceSource,
    string? ContainerExportSchemaStatus);

/// <summary>
/// Verified catalog for extracted batch 1 from <c>/Game/Pioneer/Online/PlayerStats/</c> (6 packages / 9 exports: 6 complete, 3 undecoded container exports).
/// </summary>
public static class OnlinePlayerStatsBatch1Catalog
{
    public const int PackageCount = 6;
    public const int ExportCount = 9;
    public const int CompleteExportCount = 6;
    public const int UndecodedContainerExportCount = 3;

    public static IReadOnlyList<OnlinePlayerStatsRaiderTargetEntry> RaiderTargetEntries { get; } = new OnlinePlayerStatsRaiderTargetEntry[]
    {
        new(
            "DA_PlayerStatsRaiderTarget_Enemy",
            "/Game/Pioneer/Online/PlayerStats/RaiderTargets/DA_PlayerStatsRaiderTarget_Enemy",
            "DA_PlayerStatsRaiderTarget_Enemy",
            "ScriptImport:3658b27c8d2315c9",
            "Online.PlayerStats.RaiderTargets.Enemy",
            995408715),
        new(
            "DA_PlayerStatsRaiderTarget_Self",
            "/Game/Pioneer/Online/PlayerStats/RaiderTargets/DA_PlayerStatsRaiderTarget_Self",
            "DA_PlayerStatsRaiderTarget_Self",
            "ScriptImport:3658b27c8d2315c9",
            "Online.PlayerStats.RaiderTargets.Self",
            200993951),
        new(
            "DA_PlayerStatsRaiderTarget_SquadMember",
            "/Game/Pioneer/Online/PlayerStats/RaiderTargets/DA_PlayerStatsRaiderTarget_SquadMember",
            "DA_PlayerStatsRaiderTarget_SquadMember",
            "ScriptImport:3658b27c8d2315c9",
            "Online.PlayerStats.RaiderTargets.SquadMember",
            -12896838),
    };

    public static IReadOnlyList<OnlinePlayerStatsRaiderTargetMetaDataEntry> MetaDataEntries { get; } = new OnlinePlayerStatsRaiderTargetMetaDataEntry[]
    {
        new(
            "DA_UIMetaData_PlayerStatsRaiderTarget_Enemy",
            "/Game/Pioneer/Online/PlayerStats/RaiderTargets/DA_UIMetaData_PlayerStatsRaiderTarget_Enemy",
            "UIPlayerStatsRaiderTargetMetaDataItem_0",
            "ScriptImport:1eff1109f649cd31",
            -8,
            null,
            "StringTableEntry",
            "/Game/Pioneer/UI/Localization/ST_PlayerStats.ST_PlayerStats",
            "ID_PLAYERSTATS_ENEMY",
            "",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"),
        new(
            "DA_UIMetaData_PlayerStatsRaiderTarget_Self",
            "/Game/Pioneer/Online/PlayerStats/RaiderTargets/DA_UIMetaData_PlayerStatsRaiderTarget_Self",
            "UIPlayerStatsRaiderTargetMetaDataItem_0",
            "ScriptImport:1eff1109f649cd31",
            -8,
            null,
            "StringTableEntry",
            "/Game/Pioneer/UI/Localization/ST_PlayerStats.ST_PlayerStats",
            "ID_PLAYERSTATS_SELF",
            "",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"),
        new(
            "DA_UIMetaData_PlayerStatsRaiderTarget_SquadMember",
            "/Game/Pioneer/Online/PlayerStats/RaiderTargets/DA_UIMetaData_PlayerStatsRaiderTarget_SquadMember",
            "UIPlayerStatsRaiderTargetMetaDataItem_0",
            "ScriptImport:1eff1109f649cd31",
            -8,
            null,
            "StringTableEntry",
            "/Game/Pioneer/UI/Localization/ST_PlayerStats.ST_PlayerStats",
            "ID_PLAYERSTATS_SQUADMEMBER",
            "",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"),
    };
}
