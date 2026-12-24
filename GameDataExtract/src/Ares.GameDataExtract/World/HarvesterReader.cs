using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Scripts;
using Ares.Structs.Game.World;
using B = Ares.Structs.Game.Loot.LootContainerBlueprintMembers;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads a map's Harvesters (<see cref="Harvester"/>) from the lockers inside them: a level that places any is one Harvester's.
/// Read the persistent level and every cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the lockers' world transforms.</param>
internal sealed class HarvesterReader(MapRuleSources sources, SceneResolver scenes)
{
    private readonly HarvesterCoreReader _cores = new(sources, scenes);
    private readonly List<Harvester> _harvesters = [];

    /// <summary>Reads the Harvester placed in <paramref name="package"/>, the level of <paramref name="cell"/>, if it has one.</summary>
    /// <exception cref="InvalidDataException">A locker or the core does not decode as expected.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        ImmutableArray<HarvesterLocker> lockers =
        [
            .. PlacedActors.Actors(package).Where(actor => PoweredActors.Is(package, actor.Class, HarvesterClasses.Lockers))
                .Select(actor => Locker(package, actor)).OrderBy(locker => locker.Actor, StringComparer.Ordinal),
        ];
        if (!lockers.IsEmpty)
        {
            _harvesters.Add(new Harvester(MapCells.DataLayer(cell), cell.PackageName, lockers, _cores.Read(package)));
        }
    }

    /// <summary>The Harvesters read so far, ordered by level (ordinal).</summary>
    public ImmutableArray<Harvester> Build() => [.. _harvesters.OrderBy(harvester => harvester.Cell, StringComparer.Ordinal)];

    private HarvesterLocker Locker(CookedPackage package, ZenExport actor)
    {
        ExportRef breach = PoweredActors.Component(package, actor, HarvesterClasses.BreachInteraction);
        ExportRef search = PoweredActors.Component(package, actor, HarvesterClasses.SearchInteraction);
        PropertyBag settings = sources.Members(search, B.AlignmentTime, ScriptTypeSchemas.RelativeLocation);
        PropertyBag container = sources.Members(PoweredActors.Component(package, actor, HarvesterClasses.Container), ItemContainerComponentMembers.LootType, ItemContainerComponentMembers.ItemLimit);
        (Vector3D alignment, Rotator turned) = PlacedRoot.Read(scenes, PoweredActors.Component(package, actor, HarvesterClasses.BreachAlignment), tilted: true);
        return new HarvesterLocker(actor.Name, PlacedRoot.Read(scenes, breach, tilted: true).Location, BunkerInteractionReader.Read(sources, breach), alignment, turned.Yaw,
            sources.Members(breach, ExtractorClasses.PersistHoldProgress).Get(ExtractorClasses.PersistHoldProgress, false),
            PlacedRoot.Read(scenes, search, tilted: true).Location, settings.Get<Vector3D>(ScriptTypeSchemas.RelativeLocation),
            settings.Contains(B.AlignmentTime) ? LootNumbers.Single(settings.Get<float>(B.AlignmentTime)) : InteractionMovementParameters.DefaultAlignmentSeconds,
            MapRuleSources.Tag(container.Get<PropertyBag>(ItemContainerComponentMembers.LootType)),
            container.Get(ItemContainerComponentMembers.ItemLimit, LootInteractionDefaults.SlotCount));
    }
}
