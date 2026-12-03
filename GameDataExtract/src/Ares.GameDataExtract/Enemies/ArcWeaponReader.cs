using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>
/// Reads the weapons of ARC classes: the capability definitions of the class default's capability service whose granted
/// ability derives from the trace projectile ability script. A weapon's capability id is its definition's index (every
/// definition makes one capability, so a service with a per-part definition is refused); its parts are the damage model's
/// parts its required tags match. Its turret timing and activation pattern come from the one state machine reference its
/// state machine class holds (a Blueprint deriving from the capability state machine script), whose own values must hold
/// the wind-up and wind-down times and the lock flag; the activation pattern data members it does not store take the
/// struct's defaults, so its archetypes must store none of these members. The ability's members come from its class
/// default along its archetype chain, else <see cref="ArcWeaponDefaults"/>. A part's muzzle is the socket of the style's
/// skeletal mesh (or of the mesh's skeleton) on the part's bone whose name holds the ability's muzzle socket name, placed
/// with every bone in its reference pose. A weapon's damage is the damage the <c>DamageData</c> sections of the ARC's
/// balancing entry give its parts: each part takes every section whose query matches its tags (none gives the script's
/// fallback, <see cref="ArcWeaponDefaults.Damage"/> of type <see cref="ArcWeaponDefaults.DamageType"/>), and every part
/// must end up with the same one damage.
/// </summary>
internal sealed class ArcWeaponReader
{
    private const string TraceProjectileAbility = "UTraceProjectileAbility";
    private const string CapabilityStateMachine = "UCapabilityStateMachine";
    private const string SkeletonClass = "/Script/Engine.Skeleton";
    private const string WindUpTime = "WindUpTime";
    private const string WindDownTime = "WindDownTime";
    private const string LockBeforeActivation = "LockBeforeActivation";
    private const string ActivationPatternData = "ActivationPatternData";
    private const string ProceduralBurstPrefix = "ECapabilityProceduralBurstType::";
    private const string ActivationPatternPrefix = "ECapabilityActivationPattern::";
    private const string DamageTypePrefix = "EPioneerDamageType::";

