using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>The raider hatch tables of a map (see <see cref="HatchReader"/>).</summary>
/// <param name="Hatch">What the hatches share.</param>
/// <param name="Placements">Where the server spawns them, ordered by marker name (ordinal).</param>
internal sealed record HatchData(ExtractionHatch Hatch, ImmutableArray<HatchPlacement> Placements);

/// <summary>
/// Reads the raider hatches of a map. No level places one: the server spawns them at the game mode location markers of
/// the persistent level that carry an extraction data asset. The hatch Blueprint gives the unlock items, the alignment
/// times and the animation containers of its two interactions, and the settings asset it names gives their hold times.
/// </summary>
internal static class HatchReader
{
    private const double MaxLevelAngle = 1e-6;

    /// <summary>The hatch tables of map package <paramref name="mapPackage"/>.</summary>
    /// <exception cref="InvalidDataException">A marker, the Blueprint or an asset does not decode as expected.</exception>
    public static HatchData Read(MapRuleSources sources, SceneResolver scenes, string mapPackage, MapWorldObjects world)
    {
        string archetype = HatchClasses.Blueprint.Archetype[(HatchClasses.Blueprint.Archetype.LastIndexOf('.') + 1)..];
        ExportRef classDefault = sources.Export(HatchClasses.Package, "." + archetype);
        ExportRef settings = Settings(sources, classDefault);
        PropertyBag holds = sources.Members(settings, HatchMembers.UnlockHoldDuration, HatchMembers.ExtractionHoldDuration);
        ExportRef unlock = sources.Export(HatchClasses.Package, $".{archetype}:{HatchClasses.UnlockComponent}");
        ExportRef extract = sources.Export(HatchClasses.Package, $".{archetype}:{HatchClasses.ExtractionComponent}");
        ImmutableArray<DoorUnlockItem> items = UnlockItems(sources, unlock);
        ExtractionHatch hatch = new(
            ScriptWiring.HatchExtractionType,
            Interaction(sources, unlock, Hold(holds, HatchMembers.UnlockHoldDuration, settings)),
            items.Length > 0 ? items : throw new InvalidDataException($"{unlock.Path} asks for no item"),
            Interaction(sources, extract, Hold(holds, HatchMembers.ExtractionHoldDuration, settings)));
        return new HatchData(hatch, Placements(sources, scenes, mapPackage, world));
    }

    private static ExportRef Settings(MapRuleSources sources, ExportRef classDefault)
    {
        ObjectReference reference = sources.Members(classDefault, HatchMembers.SettingsDataAsset).Get<ObjectReference>(HatchMembers.SettingsDataAsset);
        ExportRef settings = sources.Packages.Reference(classDefault.Package, reference.Value)
            ?? throw new InvalidDataException($"{classDefault.Path} names no settings asset");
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

    /// <summary>The markers of the persistent level that name an extraction data asset, with their root transform.</summary>
    private static ImmutableArray<HatchPlacement> Placements(MapRuleSources sources, SceneResolver scenes, string mapPackage, MapWorldObjects world)
    {
        CookedPackage map = sources.Load(mapPackage);
        ZenExport level = map.Exports.Single(export => map.Header.ExportPath(export.Index) == $"{map.Name}.{world.WorldName}:{world.PersistentLevelName}");
        PackageObjectIndex marker = PackageObjectIndex.FromScriptPath(HatchMembers.MarkerClass);
        List<HatchPlacement> rows = [];
        foreach (ZenExport actor in map.ChildrenOf(level.Index).Where(actor => actor.Class == marker))
        {
            if (map.Child(actor.Index, HatchMembers.ProxyComponent) is { } proxy)
            {
                rows.Add(Placement(sources, scenes, new ExportRef(map, actor), new ExportRef(map, proxy)));
            }
        }

        return rows.Select(row => row.DataAsset).Distinct(StringComparer.Ordinal).Count() == rows.Count
            ? [.. rows.OrderBy(row => row.Marker, StringComparer.Ordinal)]
            : throw new InvalidDataException($"{mapPackage}: hatches share a data asset");
    }

    private static HatchPlacement Placement(MapRuleSources sources, SceneResolver scenes, ExportRef marker, ExportRef proxy)
    {
        CookedPackage map = marker.Package;
        ObjectReference reference = sources.Members(proxy, HatchMembers.ExtractionAsset).Get<ObjectReference>(HatchMembers.ExtractionAsset);
        ExportRef asset = sources.Packages.Reference(map, reference.Value) is { } found && reference.Value < 0
            ? found
            : throw new InvalidDataException($"{marker.Path} names no imported extraction data asset");
        ZenExport root = map.Child(marker.Export.Index, HatchMembers.RootComponent) ?? throw new InvalidDataException($"{marker.Path} has no {HatchMembers.RootComponent}");
        SceneMembers scene = scenes.Scene(map, root);
        return scene is { Location: { } location, Parent: null or 0, Scale: null }
            && (scene.Rotation is not { } tilt || Math.Abs(tilt.Pitch) + Math.Abs(tilt.Roll) <= MaxLevelAngle)
            ? new HatchPlacement(marker.Export.Name, asset.Path, location, scene.Rotation ?? default)
            : throw new InvalidDataException($"{marker.Path}: unexpected root component {root.Name}");
    }
}
