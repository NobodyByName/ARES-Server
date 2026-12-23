namespace Ares.Structs.Game.World;

/// <summary>
/// How the cold of a round works on the players, as its settings asset (<c>UColdSnapDataAsset</c>) has it: a character
/// cools outdoors and warms up indoors, between a temperature of 1 (warm) and 0. The defaults are the script's.
/// </summary>
/// <param name="CoolSeconds">Seconds outdoors in which a warm character's temperature falls from 1 to 0.</param>
/// <param name="WarmSeconds">Seconds indoors in which it rises from 0 to 1.</param>
/// <param name="SnowSeconds">Seconds outdoors in which a character gets covered in snow.</param>
/// <param name="SnowMeltSeconds">Seconds indoors in which that snow melts, and after it the wetness it left dries.</param>
/// <param name="SnowWetnessPoint">How much snow is left on a character, from 0 to 1, when the wetness starts to go down.</param>
/// <param name="GraceSeconds">Seconds after a character spawns before it starts to cool.</param>
/// <param name="FreezingTemperature">Temperature below which the cold hurts.</param>
public sealed record ColdExposure(
    double CoolSeconds = 120,
    double WarmSeconds = 45,
    double SnowSeconds = 120,
    double SnowMeltSeconds = 45,
    double SnowWetnessPoint = 0.5,
    double GraceSeconds = 60,
    double FreezingTemperature = 0.2);

/// <summary>The actor that brings the cold to a round, and the members of its settings asset, by script member name.</summary>
public static class ColdExposureMembers
{
    /// <summary>Script path of the actor (<c>AColdSnapActor</c>), which Blueprints of the map conditions derive from.</summary>
    public const string ActorClass = "/Script/Angelscript.ColdSnapActor";

    /// <summary><c>AColdSnapActor.Config</c>: the settings asset.</summary>
    public const string Config = "Config";

    /// <summary><c>CoolDuration</c>.</summary>
    public const string CoolDuration = "CoolDuration";

    /// <summary><c>WarmupDuration</c>.</summary>
    public const string WarmupDuration = "WarmupDuration";

    /// <summary><c>SnowMeltDuration</c>.</summary>
    public const string SnowMeltDuration = "SnowMeltDuration";

    /// <summary><c>CoveredInSnowDuration</c>.</summary>
    public const string CoveredInSnowDuration = "CoveredInSnowDuration";

    /// <summary><c>SnowWetnessReductionPoint</c>.</summary>
    public const string SnowWetnessReductionPoint = "SnowWetnessReductionPoint";

    /// <summary><c>SpawnGracePeriod</c>.</summary>
    public const string SpawnGracePeriod = "SpawnGracePeriod";

    /// <summary><c>MinTemperatureForDamage</c>.</summary>
    public const string MinTemperatureForDamage = "MinTemperatureForDamage";

    /// <summary>Every member of the settings asset the server reads.</summary>
    public static IReadOnlyList<string> Settings { get; } =
        [CoolDuration, WarmupDuration, SnowMeltDuration, CoveredInSnowDuration, SnowWetnessReductionPoint, SpawnGracePeriod, MinTemperatureForDamage];
}
