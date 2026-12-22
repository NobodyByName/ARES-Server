using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.Movement;

namespace Ares.GameDataExtract.Movement;

/// <summary>
/// Reads the character graph's node list from the local simulation logic's root export
/// (<see cref="MovementAssets.SimulationLogicPackage"/>): the cooked object keeps it as an array of references to the node
/// data objects it owns (an int32 count followed by that many export references), the graph's root node first. A node's
/// id is its index in that array. The list must be laid out as <see cref="CharacterGraphLayout"/> describes, and every
/// fixed-node transition whose first stored member names a node must enter the node the layout gives it.
/// </summary>
internal static class CharacterGraphReader
{
    private const int ReferenceSize = 4;

    /// <summary>Reads each node's class name, in id order.</summary>
    /// <exception cref="InvalidDataException">The list is not found once, or is not laid out as expected.</exception>
    public static IReadOnlyList<string> Read(PackageCache packages)
    {
        CookedPackage package = MovementPackages.Load(packages, MovementAssets.SimulationLogicPackage);
        ReadOnlySpan<byte> raw = MovementPackages.Bytes(package, MovementPackages.Named(package, MovementPackages.ShortName(MovementAssets.SimulationLogicPackage)));
        string root = CharacterGraphLayout.NodeClass(CharacterGraphNode.Root);
        List<int[]> lists = [];
        int at = 0;
        while (at + ReferenceSize <= raw.Length)
        {
            if (References(package, raw, at) is { } nodes && ClassName(packages, package, nodes[0]) == root)
            {
                lists.Add(nodes);
                at += ReferenceSize * (nodes.Length + 1);
                continue;
            }

            at++;
        }

        if (lists.Count != 1)
        {
            throw new InvalidDataException($"{package.Name}: {lists.Count} node lists starting with {root}, expected one");
        }

        int[] exports = lists[0];
        string[] classes = [.. exports.Select(export => ClassName(packages, package, export))];
        if (CharacterGraphLayout.Validate(classes) is { } problem)
        {
            throw new InvalidDataException($"{package.Name}: the character graph's node list does not fit its layout: {problem}");
        }

        CheckTargets(package, exports);
        return classes;
    }

    /// <summary>The exports an int32 count at <paramref name="at"/> and that many export references name, or null.</summary>
    private static int[]? References(CookedPackage package, ReadOnlySpan<byte> raw, int at)
    {
        int count = ExportBytes.Int32(raw, at);
        if (count < CharacterGraphLayout.Transitions.Count || at + (ReferenceSize * ((long)count + 1)) > raw.Length)
        {
            return null;
        }

        int[] exports = new int[count];
        for (int item = 0; item < count; item++)
        {
            int reference = ExportBytes.Int32(raw, at + (ReferenceSize * (item + 1)));
            if (reference < 1 || reference > package.Exports.Count)
            {
                return null;
            }

            exports[item] = reference - 1;
        }

        return exports;
    }

    private static string ClassName(PackageCache packages, CookedPackage package, int export)
    {
        string? path = packages.ScriptPath(package.Exports[export].Class);
        return path is null ? "" : path[(path.LastIndexOf('.') + 1)..];
    }

    /// <summary>
    /// Checks the node each fixed-node transition enters, where its first stored member is a reference to a node of the
    /// list; every transition the server writes must be among them.
    /// </summary>
    private static void CheckTargets(CookedPackage package, int[] exports)
    {
        Dictionary<int, int> ids = exports.Select((export, id) => (export, id)).ToDictionary(entry => entry.export, entry => entry.id);
        int first = exports.Length - CharacterGraphLayout.Transitions.Count;
        HashSet<int> checkedTransitions = [];
        for (int transition = 0; transition < CharacterGraphLayout.Transitions.Count; transition++)
        {
            ZenExport export = package.Exports[exports[first + transition]];
            UnversionedHeader header = UnversionedHeader.Read(package.Data, CookedPackage.StartOf(export));
            if (header.Members.Count == 0 || header.Members[0] is not { Index: 0, IsNonZero: true }
                || header.ValuesOffset + ReferenceSize > CookedPackage.EndOf(export)
                || !ids.TryGetValue(ExportBytes.Int32(package.Data, header.ValuesOffset) - 1, out int target))
            {
                continue;
            }

            CharacterGraphTransition expected = CharacterGraphLayout.Transitions[transition];
            if (target != (int)expected.To)
            {
                throw new InvalidDataException($"{package.Name}: transition {first + transition} ({expected.ClassName}) enters node {target}, expected {expected.To}");
            }

            checkedTransitions.Add(transition);
        }

        // A transition whose class appears once in the list is identified by its class alone; the others must name the
        // node they enter.
        foreach (CharacterGraphTransitionKind kind in Enum.GetValues<CharacterGraphTransitionKind>())
        {
            int index = CharacterGraphLayout.TransitionIndex(kind);
            string className = CharacterGraphLayout.Transitions[index].ClassName;
            if (!checkedTransitions.Contains(index) && CharacterGraphLayout.Transitions.Count(transition => transition.ClassName == className) > 1)
            {
                throw new InvalidDataException($"{package.Name}: the {kind} transition does not name the node it enters");
            }
        }
    }
}
