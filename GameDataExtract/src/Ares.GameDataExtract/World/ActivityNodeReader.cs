using System.Collections.Immutable;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Scripts;

namespace Ares.GameDataExtract.World;

/// <summary>
/// A node of a map's world activity tree (<c>UActivityNode</c>). Members its block does not store have the values of the
/// script class default.
/// </summary>
/// <param name="Name">The object name.</param>
/// <param name="Title">The title, or null when it has none.</param>
/// <param name="ContentTags">The round configurations it applies to.</param>
/// <param name="ActiveAtOnce">Whether it never waits for a session event, not even its parent's.</param>
/// <param name="ActivationEvent">The session event it waits for itself (an <c>ESessionEvent</c> name), or null.</param>
/// <param name="SubnodesMin">Fewest subnodes it activates.</param>
/// <param name="SubnodesMax">Most subnodes it activates.</param>
/// <param name="Weighted">Whether it draws its subnodes by their weight.</param>
/// <param name="Weight">Its weight among its parent's subnodes.</param>
/// <param name="Subnodes">Its subnodes, as export indices.</param>
/// <param name="Activities">Its activity containers, as export indices.</param>
internal sealed record ActivityNode(
    string Name,
    string? Title,
    IReadOnlyList<string> ContentTags,
    bool ActiveAtOnce,
    string? ActivationEvent,
    int SubnodesMin,
    int SubnodesMax,
    bool Weighted,
    double Weight,
    ImmutableArray<int> Subnodes,
    ImmutableArray<int> Activities);

/// <summary>Reads the activity tree nodes of a map's levels (its persistent level or a generated cell).</summary>
internal sealed class ActivityNodeReader
{
    private const string NodeClass = "UActivityNode";
    private const string EventEnum = "ESessionEvent";
    private const string NoEvent = "None";

    /// <summary>A node's weight when its block stores none (the script class default).</summary>
    private const double DefaultWeight = 1;

    /// <summary>A node's content tags when its block stores none (the script class default).</summary>
    private static readonly string[] s_defaultContentTags = ["RoundConfiguration.Standard"];

    private readonly StructSchema _schema;
    private readonly Lazy<ScriptEnumDefinition> _events;

    /// <summary>A reader with the member chains of <paramref name="layouts"/>.</summary>
    /// <exception cref="InvalidDataException">The node class changed.</exception>
    public ActivityNodeReader(ScriptLayouts layouts)
    {
        ScriptMemberChain.ExpectReflected(layouts, NodeClass, "Title", "LocationTags", "ContentTags", "bInheritParentNodeLocationTags", "bForceNoDelayedActivation",
            "DelayedActivationEvent", "SubnodesMin", "SubnodesMax", "bUseWeightingForChildNodeSelection", "Weight", "NumSubnodesAvailable", "Subnodes", "Archetypes",
            "Activities");
        _schema = layouts.Schemas().Of(NodeClass);
        _events = new Lazy<ScriptEnumDefinition>(() => layouts.Enum(EventEnum));
    }

    /// <summary>The class of the node exports.</summary>
    public static PackageObjectIndex ScriptClass { get; } = PackageObjectIndex.FromScriptPath("/Script/Angelscript.ActivityNode");

    /// <summary>The node <paramref name="export"/> of <paramref name="level"/>.</summary>
    /// <exception cref="InvalidDataException">The node does not decode.</exception>
    public ActivityNode Read(CookedPackage level, ZenExport export)
    {
        PropertyBag values = Properties(level, export, _schema);
        string title = values.Get("Title", CookedPackage.NoneName);
        return new ActivityNode(
            export.Name,
            title is "" or CookedPackage.NoneName ? null : title,
            values.Get("ContentTags", s_defaultContentTags),
            values.Get("bForceNoDelayedActivation", false),
            Event(export, values.Get<byte>("DelayedActivationEvent", 0)),
            values.Get("SubnodesMin", 0),
            values.Get("SubnodesMax", 0),
            values.Get("bUseWeightingForChildNodeSelection", false),
            values.Get("Weight", DefaultWeight),
            Exports(level, export, values.Get<object[]>("Subnodes", [])),
            Exports(level, export, values.Get<object[]>("Activities", [])));
    }

    /// <summary>
    /// The members the activity object <paramref name="export"/> stores; the others have the values of its script class
    /// default, which must be its archetype.
    /// </summary>
    /// <exception cref="InvalidDataException">The object does not decode, or it has another archetype.</exception>
    public static PropertyBag Properties(CookedPackage level, ZenExport export, StructSchema schema) =>
        export.Template.Kind is PackageObjectKind.ScriptImport or PackageObjectKind.Null
            ? PropertyReader.ReadExport(level, export, schema, ItemSources.ExportTrailer)
            : throw new InvalidDataException($"{level.Header.ExportPath(export.Index)} inherits from an archetype other than its script class default");

    private string? Event(ZenExport export, byte value)
    {
        int index = _events.Value.Values.ToList().IndexOf(value);
        string name = index >= 0 ? _events.Value.Names[index] : throw new InvalidDataException($"{export.Name}: {EventEnum} has no value {value}");
        return name == NoEvent ? null : name;
    }

    private static ImmutableArray<int> Exports(CookedPackage level, ZenExport export, object[] references) =>
        [.. references.Cast<ObjectReference>().Select(reference => reference.Value > 0 && reference.Value <= level.Exports.Count
            ? reference.Value - 1
            : throw new InvalidDataException($"{export.Name} refers to an object outside the level ({reference.Value})"))];
}
