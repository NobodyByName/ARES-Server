using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Physics;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads the mines of the catalogue (<see cref="JumpMineDefinition"/>): every item that puts down an actor that watches how
/// fast its targets move and jumps at them. How long it is held and where it goes is in the item class and its placement
/// strategy, the rest in the components and the timed triggers of the mine itself. What none of them sets is the script's default.
/// </summary>
/// <param name="sources">The game's assets.</param>
/// <param name="classes">The item classes.</param>
internal sealed class JumpMineReader(ItemSources sources, ItemClasses classes)
{
    private const string ItemScript = "UDeployableItem";
    private const string DataAssetScript = "UItemDataAsset";
    private const string StrategyScript = "UDeployableItemDefaultPlacementStrategy";
    private const string SpeedCheck = "SpeedCheckTargetingWorldItemComponent";
    private const string Jump = "DirectionalForceWorldItemComponent";
    private const string ActorClassMember = "DeployableActorClass";
    private const string StrategyMember = "PlacementStrategy";
    private const string TargetType = "Server_TargetType";
    private const string OwnDamage = "Server_AttributeInitEffect";
    private const string Effect = "Server_ModifierEffect";
    private const string MoreEffects = "Server_ModifierEffects";
    private const string SpawnedItem = "Server_WorldItemToSpawn";
    private const string ActivationMember = "Server_ActivationTriggerName";
    private const string TriggersMember = "ServerTriggers";

    // The server's timed steps of a mine: armed after the first, off the ground after the second, burst after the third.
    private const string Placed = "OnPlacement";
    private const string Noticed = "OnDetonationStart";
    private const string Jumped = "OnDetonationStartDelayed";

    // A component that waits for no trigger never runs.
    private const string NoTrigger = "None";

    private readonly ArcBlueprints _blueprints = new(sources);
    private readonly ArcExplosionReader _explosions = new(sources);
    private readonly DamageEffectReader _effects = new(sources);
    private readonly ComponentReader _components = new(sources.Packages);

    /// <summary>Every mine of the catalogue, ordered by technical name (ordinal).</summary>
    /// <param name="items">The catalogue.</param>
    /// <returns>The mines.</returns>
    /// <exception cref="InvalidDataException">A mine does not decode as expected.</exception>
    public ImmutableArray<JumpMineDefinition> Read(IEnumerable<ItemAsset> items) =>
    [
        .. items.Where(item => sources.Derives(item.Class.ScriptClass, ItemScript))
            .OrderBy(item => item.Row.TechnicalName, StringComparer.Ordinal)
            .Select(item => (Item: item, Mine: Class(item.Class.DefaultObject, ActorClassMember)))
            .Where(entry => entry.Mine is { } mine && Template(mine, SpeedCheck) is not null && Template(mine, Jump) is not null)
            .Select(entry => Definition(entry.Item, entry.Mine!.Value)),
    ];

    private JumpMineDefinition Definition(ItemAsset item, ExportRef mine)
    {
        PropertyBag values = classes.Defaults(item.Class);
        double range = sources.Number(values, ItemScript, "DeployRange", JumpMineDefaults.DeployRange);
        return new JumpMineDefinition(
            item.Row.TechnicalName,
            item.Class.Path,
            mine.Path,
            sources.Flag(values, ItemScript, "bUseDeploymentTime", false) ? sources.Number(values, ItemScript, "DeploymentTime", 0) : 0,
            sources.Number(values, ItemScript, "CooldownAfterDeploy", JumpMineDefaults.Cooldown),
            sources.Flag(item.Values, DataAssetScript, "bConsumedOnUse", HealingItemDefaults.ConsumedOnUse),
            sources.Flag(values, ItemScript, "bWalkOnPrimaryUse", HealingItemDefaults.WalkOnPrimaryUse),
            sources.Flag(values, ItemScript, "bBlockSprintDuringPrimaryUse", HealingItemDefaults.BlockSprintDuringPrimaryUse),
            Placement(Class(item.Class.DefaultObject, StrategyMember) ?? throw new InvalidDataException($"{item.Class.Path} has no placement strategy of its own"), range),
            Trigger(mine),
            new JumpMineBurst(Blast(mine), Push(mine), Leaves(mine)));
    }

    private DeployPlacementRules Placement(ExportRef strategy, double range)
    {
        PropertyBag values = sources.Defaults.Resolve(ArcBlueprints.ClassDefault(strategy));
        DeployPlacementRules usual = new(range);
        return new DeployPlacementRules(
            range,
            sources.Flag(values, StrategyScript, "bAlignToSurface", usual.AlignToSurface),
            sources.Flag(values, StrategyScript, "bAlignForwardWithCamera", usual.AlignWithAim),
            sources.Flag(values, StrategyScript, "bLevelSurfacesOnly", usual.LevelOnly),
            sources.Number(values, StrategyScript, "LevelSurfaceMaxAngleDegrees", usual.MostSlope),
            sources.Number(values, StrategyScript, "GroundTraceDistance", usual.GroundTrace),
            sources.Number(values, StrategyScript, "SurfaceOffset", usual.SurfaceOffset));
    }

