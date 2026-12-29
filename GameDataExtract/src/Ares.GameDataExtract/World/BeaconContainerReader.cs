using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Scripts;
using Ares.Structs.Game.World;
using B = Ares.Structs.Game.Loot.LootContainerBlueprintMembers;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the item containers of the actors around the Emperor Beacons, and how raiders search them (<see cref="BeaconContainer"/>),
/// from the actors' Blueprints.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves scene components.</param>
internal sealed class BeaconContainerReader(MapRuleSources sources, SceneResolver scenes)
{
    private const string TemplateSuffix = "_GEN_VARIABLE";
    private const int OffsetDigits = 4;

    /// <summary>The container of the Blueprint in <paramref name="blueprint"/>.</summary>
    /// <param name="blueprint">The Blueprint's package.</param>
    /// <param name="quests">Name of the component that says what a search counts as.</param>
    /// <param name="searchName">Name of the interaction that searches it.</param>
    /// <param name="containerName">Name of the item container.</param>
    /// <param name="alignedApart">Whether the character lines up with a component of its own for a breach, not with the interaction itself.</param>
    /// <exception cref="InvalidDataException">The Blueprint has no such container, or it does not decode as expected.</exception>
    public BeaconContainer Read(CookedPackage blueprint, string quests, string searchName = B.InteractionComponent, string containerName = B.ItemContainerComponent, bool alignedApart = true)
    {
        ExportRef search = Component(blueprint, searchName);
        BunkerInteraction interaction = BunkerInteractionReader.Read(sources, search);
        PropertyBag settings = sources.Members(search, ExtractorClasses.PersistHoldProgress, B.EquipRaiderTool, ScriptTypeSchemas.RelativeLocation);
        PropertyBag container = sources.Members(Component(blueprint, containerName), ItemContainerComponentMembers.LootType, ItemContainerComponentMembers.ItemLimit);

        // The game holds whatever has a hold time, also when its type says that it is pressed.
        bool breach = interaction.HoldSeconds > 0;
        return new BeaconContainer(
            searchName,
            containerName,
            settings.Get(ScriptTypeSchemas.RelativeLocation, default(Vector3D)),
            interaction.AlignmentSeconds,
            breach && alignedApart ? Alignment(blueprint) : null,
            breach ? interaction.HoldSeconds : 0,
            settings.Get(ExtractorClasses.PersistHoldProgress, false),
            settings.Get(B.EquipRaiderTool, LootInteractionDefaults.EquipsRaiderTool),
            breach ? Asset(search, B.BreachItems)?.Export.Name : null,
            Asset(search, B.AnimationContainer)?.Path,
            MapRuleSources.Tag(container.Contains(ItemContainerComponentMembers.LootType)
                ? container.Get<PropertyBag>(ItemContainerComponentMembers.LootType)
                : sources.Members(Component(blueprint, HuskClasses.Loot), HuskClasses.LootType).Get<PropertyBag>(HuskClasses.LootType)),
            container.Get(ItemContainerComponentMembers.ItemLimit, LootInteractionDefaults.SlotCount),
            Interactions(Component(blueprint, quests)));
    }

    /// <summary>The component <paramref name="name"/> of the Blueprint in <paramref name="blueprint"/>: one of its class default, or one the Blueprint adds.</summary>
    /// <exception cref="InvalidDataException">The Blueprint has none, or several.</exception>
    public static ExportRef Component(CookedPackage blueprint, string name)
    {
        ZenExport[] found =
        [
            .. blueprint.Exports.Where(export => export.Name == name || export.Name == name + TemplateSuffix)
                .Where(export => blueprint.Header.ExportPath(export.Index).Contains(':', StringComparison.Ordinal)).Take(2),
        ];
        return found is [{ } component]
            ? new ExportRef(blueprint, component)
            : throw new InvalidDataException($"{blueprint.Name} has {(found.Length == 0 ? "no" : "more than one")} component {name}");
    }

    private BeaconAlignment Alignment(CookedPackage blueprint)
    {
        (Vector3D location, Rotator rotation) = PlacedRoot.Read(scenes, Component(blueprint, HarvesterClasses.BreachAlignment), tilted: true);
        return new BeaconAlignment(DecimalRounding.Round(location, OffsetDigits), rotation.Yaw);
    }

    private ExportRef? Asset(ExportRef target, string name) =>
        sources.Nearest(target, name) is { } stored ? sources.Packages.Reference(stored.Package, stored.Values.Get(name, default(ObjectReference)).Value) : null;

    /// <summary>Asset names of the interactions that a use of an actor counts as, from its component that says so; none when it names none.</summary>
    /// <param name="component">The component.</param>
    public ImmutableArray<string> Interactions(ExportRef component) => sources.Nearest(component, B.Quests) is not ({ } values, { } package) ? [] :
    [
        .. values.Get<object[]>(B.Quests)
            .Select(quest => ItemSources.ImportedPackage(package, (ObjectReference)quest))
            .Select(path => path[(path.LastIndexOf('/') + 1)..]),
    ];
}
