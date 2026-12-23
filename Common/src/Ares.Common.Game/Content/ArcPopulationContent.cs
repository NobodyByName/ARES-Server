using System.Collections.Frozen;
using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;
using Ares.Structs.Game;

namespace Ares.Common.Game.Content;

/// <summary><c>arc-population.json</c> (see <see cref="ArcPopulationSettings"/>).</summary>
internal sealed record ArcPopulationDocument(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("keepEscorts")] bool KeepEscorts,
    [property: JsonPropertyName("budget")] ArcSpawnBudgetDocument Budget,
    [property: JsonPropertyName("phases")] ArcSpawnPhasesDocument Phases,
    [property: JsonPropertyName("activation")] ArcSpawnActivationDocument Activation,
    [property: JsonPropertyName("arrival")] ArcSpawnArrivalDocument Arrival,
    [property: JsonPropertyName("profiles")] IReadOnlyDictionary<string, ArcSpawnerProfileDocument?> Profiles);

/// <summary>The <c>budget</c> of <c>arc-population.json</c> (see <see cref="ArcSpawnBudget"/>).</summary>
internal sealed record ArcSpawnBudgetDocument(
    [property: JsonPropertyName("max")] int Max,
    [property: JsonPropertyName("mapFactors")] IReadOnlyDictionary<string, double>? MapFactors,
    [property: JsonPropertyName("afterLateJoins")] int AfterLateJoins,
    [property: JsonPropertyName("tightShare")] double TightShare,
    [property: JsonPropertyName("spawnsPerSecond")] double SpawnsPerSecond,
    [property: JsonPropertyName("retrySeconds")] double RetrySeconds);

/// <summary>The <c>phases</c> of <c>arc-population.json</c> (see <see cref="ArcSpawnPhases"/>).</summary>
internal sealed record ArcSpawnPhasesDocument(
    [property: JsonPropertyName("lateJoinsCloseSeconds")] double LateJoinsCloseSeconds,
    [property: JsonPropertyName("delayedWaveSeconds")] double DelayedWaveSeconds,
    [property: JsonPropertyName("climaxSecondsBeforeEnd")] double ClimaxSecondsBeforeEnd);

/// <summary>The <c>activation</c> of <c>arc-population.json</c> (see <see cref="ArcSpawnActivation"/>).</summary>
internal sealed record ArcSpawnActivationDocument(
    [property: JsonPropertyName("spawnersPerTick")] int SpawnersPerTick,
    [property: JsonPropertyName("tooCloseRetrySeconds")] double TooCloseRetrySeconds,
    [property: JsonPropertyName("fastPlayerSpeed")] double FastPlayerSpeed,
    [property: JsonPropertyName("fastPlayerStretch")] double FastPlayerStretch,
    [property: JsonPropertyName("routeSpeed")] double RouteSpeed);

/// <summary>The <c>arrival</c> of <c>arc-population.json</c> (see <see cref="ArcSpawnArrival"/>).</summary>
internal sealed record ArcSpawnArrivalDocument(
    [property: JsonPropertyName("seconds")] double Seconds,
    [property: JsonPropertyName("height")] double Height,
    [property: JsonPropertyName("spacing")] double Spacing);

/// <summary>One of the <c>profiles</c> of <c>arc-population.json</c> (see <see cref="ArcSpawnerProfile"/>).</summary>
internal sealed record ArcSpawnerProfileDocument(
    [property: JsonPropertyName("spawnDistance")] double SpawnDistance,
    [property: JsonPropertyName("minDistanceToPlayer")] double MinDistanceToPlayer,
    [property: JsonPropertyName("despawnDistance")] double DespawnDistance,
    [property: JsonPropertyName("firstSpawn")] string FirstSpawn,
    [property: JsonPropertyName("airStrike")] ArcAirStrikeDocument? AirStrike,
    [property: JsonPropertyName("sneak")] ArcSneakDocument? Sneak,
    [property: JsonPropertyName("restockSeconds")] double? RestockSeconds);

/// <summary>The <c>airStrike</c> of a spawner profile (see <see cref="ArcAirStrikeRespawn"/>).</summary>
internal sealed record ArcAirStrikeDocument(
    [property: JsonPropertyName("seconds")] double Seconds,
    [property: JsonPropertyName("distance")] double Distance,
    [property: JsonPropertyName("memberMinSeconds")] double MemberMinSeconds,
    [property: JsonPropertyName("memberMaxSeconds")] double MemberMaxSeconds);

/// <summary>The <c>sneak</c> of a spawner profile (see <see cref="ArcSneakRespawn"/>).</summary>
internal sealed record ArcSneakDocument(
    [property: JsonPropertyName("seconds")] double Seconds,
    [property: JsonPropertyName("minDistanceToPlayer")] double MinDistanceToPlayer,
    [property: JsonPropertyName("sightDistance")] double SightDistance,
    [property: JsonPropertyName("retrySeconds")] double RetrySeconds);

