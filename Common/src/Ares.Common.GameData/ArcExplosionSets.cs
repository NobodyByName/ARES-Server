using System.Collections.Immutable;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Common.GameData;

/// <summary>
/// The explosions of the ARC classes, checked for consistency with their damage models: capability ids, parts and value
/// ranges.
/// </summary>
public sealed class ArcExplosionSets
{
    /// <summary>Checks and indexes explosions.</summary>
    /// <param name="sets">The explosions of each ARC class that has any.</param>
    /// <param name="damage">The damage models of the ARC classes.</param>
    /// <exception cref="GameDataException">An explosion cannot belong to its ARC or has a value out of range.</exception>
    public ArcExplosionSets(ImmutableArray<ArcExplosionSet> sets, ArcDamageModels damage)
    {
        ArgumentNullException.ThrowIfNull(damage);
        All = sets;
        foreach (ArcExplosionSet set in All)
        {
            Check(set, damage);
        }

        ByClass = GameDataIndex.Unique(All.Select(set => (set.ArcClass, set)), "ARC explosion set of class", StringComparer.Ordinal);
    }

    /// <summary>Every ARC class that has explosions, ordered by class path.</summary>
    public ImmutableArray<ArcExplosionSet> All { get; }

    /// <summary>The explosion sets by ARC class path (<see cref="ArcExplosionSet.ArcClass"/>); a class without explosions has none.</summary>
    public IReadOnlyDictionary<string, ArcExplosionSet> ByClass { get; }

    private static void Check(ArcExplosionSet set, ArcDamageModels damage)
    {
        if (!damage.ByClass.TryGetValue(set.ArcClass, out ArcDamageModel? model))
        {
            throw Invalid($"The ARC explosions of {set.ArcClass} belong to a class without a damage model");
        }

        if (set.Explosions.Count == 0 || set.Explosions.Select(explosion => explosion.CapabilityId).Distinct().Count() != set.Explosions.Count)
        {
            throw Invalid($"The ARC explosions of {set.ArcClass} need at least one explosion and distinct capability ids");
        }

        foreach (ArcExplosion explosion in set.Explosions)
        {
            Check($"The ARC explosion {explosion.CapabilityId} of {set.ArcClass}", explosion, model.Parts.Count);
        }
    }

    private static void Check(string where, ArcExplosion explosion, int parts)
    {
        if (explosion.CapabilityId is < 0 or > byte.MaxValue || explosion.PartIds.Count == 0
            || explosion.PartIds.Concat(explosion.DestroyedPartIds).Any(part => part < 0 || part >= parts))
        {
            throw Invalid($"{where} needs a capability id from 0 to {byte.MaxValue} and parts among its ARC's parts");
        }

        bool valid = explosion.RequiredIntactness is >= 0 and <= 1
            && NonNegative(explosion.WindUpSeconds) && NonNegative(explosion.WindDownSeconds) && NonNegative(explosion.TimerSeconds)
            && NonNegative(explosion.ReadySeconds) && double.IsFinite(explosion.RaisedBy)
            && explosion.Damage.Count > 0 && explosion.Damage.All(damage => Enum.IsDefined(damage.Type) && NonNegative(damage.Amount))
            && Valid(explosion.Area)
            && (explosion.Stomp is not { } stomp || (stomp.LegPartIds.Count > 0 && stomp.LegPartIds.All(part => part >= 0 && part < parts)
                && NonNegative(stomp.FollowSeconds) && NonNegative(stomp.RecoverySeconds) && double.IsFinite(stomp.OriginHeight)
                && explosion.TimerSeconds > 0));
        if (!valid)
        {
            throw Invalid($"{where} needs an intactness share from 0 to 1, finite timings, damage of known types, a radius and falloff keys in order, and a stomp also legs and time to come down");
        }
    }

    /// <summary>Whether a blast's sphere has a radius and its falloff keys are finite and in order.</summary>
    /// <param name="area">The sphere.</param>
    /// <returns>True when it can be used.</returns>
    internal static bool Valid(BlastArea area) =>
        NonNegative(area.Radius) && area.Radius > 0
        && (area.Source is not { } source || (NonNegative(source.Radius) && NonNegative(source.Top) && NonNegative(source.Side) && NonNegative(source.Bottom)))
        && area.Falloff.All(key => float.IsFinite(key.Time) && float.IsFinite(key.Value))
        && area.Falloff.Zip(area.Falloff.Skip(1)).All(pair => pair.First.Time <= pair.Second.Time);

    private static bool NonNegative(double value) => double.IsFinite(value) && value >= 0;

    private static GameDataException Invalid(string problem) => new($"{problem}. Run the ARES-GameDataExtract of this ARES version again.");
}
