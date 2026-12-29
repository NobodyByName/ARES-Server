using System.Globalization;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the self-destruct defaults (<see cref="ExplodingSimpleLootActivityDefaults"/>) from the
/// <c>AExplodingSimpleLootActivity</c> Blueprints (<c>BP_RaiderCacheSelfDestruct_WA</c> and
/// <c>BP_RaiderCacheSelfDestructFrozenTrail_WA</c>).
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
internal sealed class ExplodingSimpleLootActivityReader(MapRuleSources sources)
{
    /// <summary>Reads the defaults of a single <c>AExplodingSimpleLootActivity</c> Blueprint CDO export.</summary>
    /// <param name="target">The Blueprint default object export.</param>
    /// <returns>The validated timing and safe-zone defaults.</returns>
    /// <exception cref="InvalidDataException">A required member is missing or out of range.</exception>
    public ExplodingSimpleLootActivityDefaults Read(ExportRef target)
    {
        PropertyBag values = sources.Members(
            target,
            ExplodingSimpleLootActivityClasses.ExplosionTimeInterval,
            ExplodingSimpleLootActivityClasses.ExplosionSafezoneRadius);
        return Read(values, target.Path);
    }

    /// <summary>Reads every Blueprint default object and ensures they agree on identical values.</summary>
    /// <param name="targets">The Blueprint default object exports.</param>
    /// <returns>The shared defaults.</returns>
    /// <exception cref="InvalidDataException">No targets were given, any target is invalid, or targets disagree.</exception>
    public ExplodingSimpleLootActivityDefaults ReadShared(IReadOnlyList<ExportRef> targets)
    {
        if (targets.Count == 0)
        {
            throw new InvalidDataException($"No {ExplodingSimpleLootActivityClasses.ScriptClass} Blueprint default objects were provided");
        }

        ExplodingSimpleLootActivityDefaults[] results = [.. targets.Select(Read).Distinct()];
        return results.Length == 1
            ? results[0]
            : throw new InvalidDataException($"{ExplodingSimpleLootActivityClasses.ScriptClass} Blueprints disagree on their self-destruct defaults");
    }

    /// <summary>Decodes and validates <see cref="ExplodingSimpleLootActivityDefaults"/> from a property bag.</summary>
    /// <param name="values">The decoded CDO members.</param>
    /// <param name="source">Source label for error messages.</param>
    /// <returns>The validated defaults.</returns>
    /// <exception cref="InvalidDataException">A required member is missing or out of range.</exception>
    public static ExplodingSimpleLootActivityDefaults Read(PropertyBag values, string source)
    {
        PropertyBag interval = values.Get<PropertyBag?>(ExplodingSimpleLootActivityClasses.ExplosionTimeInterval, null)
            ?? throw new InvalidDataException($"{source} has no {ExplodingSimpleLootActivityClasses.ExplosionTimeInterval}");

        double min = Number(interval, ExplodingSimpleLootActivityClasses.Min, source);
        double max = Number(interval, ExplodingSimpleLootActivityClasses.Max, source);
        double safezone = Number(values, ExplodingSimpleLootActivityClasses.ExplosionSafezoneRadius, source);

        if (!double.IsFinite(min) || min <= 0 || !double.IsFinite(max) || max < min)
        {
            throw new InvalidDataException($"{source}: {ExplodingSimpleLootActivityClasses.ExplosionTimeInterval} is [{min}, {max}]");
        }

        if (!double.IsFinite(safezone) || safezone < 0)
        {
            throw new InvalidDataException($"{source}: {ExplodingSimpleLootActivityClasses.ExplosionSafezoneRadius} is {safezone}");
        }

        return new ExplodingSimpleLootActivityDefaults(min, max, safezone);
    }

    private static double Number(PropertyBag bag, string name, string source) =>
        bag.Contains(name)
            ? Convert.ToDouble(bag.Get<object>(name), CultureInfo.InvariantCulture)
            : throw new InvalidDataException($"{source} does not set {name}");
}
