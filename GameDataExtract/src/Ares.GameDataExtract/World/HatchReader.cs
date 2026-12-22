using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>The raider hatch tables of a map (see <see cref="HatchReader"/>).</summary>
/// <param name="Hatch">What the hatches share.</param>
/// <param name="Placements">The hatches, ordered by actor name (ordinal).</param>
internal sealed record HatchData(ExtractionHatch Hatch, ImmutableArray<HatchPlacement> Placements);

/// <summary>
/// Reads the raider hatches of a map: those its levels place, and the game mode location markers that carry an extraction
/// data asset, where the server spawns one. The hatch Blueprint gives the unlock items, the alignment times and the
/// animation containers of its two interactions, and the settings asset it names gives their hold times. Read the
/// persistent level and every cell with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
internal sealed class HatchReader(MapRuleSources sources, SceneResolver scenes)
{
    private static readonly PackageObjectIndex s_marker = PackageObjectIndex.FromScriptPath(HatchMembers.MarkerClass);

    private readonly List<HatchPlacement> _placements = [];

    /// <summary>Reads the hatches and the hatch markers of the level package <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A hatch or a marker does not decode as expected.</exception>
    public void ReadLevel(string cell, CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package))
        {
            ExportRef placed = new(package, actor);
            if (actor.Class == s_marker)
            {
                if (package.Child(actor.Index, HatchMembers.ProxyComponent) is { } proxy)
                {
                    _placements.Add(Placement(null, placed, new ExportRef(package, proxy), HatchMembers.ExtractionAsset));
                }
            }
            else if (IsHatch(package, actor.Class))
            {
                _placements.Add(Placement(cell, placed, placed, ExtractionMembers.ExtractionDataAsset));
            }
        }
    }

    /// <summary>The hatches read so far, and what they share.</summary>
    /// <exception cref="InvalidDataException">Two hatches share a data asset, or the Blueprint does not decode as expected.</exception>
    public HatchData Build()
    {
        if (_placements.GroupBy(row => row.DataAsset, StringComparer.Ordinal).FirstOrDefault(rows => rows.Count() > 1) is { } shared)
        {
            throw new InvalidDataException($"Hatches {string.Join(", ", shared.Select(row => row.Actor))} share data asset {shared.Key}");
        }

        return new HatchData(Hatch(), [.. _placements.OrderBy(row => row.Actor, StringComparer.Ordinal).ThenBy(row => row.Cell, StringComparer.Ordinal)]);
    }

    /// <summary>What the hatches share.</summary>
    private ExtractionHatch Hatch()
    {
        string archetype = HatchClasses.Blueprint.Archetype[(HatchClasses.Blueprint.Archetype.LastIndexOf('.') + 1)..];
        ExportRef classDefault = sources.Export(HatchClasses.Package, "." + archetype);
        ExportRef settings = Settings(sources, classDefault);
        PropertyBag holds = sources.Members(settings, HatchMembers.UnlockHoldDuration, HatchMembers.ExtractionHoldDuration);
        ExportRef unlock = sources.Export(HatchClasses.Package, $".{archetype}:{HatchClasses.UnlockComponent}");
        ExportRef extract = sources.Export(HatchClasses.Package, $".{archetype}:{HatchClasses.ExtractionComponent}");
        ImmutableArray<DoorUnlockItem> items = UnlockItems(sources, unlock);
        return new ExtractionHatch(
            ScriptWiring.HatchExtractionType,
            Interaction(sources, unlock, Hold(holds, HatchMembers.UnlockHoldDuration, settings)),
            items.Length > 0 ? items : throw new InvalidDataException($"{unlock.Path} asks for no item"),
            Interaction(sources, extract, Hold(holds, HatchMembers.ExtractionHoldDuration, settings)));
    }

    private static ExportRef Settings(MapRuleSources sources, ExportRef classDefault)
    {
        ExportRef settings = sources.Asset(classDefault, HatchMembers.SettingsDataAsset);
        (_, string settingsClass) = sources.ScriptClassOf(settings.Package, settings.Export.Class, settings.Path);
        return settingsClass == HatchClasses.SettingsClass
            ? settings
            : throw new InvalidDataException($"{settings.Path} is a {settingsClass}, not a {HatchClasses.SettingsClass}");
    }

    private static double Hold(PropertyBag holds, string member, ExportRef settings) => holds.Contains(member)
        ? LootNumbers.Single(holds.Get<float>(member))
        : throw new InvalidDataException($"{settings.Path} sets no {member}");

    /// <summary>An interaction template of the Blueprint over the standard interaction's class defaults, with its hold time from the settings asset.</summary>
    private static HatchInteraction Interaction(MapRuleSources sources, ExportRef template, double holdSeconds)
    {
        PropertyBag settings = sources.Members(template, ExtractionMembers.AlignmentTime, ExtractionMembers.AnimationContainer);
        double alignment = settings.Contains(ExtractionMembers.AlignmentTime)
            ? LootNumbers.Single(settings.Get<float>(ExtractionMembers.AlignmentTime))
            : InteractionMovementParameters.DefaultAlignmentSeconds;
        string? container = settings.Get(ExtractionMembers.AnimationContainer, default(ObjectReference)) is { IsNull: false } reference
            ? (sources.Packages.Reference(template.Package, reference.Value)
                ?? throw new InvalidDataException($"{template.Path}: the animation container is a script object")).Package.Name
            : null;
        return new HatchInteraction(holdSeconds, alignment, container);
    }

    /// <summary>The items the unlock interaction asks for.</summary>
    private static ImmutableArray<DoorUnlockItem> UnlockItems(MapRuleSources sources, ExportRef unlock)
    {
        ImmutableArray<DoorUnlockItem>.Builder items = ImmutableArray.CreateBuilder<DoorUnlockItem>();
        foreach (PropertyBag item in sources.Members(unlock, HatchMembers.RequiredItems).Get<object[]>(HatchMembers.RequiredItems, []).Cast<PropertyBag>())
        {
            ObjectReference reference = item.Get(DoorUnlockMembers.RequiredItem, new ObjectReference(0));
            ExportRef type = sources.Packages.Reference(unlock.Package, reference.Value) ?? throw new InvalidDataException($"{unlock.Path}: an unlock item names no item class");
            int amount = item.Get(DoorUnlockMembers.RequiredAmount, 0);
            items.Add(amount >= 1
                ? new DoorUnlockItem(type.Path, amount, item.Get(DoorUnlockMembers.ConsumeItemOnInteract, false))
                : throw new InvalidDataException($"{unlock.Path}: an unlock item asks for {amount} items"));
        }

        return items.ToImmutable();
    }

    private bool IsHatch(CookedPackage package, PackageObjectIndex index)
    {
        return index.Kind == PackageObjectKind.PackageImport
            && index.ImportedPackageIndex < package.Header.ImportedPackageNames.Count
            && package.Header.ImportedPackageNames[index.ImportedPackageIndex] == HatchClasses.Package
            && sources.Packages.Resolve(package, index)?.Path == HatchClasses.Blueprint.Class;
    }

    /// <summary>A hatch or a marker, with its root transform and the data asset that member <paramref name="member"/> of <paramref name="owner"/> names.</summary>
    private HatchPlacement Placement(string? cell, ExportRef placed, ExportRef owner, string member)
    {
        ZenExport root = placed.Package.Child(placed.Export.Index, HatchMembers.RootComponent)
            ?? throw new InvalidDataException($"{placed.Path} has no {HatchMembers.RootComponent}");
        (Vector3D location, Rotator rotation) = PlacedRoot.Read(scenes, new ExportRef(placed.Package, root));
        return new HatchPlacement(cell, placed.Export.Name, sources.Asset(owner, member).Path, location, rotation);
    }
}
