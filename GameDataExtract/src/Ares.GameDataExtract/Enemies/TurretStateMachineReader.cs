using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Enemies;

/// <summary>
/// Reads the turret settings of a capability's state machine. The capability's Blueprint state machine is a graph of
/// referenced state machines (Blueprints deriving from the capability state machine script), each with a template that
/// holds its own values. The turret runs the one the graph starts in; a graph may hold others that nothing leads to.
/// </summary>
internal sealed class TurretStateMachineReader
{
    /// <summary>Time the turret tracks its target before it fires, in seconds.</summary>
    public const string WindUpTime = "WindUpTime";

    /// <summary>Time the turret stays on after firing, in seconds.</summary>
    public const string WindDownTime = "WindDownTime";

    /// <summary>Whether the turret locks its aim before it fires.</summary>
    public const string LockBeforeActivation = "LockBeforeActivation";

    /// <summary>How the activations of one firing are spaced.</summary>
    public const string ActivationPatternData = "ActivationPatternData";

    private const string CapabilityStateMachine = "UCapabilityStateMachine";

    /// <summary>The members a turret state machine declares; one that lacks any of them runs a firing cycle of its own.</summary>
    private static readonly string[] s_members = [WindUpTime, WindDownTime, LockBeforeActivation, ActivationPatternData];

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public TurretStateMachineReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
    }

    /// <summary>
    /// The values of the state machine <paramref name="machineClass"/> starts in: its template's over those of its class.
    /// A Blueprint member neither stores is zero; an activation pattern member neither stores has the struct's default.
    /// </summary>
    /// <exception cref="UnsupportedCapabilityException">The class does not start in one turret state machine.</exception>
    /// <exception cref="InvalidDataException">The state machine's data is malformed.</exception>
    public PropertyBag Read(ExportRef machineClass)
    {
        ExportRef template = StartingTemplate(machineClass);
        if (_sources.Packages.Resolve(template.Package, template.Export.Class) is not { } type
            || _sources.Layouts.NameOf(_blueprints.ScriptClass(type), "U") is not { } script || !_sources.Derives(script, CapabilityStateMachine))
        {
            throw new UnsupportedCapabilityException($"{machineClass.Path} starts in {template.Export.Name}, which is no capability state machine");
        }

        StructSchema schema = _sources.ChainOf(template);
        HashSet<string?> declared = [.. Enumerable.Range(0, schema.ChainLength).Select(i => schema.At(i).Field?.Name)];
        return s_members.FirstOrDefault(member => !declared.Contains(member)) is { } missing
            ? throw new UnsupportedCapabilityException($"{type.Path}, which {machineClass.Path} starts in, has no {missing}")
            : _blueprints.ScriptMembers(template);
    }

    /// <summary>
    /// The values of every turret state machine <paramref name="machineClass"/> refers to, for a graph that chooses between
    /// several, each as <see cref="Read"/> gives them.
    /// </summary>
    /// <exception cref="UnsupportedCapabilityException">The class refers to no turret state machine.</exception>
    public IReadOnlyList<PropertyBag> ReadAll(ExportRef machineClass)
    {
        PropertyBag[] turrets =
        [
            .. machineClass.Package.ChildrenOf(machineClass.Export.Index).Select(export => new ExportRef(machineClass.Package, export))
                .Where(IsTurret).Select(_blueprints.ScriptMembers),
        ];
        return turrets.Length > 0 ? turrets : throw new UnsupportedCapabilityException($"{machineClass.Path} refers to no turret state machine");
    }

    private bool IsTurret(ExportRef template)
    {
        if (_sources.Packages.Resolve(template.Package, template.Export.Class) is not { } type || !type.Package.Name.StartsWith("/Game/", StringComparison.Ordinal)
            || _sources.Layouts.NameOf(_blueprints.ScriptClass(type), "U") is not { } script || !_sources.Derives(script, CapabilityStateMachine))
        {
            return false;
        }

        StructSchema schema = _sources.ChainOf(template);
        HashSet<string?> declared = [.. Enumerable.Range(0, schema.ChainLength).Select(i => schema.At(i).Field?.Name)];
        return s_members.All(declared.Contains);
    }

    /// <summary>The template of the one referenced state machine the graph of <paramref name="machineClass"/> starts in.</summary>
    private ExportRef StartingTemplate(ExportRef machineClass)
    {
        PropertyBag graph = _blueprints.OwnScriptMembers(ArcBlueprints.ClassDefault(machineClass));
        string[] starting =
        [
            .. graph.Names.Select(name => graph.Get<object>(name)).OfType<PropertyBag>()
                .Where(node => node.Contains(StateMachineStructs.ReferencedTemplateName) && node.Get(StateMachineStructs.IsRootNode, false))
                .Select(node => node.Get<string>(StateMachineStructs.ReferencedTemplateName)),
        ];
        if (starting.Length != 1)
        {
            throw new UnsupportedCapabilityException($"{machineClass.Path} starts in {starting.Length} referenced state machines, expected one");
        }

        ZenExport template = machineClass.Package.ChildrenOf(machineClass.Export.Index).SingleOrDefault(export => export.Name == starting[0])
            ?? throw new InvalidDataException($"{machineClass.Path} has no state machine template {starting[0]}");
        return new ExportRef(machineClass.Package, template);
    }
}
