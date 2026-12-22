using Ares.Common.GameData;
using Ares.Structs.Backend.Matchmaking;
using Ares.Structs.Game;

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
    /// <summary>
    /// Asset id of the Dam's location (<c>DA_Persistence_Level_TheDam_02</c>, <c>Online.Location.TheDam.02</c>): the map
    /// selection places a scenario on the map by it (0 leaves it without a location and the screen shows none).
    /// </summary>
    private const int DamLocation = -636184135;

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

    /// <summary>The scenarios of the maps the game data has.</summary>
    /// <param name="gameData">The game data.</param>
    /// <returns>The scenarios.</returns>
    public static RaidScenarios Of(GameDataSet gameData)
    {
        ArgumentNullException.ThrowIfNull(gameData);
        RaidScenario[] known = [Regular(ScenarioNames.TheDam, GameNames.Maps.Dam, DamLocation)];
        return new RaidScenarios([.. known.Where(scenario => gameData.FindMap(scenario.Map) is not null)]);
    }

    /// <summary>A scenario by its name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The scenario, or null when Host does not offer it.</returns>
    public RaidScenario? Find(string? name) => name is null ? null : _byName.GetValueOrDefault(name);

    private static RaidScenario Regular(string name, string map, int location) => new(
        new MatchmakingScenario(
            name,
            new ScenarioParameters(ScenarioNames.RaidGameMode, name, 0, 0, 3, new UnknownFeatureFlags()),
            new ScenarioUiSettings(Visible: true, Disabled: false, Active: true, [], []),
            new ScenarioGameSettings(location, new MapConditions(IsOptIn: false, []))),
        map);
}
