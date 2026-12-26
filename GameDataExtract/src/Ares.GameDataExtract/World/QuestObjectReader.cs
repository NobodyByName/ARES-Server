using System.Collections.Immutable;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.World;
using Q = Ares.Structs.Game.World.InteractQuestMembers;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the objects a map places for quests alone (<see cref="QuestObject"/>): those with a component of
/// <see cref="Q.ClassPath"/> that counts a use for an asset with <see cref="Q.LimitsToQuestHavers"/>. Objects whose use only
/// counts for a quest, such as containers, are for everyone and not among them. Read the persistent level and every cell with
/// <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
internal sealed class QuestObjectReader(MapRuleSources sources)
{
    private readonly Dictionary<string, bool> _limits = new(StringComparer.Ordinal);
    private readonly List<QuestObject> _objects = [];

    /// <summary>Reads the quest objects placed in <paramref name="package"/>, the level <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">An object's quest component does not decode, or names an interaction the object does not have.</exception>
    public void ReadLevel(string cell, CookedPackage package)
    {
        HashSet<int> levels = PlacedActors.Levels(package);
        foreach (IGrouping<int, ZenExport> actor in package.Exports.Where(export => sources.Packages.ScriptPath(export.Class) == Q.ClassPath)
            .Where(export => PlacedActors.ActorOf(package, export, levels) is not null).GroupBy(export => export.Outer.ExportIndex))
        {
            // Several components of an object may be about the same interaction; one that limits it is enough.
            SortedDictionary<string, SortedSet<string>> interactions = new(StringComparer.Ordinal);
            foreach (ExportRef component in actor.Select(export => new ExportRef(package, export)))
            {
                ExportRef[] quests = Quests(component);
                if (!quests.Any(IsLimited))
                {
                    continue;
                }

                foreach (string target in Targets(component))
                {
                    if (!package.Exports.Any(export => export.Outer == component.Export.Outer && export.Name == target))
                    {
                        throw new InvalidDataException($"{component.Path} is about {target}, which its object does not have");
                    }

                    if (!interactions.TryGetValue(target, out SortedSet<string>? names))
                    {
                        interactions[target] = names = new SortedSet<string>(StringComparer.Ordinal);
                    }

                    names.UnionWith(quests.Select(quest => quest.Export.Name));
                }
            }

            if (interactions.Count > 0)
            {
                _objects.Add(new QuestObject(cell, package.Exports[actor.Key].Name,
                    [.. interactions.Select(entry => new QuestInteraction(entry.Key, [.. entry.Value]))]));
            }
        }
    }

    /// <summary>The objects read so far, ordered by cell and actor name (ordinal).</summary>
    public ImmutableArray<QuestObject> Build() =>
        [.. _objects.OrderBy(row => row.Cell, StringComparer.Ordinal).ThenBy(row => row.Actor, StringComparer.Ordinal)];

    // The assets a use counts as. A slot may be empty.
    private ExportRef[] Quests(ExportRef component) => sources.Nearest(component, Q.Quests) is not ({ } values, { } package) ? [] :
    [
        .. values.Get<object[]>(Q.Quests).Cast<ObjectReference>().Where(quest => quest.Value != 0)
            .Select(quest => sources.Packages.Reference(package, quest.Value) ?? throw new InvalidDataException($"{component.Path} counts for an asset no container has")),
    ];

    private bool IsLimited(ExportRef quest)
    {
        if (!_limits.TryGetValue(quest.Path, out bool limited))
        {
            _limits[quest.Path] = limited = sources.Members(quest, Q.LimitsToQuestHavers).Get(Q.LimitsToQuestHavers, false);
        }

        return limited;
    }

    private string[] Targets(ExportRef component)
    {
        string[] targets = sources.Nearest(component, Q.TargetInteractions) is not { } stored ? [] :
        [
            .. stored.Values.Get<object[]>(Q.TargetInteractions).Cast<PropertyBag>()
                .Select(target => target.Get<PropertyBag>(Q.Selector).Get<string>(HuskClasses.SelectedComponent)),
        ];
        return targets.Length == 0 ? [Q.DefaultInteraction] : targets;
    }
}
