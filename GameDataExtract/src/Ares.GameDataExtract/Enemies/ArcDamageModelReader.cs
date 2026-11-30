using System.Collections.Immutable;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>
/// Reads the damage model of ARC classes. The parts are the bones of the skeletal mesh of the class's style (the class
/// default's spawn size component names the style class, whose package imports the mesh and its tag config): a part's
/// id is its bone's index, its parent is its bone's parent, its tags and resistance group come from the tag config. A
/// part's health is the health of the last attribute section of the class's balancing entry (the balancing asset whose
/// entry name is the class name) whose query matches the part's tags, else the attribute's class default. The health
/// groups and collision classes come from the class default's health group and collision services, resolved over their
/// archetypes, else the services' class defaults.
/// </summary>
internal sealed class ArcDamageModelReader
{
    /// <summary>Health of a part no attribute section matches (the damage model attribute set's class default).</summary>
    private const double DefaultMaxHealth = 100;

    /// <summary>Destruction level of a health group that stores none (the health group struct's default).</summary>
    private const double DefaultDestructionMaxLevel = 1;

    private const string BalancingEntryClass = "/Script/Angelscript.BalancingEntryDataAsset";
    private const string SkeletalMeshClass = "/Script/Engine.SkeletalMesh";
    private const string ResistanceGroupPrefix = "EPartResistanceGroup::";
    private const string CollisionTypePrefix = "EConstructableCollisionType::";
    private const string DefaultPrefix = "Default__";
    private const int MaxDepth = 32;

    /// <summary>The collision thresholds of a collision service that stores none (its class default).</summary>
    private static readonly (ArcCollisionType Type, double Threshold)[] s_defaultThresholds =
    [
        (ArcCollisionType.VerySmall, 10),
        (ArcCollisionType.Small, 50),
        (ArcCollisionType.Medium, 100),
        (ArcCollisionType.Heavy, 500),
        (ArcCollisionType.VeryHeavy, 1500),
    ];

    private readonly ItemSources _sources;
    private readonly Lazy<Dictionary<string, PropertyBag>> _balancing;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public ArcDamageModelReader(ItemSources sources)
    {
        _sources = sources;
        _balancing = new Lazy<Dictionary<string, PropertyBag>>(ReadBalancing);
    }

    /// <summary>The damage models of <paramref name="arcs"/>, ordered by class path (ordinal).</summary>
    /// <exception cref="InvalidDataException">An ARC's data does not decode or breaks a rule the model relies on.</exception>
    public ImmutableArray<ArcDamageModel> Read(IEnumerable<ArchetypeClass> arcs) =>
        [.. arcs.OrderBy(arc => arc.Class, StringComparer.Ordinal).Select(Read)];

