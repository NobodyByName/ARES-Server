using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;
using B = Ares.Structs.Game.Loot.LootContainerBlueprintMembers;

namespace Ares.GameDataExtract.World;

/// <summary>Reads the core of a Harvester (<see cref="HarvesterCore"/>) with the boxes and weak points its sectors name.</summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves world transforms.</param>
internal sealed class HarvesterCoreReader(MapRuleSources sources, SceneResolver scenes)
{
    private const int OffsetDigits = 4;

    private readonly DropBoxReader _boxes = new(sources, scenes);
    private readonly HarvesterHeatReader _heat = new(sources, scenes);

    /// <summary>The core placed in <paramref name="package"/>, a Harvester's level.</summary>
    /// <exception cref="InvalidDataException">The level does not place exactly one, or it does not decode as expected.</exception>
    public HarvesterCore Read(CookedPackage package)
    {
        ZenExport[] cores = [.. PlacedActors.Actors(package).Where(actor => PoweredActors.Is(package, actor.Class, HarvesterCoreClasses.Cores))];
        if (cores is not [ZenExport actor])
        {
            throw new InvalidDataException($"{package.Name} places {cores.Length} cores of a Harvester");
        }

        ExportRef core = new(package, actor);
        if (sources.Nearest(core, HarvesterCoreClasses.Sectors) is not { } stored
            || stored.Values.Get<object[]>(HarvesterCoreClasses.Sectors, []) is not { Length: > 0 } sectors)
        {
            throw new InvalidDataException($"{core.Path} has no sectors");
        }

        return new HarvesterCore(actor.Name, Venting(core), _heat.Read(core),
            sources.Members(core, HarvesterCoreClasses.OpeningDuration).Get(HarvesterCoreClasses.OpeningDuration, HarvesterCoreClasses.DefaultOpeningDuration),
            [.. sectors.Cast<PropertyBag>().Select(sector => Sector(package, stored.Package, sector))], Containers(package, actor));
    }

    private HarvesterVenting Venting(ExportRef core)
    {
        HarvesterVenting unset = HarvesterCoreClasses.DefaultVenting;
        PropertyBag values = sources.Members(core, HarvesterCoreClasses.IdleVentingCycle, HarvesterCoreClasses.VentingPrepCycle, HarvesterCoreClasses.VentingDuration,
            HarvesterCoreClasses.VentingHeatAmount, HarvesterCoreClasses.VentingHeatIncreasePerStep, HarvesterCoreClasses.MaxVentingHeatAmount,
            HarvesterCoreClasses.HeatBaseline, HarvesterCoreClasses.HeatBaselineIncreasePerStep, HarvesterCoreClasses.MaxHeatBaseline);
        return new HarvesterVenting(
            values.Get(HarvesterCoreClasses.IdleVentingCycle, unset.IdleSeconds),
            values.Get(HarvesterCoreClasses.VentingPrepCycle, unset.WarningSeconds),
            values.Get(HarvesterCoreClasses.VentingDuration, unset.Seconds),
            values.Get(HarvesterCoreClasses.VentingHeatAmount, unset.Heat),
            values.Get(HarvesterCoreClasses.VentingHeatIncreasePerStep, unset.HeatStep),
            values.Get(HarvesterCoreClasses.MaxVentingHeatAmount, unset.MaxHeat),
            values.Get(HarvesterCoreClasses.HeatBaseline, unset.Baseline),
            values.Get(HarvesterCoreClasses.HeatBaselineIncreasePerStep, unset.BaselineStep),
            values.Get(HarvesterCoreClasses.MaxHeatBaseline, unset.MaxBaseline));
    }

    // A sector names its box and its weak points, which the same level places. Without a weak point it would be done from the start.
    private HarvesterSector Sector(CookedPackage level, CookedPackage package, PropertyBag sector)
    {
        object[] weakPoints = sector.Get<object[]>(HarvesterCoreClasses.WeakPoints, []);
        return weakPoints.Length > 0
            ? new HarvesterSector(Box(level, Placed(level, package, sector.Get(HarvesterCoreClasses.PowerCell, default(ObjectReference)))),
                [.. weakPoints.Cast<ObjectReference>().Select(point => WeakPoint(level, Placed(level, package, point)))])
            : throw new InvalidDataException($"{level.Name}: a sector of the Harvester's core has no weak points");
    }

    private ZenExport Placed(CookedPackage level, CookedPackage package, ObjectReference reference) =>
        !reference.IsNull && sources.Packages.Reference(package, reference.Value) is { } actor && actor.Package.Name == level.Name
            ? actor.Export
            : throw new InvalidDataException($"{level.Name}: a sector of the Harvester's core names something the level does not place");

    private HarvesterBox Box(CookedPackage package, ZenExport actor)
    {
        ExportRef button = PoweredActors.Component(package, actor, HarvesterCoreClasses.ButtonInteraction);
        return new HarvesterBox(actor.Name, PlacedRoot.Read(scenes, button, tilted: true).Location, BunkerInteractionReader.Read(sources, button),
            _boxes.Read(package, actor, HarvesterCoreClasses.DropComponent, HarvesterCoreClasses.DropInteraction),
            sources.Members(new ExportRef(package, actor), HarvesterCoreClasses.AutomaticCloseTime).Get(HarvesterCoreClasses.AutomaticCloseTime, HarvesterCoreClasses.DefaultAutomaticCloseTime));
    }

    private HarvesterWeakPoint WeakPoint(CookedPackage package, ZenExport actor) => new(actor.Name,
        PlacedRoot.Read(scenes, PoweredActors.Component(package, actor, HarvesterCoreClasses.WeakPointRoot), tilted: true).Location,
        sources.Members(PoweredActors.Component(package, actor, HarvesterCoreClasses.HealthComponent), HarvesterCoreClasses.MaxHealth)
            .Get(HarvesterCoreClasses.MaxHealth, HarvesterCoreClasses.DefaultMaxHealth));

    // The containers' interactions hang on parts of the core, but characters line up with its root.
    private ImmutableArray<HarvesterCoreContainer> Containers(CookedPackage package, ZenExport actor)
    {
        (Vector3D root, Rotator turned) = PlacedRoot.Read(scenes, PoweredActors.Component(package, actor, HarvesterCoreClasses.CoreRoot), tilted: true);
        return [.. HarvesterCoreClasses.Containers.Select(names => Container(names.Interaction, names.Container))];

        HarvesterCoreContainer Container(string interaction, string component)
        {
            ExportRef search = PoweredActors.Component(package, actor, interaction);
            Vector3D at = PlacedRoot.Read(scenes, search, tilted: true).Location;
            PropertyBag settings = sources.Members(search, B.AlignmentTime);
            PropertyBag container = sources.Members(PoweredActors.Component(package, actor, component), ItemContainerComponentMembers.LootType, ItemContainerComponentMembers.ItemLimit);
            return new HarvesterCoreContainer(interaction, component, at,
                DecimalRounding.Round(turned.Unrotate(new Vector3D(at.X - root.X, at.Y - root.Y, at.Z - root.Z)), OffsetDigits),
                settings.Contains(B.AlignmentTime) ? LootNumbers.Single(settings.Get<float>(B.AlignmentTime)) : InteractionMovementParameters.DefaultAlignmentSeconds,
                MapRuleSources.Tag(container.Get<PropertyBag>(ItemContainerComponentMembers.LootType)),
                container.Get(ItemContainerComponentMembers.ItemLimit, LootInteractionDefaults.SlotCount));
        }
    }
}
