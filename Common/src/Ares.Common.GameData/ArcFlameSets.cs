using System.Collections.Immutable;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.GameData;

/// <summary>
/// The flamethrowers of the ARC classes, checked for consistency with their damage models: capability ids, parts and value
/// ranges.
/// </summary>
public sealed class ArcFlameSets
{
    /// <summary>Checks and indexes flamethrowers.</summary>
    /// <param name="sets">The flamethrowers of each ARC class that has any.</param>
    /// <param name="damage">The damage models of the ARC classes.</param>
    /// <exception cref="GameDataException">A flamethrower cannot belong to its ARC or has a value out of range.</exception>
    public ArcFlameSets(ImmutableArray<ArcFlameSet> sets, ArcDamageModels damage)
    {
        ArgumentNullException.ThrowIfNull(damage);
        All = sets;
        foreach (ArcFlameSet set in All)
        {
            Check(set, damage);
        }

        ByClass = GameDataIndex.Unique(All.Select(set => (set.ArcClass, set)), "ARC flame set of class", StringComparer.Ordinal);
    }

    /// <summary>Every ARC class that has flamethrowers, ordered by class path.</summary>
    public ImmutableArray<ArcFlameSet> All { get; }

    /// <summary>The flame sets by ARC class path (<see cref="ArcFlameSet.ArcClass"/>); a class without flamethrowers has none.</summary>
    public IReadOnlyDictionary<string, ArcFlameSet> ByClass { get; }

    private static void Check(ArcFlameSet set, ArcDamageModels damage)
    {
        if (!damage.ByClass.TryGetValue(set.ArcClass, out ArcDamageModel? model))
        {
            throw Invalid($"The ARC flames of {set.ArcClass} belong to a class without a damage model");
        }

        if (set.Flames.Count == 0 || set.Flames.Select(flame => flame.CapabilityId).Distinct().Count() != set.Flames.Count)
        {
            throw Invalid($"The ARC flames of {set.ArcClass} need at least one flame and distinct capability ids");
        }

        foreach (ArcFlame flame in set.Flames)
        {
            Check($"The ARC flame {flame.CapabilityId} of {set.ArcClass}", flame, model.Parts.Count);
        }
    }

    private static void Check(string where, ArcFlame flame, int parts)
    {
        if (flame.CapabilityId is < 0 or > byte.MaxValue || flame.PartIds.Count == 0 || flame.PartIds.Any(part => part < 0 || part >= parts)
            || !flame.PartIds.SequenceEqual(flame.Muzzles.Select(muzzle => muzzle.PartId)))
        {
            throw Invalid($"{where} needs a capability id from 0 to {byte.MaxValue} and parts among its ARC's parts, each with a muzzle");
        }

        double[] values =
        [
            flame.WindUpSeconds, flame.WindDownSeconds, flame.DurationSeconds, flame.MinGapSeconds, flame.MaxGapSeconds, flame.Radius, flame.StartRadius, flame.FullRadiusSeconds,
            flame.GravityScale,
        ];
        bool valid = flame.RequiredIntactness is >= 0 and <= 1
            && values.All(value => double.IsFinite(value) && value >= 0)
            && flame.MinGapSeconds <= flame.MaxGapSeconds
            && double.IsFinite(flame.Range) && flame.Range > 2 * flame.Radius
            && double.IsFinite(flame.TravelSpeed) && flame.TravelSpeed > 0
            && double.IsFinite(flame.TraceStartOffset)
            && flame is { MaxTraces: > 0, Patterns.Count: > 0 }
            && flame.Patterns.All(pattern => pattern is { Kind: ArcActivationPatternKind.Procedural, TimeBetweenActivations: > 0, DesiredPatternDuration: >= 0 }
                && double.IsFinite(pattern.TimeBetweenActivations) && double.IsFinite(pattern.DesiredPatternDuration));
        if (!valid)
        {
            throw Invalid($"{where} needs an intactness share from 0 to 1, finite timings, a range beyond its radius, a speed, traces and procedural patterns");
        }
    }

    private static GameDataException Invalid(string problem) => new($"{problem}. Run the ARES-GameDataExtract of this ARES version again.");
}