    /// <summary>The damage model of <paramref name="arc"/>.</summary>
    /// <exception cref="InvalidDataException">The ARC's data does not decode or breaks a rule the model relies on.</exception>
    private ArcDamageModel Read(ArchetypeClass arc)
    {
        ExportRef classExport = Export(arc.Class);
        ExportRef styleClass = StyleClass(classExport);
        (StyleTagConfig tags, IReadOnlyList<SkeletonBone> bones) = Style(styleClass);
        Dictionary<string, IReadOnlyList<string>> partTags = new(StringComparer.Ordinal);
        foreach ((string name, IReadOnlyList<string> own) in tags.PartTags)
        {
            partTags[name] = own;
        }

        Dictionary<string, string> groups = new(StringComparer.Ordinal);
        foreach ((string name, string group) in tags.ResistanceGroups)
        {
            groups[name] = group;
        }

        string className = arc.Class[(arc.Class.LastIndexOf('.') + 1)..];
        string entryName = className.EndsWith("_C", StringComparison.Ordinal) ? className[..^2] : className;
        PropertyBag balancing = _balancing.Value.GetValueOrDefault(entryName)
            ?? throw new InvalidDataException($"{arc.Class}: no balancing entry is named {entryName}");
        (GameplayTagQuery Query, double Health)[] sections = [.. balancing.Get<object[]>("AttributeData", []).Cast<PropertyBag>()
            .Select(section => (GameplayTagQuery.Of(section.Get<PropertyBag>("IdentifierQuery")), Number(section, "Health", 0)))];

        ArcDamagePart[] parts = new ArcDamagePart[bones.Count];
        for (int id = 0; id < bones.Count; id++)
        {
            SkeletonBone bone = bones[id];
            IReadOnlyList<string> own = partTags.GetValueOrDefault(bone.Name) ?? [];
            string group = groups.GetValueOrDefault(bone.Name) ?? throw new InvalidDataException($"{arc.Class}: bone {bone.Name} has no resistance group");
            double health = sections.LastOrDefault(section => section.Query.Matches(own), (null!, DefaultMaxHealth)).Health;
            parts[id] = new ArcDamagePart(id, bone.Name, own, ResistanceGroup(arc.Class, group), bone.Parent, health,
                Holds(own, GameNames.ArcPartTags.DestructionImmunity) || Holds(own, GameNames.ArcPartTags.Indestructible),
                Holds(own, GameNames.ArcPartTags.Thruster),
                Holds(own, GameNames.ArcPartTags.Core) || Holds(own, GameNames.ArcPartTags.Weakpoint),
                Holds(own, GameNames.ArcPartTags.PreferParent));
        }

        int[] frames = [.. parts.Where(part => Holds(part.Tags, GameNames.ArcPartTags.Frame)).Select(part => part.PartId)];
        int frame = frames.Length == 1 ? frames[0] : throw new InvalidDataException($"{arc.Class}: {frames.Length} parts are tagged {GameNames.ArcPartTags.Frame}");
        return new ArcDamageModel(arc.Class, frame, parts, HealthGroups(classExport, parts, frame), Collisions(classExport));
    }

    private static bool Holds(IReadOnlyList<string> tags, string tag) => tags.Any(own => own == tag || own.StartsWith(tag + ".", StringComparison.Ordinal));

    private static ArcResistanceGroup ResistanceGroup(string arc, string name) =>
        name.StartsWith(ResistanceGroupPrefix, StringComparison.Ordinal) && Enum.TryParse(name[ResistanceGroupPrefix.Length..], ignoreCase: false, out ArcResistanceGroup group)
        && Enum.IsDefined(group)
            ? group
            : throw new InvalidDataException($"{arc}: unknown resistance group {name}");

    private static double Number(PropertyBag values, string member, double fallback) => values.Get<object?>(member, null) switch
    {
        null => fallback,
        double value => value,
        float value => value,
        { } other => throw new InvalidDataException($"{member} holds a {other.GetType().Name}, not a number"),
    };

    /// <summary>The health groups: the base group (the frame when the service stores no query), then each subgroup.</summary>
    private List<ArcHealthGroup> HealthGroups(ExportRef classExport, ArcDamagePart[] parts, int frame)
    {
        PropertyBag service = Component(classExport, "HealthGroupService") is { } found ? _sources.Defaults.Resolve(found) : EmptyBag();
        GameplayTagQuery? baseQuery = service.Get<PropertyBag?>("BaseGroup", null)?.Get<PropertyBag?>("RequiredTags", null) is { } stored
            && stored.Get<object[]>("QueryTokenStream", []).Length > 0 ? GameplayTagQuery.Of(stored) : null;
        List<int> baseParts = baseQuery is null ? [frame] : Matching(baseQuery, parts);
        ArcHealthGroup baseGroup = new(baseParts, -1, Number(service.Get<PropertyBag?>("BaseGroup", null) ?? EmptyBag(), "DestructionMaxLevel", DefaultDestructionMaxLevel));
        PropertyBag[] subGroups = [.. service.Get<object[]>("SubGroups", []).Cast<PropertyBag>()];
        List<int>[] members = [.. subGroups.Select(group => Matching(GameplayTagQuery.Of(group.Get<PropertyBag>("RequiredTags")), parts))];
        return
        [
            baseGroup,
            .. subGroups.Select((group, i) => new ArcHealthGroup(members[i], ParentGroup(group, members, parts), Number(group, "DestructionMaxLevel", DefaultDestructionMaxLevel))),
        ];
    }

