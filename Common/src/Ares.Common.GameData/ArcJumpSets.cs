using System.Collections.Immutable;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.GameData;

/// <summary>The jumps of the ARC classes, checked for consistency with their damage models: capability ids, parts and value ranges.</summary>
public sealed class ArcJumpSets
{
    /// <summary>Checks and indexes jumps.</summary>
    /// <param name="sets">The jumps of each ARC class that has any.</param>
    /// <param name="damage">The damage models of the ARC classes.</param>
    /// <exception cref="GameDataException">A jump cannot belong to its ARC or has a value out of range.</exception>
    public ArcJumpSets(ImmutableArray<ArcJumpSet> sets, ArcDamageModels damage)
    {
        ArgumentNullException.ThrowIfNull(damage);
        All = sets;
        foreach (ArcJumpSet set in All)
        {
            if (!damage.ByClass.TryGetValue(set.ArcClass, out ArcDamageModel? model))
            {
                throw Invalid($"The ARC jumps of {set.ArcClass} belong to a class without a damage model");
            }

            if (set.Jumps.Count == 0 || set.Jumps.Select(jump => jump.CapabilityId).Distinct().Count() != set.Jumps.Count)
            {
                throw Invalid($"The ARC jumps of {set.ArcClass} need at least one jump and distinct capability ids");
            }

            foreach (ArcJump jump in set.Jumps)
            {
                Check($"The ARC jump {jump.CapabilityId} of {set.ArcClass}", jump, model.Parts.Count);
            }
        }

        ByClass = GameDataIndex.Unique(All.Select(set => (set.ArcClass, set)), "ARC jump set of class", StringComparer.Ordinal);
    }

    /// <summary>Every ARC class that jumps, ordered by class path.</summary>
    public ImmutableArray<ArcJumpSet> All { get; }

    /// <summary>The jump sets by ARC class path (<see cref="ArcJumpSet.ArcClass"/>); a class that does not jump has none.</summary>
    public IReadOnlyDictionary<string, ArcJumpSet> ByClass { get; }

    private static void Check(string where, ArcJump jump, int parts)
    {
        if (jump.CapabilityId is < 0 or > byte.MaxValue || jump.PartIds.Count == 0 || jump.PartIds.Any(part => part < 0 || part >= parts))
        {
            throw Invalid($"{where} needs a capability id from 0 to {byte.MaxValue} and parts among its ARC's parts");
        }

        double[] values = [jump.WindUpSeconds, jump.ReadySeconds, jump.WindDownSeconds, jump.HeightAboveTarget, jump.TargetOffset, jump.FallFactor];
        bool valid = jump is { RequiredIntactness: >= 0 and <= 1, MaxLaunchAngle: > 0 and <= 90, MaxLaunchSpeed: > 0 and < double.PositiveInfinity, Contacts: > 0 }
            && values.All(value => double.IsFinite(value) && value >= 0)
            && Rises(jump.BehindOffset) && Rises(jump.Airtime) && Rises(jump.Prediction) && jump.Airtime.All(key => key.Value > 0)
            && jump.Damage.All(damage => Enum.IsDefined(damage.Type) && double.IsFinite(damage.Amount) && damage.Amount >= 0)
            && ArcExplosionSets.Valid(jump.Area);
        if (!valid)
        {
            throw Invalid($"{where} needs an intactness share from 0 to 1, finite timings and distances, a launch angle and speed, curves in order, damage of known types and a landing radius");
        }
    }

    private static bool Rises(IReadOnlyList<FloatCurveKey> keys) =>
        keys.All(key => float.IsFinite(key.Time) && float.IsFinite(key.Value)) && keys.Zip(keys.Skip(1)).All(pair => pair.First.Time < pair.Second.Time);

    private static GameDataException Invalid(string problem) => new($"{problem}. Run the ARES-GameDataExtract of this ARES version again.");
}
