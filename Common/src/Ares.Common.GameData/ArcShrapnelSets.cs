using System.Collections.Immutable;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.GameData;

/// <summary>
/// The shrapnel blasts of the ARC classes, checked for consistency with their damage models: capability ids, parts and
/// value ranges.
/// </summary>
public sealed class ArcShrapnelSets
{
    /// <summary>Checks and indexes shrapnel blasts.</summary>
    /// <param name="sets">The blasts of each ARC class that has any.</param>
    /// <param name="damage">The damage models of the ARC classes.</param>
    /// <exception cref="GameDataException">A blast cannot belong to its ARC or has a value out of range.</exception>
    public ArcShrapnelSets(ImmutableArray<ArcShrapnelSet> sets, ArcDamageModels damage)
    {
        ArgumentNullException.ThrowIfNull(damage);
        All = sets;
        foreach (ArcShrapnelSet set in All)
        {
            Check(set, damage);
        }

        ByClass = GameDataIndex.Unique(All.Select(set => (set.ArcClass, set)), "ARC shrapnel set of class", StringComparer.Ordinal);
    }

    /// <summary>Every ARC class that throws shrapnel, ordered by class path.</summary>
    public ImmutableArray<ArcShrapnelSet> All { get; }

    /// <summary>The shrapnel sets by ARC class path (<see cref="ArcShrapnelSet.ArcClass"/>); a class that throws none has none.</summary>
    public IReadOnlyDictionary<string, ArcShrapnelSet> ByClass { get; }

    private static void Check(ArcShrapnelSet set, ArcDamageModels damage)
    {
        if (!damage.ByClass.TryGetValue(set.ArcClass, out ArcDamageModel? model))
        {
            throw Invalid($"The ARC shrapnel of {set.ArcClass} belongs to a class without a damage model");
        }

        if (set.Blasts.Count == 0 || set.Blasts.Select(blast => blast.Weapon.CapabilityId).Distinct().Count() != set.Blasts.Count)
        {
            throw Invalid($"The ARC shrapnel of {set.ArcClass} needs at least one blast and distinct capability ids");
        }

        foreach (ArcShrapnel blast in set.Blasts)
        {
            Check($"The ARC shrapnel {blast.Weapon.CapabilityId} of {set.ArcClass}", blast, model.Parts.Count);
        }
    }

    private static void Check(string where, ArcShrapnel blast, int parts)
    {
        ArcWeapons.Check(where, blast.Weapon, parts);
        bool valid = blast.Weapon.CapabilityId <= byte.MaxValue
            && blast.Weapon.Pattern.NumberOfActivations > 0 && blast.FragmentsPerWave > 0 && blast.AimedPerTarget >= 0
            && NonNegative(blast.ReadySeconds) && NonNegative(blast.DelaySeconds) && NonNegative(blast.TargetShrinkage)
            && NonNegative(blast.MinRange) && NonNegative(blast.MaxRange) && blast.MaxRange > 0 && blast.MinRange <= blast.MaxRange
            && NonNegative(blast.TravelFactor) && blast.TravelFactor > 0
            && blast.DegreesPerFragment is > 0 and <= 360
            && ArcExplosionSets.Valid(blast.Shockwave)
            && Enum.IsDefined(blast.ShockwaveDamage.Type) && NonNegative(blast.ShockwaveDamage.Amount);
        if (!valid)
        {
            throw Invalid($"{where} needs a capability id up to {byte.MaxValue}, waves of fragments, finite times, a range from its shortest to its longest, "
                + "an angle up to a full turn and a shockwave with a radius and falloff keys in order");
        }
    }

    private static bool NonNegative(double value) => double.IsFinite(value) && value >= 0;

    private static GameDataException Invalid(string problem) => new($"{problem}. Run the ARES-GameDataExtract of this ARES version again.");
}
