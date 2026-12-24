using Ares.Common.Maps;
using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.World;
using M = Ares.Structs.Game.World.DoorAnimationMembers;

namespace Ares.GameDataExtract.World;

/// <summary>A placed component that comes, goes or moves with the state of a door.</summary>
/// <param name="Door">Name of the door's actor.</param>
/// <param name="Kind">What it is of the door, as the level places it.</param>
/// <param name="Moved">Where a leaf is in the world once the door has moved: open, or shut for one placed open.</param>
internal readonly record struct PlacedDoorPart(string Door, DoorPartKind Kind, Transform Moved);

/// <summary>
/// Tells the barricades (<see cref="DoorClasses.BarricadeTag"/>) and the leaves of doors from their fixed parts. A leaf is
/// what the door's opening animation (<see cref="M"/>) moves, with everything attached to it; an open door has it at the end
/// of the animation's curves. A door that can swing both ways is read the way it swings for
/// <see cref="DoorSwingDirection.Forward"/>. The barrier of a metro station is placed open instead, and its own animation
/// shuts it.
/// </summary>
internal sealed class DoorPartReader
{
    private static readonly PropertyBag s_noPicker = new(LootContainerBlueprintMembers.ComponentSelection, []);

    private readonly MapRuleSources _sources;
    private readonly SceneResolver _scenes;
    private readonly Dictionary<(CookedPackage, int), IReadOnlyDictionary<int, RelativePlace>> _movedPlaces = [];

    /// <summary>A reader over <paramref name="sources"/> that finds places in the world with <paramref name="scenes"/>.</summary>
    public DoorPartReader(MapRuleSources sources, SceneResolver scenes)
    {
        _sources = sources;
        _scenes = scenes;
    }

    /// <summary>
    /// What the component <paramref name="export"/>, placed at <paramref name="world"/>, is of a door, or
    /// <see langword="null"/> when it is of none or a part that never moves.
    /// </summary>
    /// <exception cref="InvalidDataException">The component's tags or the door's animation do not decode, or a track works in a way no known door uses.</exception>
    public PlacedDoorPart? Read(CookedPackage package, ZenExport export, Transform world)
    {
        if (export.Outer.Kind != PackageObjectKind.Export || DoorClasses.InteractionComponents.Any(button => package.Child(export.Outer.ExportIndex, button) is null))
        {
            return null;
        }

        ZenExport actor = package.Exports[export.Outer.ExportIndex];
        if (_scenes.Tags(package, export).Contains(DoorClasses.BarricadeTag))
        {
            return new PlacedDoorPart(actor.Name, DoorPartKind.Barricade, world);
        }

        ZenExport? barrier = package.Child(actor.Index, M.BarrierComponent);
        if (!_movedPlaces.TryGetValue((package, actor.Index), out IReadOnlyDictionary<int, RelativePlace>? places))
        {
            places = MovedPlaces(package, actor, barrier ?? package.Child(actor.Index, M.Component));
            _movedPlaces.Add((package, actor.Index), places);
        }

        Transform moved = places.Count == 0 ? world : _scenes.WorldTransform(package, export, places);
        return moved == world ? null : new PlacedDoorPart(actor.Name, barrier is null ? DoorPartKind.ClosedLeaf : DoorPartKind.OpenLeaf, moved);
    }

    /// <summary>
    /// The seconds a door takes to open or to close: the latest key of the curves of its opening animation, over that
    /// animation's play speed.
    /// </summary>
    /// <param name="sources">What the level refers to.</param>
    /// <param name="package">The level.</param>
    /// <param name="actor">The door.</param>
    /// <returns>The seconds, or <see langword="null"/> for a door whose animation moves nothing.</returns>
    /// <exception cref="InvalidDataException">The animation does not decode.</exception>
    public static double? OpeningSeconds(MapRuleSources sources, CookedPackage package, ZenExport actor)
    {
        if (package.Child(actor.Index, M.Component) is not { } export || sources.Nearest(new ExportRef(package, export), M.Tracks) is not { } stored)
        {
            return null;
        }

        double latest = stored.Values.Get<object[]>(M.Tracks).Cast<PropertyBag>()
            .SelectMany(track => (ObjectReference[])[track.Get(M.Curve, default(ObjectReference)), track.Get(M.ScaleCurve, default(ObjectReference))])
            .Where(reference => !reference.IsNull)
            .Select(reference => sources.Packages.Reference(stored.Package, reference.Value) ?? throw new InvalidDataException("A track of a door's animation names a curve that is not there"))
            .Select(curve => (double)CurveKeyReader.LatestKeyTime(curve.Package, curve.Export, AnimationFormats.TranslateRotateCurveTrailer))
            .DefaultIfEmpty().Max();
        double speed = sources.Nearest(new ExportRef(package, export), M.PlaySpeed)?.Values.Get<double>(M.PlaySpeed) ?? ExtractionDefaults.AnimationPlaySpeed;
        return latest > 0 && speed > 0 ? latest / speed : null;
    }

