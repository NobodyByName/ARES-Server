using Ares.Common.GameData;
using Ares.Structs.Backend.Matchmaking;
using Ares.Structs.Game.World;

namespace Ares.Host.Services.Matchmaking;

/// <summary>A scenario players can start: its entry in the client's map selection and the map its raids run.</summary>
/// <param name="Menu">What the client is told about it.</param>
/// <param name="Map">World name of the map.</param>
public sealed record RaidScenario(MatchmakingScenario Menu, string Map)
{
    /// <summary>The name tickets, raids and the client know the scenario by.</summary>
    public string Name => Menu.Name;
}

/// <summary>The scenarios Host offers.</summary>
public sealed class RaidScenarios
{
    private readonly Dictionary<string, RaidScenario> _byName;

    /// <summary>Creates the list.</summary>
    /// <param name="scenarios">The scenarios, in the order the client gets them.</param>
    public RaidScenarios(IReadOnlyList<RaidScenario> scenarios)
    {
        ArgumentNullException.ThrowIfNull(scenarios);
        All = scenarios;
        _byName = scenarios.ToDictionary(scenario => scenario.Name, StringComparer.Ordinal);
        Response = new ScenariosResponse([.. scenarios.Select(scenario => scenario.Menu)]);
    }

    /// <summary>The scenarios, in the order the client gets them.</summary>
    public IReadOnlyList<RaidScenario> All { get; }

    /// <summary>The list as the client gets it.</summary>
    public ScenariosResponse Response { get; }

    /// <summary>A regular raid on each raid map the game data has, in <see cref="GameDataSet.RaidMaps"/> order.</summary>
    /// <param name="gameData">The game data.</param>
    /// <returns>The scenarios.</returns>
    public static RaidScenarios Of(GameDataSet gameData)
    {
        ArgumentNullException.ThrowIfNull(gameData);
        return new RaidScenarios([.. gameData.RaidMaps.Where(map => gameData.FindMap(map.World) is not null).Select(Regular)]);
    }

    /// <summary>A scenario by its name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The scenario, or null when Host does not offer it.</returns>
    public RaidScenario? Find(string? name) => name is null ? null : _byName.GetValueOrDefault(name);

    // The map selection places a scenario on the map by its location's asset id.
    private static RaidScenario Regular(RaidMap map) => new(
        new MatchmakingScenario(
            map.Scenario,
            new ScenarioParameters(ScenarioNames.RaidGameMode, map.Scenario, 0, 0, 3, new UnknownFeatureFlags()),
            new ScenarioUiSettings(Visible: true, Disabled: false, Active: true, [], []),
            new ScenarioGameSettings(map.LocationAssetId, new MapConditions(IsOptIn: false, []))),
        map.World);
}