    private JumpMineTrigger Trigger(ExportRef mine)
    {
        PropertyBag[] steps = [.. _blueprints.ScriptMembers(ArcBlueprints.ClassDefault(mine)).Get<object[]>(TriggersMember, []).Cast<PropertyBag>()];
        ExportRef sphere = _blueprints.Template(mine, SphereComponentMembers.ClassPath) ?? throw new InvalidDataException($"{mine.Path} watches no sphere");
        PropertyBag health = Component(mine, "HealthWorldItemComponent") ?? throw Missing(mine, "health");
        return new JumpMineTrigger(
            Delay(Placed),
            _components.Shape(sphere.Package, sphere.Export, CollisionComponentKind.Sphere).Radius,
            sources.Number(Component(mine, SpeedCheck) ?? throw Missing(mine, "speed check"), $"U{SpeedCheck}", "SpeedThreshold"),
            Delay(Noticed),
            sources.Number(Component(mine, Jump) ?? throw Missing(mine, "jump"), $"U{Jump}", "Server_Force"),
            Delay(Jumped),
            sources.Number(health, "UHealthWorldItemComponent", "MaxHealth"),
            sources.Flag(health, "UHealthWorldItemComponent", "bFriendlyFire", false));

        double Delay(string name) => steps.Where(candidate => candidate.Get("OptionalName", "") == name).ToArray() is [var step]
            ? Convert.ToDouble(step.Get<object>("WithDelay"), null)
            : throw new InvalidDataException($"{mine.Path} has no single step {name}");
    }

    private JumpMineBlast? Blast(ExportRef mine)
    {
        const string Script = "UDamageWorldItemComponent";
        ExportRef component = Template(mine, "DamageWorldItemComponent") ?? throw Missing(mine, "damage");
        PropertyBag values = _blueprints.ScriptMembers(component);
        if (values.Get<string>(ActivationMember) == NoTrigger || Class(component, TargetType) is not { } area)
        {
            return null;
        }

        return new JumpMineBlast(
            _explosions.Area(area),
            sources.Flag(values, Script, "bServer_CanDamageInstigator", false),
            [.. Classes(component, Effect).Concat(Classes(component, MoreEffects)).Select(effect => effect.Path)],
            Class(component, OwnDamage) is { } given ? Damage(given) : null);
    }

    // Null for an effect that gives the mine no damage but, for one, the strength of its stun.
    private ArcAttackDamage? Damage(ExportRef given)
    {
        try
        {
            return _effects.Given(given) is { Amount: > 0 } damage ? damage : null;
        }
        catch (UnsupportedCapabilityException)
        {
            return null;
        }
    }

    private JumpMinePush? Push(ExportRef mine)
    {
        const string Script = "URadialForceWorldItemComponent";
        return Component(mine, "RadialForceWorldItemComponent") is { } values
            ? new JumpMinePush(Magnitude("ForceMagnitude"), Magnitude("RadiusMagnitude"), sources.Byte(values, Script, "FalloffType", 1) != 0)
            : null;

        ForceMagnitude Magnitude(string member)
        {
            ForceMagnitude magnitude = (ForceMagnitude)sources.Byte(values, Script, member, (byte)ForceMagnitude.VerySmall);
            return Enum.IsDefined(magnitude) ? magnitude : throw new InvalidDataException($"{mine.Path}: {member} holds the unknown class {magnitude}");
        }
    }

    private string? Leaves(ExportRef mine) =>
        Template(mine, "SpawnWorldItemComponent") is { } component ? Class(component, SpawnedItem)?.Path : null;

    private PropertyBag? Component(ExportRef mine, string script) => Template(mine, script) is { } component ? _blueprints.ScriptMembers(component) : null;

    private ExportRef? Template(ExportRef mine, string script) => _blueprints.Template(mine, $"/Script/Angelscript.{script}");

    // The Blueprint class a member names; null when nothing sets it, or sets it to none or to a script class.
    private ExportRef? Class(ExportRef target, string member) => Classes(target, member).Cast<ExportRef?>().FirstOrDefault();

    private IEnumerable<ExportRef> Classes(ExportRef target, string member) =>
        _blueprints.ScriptHolder(target, member) is not ({ } own, { } package) ? []
            : (own.Get<object?>(member) as object?[] ?? [own.Get<object?>(member)]).OfType<ObjectReference>()
                .Where(reference => reference.Value != 0 && !IsScript(package, reference.Value))
                .Select(reference => sources.Packages.Reference(package, reference.Value) ?? throw new InvalidDataException($"{target.Path}: {member} cannot be resolved"));

    private static bool IsScript(CookedPackage package, int reference) =>
        package.IsImportReference(reference) && package.Header.Imports[-reference - 1].Kind == PackageObjectKind.ScriptImport;

    private static InvalidDataException Missing(ExportRef mine, string what) => new($"{mine.Path} has no {what} component");
}
