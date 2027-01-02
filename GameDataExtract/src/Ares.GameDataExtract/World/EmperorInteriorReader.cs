using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.World;
using C = Ares.Structs.Game.World.SignalCircuitClasses;
using M = Ares.Structs.Game.World.EmperorInteriorMembers;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads what works inside the fallen Emperor (<see cref="EmperorInterior"/>). Everything hangs on the electric field: the
/// gate and the relays are what gives its signal, and the weak points are what the relays count. Read every level the map
/// places or picks as a whole with <see cref="ReadLevel"/>, then <see cref="Build"/>.
/// </summary>
/// <param name="sources">The packages and script layouts.</param>
/// <param name="scenes">Resolves world transforms.</param>
internal sealed class EmperorInteriorReader(MapRuleSources sources, SceneResolver scenes)
{
    private const int LocationDigits = 2;

    private static readonly PackageObjectIndex s_healthTrigger = PackageObjectIndex.FromScriptPath(M.HealthTrigger);

    private readonly PoweredActors _placed = new(sources);
    private readonly List<ExportRef> _fields = [];
    private readonly List<PassivePlatform> _platforms = [];

    /// <summary>Reads the platforms placed in <paramref name="package"/>, and looks for the field.</summary>
    /// <exception cref="InvalidDataException">A platform does not decode, or works in another way.</exception>
    public void ReadLevel(CookedPackage package)
    {
        foreach (ZenExport actor in PlacedActors.Actors(package))
        {
            if (PoweredActors.Is(package, actor.Class, M.PlatformBlueprints))
            {
                _platforms.Add(Platform(new ExportRef(package, actor)));
            }
            else if (PoweredActors.Is(package, actor.Class, M.FieldBlueprints))
            {
                _fields.Add(new ExportRef(package, actor));
            }
        }
    }

    /// <summary>What was read so far, or null on a map without it.</summary>
    /// <exception cref="InvalidDataException">There are several fields, or what switches one does not decode.</exception>
    public EmperorInterior? Build()
    {
        if (_fields.Count == 0)
        {
            return _platforms.Count == 0 ? null : throw new InvalidDataException($"{_platforms[0].Cell} has {_platforms[0].Actor} but no level has the electric field");
        }

        if (_fields.Count > 1)
        {
            throw new InvalidDataException($"{_fields[1].Path} is a second electric field");
        }

        sources.CheckEnum(MovableLiftClasses.StateEnum);
        ExportRef field = _fields[0];
        ExportRef[] switches =
        [
            .. PlacedActors.Actors(field.Package).Select(actor => new ExportRef(field.Package, actor))
                .Where(actor => actor.Package.Child(actor.Export.Index, C.SignalComponent) is not null && Targets(actor).Any(target => target.Export == field.Export)),
        ];
        ExportRef last = Single(switches.Where(IsRelay), "relay");
        ExportRef gate = Single(switches.Where(actor => !IsRelay(actor)), "gate");

        // From the relay that switches the field off back to the one whose weak points show at first.
        List<EmperorRelay> relays = [];
        List<EmperorWeakPoint> points = [];
        ExportRef[] shows = [];
        for (ExportRef? relay = last; relay is { } current;)
        {
            ExportRef[] counts = Counts(current);
            EmperorWeakPoint[] counted = [.. counts.Select(WeakPoint)];
            relays.Insert(0, Relay(current, counts, shows));
            points.InsertRange(0, counted);
            if (relays.Count > PlacedActors.Actors(field.Package).Count())
            {
                throw new InvalidDataException($"{current.Path} waits for itself");
            }

            relay = counted.All(point => point.StartsExposed) ? null : ShownBy(counts);
            shows = counts;
        }

        double seconds = DoorPartReader.MoveSeconds(sources, field.Package, field.Export, M.TurnAnimation) ?? throw new InvalidDataException($"{field.Path} does not turn");
        return new EmperorInterior(field.Package.Name, gate.Export.Name,
            new EmperorField(field.Export.Name, seconds, sources.Members(field, M.Stops).Get(M.Stops, M.DefaultStops)),
            [.. relays],
            [.. points],
            [.. _platforms.OrderBy(platform => platform.Cell, StringComparer.Ordinal).ThenBy(platform => platform.Actor, StringComparer.Ordinal)]);

        ExportRef Single(IEnumerable<ExportRef> found, string what) => found.ToArray() is [var only]
            ? only
            : throw new InvalidDataException($"{field.Path} does not have exactly one {what}");
    }

    private static bool IsRelay(ExportRef actor) => PoweredActors.Is(actor.Package, actor.Export.Class, C.Relays);

