using System.Collections.Immutable;
using System.Globalization;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the Emperor Beacons of the catalogue (<see cref="EmperorBeaconDefinition"/>): how one is set down from the item and its
/// placement strategy, when it calls a drop from the beacon, and the rest from the drop and its debris. What no Blueprint sets is
/// the script's default.
/// </summary>
/// <param name="items">The game's item assets.</param>
/// <param name="classes">The item classes.</param>
/// <param name="sources">The packages and script layouts of world actors.</param>
internal sealed class EmperorBeaconReader(ItemSources items, ItemClasses classes, MapRuleSources sources)
{
    private const string ClearanceScript = "UDeployableTransmitterPlacementStrategy";
    private const string DamageTagPrefix = "Attribute.Damage.";
    private const string DropQuests = LootContainerBlueprintMembers.QuestComponent;
    private const string DebrisQuests = "InteractQuestComponent";

    private readonly DeployableItemReader _deployables = new(items, classes);
    private readonly ArcBlueprints _blueprints = new(items);
    private readonly ArcExplosionReader _explosions = new(items);
    private readonly BeaconContainerReader _containers = new(sources, new ComponentReader(items.Packages).Scenes);

    /// <summary>Every Emperor Beacon of the catalogue, ordered by technical name (ordinal).</summary>
    /// <param name="catalogue">The catalogue.</param>
    /// <exception cref="InvalidDataException">One does not decode as expected.</exception>
    public ImmutableArray<EmperorBeaconDefinition> Read(IEnumerable<ItemAsset> catalogue) =>
    [
        .. _deployables.Items(catalogue).Where(entry => _blueprints.ScriptClass(entry.Actor) == EmperorBeaconClasses.BeaconScript)
            .Select(entry => Definition(entry.Item, entry.Actor)),
    ];

    private EmperorBeaconDefinition Definition(ItemAsset item, ExportRef beacon)
    {
        DeployableUse use = _deployables.Use(item);
        PropertyBag strategy = _deployables.Values(_deployables.Strategy(item));
        ExportRef defaults = ArcBlueprints.ClassDefault(beacon);
        PropertyBag times = sources.Members(defaults, EmperorBeaconClasses.DropDelay, EmperorBeaconClasses.DebrisLead);
        return new EmperorBeaconDefinition(
            item.Row.TechnicalName,
            item.Class.Path,
            beacon.Path,
            use.HoldDuration,
            use.Cooldown,
            use.ConsumedOnUse,
            use.WalkOnPrimaryUse,
            use.BlockSprintDuringPrimaryUse,
            _deployables.Placement(strategy, new DeployPlacementRules(use.Range, AlignWithAim: true, GroundTrace: 300)),
            Clearance(strategy),
            times.Get(EmperorBeaconClasses.DropDelay, EmperorBeaconClasses.DefaultDropDelay),
            times.Get(EmperorBeaconClasses.DebrisLead, EmperorBeaconClasses.DefaultDebrisLead),
            Drop(sources.Asset(defaults, EmperorBeaconClasses.DropAsset)));
    }

    private BeaconClearance Clearance(PropertyBag strategy)
    {
        BeaconClearance unset = new();
        return items.Flag(strategy, ClearanceScript, "bAllowPlacingOnMovables", false)
            ? throw new InvalidDataException("An Emperor Beacon can stand on something that moves")
            : new BeaconClearance(
                Number("MinimumDistanceToOtherTransmitter", unset.BeaconDistance),
                Number("TrajectoryClearanceHeight", unset.SkyHeight),
                Number("TrajectoryClearanceRadius", unset.SkyRadius),
                Number("TrajectoryClearanceTolerance", unset.SkyTolerance),
                Number("InternalClearanceHeight", unset.Headroom),
                Number("InternalClearanceRadius", unset.HeadroomRadius),
                Number("InternalClearanceGroundOffset", unset.GroundOffset));

        double Number(string member, double otherwise) => items.Number(strategy, ClearanceScript, member, otherwise);
    }

    private BeaconDrop Drop(ExportRef asset)
    {
        PropertyBag spawned = sources.Members(asset, ExtractorClasses.SpawnedExtractor, ExtractorClasses.SpawnedDescent);
        ExportRef drop = _blueprints.Export(spawned.Get<SoftObjectPath>(ExtractorClasses.SpawnedExtractor).Path);
        ExportRef descent = _blueprints.Export(spawned.Get<SoftObjectPath>(ExtractorClasses.SpawnedDescent).Path);
        ExportRef defaults = ArcBlueprints.ClassDefault(drop);
        PropertyBag container = sources.Members(BeaconContainerReader.Component(drop.Package, LootContainerBlueprintMembers.ItemContainerComponent), EmperorBeaconClasses.TargetStacks);
        return new BeaconDrop(
            drop.Path,
            descent.Path,
            LootNumbers.Single((float)FrigateReader.DescentSeconds(sources, descent)),
            sources.Members(defaults, EmperorBeaconClasses.LockedDuration).Get(EmperorBeaconClasses.LockedDuration, EmperorBeaconClasses.DefaultLockedDuration),
            _containers.Read(drop.Package, DropQuests),
            [
                .. container.Get<object[]>(EmperorBeaconClasses.TargetStacks).Cast<PropertyBag>()
                    .Select(target => new LootTargetStacks(target.Get<int>("Target"), Convert.ToDouble(target.Get<object>("Weight"), CultureInfo.InvariantCulture))),
            ],
            Impact(drop.Package),
            Debris(defaults));
    }

