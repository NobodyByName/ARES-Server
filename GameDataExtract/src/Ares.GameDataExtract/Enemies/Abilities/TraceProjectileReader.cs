using Ares.Common.GameData;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>
/// Reads the weapons whose ability derives from the trace projectile ability script. A weapon's turret timing and
/// activation pattern come from its state machine (see <see cref="TurretStateMachineReader"/>). The ability's members come
/// from its class default along its archetype chain, else <see cref="ArcWeaponDefaults"/>. A part's muzzle is the socket
/// of the style's skeletal mesh (or of the mesh's skeleton) on the part's bone whose name holds the ability's muzzle
/// socket name, else its child part tagged as a muzzle, else the part itself, placed with every bone in its reference
/// pose. A weapon's damage is the damage the <c>DamageData</c> sections of the ARC's balancing entry give its parts: each
/// part takes every section whose query matches its tags (none gives the script's fallback,
/// <see cref="ArcWeaponDefaults.Damage"/> of type <see cref="ArcWeaponDefaults.DamageType"/>), and every part must end up
/// with the same one damage.
/// </summary>
internal sealed class TraceProjectileReader : IArcAbilityReader
{
    private const string TraceProjectileAbility = "UTraceProjectileAbility";
    private const string SkeletonClass = "/Script/Engine.Skeleton";
    private const string ProceduralBurstPrefix = "ECapabilityProceduralBurstType::";
    private const string ActivationPatternPrefix = "ECapabilityActivationPattern::";
    private const string DamageTypePrefix = "EPioneerDamageType::";

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly ArcBalancing _balancing;
    private readonly TurretStateMachineReader _stateMachines;
    private readonly TurretModeReader _modes;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public TraceProjectileReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _balancing = new ArcBalancing(sources);
        _stateMachines = new TurretStateMachineReader(sources);
        _modes = new TurretModeReader(sources);
    }

    /// <inheritdoc/>
    public bool Reads(ArcCapability capability) => capability.AbilityScript is { } script && _sources.Derives(script, TraceProjectileAbility);

    /// <inheritdoc/>
    public ArcWeapon Read(ArcCapability capability, ArcDamageModel model)
    {
        ExportRef abilityClass = capability.Ability ?? throw new ArgumentException("The capability grants no ability", nameof(capability));
        ExportRef machineClass = capability.StateMachine ?? throw new UnsupportedCapabilityException("it has no Blueprint state machine");
        IReadOnlyList<TurretMode> modes = _modes.Read(machineClass);
        if (capability.AbilityScript is { } script && _sources.Derives(script, PelletReader.ShotgunAbility))
        {
            return Shotgun(capability, model, abilityClass, machineClass);
        }

        PropertyBag turret = modes.Count > 0 ? modes[^1].Values : _stateMachines.Read(machineClass);
        ArcProjectileAbility projectile = Ability(abilityClass, hasRange: Reads(capability));
        (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) style = Style(_blueprints.Export(capability.ArcClass));
        return new ArcWeapon(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            capability.RequireTargetToStart,
            machineClass.Path,
            WindUp(turret),
            WindDown(turret),
            modes.Count == 0 && turret.Get(TurretStateMachineReader.LockBeforeActivation, false),
            Pattern(turret.Get<PropertyBag?>(TurretStateMachineReader.ActivationPatternData, null)),
            projectile,
            AttackDamage([.. capability.PartIds.Select(part => model.Parts[part].Tags)], DamageSections(_balancing.Entry(capability.ArcClass))),
            [.. capability.PartIds.Select(part => Muzzle(model, part, projectile.MuzzleSocketName, style))])
        {
            Nearer = modes.Count > 1 ? [.. modes.SkipLast(1).Select(Nearer)] : null,
        };
    }

    // A shotgun, whose turret may be of either kind. It fires single shots of many pellets.
    private ArcWeapon Shotgun(ArcCapability capability, ArcDamageModel model, ExportRef abilityClass, ExportRef machineClass)
    {
        TurretTiming timing = _stateMachines.ReadTiming(machineClass);
        ArcActivationPattern pattern = Pattern(timing.Pattern);
        if (pattern.Kind != ArcActivationPatternKind.Single)
        {
            throw new UnsupportedCapabilityException($"{machineClass.Path} fires its shotgun more than once");
        }

        ArcProjectileAbility projectile = Ability(abilityClass, hasRange: true);
        (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) style = Style(_blueprints.Export(capability.ArcClass));
        return new ArcWeapon(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            capability.RequireTargetToStart,
            machineClass.Path,
            timing.WindUpSeconds,
            timing.WindDownSeconds,
            timing.Locks,
            pattern,
            projectile,
            AttackDamage([.. capability.PartIds.Select(part => model.Parts[part].Tags)], DamageSections(_balancing.Entry(capability.ArcClass))),
            [.. capability.PartIds.Select(part => Muzzle(model, part, projectile.MuzzleSocketName, style))])
        {
            Pellets = PelletReader.Read(_blueprints.ScriptMembers(ArcBlueprints.ClassDefault(abilityClass)), abilityClass.Path),
        };
    }

    private static ArcRangeMode Nearer(TurretMode mode) =>
        new(mode.Within ?? 0, WindUp(mode.Values), WindDown(mode.Values), Pattern(mode.Values.Get<PropertyBag>(TurretStateMachineReader.ActivationPatternData)));

    // A turret chosen by distance, which always stores both times, names them differently from any other; it cannot lock its aim.
    private static double WindUp(PropertyBag turret) =>
        ArcDamageModelReader.Number(turret, turret.Contains(TurretModeReader.PreparingTime) ? TurretModeReader.PreparingTime : TurretStateMachineReader.WindUpTime, 0);

    private static double WindDown(PropertyBag turret) =>
        ArcDamageModelReader.Number(turret, turret.Contains(TurretModeReader.CoolingDownTime) ? TurretModeReader.CoolingDownTime : TurretStateMachineReader.WindDownTime, 0);

    /// <summary>An activation pattern from a turret's <c>ActivationPatternData</c>, else <see cref="ArcWeaponDefaults"/>.</summary>
    internal static ArcActivationPattern Pattern(PropertyBag? data)
    {
        PropertyBag values = data ?? new PropertyBag(new StructSchema(CookedPackage.NoneName, []), []);
        return new ArcActivationPattern(
            values.Contains("ActivationPattern") ? EnumValue<ArcActivationPatternKind>(values.Get<object>("ActivationPattern"), ActivationPatternPrefix) : ArcWeaponDefaults.PatternKind,
            values.Get("NumberOfActivations", ArcWeaponDefaults.NumberOfActivations),
            ArcDamageModelReader.Number(values, "TimeBetweenActivations", ArcWeaponDefaults.TimeBetweenActivations),
            ArcDamageModelReader.Number(values, "TimeBetweenActivationsRandomness", ArcWeaponDefaults.TimeBetweenActivationsRandomness),
            ArcDamageModelReader.Number(values, "DesiredPatternDuration", ArcWeaponDefaults.DesiredPatternDuration),
            values.Get("bAddImmediateInitialBurst", ArcWeaponDefaults.AddImmediateInitialBurst),
            values.Contains("BurstType") ? EnumValue<ArcProceduralBurstType>(values.Get<object>("BurstType"), ProceduralBurstPrefix) : ArcWeaponDefaults.BurstType);
    }

    // A missile's ability shares all but the range, for which MissileReader puts its lifetime.
    private ArcProjectileAbility Ability(ExportRef abilityClass, bool hasRange)
    {
        ExportRef defaults = ArcBlueprints.ClassDefault(abilityClass);
        PropertyBag values = _blueprints.ScriptMembers(defaults);
        string where = abilityClass.Path;
        if (values.Get("bRandomizeMuzzleSpeed", false) || values.Get("bForceFireInWeaponDirectionExact", false) || values.Get<object[]>("MuzzleSocketOverrides", []).Length > 0)
        {
            throw new UnsupportedCapabilityException($"{where} randomizes its muzzle speed, fires in its weapon's direction or overrides its muzzle sockets");
        }

        (string projectile, IReadOnlyList<string> effects) = Projectile(abilityClass);
        return new ArcProjectileAbility(
            where,
            projectile,
            effects,
            ArcDamageModelReader.Number(values, "MuzzleSpeed", ArcWeaponDefaults.MuzzleSpeed),
            hasRange ? ArcDamageModelReader.Number(values, "BulletRangeMultiplier", ArcWeaponDefaults.BulletRangeMultiplier) : ArcWeaponDefaults.BulletRangeMultiplier,
            ArcDamageModelReader.Number(values, "ProjectileGravityScale", ArcWeaponDefaults.GravityScale),
            values.Get("bPredictTargetMovement", ArcWeaponDefaults.PredictTargetMovement),
            ArcDamageModelReader.Number(values, "PredictionWeight", ArcWeaponDefaults.PredictionWeight),
            values.Get("bOnlyPredictMovementWithSight", ArcWeaponDefaults.OnlyPredictMovementWithSight),
            ArcDamageModelReader.Number(values, "MaxMuzzleDeviationAngleDeg", ArcWeaponDefaults.MaxMuzzleDeviationDegrees),
            ArcDamageModelReader.Number(values, "SpawnLocationOutOffset", ArcWeaponDefaults.SpawnLocationOutOffset),
            values.Get("MuzzleSocketName", ArcWeaponDefaults.MuzzleSocketName),
            values.Get("bUseComplexBallistic", ArcWeaponDefaults.UseComplexBallistics));
    }

    /// <summary>The projectile class an ability fires, and the effects it applies on impact, in stored order.</summary>
    /// <exception cref="UnsupportedCapabilityException">The ability has no projectile class.</exception>
    internal (string Class, IReadOnlyList<string> DamageEffects) Projectile(ExportRef abilityClass)
    {
        ExportRef defaults = ArcBlueprints.ClassDefault(abilityClass);
        string projectile = _blueprints.ScriptHolder(defaults, "ProjectileClass") is ({ } own, { } package)
            && own.Get<ObjectReference>("ProjectileClass") is { Value: not 0 } reference
            ? Resolve(package, reference, "projectile class").Path
            : throw new UnsupportedCapabilityException($"{abilityClass.Path} has no projectile class");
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
        return (projectile, effects);
    }

    /// <summary>The damage sections (<c>DamageData</c>) of a balancing entry, in stored order.</summary>
    internal static (GameplayTagQuery Query, ArcAttackDamage Damage)[] DamageSections(PropertyBag entry) =>
    [
        .. entry.Get<object[]>("DamageData", []).Cast<PropertyBag>().Select(section => (
            GameplayTagQuery.Of(section.Get<PropertyBag>("IdentifierQuery")),
            new ArcAttackDamage(
                section.Contains("DamageType") ? EnumValue<ArcDamageType>(section.Get<object>("DamageType"), DamageTypePrefix) : ArcWeaponDefaults.DamageType,
                ArcDamageModelReader.Number(section, "Damage", ArcWeaponDefaults.Damage)))),
    ];

    /// <summary>
    /// The one damage the parts with tags <paramref name="partTags"/> get from <paramref name="sections"/>: each part takes
    /// every section whose query matches its tags, or the script's fallback when none does.
    /// </summary>
    /// <exception cref="UnsupportedCapabilityException">The parts get more than one damage.</exception>
    internal static ArcAttackDamage AttackDamage(IReadOnlyList<IReadOnlyList<string>> partTags, IReadOnlyList<(GameplayTagQuery Query, ArcAttackDamage Damage)> sections)
    {
        ArcAttackDamage fallback = new(ArcWeaponDefaults.DamageType, ArcWeaponDefaults.Damage);
        ArcAttackDamage[] damages =
        [
            .. partTags.SelectMany(tags => sections.Where(section => section.Query.Matches(tags)).Select(section => section.Damage).DefaultIfEmpty(fallback)).Distinct(),
        ];
        return damages.Length == 1 ? damages[0] : throw new UnsupportedCapabilityException($"its parts get {damages.Length} different damages from the balancing entry");
    }

    /// <summary>The style's skeletal mesh and the sockets of the mesh, then of its skeleton.</summary>
    internal (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) Style(ExportRef classExport)
    {
        ExportRef mesh = _blueprints.StyleAssets(_blueprints.StyleClass(classExport))?.Mesh ?? throw new UnsupportedCapabilityException($"the style of {classExport.Path} has no skeleton");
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

    /// <summary>
    /// Where a part fires from, with every bone in its reference pose: the socket named after <paramref name="socketName"/>
    /// on its bone, else its one child part tagged as a muzzle, else its bone.
    /// </summary>
    internal static ArcMuzzle Muzzle(ArcDamageModel model, int partId, string socketName, (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) style)
    {
        ArcDamagePart part = model.Parts[partId];
        IReadOnlyList<SkeletonBone> bones = Bones(part, style.Mesh);
        SkeletalSocket[] sockets = [.. style.Sockets.Where(socket => socket.Bone == part.Bone && socket.Name.Contains(socketName, StringComparison.OrdinalIgnoreCase))];
        ArcDamagePart[] muzzles = [.. model.Parts.Where(child => child.ParentPartId == partId && child.Tags.Contains(GameNames.ArcPartTags.Muzzle, StringComparer.Ordinal))];
        return sockets.Length > 1 || (sockets.Length == 0 && muzzles.Length > 1)
            ? throw new UnsupportedCapabilityException($"bone {part.Bone} has {sockets.Length} sockets named after {socketName} and {muzzles.Length} muzzle parts, expected one")
            : sockets.Length == 1 ? new ArcMuzzle(partId, sockets[0].Name, TransformMath.Compose(sockets[0].Transform, Pose(bones, partId)))
            : muzzles.Length == 1 ? new ArcMuzzle(partId, muzzles[0].Bone, Pose(bones, muzzles[0].PartId))
            : new ArcMuzzle(partId, part.Bone, Pose(bones, partId));
    }

    /// <summary>A part itself as the place it fires from, with every bone in its reference pose.</summary>
    internal static ArcMuzzle Middle(ArcDamagePart part, ExportRef mesh) => new(part.PartId, part.Bone, Pose(Bones(part, mesh), part.PartId));

    // The bones of a mesh, checked to have a part's bone in its place.
    private static IReadOnlyList<SkeletonBone> Bones(ArcDamagePart part, ExportRef mesh)
    {
        IReadOnlyList<SkeletonBone> bones = ReferenceSkeletonReader.Read(mesh.Package, mesh.Export);
        return part.PartId < bones.Count && bones[part.PartId].Name == part.Bone
            ? bones
            : throw new InvalidDataException($"Part {part.PartId} is not bone {part.Bone} of {mesh.Path}");
    }

    /// <summary>A bone in the mesh's space with every bone in its reference pose.</summary>
    private static Transform Pose(IReadOnlyList<SkeletonBone> bones, int bone)
    {
        Transform pose = bones[bone].Pose;
        for (int parent = bones[bone].Parent; parent >= 0; parent = bones[parent].Parent)
        {
            pose = TransformMath.Compose(pose, bones[parent].Pose);
        }

        return pose;
    }

    private ExportRef Resolve(CookedPackage package, ObjectReference reference, string what) =>
        _sources.Packages.Reference(package, reference.Value) ?? throw new InvalidDataException($"{package.Name}: a {what} cannot be resolved");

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