    /// <summary>
    /// The parent group of a subgroup: the base group when its parent query is empty or matches no part, else the first
    /// subgroup holding every part the query matches, else the base group.
    /// </summary>
    private static int ParentGroup(PropertyBag group, List<int>[] members, ArcDamagePart[] parts)
    {
        if (group.Get<PropertyBag?>("ParentGroupTag", null) is not { } stored || stored.Get<object[]>("QueryTokenStream", []).Length == 0)
        {
            return 0;
        }

        List<int> matched = Matching(GameplayTagQuery.Of(stored), parts);
        if (matched.Count == 0)
        {
            return 0;
        }

        int index = Array.FindIndex(members, candidate => matched.All(candidate.Contains));
        return index < 0 ? 0 : index + 1;
    }

    private static List<int> Matching(GameplayTagQuery query, ArcDamagePart[] parts) =>
        [.. parts.Where(part => query.Matches(part.Tags)).Select(part => part.PartId)];

    /// <summary>The collision classes: the service's thresholds (else its class default ones), lowest first, with their effects.</summary>
    private List<ArcCollisionClass> Collisions(ExportRef classExport)
    {
        ExportRef? service = Component(classExport, "CollisionService");
        PropertyBag values = service is { } found ? _sources.Defaults.Resolve(found) : EmptyBag();
        (ArcCollisionType Type, double Threshold)[] thresholds = values.Get<KeyValuePair<object, object>[]?>("CollisionTypeThresholds", null) is { } stored
            ? [.. stored.Select(pair => (CollisionType(pair.Key), NumberValue(pair.Value)))]
            : s_defaultThresholds;
        Dictionary<ArcCollisionType, (string? Effect, bool SelfDamage)> effects = CollisionEffects(service);
        return [.. thresholds.OrderBy(entry => entry.Threshold).Select(entry => effects.TryGetValue(entry.Type, out (string? Effect, bool SelfDamage) effect)
            ? new ArcCollisionClass(entry.Type, entry.Threshold, effect.Effect, effect.SelfDamage)
            : new ArcCollisionClass(entry.Type, entry.Threshold, null, true))];
    }

    /// <summary>The effect and self-damage flag the collision service stores for each collision class (none without a service).</summary>
    private Dictionary<ArcCollisionType, (string? Effect, bool SelfDamage)> CollisionEffects(ExportRef? service)
    {
        Dictionary<ArcCollisionType, (string? Effect, bool SelfDamage)> effects = [];
        if (service is not { } holder || _sources.Holder(holder, "CollisionEffects") is not ({ } own, { } package))
        {
            return effects;
        }

        foreach ((object key, object value) in own.Get<KeyValuePair<object, object>[]>("CollisionEffects"))
        {
            PropertyBag effect = (PropertyBag)value;
            string? path = effect.Get<ObjectReference?>("Effect", null) is { Value: not 0 } reference
                ? (_sources.Packages.Reference(package, reference.Value) ?? throw new InvalidDataException($"{package.Name}: a collision effect cannot be resolved")).Path
                : null;
            effects[CollisionType(key)] = (path, effect.Get("bSelfDamage", true));
        }

        return effects;
    }

    private static ArcCollisionType CollisionType(object key) => key switch
    {
        string name when name.StartsWith(CollisionTypePrefix, StringComparison.Ordinal)
            && Enum.TryParse(name[CollisionTypePrefix.Length..], ignoreCase: false, out ArcCollisionType type) && Enum.IsDefined(type) => type,
        byte value when Enum.IsDefined((ArcCollisionType)value) => (ArcCollisionType)value,
        _ => throw new InvalidDataException($"Unknown collision type {key}"),
    };

    private static double NumberValue(object value) => value switch
    {
        double number => number,
        float number => number,
        _ => throw new InvalidDataException($"A collision threshold holds a {value.GetType().Name}"),
    };

    /// <summary>The values of an object that stores nothing: every member takes its class default.</summary>
    private static PropertyBag EmptyBag() => new(new StructSchema(CookedPackage.NoneName, []), []);