    private static readonly string[] s_stateMachineMembers = [WindUpTime, WindDownTime, LockBeforeActivation, ActivationPatternData];

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly ArcBalancing _balancing;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public ArcWeaponReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _balancing = new ArcBalancing(sources);
    }

    /// <summary>
    /// The weapons of each of <paramref name="arcs"/> that has any, ordered by class path (ordinal), with parts from the
    /// damage models <paramref name="models"/> (by class path).
    /// </summary>
    /// <exception cref="InvalidDataException">An ARC's data does not decode or breaks a rule the reader relies on.</exception>
    public ImmutableArray<ArcWeaponSet> Read(IEnumerable<ArchetypeClass> arcs, IReadOnlyDictionary<string, ArcDamageModel> models) =>
    [
        .. arcs.OrderBy(arc => arc.Class, StringComparer.Ordinal)
            .Select(arc => new ArcWeaponSet(arc.Class, Weapons(arc.Class, models.GetValueOrDefault(arc.Class) ?? throw new InvalidDataException($"{arc.Class} has no damage model"))))
            .Where(set => set.Weapons.Count > 0),
    ];

    private List<ArcWeapon> Weapons(string arcClass, ArcDamageModel model)
    {
        ExportRef classExport = _blueprints.Export(arcClass);
        if (_blueprints.Component(classExport, "CapabilityService") is not { } service
            || _sources.Holder(service, "CapabilityDefinitions") is not ({ } holder, { } package))
        {
            return [];
        }

        PropertyBag[] definitions = [.. holder.Get<object[]>("CapabilityDefinitions").Cast<PropertyBag>()];
        if (definitions.Any(definition => definition.Get("bCreatePerMatchingPart", ArcWeaponDefaults.CreatePerMatchingPart)))
        {
            throw new InvalidDataException($"{arcClass}: a capability is made per matching part, so capability ids are not definition indices");
        }

        Lazy<(ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets)> style = new(() => Style(classExport));
        Lazy<(GameplayTagQuery Query, ArcAttackDamage Damage)[]> damages = new(() => DamageSections(_balancing.Entry(arcClass)));
        List<ArcWeapon> weapons = [];
        for (int id = 0; id < definitions.Length; id++)
        {
            PropertyBag definition = definitions[id];
            if (definition.Get<ObjectReference?>("GrantedAbilityType", null) is not { Value: not 0 } granted)
            {
                continue;
            }

            ExportRef ability = Resolve(package, granted, "granted ability");
            string? script = _sources.Layouts.NameOf(_blueprints.ScriptClass(ability), "U");
            if (script is null || !_sources.Derives(script, TraceProjectileAbility))
            {
                continue;
            }

            string where = $"{arcClass} capability {id}";
            GameplayTagQuery required = GameplayTagQuery.Of(definition.Get<PropertyBag>("RequiredTags"));
            int[] parts = [.. model.Parts.Where(part => required.Matches(part.Tags)).Select(part => part.PartId)];
            if (parts.Length == 0)
            {
                throw new InvalidDataException($"{where}: no part matches its required tags");
            }

            ObjectReference machine = definition.Get<ObjectReference?>("StateMachine", null) is { Value: not 0 } stored
                ? stored
                : throw new InvalidDataException($"{where} has no state machine");
            ExportRef machineClass = Resolve(package, machine, "state machine");
            PropertyBag turret = TurretValues(machineClass);
            ArcProjectileAbility projectile = Ability(ability);
            weapons.Add(new ArcWeapon(
                id,
                definition.Get("OptionalName", CookedPackage.NoneName),
                parts,
                Number(definition, "RequiredIntactnessUNorm", ArcWeaponDefaults.RequiredIntactness),
                definition.Get("bRequireTargetToStart", ArcWeaponDefaults.RequireTargetToStart),
                machineClass.Path,
                Number(turret, WindUpTime, null),
                Number(turret, WindDownTime, null),
                turret.Contains(LockBeforeActivation) ? turret.Get<bool>(LockBeforeActivation) : throw new InvalidDataException($"{machineClass.Path} stores no {LockBeforeActivation}"),
                Pattern(turret.Get<PropertyBag?>(ActivationPatternData, null)),
                projectile,
                AttackDamage(where, [.. parts.Select(part => model.Parts[part].Tags)], damages.Value),
                [.. parts.Select(part => Muzzle(where, model.Parts[part], projectile.MuzzleSocketName, style.Value))]));
        }

        return weapons;
    }

    /// <summary>
    /// The values of the state machine reference the state machine class holds, checked against its archetypes, which must
    /// store none of the members read.
    /// </summary>
    private PropertyBag TurretValues(ExportRef machineClass)
    {
        ExportRef[] references =
        [
            .. machineClass.Package.ChildrenOf(machineClass.Export.Index)
                .Where(export => export.Class.Kind is PackageObjectKind.Export or PackageObjectKind.PackageImport)
                .Select(export => new ExportRef(machineClass.Package, export))
                .Where(export => _sources.Packages.Resolve(export.Package, export.Export.Class) is { } type
                    && _sources.Layouts.NameOf(_blueprints.ScriptClass(type), "U") is { } script && _sources.Derives(script, CapabilityStateMachine)),
        ];
        if (references.Length != 1)
        {
            throw new InvalidDataException($"{machineClass.Path} holds {references.Length} state machine references, expected one");
        }

        ExportRef reference = references[0];
        foreach (ExportRef archetype in _sources.Defaults.Archetypes(reference).Skip(1))
        {
            StructSchema schema = _sources.ChainOf(archetype);
            string? inherited = UnversionedHeader.Read(archetype.Package.Data, CookedPackage.StartOf(archetype.Export)).Members
                .Select(member => schema.At(member.Index).Field?.Name)
                .FirstOrDefault(name => name is not null && s_stateMachineMembers.Contains(name));
            if (inherited is not null)
            {
                throw new InvalidDataException($"{archetype.Path} stores {inherited}, which its references inherit");
            }
        }

        return _blueprints.OwnScriptMembers(reference);
    }

    private static ArcActivationPattern Pattern(PropertyBag? data)
    {
        PropertyBag values = data ?? new PropertyBag(new StructSchema(CookedPackage.NoneName, []), []);
        return new ArcActivationPattern(
            values.Contains("ActivationPattern") ? EnumValue<ArcActivationPatternKind>(values.Get<object>("ActivationPattern"), ActivationPatternPrefix) : ArcWeaponDefaults.PatternKind,
            values.Get("NumberOfActivations", ArcWeaponDefaults.NumberOfActivations),
            Number(values, "TimeBetweenActivations", ArcWeaponDefaults.TimeBetweenActivations),
            Number(values, "TimeBetweenActivationsRandomness", ArcWeaponDefaults.TimeBetweenActivationsRandomness),
            Number(values, "DesiredPatternDuration", ArcWeaponDefaults.DesiredPatternDuration),
            values.Get("bAddImmediateInitialBurst", ArcWeaponDefaults.AddImmediateInitialBurst),
            values.Contains("BurstType") ? EnumValue<ArcProceduralBurstType>(values.Get<object>("BurstType"), ProceduralBurstPrefix) : ArcWeaponDefaults.BurstType);
    }

    private ArcProjectileAbility Ability(ExportRef abilityClass)
    {
        ExportRef defaults = ArcBlueprints.ClassDefault(abilityClass);
        PropertyBag values = _blueprints.ScriptMembers(defaults);
        string where = abilityClass.Path;
        if (values.Get("bRandomizeMuzzleSpeed", false) || values.Get("bForceFireInWeaponDirectionExact", false) || values.Get<object[]>("MuzzleSocketOverrides", []).Length > 0)
        {
            throw new InvalidDataException($"{where} randomizes its muzzle speed, fires in its weapon's direction or overrides its muzzle sockets");
        }

        string projectile = _blueprints.ScriptHolder(defaults, "ProjectileClass") is ({ } own, { } package)
            && own.Get<ObjectReference>("ProjectileClass") is { Value: not 0 } reference
            ? Resolve(package, reference, "projectile class").Path
            : throw new InvalidDataException($"{where} has no projectile class");
        string[] effects = _blueprints.ScriptHolder(defaults, "ImpactEffects") is ({ } holder, { } effectPackage)
            ?
            [
                .. holder.Get<object[]>("ImpactEffects").Cast<PropertyBag>()
                    .Select(effect => effect.Get<ObjectReference?>("DamageEffect", null))
                    .OfType<ObjectReference>()
                    .Where(damage => damage.Value != 0)
                    .Select(damage => Resolve(effectPackage, damage, "damage effect").Path),
            ]
            : [];

        return new ArcProjectileAbility(
            where,
            projectile,
            effects,
            Number(values, "MuzzleSpeed", ArcWeaponDefaults.MuzzleSpeed),
            Number(values, "BulletRangeMultiplier", ArcWeaponDefaults.BulletRangeMultiplier),
            Number(values, "ProjectileGravityScale", ArcWeaponDefaults.GravityScale),
            values.Get("bPredictTargetMovement", ArcWeaponDefaults.PredictTargetMovement),
            Number(values, "PredictionWeight", ArcWeaponDefaults.PredictionWeight),
            values.Get("bOnlyPredictMovementWithSight", ArcWeaponDefaults.OnlyPredictMovementWithSight),
            Number(values, "MaxMuzzleDeviationAngleDeg", ArcWeaponDefaults.MaxMuzzleDeviationDegrees),
            Number(values, "SpawnLocationOutOffset", ArcWeaponDefaults.SpawnLocationOutOffset),
            values.Get("MuzzleSocketName", ArcWeaponDefaults.MuzzleSocketName));
    }

    /// <summary>The damage sections (<c>DamageData</c>) of a balancing entry, in stored order.</summary>
    private static (GameplayTagQuery Query, ArcAttackDamage Damage)[] DamageSections(PropertyBag entry) =>
    [
        .. entry.Get<object[]>("DamageData", []).Cast<PropertyBag>().Select(section => (
            GameplayTagQuery.Of(section.Get<PropertyBag>("IdentifierQuery")),
            new ArcAttackDamage(
                section.Contains("DamageType") ? EnumValue<ArcDamageType>(section.Get<object>("DamageType"), DamageTypePrefix) : ArcWeaponDefaults.DamageType,
                Number(section, "Damage", ArcWeaponDefaults.Damage)))),
    ];

    /// <summary>
    /// The one damage the parts with tags <paramref name="partTags"/> get from <paramref name="sections"/>: each part takes
    /// every section whose query matches its tags, or the script's fallback when none does.
    /// </summary>
    /// <exception cref="InvalidDataException">The parts get more than one damage.</exception>
    internal static ArcAttackDamage AttackDamage(string where, IReadOnlyList<IReadOnlyList<string>> partTags, IReadOnlyList<(GameplayTagQuery Query, ArcAttackDamage Damage)> sections)
    {
        ArcAttackDamage fallback = new(ArcWeaponDefaults.DamageType, ArcWeaponDefaults.Damage);
        ArcAttackDamage[] damages =
        [
            .. partTags.SelectMany(tags => sections.Where(section => section.Query.Matches(tags)).Select(section => section.Damage).DefaultIfEmpty(fallback)).Distinct(),
        ];
        return damages.Length == 1 ? damages[0] : throw new InvalidDataException($"{where}: its parts get {damages.Length} different damages from the balancing entry");
    }

    /// <summary>The style's skeletal mesh and the sockets of the mesh, then of its skeleton.</summary>
    private (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) Style(ExportRef classExport)
    {
        ExportRef mesh = _blueprints.StyleAssets(_blueprints.StyleClass(classExport)).Mesh;
        ExportRef[] skeletons =
        [
            .. mesh.Package.Header.ImportedPackageNames
                .Select(name => _sources.Packages.Load(name))
                .OfType<CookedPackage>()
                .SelectMany(package => package.Exports.Where(export => _sources.Packages.ScriptPath(export.Class) == SkeletonClass).Select(export => new ExportRef(package, export))),
        ];
        return skeletons.Length == 1
            ? (mesh, [.. SkeletalMeshSocketReader.Read(mesh), .. SkeletalMeshSocketReader.Read(skeletons[0])])
            : throw new InvalidDataException($"{mesh.Path} imports {skeletons.Length} skeletons, expected one");
    }

    private static ArcMuzzle Muzzle(string where, ArcDamagePart part, string socketName, (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) style)
    {
        IReadOnlyList<SkeletonBone> bones = ReferenceSkeletonReader.Read(style.Mesh.Package, style.Mesh.Export);
        if (part.PartId >= bones.Count || bones[part.PartId].Name != part.Bone)
        {
            throw new InvalidDataException($"{where}: part {part.PartId} is not bone {part.Bone} of {style.Mesh.Path}");
        }

        SkeletalSocket[] sockets = [.. style.Sockets.Where(socket => socket.Bone == part.Bone && socket.Name.Contains(socketName, StringComparison.OrdinalIgnoreCase))];
        if (sockets.Length != 1)
        {
            throw new InvalidDataException($"{where}: bone {part.Bone} has {sockets.Length} sockets named after {socketName}, expected one");
        }

        Transform bone = bones[part.PartId].Pose;
        for (int parent = bones[part.PartId].Parent; parent >= 0; parent = bones[parent].Parent)
        {
            bone = TransformMath.Compose(bone, bones[parent].Pose);
        }

        return new ArcMuzzle(part.PartId, sockets[0].Name, TransformMath.Compose(sockets[0].Transform, bone));
    }

    private ExportRef Resolve(CookedPackage package, ObjectReference reference, string what) =>
        _sources.Packages.Reference(package, reference.Value) ?? throw new InvalidDataException($"{package.Name}: a {what} cannot be resolved");

    private static double Number(PropertyBag values, string member, double? fallback) => values.Get<object?>(member, null) switch
    {
        null => fallback ?? throw new InvalidDataException($"{member} is not stored"),
        double value => value,
        float value => value,
        { } other => throw new InvalidDataException($"{member} holds a {other.GetType().Name}, not a number"),
    };

    private static TEnum EnumValue<TEnum>(object value, string prefix)
        where TEnum : struct, Enum
    {
        TEnum? parsed = value switch
        {
            string name when name.StartsWith(prefix, StringComparison.Ordinal) && Enum.TryParse(name[prefix.Length..], ignoreCase: false, out TEnum named) => named,
            byte number => (TEnum)Enum.ToObject(typeof(TEnum), number),
            _ => null,
        };
        return parsed is { } result && Enum.IsDefined(result) ? result : throw new InvalidDataException($"Unknown {typeof(TEnum).Name} {value}");
    }
}
