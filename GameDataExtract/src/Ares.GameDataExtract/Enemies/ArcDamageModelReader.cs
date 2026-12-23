using System.Collections.Immutable;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>
/// Reads the damage model of ARC classes. The parts are the bones of the skeletal mesh of the class's style (the class
/// default's spawn size component names the style class, whose package imports the mesh and its tag config): a part's
/// id is its bone's index, its parent is its bone's parent, its tags and resistance group come from the tag config. An
/// ARC whose style has no such mesh has its static mesh parts instead, with their own tags and no parent. A part's health is the health of the last attribute section of the class's balancing entry (the balancing asset whose
/// entry name is the class name) whose query matches the part's tags, else the attribute's class default. The health
/// groups and collision classes come from the class default's health group and collision services, resolved over their
/// archetypes, else the services' class defaults. Whether it flies comes from the enemy type its class names.
/// </summary>
internal sealed class ArcDamageModelReader
{
    /// <summary>Health of a part no attribute section matches (the damage model attribute set's class default).</summary>
    private const double DefaultMaxHealth = 100;

    /// <summary>Destruction level of a health group that stores none (the health group struct's default).</summary>
    private const double DefaultDestructionMaxLevel = 1;

    private const string ResistanceGroupPrefix = "EPartResistanceGroup::";
    private const string CollisionTypePrefix = "EConstructableCollisionType::";
    private const string EnemyTypeMember = "EnemyTypeDataAsset";
    private const string EnemyTypeScript = "UEnemyTypeDataAsset";

    /// <summary>The collision thresholds of a collision service that stores none (its class default).</summary>
    private static readonly (ArcCollisionType Type, double Threshold)[] s_defaultThresholds =
    [
        (ArcCollisionType.VerySmall, 10),
        (ArcCollisionType.Small, 50),
        (ArcCollisionType.Medium, 100),
        (ArcCollisionType.Heavy, 500),
        (ArcCollisionType.VeryHeavy, 1500),
    ];