    private BeaconDebrisFall Debris(ExportRef drop)
    {
        PropertyBag values = sources.Members(drop, EmperorBeaconClasses.MediumWeight, EmperorBeaconClasses.LargeWeight, EmperorBeaconClasses.DebrisCount, EmperorBeaconClasses.DebrisTimes,
            EmperorBeaconClasses.DebrisTiming, EmperorBeaconClasses.DebrisDistances, EmperorBeaconClasses.DebrisAngle);
        (double latest, double earliest) = Interval(values, EmperorBeaconClasses.DebrisTimes);
        (double nearest, double farthest) = Interval(values, EmperorBeaconClasses.DebrisDistances);
        return new BeaconDebrisFall(
            values.Get<int>(EmperorBeaconClasses.DebrisCount),
            latest,
            earliest,
            Timing(values.Get<PropertyBag>(EmperorBeaconClasses.DebrisTiming)),
            nearest,
            farthest,
            values.Get(EmperorBeaconClasses.DebrisAngle, EmperorBeaconClasses.DefaultDebrisAngle),
            values.Get(EmperorBeaconClasses.MediumWeight, EmperorBeaconClasses.DefaultMediumWeight),
            values.Get(EmperorBeaconClasses.LargeWeight, EmperorBeaconClasses.DefaultLargeWeight),
            Pieces(drop, EmperorBeaconClasses.MediumDebris, searched: false),
            Pieces(drop, EmperorBeaconClasses.LargeDebris, searched: true));
    }

    private static (double Least, double Most) Interval(PropertyBag values, string member)
    {
        PropertyBag interval = values.Get<PropertyBag>(member);
        return (interval.Get<float>("Min"), interval.Get<float>("Max"));
    }

    private static IReadOnlyList<FloatCurveKey> Timing(PropertyBag curve) =>
        curve.Get("ExternalCurve", default(ObjectReference)).IsNull && curve.Get<PropertyBag>("EditorCurveData").Get<object[]>("Keys", []) is { Length: > 0 } keys
            ? [.. keys.Cast<FloatCurveKey>()]
            : throw new InvalidDataException($"{EmperorBeaconClasses.DebrisTiming} has no keys of its own");

    private ImmutableArray<BeaconDebris> Pieces(ExportRef drop, string member, bool searched)
    {
        (PropertyBag values, CookedPackage package) = sources.Nearest(drop, member) ?? throw new InvalidDataException($"{drop.Path} has no {member}");
        return
        [
            .. values.Get<object[]>(member).Cast<PropertyBag>().Select(entry =>
            {
                ExportRef piece = items.Packages.Reference(package, entry.Get<ObjectReference>(EmperorBeaconClasses.DebrisClass).Value)
                    ?? throw new InvalidDataException($"{drop.Path}: {member} names no Blueprint");
                return new BeaconDebris(piece.Path, entry.Get(EmperorBeaconClasses.DebrisClassWeight, 1.0), Impact(piece.Package),
                    searched ? _containers.Read(piece.Package, DebrisQuests) : null);
            }),
        ];
    }

    private BeaconImpact Impact(CookedPackage blueprint)
    {
        ExportRef component = BeaconContainerReader.Component(blueprint, EmperorBeaconClasses.DamageComponent);
        PropertyBag values = sources.Members(component, EmperorBeaconClasses.DamageEffects, EmperorBeaconClasses.DamageForce);
        PropertyBag force = values.Get<PropertyBag>(EmperorBeaconClasses.DamageForce);
        ForceMagnitude strength = BlastPushReader.Strength(force, "RadialImpactForce", ForceMagnitude.None);
        ForceMagnitude reach = BlastPushReader.Strength(force, "RadialForceRadius", ForceMagnitude.None);
        bool pushes = force.Get("bShouldKnockbackPlayers", false) && strength != ForceMagnitude.None && reach != ForceMagnitude.None;
        return new BeaconImpact(_explosions.AreaOf(Sphere(component)), Damage(component, values), pushes ? new JumpMinePush(strength, reach, Weakens: true) : null);
    }

    // The sphere is an object of the Blueprint itself.
    private ExportRef Sphere(ExportRef component) =>
        sources.Nearest(component, EmperorBeaconClasses.DamageArea) is { } stored
        && items.Packages.Reference(stored.Package, stored.Values.Get(EmperorBeaconClasses.DamageArea, default(ObjectReference)).Value) is { } sphere
            ? sphere
            : throw new InvalidDataException($"{component.Path} has no {EmperorBeaconClasses.DamageArea}");

    private static ArcAttackDamage Damage(ExportRef component, PropertyBag values) =>
        values.Get<object[]>(EmperorBeaconClasses.DamageEffects, []) is [PropertyBag effect] && effect.Get<object[]>("Modifiers", []) is [PropertyBag modifier]
        && MapRuleSources.Tag(modifier.Get<PropertyBag>("SetByCaller")) is var tag && tag.StartsWith(DamageTagPrefix, StringComparison.Ordinal)
        && Enum.TryParse(tag[DamageTagPrefix.Length..], out ArcDamageType type)
            ? new ArcAttackDamage(type, ArcDamageModelReader.Number(modifier, "Magnitude", 0))
            : throw new InvalidDataException($"{component.Path} does more than damage of one type");
}
