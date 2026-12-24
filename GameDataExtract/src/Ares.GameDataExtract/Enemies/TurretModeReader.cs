using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;

namespace Ares.GameDataExtract.Enemies;

/// <summary>One of the turret state machines a capability chooses between by how far its target is.</summary>
/// <param name="Values">Its values: <see cref="TurretModeReader.PreparingTime"/> and its like.</param>
/// <param name="Within">It runs for a target nearer than this, in centimetres; null for the one that takes any farther target.</param>
internal sealed record TurretMode(PropertyBag Values, double? Within);

/// <summary>The two state machines a capability chooses between by how many targets its ARC has.</summary>
/// <param name="Few">The template of the one for fewer targets than <paramref name="Targets"/>.</param>
/// <param name="Many">The template of the one for that many or more.</param>
/// <param name="Targets">From how many targets on it takes the other one.</param>
internal sealed record TurretCrowd(ExportRef Few, ExportRef Many, int Targets);

/// <summary>
/// Reads a capability state machine whose graph starts in a conduit or state, which leads to one of several state machines:
/// by the target's distance, or by how many targets the ARC has. The turrets chosen by distance wind up and down like the
/// others (<see cref="TurretStateMachineReader"/>), but name the times differently.
/// </summary>
internal sealed class TurretModeReader(ItemSources sources)
{
    /// <summary>Time the turret tracks its target before it fires, in seconds.</summary>
    public const string PreparingTime = "PreparingTime";

    /// <summary>Time the turret stays on after firing, in seconds.</summary>
    public const string CoolingDownTime = "CoolingDownTime";

    // The members of a transition that needs its target nearer than one distance and farther than another.
    private const string NearerThan = "TargetClosestDistance";
    private const string FartherThan = "TargetFurthestDistance";

    // The members of a transition that needs its ARC to have at least and at most so many targets.
    private const string LeastTargets = "MinTargets";
    private const string MostTargets = "MaxTargets";

    private readonly ArcBlueprints _blueprints = new(sources);

    /// <summary>The state machines <paramref name="machineClass"/> chooses between, the one for the nearest target first.</summary>
    /// <returns>The state machines; none when it does not start in a choice.</returns>
    /// <exception cref="UnsupportedCapabilityException">It chooses by something else, or leaves a distance out.</exception>
    /// <exception cref="InvalidDataException">The state machine's data is malformed.</exception>
    public IReadOnlyList<TurretMode> Read(ExportRef machineClass)
    {
        PropertyBag graph = _blueprints.OwnScriptMembers(ArcBlueprints.ClassDefault(machineClass));
        List<(PropertyBag Values, double Nearer, double Farther)> modes = [];
        foreach ((string machine, string transition) in Choices([.. graph.Names.Select(name => graph.Get<object>(name)).OfType<PropertyBag>()]))
        {
            PropertyBag values = _blueprints.ScriptMembers(Template(machineClass, machine));
            PropertyBag condition = _blueprints.ScriptMembers(Template(machineClass, transition));
            if (!values.Contains(PreparingTime) || !values.Contains(CoolingDownTime) || !values.Contains(TurretStateMachineReader.ActivationPatternData))
            {
                throw new UnsupportedCapabilityException($"{machineClass.Path} chooses {machine}, which is no turret with a {PreparingTime}");
            }

            modes.Add((values, ArcDamageModelReader.Number(condition, NearerThan, -1), ArcDamageModelReader.Number(condition, FartherThan, -1)));
        }

        return ByDistance(modes, machineClass.Path);
    }

    /// <summary>The two state machines <paramref name="machineClass"/> chooses between by how many targets the ARC has.</summary>
    /// <returns>The state machines; null when it does not start in a choice.</returns>
    /// <exception cref="UnsupportedCapabilityException">It chooses by something else, or both or neither run for some number.</exception>
    /// <exception cref="InvalidDataException">The state machine's data is malformed.</exception>
    public TurretCrowd? ReadCrowd(ExportRef machineClass)
    {
        PropertyBag graph = _blueprints.OwnScriptMembers(ArcBlueprints.ClassDefault(machineClass));
        IReadOnlyList<(string Machine, string Transition)> choices = Choices([.. graph.Names.Select(name => graph.Get<object>(name)).OfType<PropertyBag>()]);
        return choices.Count == 0 ? null
            : ByTargets([.. choices.Select(choice => (Template(machineClass, choice.Machine), _blueprints.ScriptMembers(Template(machineClass, choice.Transition))))], machineClass.Path);
    }