    private const string NoCollisionType = CollisionTypePrefix + "None";

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly ArcBalancing _balancing;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public ArcDamageModelReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _balancing = new ArcBalancing(sources);
    }

    /// <summary>The damage models of <paramref name="arcs"/>, ordered by class path (ordinal).</summary>
    /// <exception cref="InvalidDataException">An ARC's data does not decode or breaks a rule the model relies on.</exception>
    public ImmutableArray<ArcDamageModel> Read(IEnumerable<ArchetypeClass> arcs) =>
        [.. arcs.OrderBy(arc => arc.Class, StringComparer.Ordinal).Select(Read)];

    /// <summary>The damage model of <paramref name="arc"/>.</summary>
    /// <exception cref="InvalidDataException">The ARC's data does not decode or breaks a rule the model relies on.</exception>
    private ArcDamageModel Read(ArchetypeClass arc)
    {
        ExportRef classExport = _blueprints.Export(arc.Class);
        StylePart[] style = [.. StyleParts(arc.Class, _blueprints.StyleClass(classExport))];
        PropertyBag balancing = _balancing.Entry(arc.Class);
        (GameplayTagQuery Query, double Health)[] sections = [.. balancing.Get<object[]>("AttributeData", []).Cast<PropertyBag>()
            .Select(section => (GameplayTagQuery.Of(section.Get<PropertyBag>("IdentifierQuery")), Number(section, "Health", 0)))];

        ArcDamagePart[] parts = new ArcDamagePart[style.Length];
        for (int id = 0; id < style.Length; id++)
        {
            (string name, IReadOnlyList<string> own, ArcResistanceGroup group, int parent) = style[id];
            double health = sections.LastOrDefault(section => section.Query.Matches(own), (null!, DefaultMaxHealth)).Health;
            parts[id] = new ArcDamagePart(id, name, own, group, parent, health,
                Holds(own, GameNames.ArcPartTags.DestructionImmunity) || Holds(own, GameNames.ArcPartTags.Indestructible),
                Holds(own, GameNames.ArcPartTags.Thruster),
                Holds(own, GameNames.ArcPartTags.Core) || Holds(own, GameNames.ArcPartTags.Weakpoint),
                Holds(own, GameNames.ArcPartTags.PreferParent));
        }

        int[] frames = [.. parts.Where(part => Holds(part.Tags, GameNames.ArcPartTags.Frame)).Select(part => part.PartId)];
        int frame = frames.Length == 1 ? frames[0] : throw new InvalidDataException($"{arc.Class}: {frames.Length} parts are tagged {GameNames.ArcPartTags.Frame}");
        return new ArcDamageModel(arc.Class, frame, parts, HealthGroups(classExport, parts, frame), Collisions(classExport), CanFly(classExport));
    }

    /// <summary>Whether the enemy type the class default names counts as a flying one.</summary>
    /// <exception cref="InvalidDataException">The class names no enemy type in the game files.</exception>
    private bool CanFly(ExportRef classExport)
    {
        if (_blueprints.ScriptHolder(ArcBlueprints.ClassDefault(classExport), EnemyTypeMember) is not ({ } own, { } package)
            || _sources.Packages.Reference(package, own.Get<ObjectReference>(EnemyTypeMember).Value) is not { } enemyType)
        {
            throw new InvalidDataException($"{classExport.Path}: {EnemyTypeMember} names no enemy type in the game files");
        }

        return _sources.Flag(_sources.Defaults.Resolve(enemyType), EnemyTypeScript, "bCanFly", fallback: true);
    }

    /// <summary>The parts of a style: the bones of its skeletal mesh, else its static mesh parts, which name no resistance group.</summary>
    private IEnumerable<StylePart> StyleParts(string arc, ExportRef styleClass)
    {
        if (_blueprints.StyleAssets(styleClass) is not { } assets)
        {
            return _blueprints.StaticParts(styleClass).Select(part => new StylePart(part.Name, part.Tags, ArcResistanceGroup.Normal, -1));
        }

        StyleTagConfig config = StyleTagConfigReader.Read(assets.TagConfig.Package, assets.TagConfig.Export);
        Dictionary<string, IReadOnlyList<string>> tags = new(StringComparer.Ordinal);
        foreach ((string name, IReadOnlyList<string> own) in config.PartTags)
        {
            tags[name] = own;
        }

        Dictionary<string, string> groups = new(StringComparer.Ordinal);
        foreach ((string name, string group) in config.ResistanceGroups)
        {
            groups[name] = group;
        }

        return ReferenceSkeletonReader.Read(assets.Mesh.Package, assets.Mesh.Export).Select(bone => new StylePart(bone.Name, tags.GetValueOrDefault(bone.Name) ?? [],
            ResistanceGroup(arc, groups.GetValueOrDefault(bone.Name) ?? throw new InvalidDataException($"{arc}: bone {bone.Name} has no resistance group")), bone.Parent));
    }

    /// <summary>A part of a style: its bone or component name, its tags, its resistance group and its parent part (-1 for none).</summary>
    private readonly record struct StylePart(string Name, IReadOnlyList<string> Tags, ArcResistanceGroup Group, int Parent);

    private static bool Holds(IReadOnlyList<string> tags, string tag) => tags.Any(own => own == tag || own.StartsWith(tag + ".", StringComparison.Ordinal));

    private static ArcResistanceGroup ResistanceGroup(string arc, string name) =>
        name.StartsWith(ResistanceGroupPrefix, StringComparison.Ordinal) && Enum.TryParse(name[ResistanceGroupPrefix.Length..], ignoreCase: false, out ArcResistanceGroup group)
        && Enum.IsDefined(group)
            ? group
            : throw new InvalidDataException($"{arc}: unknown resistance group {name}");

    /// <summary>A floating-point member's value from <paramref name="values"/>, or <paramref name="fallback"/> when they do not hold it.</summary>
    /// <exception cref="InvalidDataException">The member holds no number.</exception>
    internal static double Number(PropertyBag values, string member, double fallback) => values.Get<object?>(member, null) switch
    {
        null => fallback,
        double value => value,
        float value => value,
        { } other => throw new InvalidDataException($"{member} holds a {other.GetType().Name}, not a number"),
    };

    /// <summary>The health groups: the base group (the frame when the service stores no query), then each subgroup.</summary>
    private List<ArcHealthGroup> HealthGroups(ExportRef classExport, ArcDamagePart[] parts, int frame)
    {
        PropertyBag service = _blueprints.Component(classExport, "HealthGroupService") is { } found ? _sources.Defaults.Resolve(found) : EmptyBag();
        GameplayTagQuery? baseQuery = service.Get<PropertyBag?>("BaseGroup", null)?.Get<PropertyBag?>("RequiredTags", null) is { } stored
            && stored.Get<object[]>("QueryTokenStream", []).Length > 0 ? GameplayTagQuery.Of(stored) : null;
        List<int> baseParts = baseQuery is null ? [frame] : Matching(baseQuery, parts);
        ArcHealthGroup baseGroup = new(baseParts, -1, Number(service.Get<PropertyBag?>("BaseGroup", null) ?? EmptyBag(), "DestructionMaxLevel", DefaultDestructionMaxLevel));
        PropertyBag[] subGroups = [.. service.Get<object[]>("SubGroups", []).Cast<PropertyBag>()];
        List<int>[] members = [.. subGroups.Select(group => Matching(GameplayTagQuery.Of(group.Get<PropertyBag>("RequiredTags")), parts))];
        return
        [
            baseGroup,
            .. subGroups.Select((group, i) => new ArcHealthGroup(members[i], ParentGroup(group, members, parts), Number(group, "DestructionMaxLevel", DefaultDestructionMaxLevel))
            {
                DestructionDamage = Number(group, "DestructionDamage", 0),
            }),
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
        ExportRef? service = _blueprints.Component(classExport, "CollisionService");
        PropertyBag values = service is { } found ? _sources.Defaults.Resolve(found) : EmptyBag();
        (ArcCollisionType Type, double Threshold)[] thresholds = Thresholds(values.Get<object?>("CollisionTypeThresholds", null));
        Dictionary<ArcCollisionType, string?> effects = CollisionEffects(service);

        // The game stores nothing about self-damage: the column is the same in every row, and the servers do not use it.
        return [.. thresholds.OrderBy(entry => entry.Threshold)
            .Select(entry => new ArcCollisionClass(entry.Type, entry.Threshold, effects.GetValueOrDefault(entry.Type), SelfDamage: true))];
    }

    /// <summary>The thresholds a collision service stores, else its class default's, without those it removes.</summary>
    internal static (ArcCollisionType Type, double Threshold)[] Thresholds(object? stored) => stored switch
    {
        null => s_defaultThresholds,
        IReadOnlyList<KeyValuePair<object, object>> pairs => [.. pairs.Select(pair => (CollisionType(pair.Key), NumberValue(pair.Value)))],
        MapChange change => [.. s_defaultThresholds.ExceptBy(change.Removed.Concat(change.Added.Select(pair => pair.Key)).Select(CollisionType), entry => entry.Type), .. Thresholds(change.Added)],
        _ => throw new InvalidDataException($"The collision thresholds hold a {stored.GetType().Name}"),
    };

    /// <summary>The effect the collision service stores for each collision class (none without a service).</summary>
    private Dictionary<ArcCollisionType, string?> CollisionEffects(ExportRef? service)
    {
        Dictionary<ArcCollisionType, string?> effects = [];
        if (service is not { } holder || _sources.Holder(holder, "CollisionEffects") is not ({ } own, { } package))
        {
            return effects;
        }

        // What is stored for no class at all is never applied: every collision that counts is above a threshold.
        foreach ((object key, object value) in own.Get<KeyValuePair<object, object>[]>("CollisionEffects").Where(entry => entry.Key is not ((byte)0 or NoCollisionType)))
        {
            PropertyBag effect = (PropertyBag)value;
            effects[CollisionType(key)] = effect.Get<ObjectReference?>("Effect", null) is { Value: not 0 } reference
                ? (_sources.Packages.Reference(package, reference.Value) ?? throw new InvalidDataException($"{package.Name}: a collision effect cannot be resolved")).Path
                : null;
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
}
