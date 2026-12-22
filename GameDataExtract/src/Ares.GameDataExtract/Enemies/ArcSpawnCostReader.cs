using System.Collections.Immutable;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>Reads what each ARC takes of the spawn budget.</summary>
internal static class ArcSpawnCostReader
{
    private const string CostMember = "SpawnBudgetCost";

    /// <summary>The cost each ARC's class default has, its own or the nearest parent class's, ordered by class path (ordinal).</summary>
    /// <exception cref="InvalidDataException">A class default does not decode, or no class of its chain sets a cost.</exception>
    public static ImmutableArray<ArcSpawnCost> Read(ArcBlueprints blueprints, IEnumerable<ArchetypeClass> arcs) =>
    [
        .. arcs.OrderBy(arc => arc.Class, StringComparer.Ordinal).Select(arc =>
        {
            PropertyBag members = blueprints.ScriptMembers(ArcBlueprints.ClassDefault(blueprints.Export(arc.Class)));
            return members.Contains(CostMember)
                ? new ArcSpawnCost(arc.Class, members.Get<sbyte>(CostMember))
                : throw new InvalidDataException($"{arc.Class} sets no {CostMember}");
        }),
    ];
}