    private PassivePlatform Platform(ExportRef platform)
    {
        PropertyBag members = sources.Members(platform, MovableLiftClasses.StartState, M.StartOffset);
        if (!sources.Flags(platform, [M.Passive]).GetValueOrDefault(M.Passive) || members.Get(M.StartOffset, 0.0) != 0
            || (MovablePlatformState)members.Get(MovableLiftClasses.StartState, (byte)MovablePlatformState.Start) != MovablePlatformState.Start)
        {
            throw new InvalidDataException($"{platform.Path} does not set out from its start by itself as the raid begins");
        }

        double seconds = DoorPartReader.MoveSeconds(sources, platform.Package, platform.Export, MovableLiftClasses.Animation)
            ?? throw new InvalidDataException($"{platform.Path} does not move");
        return new PassivePlatform(platform.Package.Name, platform.Export.Name, seconds);
    }

    private EmperorRelay Relay(ExportRef relay, ExportRef[] counts, ExportRef[] shows)
    {
        int required = sources.Members(Signal(relay), C.InitialRequiredProperty).Get(C.InitialRequiredProperty, 0);
        double delay = Propagator(relay) is { } propagator && sources.Has(propagator, M.Delay) ? sources.Members(propagator, M.Delay).Get(M.Delay, 0.0) : 0;
        return required > 0 && required <= counts.Length && delay >= 0
            ? new EmperorRelay(relay.Export.Name, PowerStationReader.BlueprintPath(relay.Package, relay.Export.Class), [.. counts.Select(point => point.Export.Name)], required, delay,
                [.. shows.Select(point => point.Export.Name)])
            : throw new InvalidDataException($"{relay.Path} waits for {required} of {counts.Length} weak points");
    }

    // The relay that shows all of some weak points, and nothing else.
    private ExportRef ShownBy(ExportRef[] points)
    {
        HashSet<string> names = [.. points.Select(point => point.Export.Name)];
        ExportRef[] relays =
        [
            .. PlacedActors.Actors(points[0].Package).Select(actor => new ExportRef(points[0].Package, actor))
                .Where(actor => IsRelay(actor) && names.SetEquals(Targets(actor).Select(target => target.Export.Name))),
        ];
        return relays is [var only] ? only : throw new InvalidDataException($"{points[0].Path} is not shown by exactly one relay");
    }

    // The weak points a relay counts.
    private ExportRef[] Counts(ExportRef relay)
    {
        ExportRef[] triggers =
        [
            .. sources.Members(Signal(relay), M.Triggers).Get<object[]>(M.Triggers, []).Cast<ObjectReference>()
                .Select(reference => sources.Packages.Reference(relay.Package, reference.Value) ?? throw new InvalidDataException($"{relay.Path} has a trigger that is not there")),
        ];
        ExportRef[] counts = triggers is [var trigger] && trigger.Export.Class == s_healthTrigger
            ? [.. sources.Members(trigger, C.SourcesProperty).Get<object[]>(C.SourcesProperty, []).Cast<SoftObjectPath>().Select(_placed.Placed)]
            : [];
        return counts.Length > 0 && counts.All(point => point.Package == relay.Package && PoweredActors.Is(point.Package, point.Export.Class, M.WeakPointBlueprints))
            ? counts
            : throw new InvalidDataException($"{relay.Path} does not count weak points alone");
    }

    private EmperorWeakPoint WeakPoint(ExportRef point) => new(
        point.Export.Name,
        DecimalRounding.Round(scenes.WorldTransform(point.Package, PoweredActors.Component(point.Package, point.Export, M.WeakPointMesh).Export).Translation, LocationDigits),
        sources.Members(PoweredActors.Component(point.Package, point.Export, M.WeakPointHealth), M.MaxHealth).Get(M.MaxHealth, M.DefaultMaxHealth),
        sources.Flags(point, [M.StartsExposed]).GetValueOrDefault(M.StartsExposed));

    private ExportRef[] Targets(ExportRef actor) => Propagator(actor) is { } propagator && sources.Has(propagator, C.TargetsProperty)
        ? [.. sources.Members(propagator, C.TargetsProperty).Get<object[]>(C.TargetsProperty, []).Cast<SoftObjectPath>().Where(path => !path.IsNull).Select(_placed.Placed)]
        : [];

    private ExportRef? Propagator(ExportRef actor)
    {
        ExportRef signal = Signal(actor);
        return sources.Members(signal, C.PropagatorProperty).Get(C.PropagatorProperty, default(ObjectReference)) is { IsNull: false } reference
            ? sources.Packages.Reference(actor.Package, reference.Value)
            : null;
    }

    private static ExportRef Signal(ExportRef actor) => PoweredActors.Component(actor.Package, actor.Export, C.SignalComponent);
}
