using Ares.Structs.Net.GameplayTags;

namespace Ares.Structs.Game.World;

/// <summary>
/// An authored round configuration. Only the values set on the asset itself are included;
/// inherited defaults are resolved for the session and shutdown times only.
/// </summary>
/// <param name="Name">Short name, e.g. <c>Spearmint</c>.</param>
/// <param name="Package">Asset package.</param>
/// <param name="Identifier">Online identifier tag.</param>
/// <param name="AssetId">Numeric asset id.</param>
/// <param name="FilterPlayerStarts">Whether player starts are filtered by <paramref name="ContentQuery"/>.</param>
/// <param name="ContentQuery">Tag query for regular rounds.</param>
/// <param name="ContentQueryPvE">Tag query for PvE rounds.</param>
/// <param name="DataLayers">Data layers the round enables.</param>
/// <param name="Tags">Additional round tags.</param>
/// <param name="MaxSessionLength">Seconds the raid lasts, grace period included.</param>
/// <param name="GracePeriod">Seconds the raid goes on after the time players see reached zero.</param>
/// <param name="FirstExtractionShutdown">Seconds into the raid the first extraction point shuts down.</param>
/// <param name="ExtractionShutdownSound">Object path of the sound of the warnings of extraction points about to shut down; null for none.</param>
public sealed record RoundConfiguration(
    string Name,
    string Package,
    string Identifier,
    ulong AssetId,
    bool FilterPlayerStarts,
    GameplayTagQuery ContentQuery,
    GameplayTagQuery ContentQueryPvE,
    IReadOnlyList<RoundDataLayer> DataLayers,
    IReadOnlyList<string> Tags,
    double MaxSessionLength = RoundSessionDefaults.MaxSessionLength,
    double GracePeriod = RoundSessionDefaults.GracePeriod,
    double FirstExtractionShutdown = RoundSessionDefaults.FirstExtractionShutdown,
    string? ExtractionShutdownSound = null);

/// <summary>
/// The script defaults of a round's session times (<c>FRoundConfigurationSessionTimeConfig</c>) and of the time its
/// extraction points start to shut down (<c>FExtractionPointShutdownSettings</c>), which a round that sets none takes.
/// </summary>
public static class RoundSessionDefaults
{
    /// <summary><c>MaxSessionLength</c>, in seconds.</summary>
    public const double MaxSessionLength = 1895;

    /// <summary><c>GracePeriod</c>, in seconds.</summary>
    public const double GracePeriod = 95;

    /// <summary><c>FirstExtractionPointShutdownTime</c>, in seconds.</summary>
    public const double FirstExtractionShutdown = 900;
}

/// <summary>A data layer enabled by a round configuration.</summary>
/// <param name="Package">Data layer asset package.</param>
/// <param name="ExportHash">Public export hash of the asset.</param>
public readonly record struct RoundDataLayer(string Package, ulong ExportHash);
