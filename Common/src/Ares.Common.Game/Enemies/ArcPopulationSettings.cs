using System.Collections.Frozen;

namespace Ares.Common.Game.Enemies;

/// <summary>How raids fill their map with ARCs on their own, and how killed ARCs come back.</summary>
/// <param name="Enabled">Whether they do; otherwise a raid only has the ARCs its operator spawns.</param>
/// <param name="KeepEscorts">Whether a group with ARCs the server does not have still spawns the ones it has; otherwise the whole group is left out.</param>
/// <param name="Budget">How many ARCs live at once.</param>
/// <param name="Phases">When the spawners that wait for a raid event become active.</param>
/// <param name="Activation">How spawners react to players nearby.</param>
/// <param name="Arrival">How groups drop in that arrive during the raid.</param>
/// <param name="Profiles">The distances and respawns of each kind of spawner, by <see cref="ArcSpawner.Class"/>; null for a kind that never spawns on its own.</param>
public sealed record ArcPopulationSettings(bool Enabled, bool KeepEscorts, ArcSpawnBudget Budget, ArcSpawnPhases Phases, ArcSpawnActivation Activation, ArcSpawnArrival Arrival,
    IReadOnlyDictionary<string, ArcSpawnerProfile?> Profiles)
{
    /// <summary>What a map multiplies the budget's <see cref="ArcSpawnBudget.Max"/> by, by the map's world name; 1 for one that is not there.</summary>
    public IReadOnlyDictionary<string, double> BudgetFactors { get; init; } = FrozenDictionary<string, double>.Empty;

    /// <summary>The settings on a map, with the budget it has there.</summary>
    /// <param name="map">World name of the map.</param>
    /// <returns>The settings.</returns>
    public ArcPopulationSettings For(string map) =>
        BudgetFactors.TryGetValue(map, out double factor) ? this with { Budget = Budget with { Max = (int)(Budget.Max * factor) } } : this;
}

/// <summary>How the groups of an <see cref="ArcAirStrikeRespawn"/> drop in. Distances are in centimetres.</summary>
/// <param name="Seconds">Seconds each ARC's smoke trail falls before the ARC is there.</param>
/// <param name="Height">How far above the ground a flying ARC arrives.</param>
/// <param name="Spacing">Distance between the places of a group's ARCs; larger ARCs keep as much as their bodies need.</param>
public sealed record ArcSpawnArrival(double Seconds, double Height, double Spacing);

/// <summary>The spawn budget of a raid: each living or queued ARC takes its cost of it.</summary>
/// <param name="Max">The budget.</param>
/// <param name="AfterLateJoins">What it grows by once no player can join any more.</param>
/// <param name="TightShare">Share of the budget in use (0 to 1) from which groups come at half their size.</param>
/// <param name="SpawnsPerSecond">Most ARCs spawned each second.</param>
/// <param name="RetrySeconds">Seconds a spawner waits when its ARCs do not fit the budget.</param>
public sealed record ArcSpawnBudget(int Max, int AfterLateJoins, double TightShare, double SpawnsPerSecond, double RetrySeconds);

/// <summary>When the spawners that wait for a raid event become active.</summary>
/// <param name="LateJoinsCloseSeconds">Seconds into the raid at which no player can join any more.</param>
/// <param name="DelayedWaveSeconds">Seconds after that at which the spawners that wait for it become active.</param>
/// <param name="ClimaxSecondsBeforeEnd">Seconds before the raid's end at which the last spawners become active.</param>
public sealed record ArcSpawnPhases(double LateJoinsCloseSeconds, double DelayedWaveSeconds, double ClimaxSecondsBeforeEnd);

/// <summary>How spawners react to players nearby. Distances are in centimetres.</summary>
/// <param name="SpawnersPerTick">How many spawners are looked at each server tick, in turn.</param>
/// <param name="TooCloseRetrySeconds">Seconds a spawner waits when a player is too close to it to spawn.</param>
/// <param name="FastPlayerSpeed">Speed, in centimetres per second, from which a player activates spawners ahead of them from farther away.</param>
/// <param name="FastPlayerStretch">How much farther at most, as a share of the spawn distance.</param>
/// <param name="RouteSpeed">Speed, in centimetres per second, at which a spawner's spawn point moves along its route.</param>
public sealed record ArcSpawnActivation(int SpawnersPerTick, double TooCloseRetrySeconds, double FastPlayerSpeed, double FastPlayerStretch, double RouteSpeed);

/// <summary>The distances and respawns of a kind of spawner. Distances are in centimetres.</summary>
/// <param name="SpawnDistance">It becomes active when a player is this close to its spawn point, seen from above.</param>
/// <param name="MinDistanceToPlayer">It does not become active while a player is closer than this.</param>
/// <param name="DespawnDistance">It becomes inactive, and stops respawning, once no player is within this distance; its living ARCs stay.</param>
/// <param name="FirstSpawn">How its first group arrives.</param>
/// <param name="AirStrike">How its whole group comes back, or null when it does not.</param>
/// <param name="Sneak">How its members come back one by one, or null when they do not.</param>
/// <param name="RestockSeconds">Seconds after its last ARC died at which it spawns a newly drawn group in place, or null when it does not.</param>
public sealed record ArcSpawnerProfile(double SpawnDistance, double MinDistanceToPlayer, double DespawnDistance, ArcFirstSpawn FirstSpawn, ArcAirStrikeRespawn? AirStrike,
    ArcSneakRespawn? Sneak, double? RestockSeconds);

/// <summary>How a spawner's first group arrives.</summary>
public enum ArcFirstSpawn
{
    /// <summary>The whole group is there at once when the spawner becomes active.</summary>
    Group,

    /// <summary>The group arrives like a respawned one (<see cref="ArcAirStrikeRespawn"/>).</summary>
    AirStrike,
}

/// <summary>A group that comes back whole, some time after its last member died, on its route near where it died.</summary>
/// <param name="Seconds">Seconds after the last death.</param>
/// <param name="Distance">How far its arrival point is pushed along the route away from the players, in centimetres; negative pushes it towards them.</param>
/// <param name="MemberMinSeconds">Fewest seconds between two members.</param>
/// <param name="MemberMaxSeconds">Most seconds between two members.</param>
public sealed record ArcAirStrikeRespawn(double Seconds, double Distance, double MemberMinSeconds, double MemberMaxSeconds);

/// <summary>A member that comes back alone while others of its group live, out of the players' sight.</summary>
/// <param name="Seconds">Seconds after its own death.</param>
/// <param name="MinDistanceToPlayer">Least distance to any player, in centimetres.</param>
/// <param name="SightDistance">Players farther than this do not count as seeing it, in centimetres.</param>
/// <param name="RetrySeconds">Seconds until the next try when no place is out of sight.</param>
public sealed record ArcSneakRespawn(double Seconds, double MinDistanceToPlayer, double SightDistance, double RetrySeconds);