/// <summary>Turns <c>arc-population.json</c> into the settings, refusing values out of range.</summary>
internal static class ArcPopulationContent
{
    /// <summary>Checks the file: every value in its range, and an <c>airStrike</c> for each spawner whose first group arrives by one.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The settings.</returns>
    public static ArcPopulationSettings Settings(ArcPopulationDocument document, Func<string, AresContentException> invalid)
    {
        ArcSpawnBudgetDocument budget = document.Budget;
        if (budget.Max < 0 || budget.AfterLateJoins < 0 || budget.TightShare is not (>= 0 and <= 1) || !Positive(budget.SpawnsPerSecond) || !Positive(budget.RetrySeconds))
        {
            throw invalid("budget: max and afterLateJoins must be zero or more, tightShare from 0 to 1, spawnsPerSecond and retrySeconds positive");
        }

        if (budget.MapFactors?.FirstOrDefault(pair => !Positive(pair.Value) || !GameNames.Maps.All.Contains(pair.Key)) is { Key: { } map })
        {
            throw invalid($"budget.mapFactors: {map} must be the name of a map, and its factor positive");
        }

        ArcSpawnPhasesDocument phases = document.Phases;
        if (!ZeroOrMore(phases.LateJoinsCloseSeconds) || !ZeroOrMore(phases.DelayedWaveSeconds) || !ZeroOrMore(phases.ClimaxSecondsBeforeEnd))
        {
            throw invalid("phases: every time must be zero or more");
        }

        ArcSpawnActivationDocument activation = document.Activation;
        if (activation.SpawnersPerTick < 1 || !Positive(activation.TooCloseRetrySeconds) || !Positive(activation.FastPlayerSpeed) || !ZeroOrMore(activation.FastPlayerStretch)
            || !ZeroOrMore(activation.RouteSpeed))
        {
            throw invalid("activation: spawnersPerTick, tooCloseRetrySeconds and fastPlayerSpeed must be positive, fastPlayerStretch and routeSpeed zero or more");
        }

        ArcSpawnArrivalDocument arrival = document.Arrival;
        if (!ZeroOrMore(arrival.Seconds) || !ZeroOrMore(arrival.Height) || !ZeroOrMore(arrival.Spacing))
        {
            throw invalid("arrival: seconds, height and spacing must be zero or more");
        }

        return new ArcPopulationSettings(document.Enabled, document.KeepEscorts,
            new ArcSpawnBudget(budget.Max, budget.AfterLateJoins, budget.TightShare, budget.SpawnsPerSecond, budget.RetrySeconds),
            new ArcSpawnPhases(phases.LateJoinsCloseSeconds, phases.DelayedWaveSeconds, phases.ClimaxSecondsBeforeEnd),
            new ArcSpawnActivation(activation.SpawnersPerTick, activation.TooCloseRetrySeconds, activation.FastPlayerSpeed, activation.FastPlayerStretch, activation.RouteSpeed),
            new ArcSpawnArrival(arrival.Seconds, arrival.Height, arrival.Spacing),
            document.Profiles.ToFrozenDictionary(pair => pair.Key, pair => Profile(pair.Key, pair.Value, invalid), StringComparer.Ordinal))
        {
            BudgetFactors = budget.MapFactors?.ToFrozenDictionary(StringComparer.Ordinal) ?? FrozenDictionary<string, double>.Empty,
        };
    }

    private static ArcSpawnerProfile? Profile(string name, ArcSpawnerProfileDocument? row, Func<string, AresContentException> invalid)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw invalid("profiles: every profile needs the name of its spawner class");
        }

        if (row is null)
        {
            return null;
        }

        if (!Positive(row.SpawnDistance) || !ZeroOrMore(row.MinDistanceToPlayer) || row.MinDistanceToPlayer >= row.SpawnDistance || !double.IsFinite(row.DespawnDistance)
            || row.DespawnDistance < row.SpawnDistance)
        {
            throw invalid($"{name}: spawnDistance must be positive, minDistanceToPlayer from 0 to below spawnDistance, despawnDistance at least spawnDistance");
        }

        ArcFirstSpawn first = row.FirstSpawn switch
        {
            "group" => ArcFirstSpawn.Group,
            "airStrike" => ArcFirstSpawn.AirStrike,
            _ => throw invalid($"{name}: firstSpawn must be group or airStrike"),
        };
        if (first == ArcFirstSpawn.AirStrike && row.AirStrike is null)
        {
            throw invalid($"{name}: a firstSpawn of airStrike needs an airStrike");
        }

        if (row.AirStrike is { } strike && (!ZeroOrMore(strike.Seconds) || !double.IsFinite(strike.Distance) || !ZeroOrMore(strike.MemberMinSeconds)
            || !double.IsFinite(strike.MemberMaxSeconds) || strike.MemberMaxSeconds < strike.MemberMinSeconds))
        {
            throw invalid($"{name} airStrike: seconds and memberMinSeconds must be zero or more, memberMaxSeconds at least memberMinSeconds, distance finite");
        }

        if (row.Sneak is { } sneak && (!ZeroOrMore(sneak.Seconds) || !ZeroOrMore(sneak.MinDistanceToPlayer) || !ZeroOrMore(sneak.SightDistance) || !Positive(sneak.RetrySeconds)))
        {
            throw invalid($"{name} sneak: seconds and the distances must be zero or more, retrySeconds positive");
        }

        if (row.RestockSeconds is { } restock && !ZeroOrMore(restock))
        {
            throw invalid($"{name}: restockSeconds must be null (never) or zero or more");
        }

        return new ArcSpawnerProfile(row.SpawnDistance, row.MinDistanceToPlayer, row.DespawnDistance, first,
            row.AirStrike is { } air ? new ArcAirStrikeRespawn(air.Seconds, air.Distance, air.MemberMinSeconds, air.MemberMaxSeconds) : null,
            row.Sneak is { } alone ? new ArcSneakRespawn(alone.Seconds, alone.MinDistanceToPlayer, alone.SightDistance, alone.RetrySeconds) : null,
            row.RestockSeconds);
    }

    private static bool Positive(double value) => value > 0 && double.IsFinite(value);

    private static bool ZeroOrMore(double value) => value >= 0 && double.IsFinite(value);
}
