using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.World;
using B = Ares.Structs.Game.Loot.LootContainerBlueprintMembers;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the wrecks a map places (<see cref="Husks"/>): where they are from the levels, how raiders search them from their
/// Blueprints. Read the persistent level and every cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves the wrecks' world transforms.</param>
internal sealed class HuskReader(MapRuleSources sources, SceneResolver scenes)
{
    private const string TemplateSuffix = "_GEN_VARIABLE";
    private const string ClassSuffix = "_C";
    private const int Digits = 4;

    private readonly BeaconContainerReader _containers = new(sources, scenes);
    private readonly SortedDictionary<string, HuskModel> _models = new(StringComparer.Ordinal);
    private readonly List<(Husk Husk, string Class)> _placed = [];

    /// <summary>Reads the wrecks placed in <paramref name="package"/>, the level of <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A wreck does not decode as expected.</exception>
    public void ReadLevel(MapCell cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package).Where(actor => PoweredActors.Is(package, actor.Class, HuskClasses.Blueprints)))
        {
            string blueprint = package.Header.ImportedPackageNames[actor.Class.ImportedPackageIndex];
            if (!_models.TryGetValue(blueprint, out HuskModel? model))
            {
                _models[blueprint] = model = Model(sources.Load(blueprint));
            }

            _placed.Add((new Husk(cell.PackageName, MapCells.DataLayer(cell), actor.Name, 0, model.Breach is null ? null : Place(HuskClasses.BreachInteraction),
                [.. model.Containers.Select(container => Place(container.Container.Interaction))]), blueprint));
            continue;

            HuskPlace Place(string component)
            {
                (Vector3D location, Rotator rotation) = PlacedRoot.Read(scenes, PoweredActors.Component(package, actor, component), tilted: true);
                return new HuskPlace(location, rotation.Yaw);
            }
        }
    }

    /// <summary>The wrecks read so far; null on a map without any.</summary>
    public Husks? Build()
    {
        string[] classes = [.. _models.Keys];
        return _placed.Count == 0 ? null : new Husks([.. _models.Values],
            [
                .. _placed.Select(entry => entry.Husk with { Model = Array.IndexOf(classes, entry.Class) })
                    .OrderBy(husk => husk.Cell, StringComparer.Ordinal).ThenBy(husk => husk.Actor, StringComparer.Ordinal),
            ]);
    }

    private HuskModel Model(CookedPackage blueprint)
    {
        ExportRef state = BeaconContainerReader.Component(blueprint, HarvesterClasses.LootState);
        PropertyBag settings = sources.Members(state, HuskClasses.BreachesFirst, HuskClasses.EnablesSearch, LaunchTowerBoxClasses.Waits);
        bool breaches = settings.Get(HuskClasses.BreachesFirst, HuskClasses.DefaultBreachesFirst);
        if (settings.Get(LaunchTowerBoxClasses.Waits, false) || !settings.Get(HuskClasses.EnablesSearch, HuskClasses.DefaultEnablesSearch))
        {
            throw new InvalidDataException($"{state.Path} does not open right after its breach");
        }

        string[] containers = Components(blueprint, B.ItemContainerClassPath);
        return new HuskModel(
            $"{blueprint.Name}.{blueprint.Name[(blueprint.Name.LastIndexOf('/') + 1)..]}{ClassSuffix}",
            breaches ? Breach(BeaconContainerReader.Component(blueprint, HuskClasses.BreachInteraction)) : null,
            [.. Components(blueprint, B.InteractionClassPath).Select(search => Container(blueprint, search, containers))]);
    }

    // Names of a Blueprint's components of a class: its own, and those it adds for the other wrecks of a pile.
    private string[] Components(CookedPackage blueprint, string type) =>
    [
        .. blueprint.Exports.Where(export => sources.Packages.ScriptPath(export.Class) == type)
            .Select(export => export.Name.EndsWith(TemplateSuffix, StringComparison.Ordinal) ? export.Name[..^TemplateSuffix.Length] : export.Name).Order(StringComparer.Ordinal),
    ];

    private HuskBreach Breach(ExportRef interaction)
    {
        PropertyBag settings = sources.Members(interaction, ExtractorClasses.PersistHoldProgress, B.EquipRaiderTool);
        return settings.Get(B.EquipRaiderTool, false)
            ? new HuskBreach(BunkerInteractionReader.Read(sources, interaction), settings.Get(ExtractorClasses.PersistHoldProgress, false),
                sources.Nearest(interaction, B.BreachItems) is { } stored
                    ? sources.Packages.Reference(stored.Package, stored.Values.Get(B.BreachItems, default(ObjectReference)).Value)?.Export.Name : null)
            : throw new InvalidDataException($"{interaction.Path} is not breached with the raider tool");
    }

    private HuskContainer Container(CookedPackage blueprint, string search, string[] containers)
    {
        ExportRef interaction = BeaconContainerReader.Component(blueprint, search);
        PropertyBag settings = sources.Members(interaction, HuskClasses.SearchedContainer, B.DisableHoldAfterFirstOpen);

        // With one container the selection may name some other component, such as the mesh.
        string container = containers is [{ } only] ? only
            : settings.Contains(HuskClasses.SearchedContainer) ? settings.Get<PropertyBag>(HuskClasses.SearchedContainer).Get(HuskClasses.SelectedComponent, B.ItemContainerComponent)
            : B.ItemContainerComponent;
        if (!containers.Contains(container, StringComparer.Ordinal))
        {
            throw new InvalidDataException($"{interaction.Path} searches {container}, which is no item container");
        }

        return new HuskContainer(
            _containers.Read(blueprint, HuskClasses.Quests, search, container, alignedApart: false) with
            {
                Location = DecimalRounding.Round(PlacedRoot.Read(scenes, interaction, tilted: true).Location, Digits),
            },
            !settings.Get(B.DisableHoldAfterFirstOpen, LootInteractionDefaults.DisablesHoldAfterFirstOpen));
    }
}