    /// <summary>The two state machines a graph chooses between by the number of targets.</summary>
    /// <param name="choices">Each machine's template, and the values of the transition to it.</param>
    /// <param name="where">The capability, for the message.</param>
    /// <returns>The state machines.</returns>
    /// <exception cref="UnsupportedCapabilityException">These are not one up to a number and one from the next number on.</exception>
    internal static TurretCrowd ByTargets(IReadOnlyList<(ExportRef Machine, PropertyBag Condition)> choices, string where)
    {
        (ExportRef Machine, PropertyBag Condition)[] few = [.. choices.Where(choice => choice.Condition.Contains(MostTargets) && !choice.Condition.Contains(LeastTargets))];
        (ExportRef Machine, PropertyBag Condition)[] many = [.. choices.Where(choice => choice.Condition.Contains(LeastTargets) && !choice.Condition.Contains(MostTargets))];
        return choices.Count == 2 && few is [var fewer] && many is [var more] && more.Condition.Get<int>(LeastTargets) is var from && fewer.Condition.Get<int>(MostTargets) == from - 1
            ? new TurretCrowd(fewer.Machine, more.Machine, from)
            : throw new UnsupportedCapabilityException($"{where} does not choose its state machine by its number of targets alone");
    }

    /// <summary>The state machines a graph's starting conduit or state leads to: the template of each, and of the transition to it.</summary>
    /// <param name="nodes">The graph's nodes and transitions.</param>
    /// <returns>The template names; none when the graph starts in a state machine.</returns>
    internal static IReadOnlyList<(string Machine, string Transition)> Choices(IReadOnlyList<PropertyBag> nodes)
    {
        // Transitions are among the nodes and have no such flag.
        PropertyBag[] starts = [.. nodes.Where(node => node.Contains(StateMachineStructs.IsRootNode) && node.Get<bool>(StateMachineStructs.IsRootNode))];
        if (starts is not [{ } start] || start.Contains(StateMachineStructs.ReferencedTemplateName))
        {
            return [];
        }

        uint[] from = start.Get<uint[]>(StateMachineStructs.Guid);
        return
        [
            .. nodes.Where(node => node.Contains(StateMachineStructs.FromGuid) && node.Get<uint[]>(StateMachineStructs.FromGuid).SequenceEqual(from))
                .SelectMany(transition => nodes
                    .Where(node => node.Contains(StateMachineStructs.ReferencedTemplateName)
                        && node.Get<uint[]>(StateMachineStructs.Guid).SequenceEqual(transition.Get<uint[]>(StateMachineStructs.ToGuid)))
                    .Select(machine => (machine.Get<string>(StateMachineStructs.ReferencedTemplateName), transition.Get<string>(StateMachineStructs.TemplateName)))),
        ];
    }

    /// <summary>State machines ordered by the distance each runs for, which must follow one another without a gap.</summary>
    /// <param name="modes">Each machine's values, and the distances its target must be nearer and farther than (negative for none).</param>
    /// <param name="where">The capability, for the message.</param>
    /// <returns>The state machines, the one for the nearest target first.</returns>
    /// <exception cref="UnsupportedCapabilityException">The distances overlap or leave some out.</exception>
    internal static IReadOnlyList<TurretMode> ByDistance(IReadOnlyList<(PropertyBag Values, double Nearer, double Farther)> modes, string where)
    {
        List<TurretMode> ordered = [];
        double reached = -1;
        foreach ((PropertyBag values, double nearer, double farther) in modes.OrderBy(mode => mode.Farther))
        {
            if (!(farther < 0 ? ordered.Count == 0 : Math.Abs(farther - reached) < 1) || (nearer < 0 && ordered.Count < modes.Count - 1))
            {
                throw new UnsupportedCapabilityException($"{where} does not choose its state machine by its target's distance alone");
            }

            ordered.Add(new TurretMode(values, nearer < 0 ? null : nearer));
            reached = nearer;
        }

        return ordered.Count == 0 || ordered[^1].Within is null
            ? ordered
            : throw new UnsupportedCapabilityException($"{where} has no state machine for a target farther than {reached}");
    }

    private static ExportRef Template(ExportRef machineClass, string name)
    {
        ZenExport template = machineClass.Package.ChildrenOf(machineClass.Export.Index).SingleOrDefault(export => export.Name == name)
            ?? throw new InvalidDataException($"{machineClass.Path} has no template {name}");
        return new ExportRef(machineClass.Package, template);
    }
}