    // The components a door's animation moves, by export index, with their places relative to what they are attached to at
    // its end. Empty for a door without tracks.
    private Dictionary<int, RelativePlace> MovedPlaces(CookedPackage package, ZenExport actor, ZenExport? animation)
    {
        Dictionary<int, RelativePlace> places = [];
        if (animation is null
            || _sources.Nearest(new ExportRef(package, animation), M.Tracks) is not { } stored)
        {
            return places;
        }

        foreach (PropertyBag track in stored.Values.Get<object[]>(M.Tracks).Cast<PropertyBag>())
        {
            if (track.Get(M.IdentifiedBy, (byte)0) != M.ByPicker || track.Get(M.ScalesTranslation, false) || track.Get(M.ScalesRotation, false))
            {
                throw new InvalidDataException("A track of a door's animation names its component otherwise than by a picker, or scales its curves");
            }

            string name = track.Get(M.Picker, s_noPicker).Get(M.PickedName, "");
            ZenExport component = package.Child(actor.Index, name) ?? throw new InvalidDataException($"A door's animation moves {name}, which the door does not have");
            double[] end = CurveEnd(track.Get(M.Curve, default(ObjectReference)), stored.Package, M.CurveAxes);
            Vector3D way = Mirrored(new Vector3D(end[0], end[1], end[2]), track.Get(M.MirroredTranslation, (byte)0));
            Vector3D turn = Mirrored(new Vector3D(end[3], end[4], end[5]), track.Get(M.MirroredRotation, (byte)0));
            bool replaces = track.Get(M.Mode, M.Replaces) == M.Replaces;
            RelativePlace own = _scenes.RelativePlace(package, component);
            RelativePlace from = replaces ? default : own;
            Vector3D scale = own.Scale;
            if (track.Get(M.ScaleCurve, default(ObjectReference)) is { IsNull: false } scaleCurve)
            {
                double[] size = CurveEnd(scaleCurve, stored.Package, M.ScaleCurveAxes);
                scale = replaces ? new Vector3D(size[0], size[1], size[2]) : new Vector3D(own.Scale.X * size[0], own.Scale.Y * size[1], own.Scale.Z * size[2]);
            }

            places[component.Index] = new RelativePlace(
                new Vector3D(from.Location.X + way.X, from.Location.Y + way.Y, from.Location.Z + way.Z),
                new Rotator(from.Rotation.Pitch + turn.Y, from.Rotation.Yaw + turn.Z, from.Rotation.Roll + turn.X),
                scale);
        }

        return places;
    }

    // The last value of each of a curve asset's curves; zero for one the asset does not store.
    private double[] CurveEnd(ObjectReference reference, CookedPackage package, int axes)
    {
        ExportRef curve = (reference.IsNull ? null : _sources.Packages.Reference(package, reference.Value)) ?? throw new InvalidDataException("A track of a door's animation has no curve");
        return
        [
            .. Enumerable.Range(AnimationFormats.TranslateRotateCurveTranslation, axes)
                .Select(axis => CurveKeyReader.ReadUnweighted(curve.Package, curve.Export, AnimationFormats.TranslateRotateCurveTrailer, axis))
                .Select(keys => keys.Count == 0 ? 0.0 : keys[^1].Value),
        ];
    }

    private static Vector3D Mirrored(Vector3D value, byte axes) =>
        new((axes & 1) != 0 ? -value.X : value.X, (axes & 2) != 0 ? -value.Y : value.Y, (axes & 4) != 0 ? -value.Z : value.Z);
}
