namespace Ares.Structs.Game.World;

/// <summary>Defaults of the self-destructing raider cache Blueprints (<c>AExplodingSimpleLootActivity</c>).</summary>
/// <param name="ExplosionTimeMin">Minimum seconds from activity start until the cache explodes (<c>ExplosionTimeInterval.Min</c>).</param>
/// <param name="ExplosionTimeMax">Maximum seconds from activity start until the cache explodes (<c>ExplosionTimeInterval.Max</c>).</param>
/// <param name="ExplosionSafezoneRadius">Safe-zone radius in centimetres around the cache (<c>ExplosionSafezoneRadius</c>).</param>
public readonly record struct ExplodingSimpleLootActivityDefaults(
    double ExplosionTimeMin,
    double ExplosionTimeMax,
    double ExplosionSafezoneRadius);

/// <summary>Class and member names of <c>AExplodingSimpleLootActivity</c> and its self-destructing raider cache Blueprints.</summary>
public static class ExplodingSimpleLootActivityClasses
{
    /// <summary>The script class name.</summary>
    public const string ScriptClass = "AExplodingSimpleLootActivity";

    /// <summary>The interval member holding <c>Min</c> and <c>Max</c> seconds until explosion.</summary>
    public const string ExplosionTimeInterval = "ExplosionTimeInterval";

    /// <summary>The safe-zone radius member in centimetres.</summary>
    public const string ExplosionSafezoneRadius = "ExplosionSafezoneRadius";

    /// <summary>Lower bound member name inside <c>FFloatInterval</c>.</summary>
    public const string Min = "Min";

    /// <summary>Upper bound member name inside <c>FFloatInterval</c>.</summary>
    public const string Max = "Max";

    /// <summary>The two self-destructing raider cache activity Blueprint names.</summary>
    public static IReadOnlyList<string> Blueprints { get; } =
    [
        "BP_RaiderCacheSelfDestruct_WA",
        "BP_RaiderCacheSelfDestructFrozenTrail_WA",
    ];
}
