using System.Collections.Immutable;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.GameData;

/// <summary>
/// The rams of the ARC classes, checked for consistency with their damage models: capability ids, parts and value ranges.
/// </summary>
public sealed class ArcRamSets
{
    /// <summary>Checks and indexes rams.</summary>
    /// <param name="sets">The rams of each ARC class that has any.</param>
    /// <param name="damage">The damage models of the ARC classes.</param>
    /// <exception cref="GameDataException">A ram cannot belong to its ARC or has a value out of range.</exception>
    public ArcRamSets(ImmutableArray<ArcRamSet> sets, ArcDamageModels damage)
    {
        ArgumentNullException.ThrowIfNull(damage);
        All = sets;
        foreach (ArcRamSet set in All)
        {
            Check(set, damage);
        }

        ByClass = GameDataIndex.Unique(All.Select(set => (set.ArcClass, set)), "ARC ram set of class", StringComparer.Ordinal);
    }

    /// <summary>Every ARC class that rams, ordered by class path.</summary>
    public ImmutableArray<ArcRamSet> All { get; }

    /// <summary>The ram sets by ARC class path (<see cref="ArcRamSet.ArcClass"/>); a class that does not ram has none.</summary>
    public IReadOnlyDictionary<string, ArcRamSet> ByClass { get; }

    private static void Check(ArcRamSet set, ArcDamageModels damage)
    {
        if (!damage.ByClass.TryGetValue(set.ArcClass, out ArcDamageModel? model))
        {
            throw Invalid($"The ARC rams of {set.ArcClass} belong to a class without a damage model");
        }

        if (set.Rams.Count == 0 || set.Rams.Select(ram => ram.CapabilityId).Distinct().Count() != set.Rams.Count)
        {
            throw Invalid($"The ARC rams of {set.ArcClass} need at least one ram and distinct capability ids");
        }

        foreach (ArcRam ram in set.Rams)
        {
            Check($"The ARC ram {ram.CapabilityId} of {set.ArcClass}", ram, model.Parts.Count);
        }
    }

    private static void Check(string where, ArcRam ram, int parts)
    {
        if (ram.CapabilityId is < 0 or > byte.MaxValue || ram.PartIds.Count == 0 || ram.PartIds.Any(part => part < 0 || part >= parts))
        {
            throw Invalid($"{where} needs a capability id from 0 to {byte.MaxValue} and parts among its ARC's parts");
        }

        double[] values =
        [
            ram.WindUpSeconds, ram.ReadySeconds, ram.WindDownSeconds, ram.Overshoot, ram.MaxSeconds, ram.TrackingSpeed, ram.MaxTurnDegrees, ram.Reach, ram.LookAheadSeconds,
            ram.MinSpeed,
        ];
        bool valid = ram.RequiredIntactness is >= 0 and <= 1
            && values.All(value => double.IsFinite(value) && value >= 0)
            && ram.MaxSeconds > 0
            && Enum.IsDefined(ram.Force)
            && (ram.Damage.Count > 0 || !ram.Hits) && ram.Burn is null or { Radius: > 0 and < double.PositiveInfinity, Effect.Length: > 0 }
            && ram.Damage.All(damage => Enum.IsDefined(damage.Type) && double.IsFinite(damage.Amount) && damage.Amount >= 0);
        if (!valid)
        {
            throw Invalid($"{where} needs an intactness share from 0 to 1, finite timings, distances and speeds, a longest charge, a known force and damage of known types");
        }
    }

    private static GameDataException Invalid(string problem) => new($"{problem}. Run the ARES-GameDataExtract of this ARES version again.");
}