    /// <summary>The style class the class default's spawn size component names.</summary>
    private ExportRef StyleClass(ExportRef classExport)
    {
        ExportRef component = Component(classExport, "SpawnSizeComponent") ?? throw new InvalidDataException($"{classExport.Path}: no spawn size component");
        return _sources.Holder(component, "StyleAssemblyClass") is ({ } own, { } package)
            && _sources.Packages.Reference(package, own.Get<ObjectReference>("StyleAssemblyClass").Value) is { } style
            ? style
            : throw new InvalidDataException($"{classExport.Path}: the spawn size component names no style class");
    }

    /// <summary>The tag config and the mesh skeleton the style class (or a parent Blueprint class) imports.</summary>
    private (StyleTagConfig Tags, IReadOnlyList<SkeletonBone> Bones) Style(ExportRef styleClass)
    {
        List<ExportRef> configs = [];
        List<ExportRef> meshes = [];
        foreach (ExportRef type in ClassChain(styleClass))
        {
            foreach (string name in type.Package.Header.ImportedPackageNames.Where(name => name.StartsWith("/Game/", StringComparison.Ordinal)))
            {
                if (_sources.Packages.Load(name) is not { } imported)
                {
                    continue;
                }

                foreach (ZenExport export in imported.Exports)
                {
                    switch (_sources.Packages.ScriptPath(export.Class))
                    {
                        case StyleTagConfigReader.TagConfigClass:
                            configs.Add(new ExportRef(imported, export));
                            break;
                        case SkeletalMeshClass:
                            meshes.Add(new ExportRef(imported, export));
                            break;
                    }
                }
            }

            if (configs.Count > 0 || meshes.Count > 0)
            {
                break;
            }
        }

        if (configs.Count != 1 || meshes.Count != 1)
        {
            throw new InvalidDataException($"{styleClass.Path}: expected one tag config and one skeletal mesh, found {configs.Count} and {meshes.Count}");
        }

        return (StyleTagConfigReader.Read(configs[0].Package, configs[0].Export), ReferenceSkeletonReader.Read(meshes[0].Package, meshes[0].Export));
    }

    /// <summary>The component <paramref name="name"/> of the class default of <paramref name="classExport"/> or of the nearest parent class that has it.</summary>
    private ExportRef? Component(ExportRef classExport, string name)
    {
        foreach (ExportRef type in ClassChain(classExport))
        {
            string path = $"{type.Package.Name}.{DefaultPrefix}{type.Export.Name}:{name}";
            if (type.Package.Exports.FirstOrDefault(export => type.Package.Header.ExportPath(export.Index) == path) is { } found)
            {
                return new ExportRef(type.Package, found);
            }
        }

        return null;
    }

    /// <summary><paramref name="classExport"/>, then each parent Blueprint class up to the first script class.</summary>
    private List<ExportRef> ClassChain(ExportRef classExport)
    {
        List<ExportRef> chain = [classExport];
        while (chain[^1].Export.Super.Kind == PackageObjectKind.PackageImport)
        {
            if (chain.Count > MaxDepth)
            {
                throw new InvalidDataException($"{classExport.Path}: the class chain is too long");
            }

            chain.Add(_sources.Packages.Resolve(chain[^1].Package, chain[^1].Export.Super)
                ?? throw new InvalidDataException($"{chain[^1].Path}: the super class cannot be resolved"));
        }

        return chain;
    }

    private ExportRef Export(string objectPath)
    {
        int dot = objectPath.LastIndexOf('.');
        CookedPackage package = _sources.Packages.Load(objectPath[..dot]) ?? throw new InvalidDataException($"{objectPath[..dot]} is not in the game archives");
        ZenExport export = package.Exports.FirstOrDefault(candidate => package.Header.ExportPath(candidate.Index) == objectPath)
            ?? throw new InvalidDataException($"{package.Name} has no export {objectPath}");
        return new ExportRef(package, export);
    }

    private Dictionary<string, PropertyBag> ReadBalancing()
    {
        Dictionary<string, PropertyBag> entries = new(StringComparer.Ordinal);
        foreach (RegistryAsset asset in _sources.AssetsOf(BalancingEntryClass))
        {
            PropertyBag values = _sources.ReadAsset(asset);
            if (values.Get<string?>("EntryName", null) is { } name && !entries.TryAdd(name, values))
            {
                throw new InvalidDataException($"Two balancing assets have the entry name {name}");
            }
        }

        return entries;
    }
}
