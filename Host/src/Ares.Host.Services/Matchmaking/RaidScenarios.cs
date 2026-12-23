using Ares.Common.CommandLine;
using Ares.Common.GameData;
using Ares.Structs.Backend.Matchmaking;
using Ares.Structs.Game.World;

namespace Ares.Host.Services.Matchmaking;

/// <summary>A scenario players can start: its entry in the client's map selection and the map its raids run.</summary>
/// <param name="Menu">What the client is told about it.</param>
/// <param name="Map">World name of the map.</param>
/// <param name="Lightings">Tags of the lightings its raids draw from.</param>
public sealed record RaidScenario(MatchmakingScenario Menu, string Map, IReadOnlyList<string> Lightings)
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
    /// <param name="offered">Names of the only scenarios to offer; none offers them all.</param>
    /// <returns>The scenarios.</returns>
    /// <exception cref="CommandLineException">A name of <paramref name="offered"/> is no raid map of the game data.</exception>
    public static RaidScenarios Of(GameDataSet gameData, params IReadOnlyList<string> offered)
    {
        ArgumentNullException.ThrowIfNull(gameData);
        ArgumentNullException.ThrowIfNull(offered);
        RaidScenario[] all = [.. gameData.RaidMaps.Select(map => gameData.FindMap(map.World) is { } data ? Regular(map, data) : null).OfType<RaidScenario>()];
        if (offered.FirstOrDefault(name => !all.Any(scenario => IsNamed(scenario, name))) is not { } unknown)
        {
            return new RaidScenarios([.. all.Where(scenario => offered.Count == 0 || offered.Any(name => IsNamed(scenario, name)))]);
        }

        IEnumerable<string> known = gameData.RaidMaps.Where(map => gameData.FindMap(map.World) is not null || gameData.LeftOutMaps.Contains(map.World))
            .Select(map => map.Scenario);
        throw new CommandLineException($"--raid-maps: the game data has no raid map {unknown}; it has {string.Join(", ", known)}");
    }

    /// <summary>A scenario by its name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The scenario, or null when Host does not offer it.</returns>
    public RaidScenario? Find(string? name) => name is null ? null : _byName.GetValueOrDefault(name);

    /// <summary>Refuses a lighting for the raids that none of the scenarios could have.</summary>
    /// <param name="lighting">Tag of the lighting.</param>
    /// <exception cref="CommandLineException">No scenario's map has it.</exception>
    public void RequireLighting(string lighting)
    {
        if (!All.Any(scenario => scenario.Lightings.Contains(lighting)))
        {
            throw new CommandLineException($"--raid-lighting: no offered map has {lighting}; they have "
                + string.Join(", ", All.SelectMany(scenario => scenario.Lightings).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)));
        }
    }

    // The map selection places a scenario on the map by its location's asset id.
    private static RaidScenario Regular(RaidMap map, MapData data) => new(
        new MatchmakingScenario(
            map.Scenario,
            new ScenarioParameters(ScenarioNames.RaidGameMode, map.Scenario, 0, 0, 3, new UnknownFeatureFlags()),
            new ScenarioUiSettings(Visible: true, Disabled: false, Active: true, [], []),
            new ScenarioGameSettings(map.LocationAssetId, new MapConditions(IsOptIn: false, []))),
        map.World,
        [.. data.RaidLightings.Select(row => row.Tag)]);

    private static bool IsNamed(RaidScenario scenario, string name) => string.Equals(scenario.Name, name, StringComparison.OrdinalIgnoreCase);
}
