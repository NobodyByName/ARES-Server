using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads what the extraction points of one kind share (<see cref="ExtractionPointModel"/>) from their Blueprint: the buttons
/// and the zone trigger, the settings asset it names (which must store nothing over its class defaults; the hold times are
/// those of <see cref="ExtractionDefaults"/>), the lengths of its animations and the class defaults the server needs.
/// </summary>
internal static class ExtractionModelReader
{
    /// <summary>What the extraction points of class <paramref name="type"/> share.</summary>
    /// <exception cref="InvalidDataException">The Blueprint or an asset it names does not decode as expected.</exception>
    public static ExtractionPointModel Read(MapRuleSources sources, SceneResolver scenes, ExtractionPointClass type)
    {
        string archetype = type.Blueprint.Archetype[(type.Blueprint.Archetype.LastIndexOf('.') + 1)..];
        ExportRef classDefault = sources.Export(type.Package, "." + archetype);
        (Vector3D halfExtent, Vector3D location, Rotator rotation) = Zone(scenes, Component(ExtractionMembers.ExtractionZoneTrigger));
        ExtractionFan? fan = type.Kind is ExtractionPointKind.FanVertical or ExtractionPointKind.FanHorizontal
            ? new ExtractionFan(ExtractionDefaults.FanBrakeDelaySeconds, Seconds(ExtractionMembers.FanStartAnimation), Seconds(ExtractionMembers.FanLoopAnimation),
                Seconds(ExtractionMembers.FanStopAnimation))
            : null;
        return new ExtractionPointModel(
            type.Kind,
            type.ExtractionType,
            SettingsAsset(sources, classDefault),
            new ExtractionSettings(ExtractionDefaults.SummonHoldSeconds, ExtractionDefaults.ExtractionHoldSeconds),
            halfExtent,
            location,
            rotation,
            StandardInteractionDefaults.NoHoldStartedTime,
            ExtractionDefaults.NoExtractionStartedTime,
            Seconds(type.ClosingAnimation),
            type.Kind == ExtractionPointKind.Metro ? MetroArrivalSeconds(sources, classDefault) + Seconds(ExtractionMembers.MetroArrivalAnimation)
                : fan is not null ? fan.BrakeDelaySeconds + fan.StopSeconds
                : 0,
            fan,
            [.. type.Buttons.Select(button => Button(sources, Component(button.Component), button))]);

        ExportRef Component(string name) => sources.Export(type.Package, $".{archetype}:{name}");

        double Seconds(string animation) => SequenceLengthReader.Seconds(sources, Component(animation));
    }

    private static string SettingsAsset(MapRuleSources sources, ExportRef classDefault)
    {
        ExportRef settings = sources.Asset(classDefault, ExtractionMembers.SettingsDataAsset);
        if (UnversionedHeader.Read(settings.Package.Data, CookedPackage.StartOf(settings.Export)).Members.Count != 0)
        {
            throw new InvalidDataException($"{settings.Path} overrides its script defaults");
        }

        (_, string settingsClass) = sources.ScriptClassOf(settings.Package, settings.Export.Class, settings.Path);
        return settingsClass == ExtractionDefaults.SettingsClass
            ? settings.Package.Name
            : throw new InvalidDataException($"{settings.Path} is a {settingsClass}, not a {ExtractionDefaults.SettingsClass}");
    }

    /// <summary>Seconds from the call until the train starts to arrive.</summary>
    private static double MetroArrivalSeconds(MapRuleSources sources, ExportRef classDefault) =>
        sources.Members(classDefault, ExtractionMembers.MetroArrivalDelay).Get(ExtractionMembers.MetroArrivalDelay, ExtractionDefaults.MetroArrivalDelaySeconds);

    /// <summary>The zone trigger's box, relative to the extraction point.</summary>
    private static (Vector3D HalfExtent, Vector3D Location, Rotator Rotation) Zone(SceneResolver scenes, ExportRef zone)
    {
        SceneMembers scene = scenes.Scene(zone.Package, zone.Export);
        if (scene is not { Location: { } location, Parent: { } parent } || parent <= 0 || parent > zone.Package.Exports.Count
            || scenes.Scene(zone.Package, zone.Package.Exports[parent - 1]) is not { Location: null, Rotation: null, Scale: null, Parent: null or 0 })
        {
            throw new InvalidDataException($"{zone.Path}: the zone trigger template sets no location, or is not attached to the root component");
        }

        Vector3D extent = BoxExtent(zone);
        Vector3D scale = scene.Scale ?? Vector3D.One;
        Rotator rotation = scene.Rotation ?? default;
        return (new Vector3D(extent.X * Math.Abs(scale.X), extent.Y * Math.Abs(scale.Y), extent.Z * Math.Abs(scale.Z)),
            new Vector3D(location.X + 0.0, location.Y + 0.0, location.Z + 0.0),
            new Rotator(rotation.Pitch + 0.0, rotation.Yaw + 0.0, rotation.Roll + 0.0));
    }

    /// <summary>The box extent a zone trigger template stores first (<see cref="BoxComponentMembers.BoxExtent"/>).</summary>
    private static Vector3D BoxExtent(ExportRef zone)
    {
        UnversionedHeader header = UnversionedHeader.Read(zone.Package.Data, CookedPackage.StartOf(zone.Export));
        return header.Members is [{ Index: BoxComponentMembers.BoxExtent, IsNonZero: true }, ..]
            ? zone.Package.ReadVector(header.ValuesOffset)
            : throw new InvalidDataException($"{zone.Path}: the zone trigger template sets no box extent");
    }

    /// <summary>A button, with the interaction settings of the Blueprint's template over its class defaults.</summary>
    private static ExtractionButton Button(MapRuleSources sources, ExportRef template, ExtractionButtonClass button)
    {
        (string classPath, _) = sources.ScriptClassOf(template.Package, template.Export.Class, template.Path);
        if (button.Role == ExtractionButtonRole.Repair)
        {
            return new ExtractionButton(button.Component, button.Role, classPath, null, 0.0, 0.0, null);
        }

        PropertyBag settings = sources.Members(template,
            ExtractionMembers.InteractionType, ExtractionMembers.HoldDuration, ExtractionMembers.AlignmentTime, ExtractionMembers.AnimationContainer);
        StandardInteractionType type = (StandardInteractionType)settings.Get(ExtractionMembers.InteractionType, (byte)StandardInteractionDefaults.InteractionType);
        double hold = settings.Contains(ExtractionMembers.HoldDuration)
            ? LootNumbers.Single(settings.Get<float>(ExtractionMembers.HoldDuration))
            : StandardInteractionDefaults.HoldSeconds;
        double alignment = settings.Contains(ExtractionMembers.AlignmentTime)
            ? LootNumbers.Single(settings.Get<float>(ExtractionMembers.AlignmentTime))
            : button.AlignmentSeconds ?? InteractionMovementParameters.DefaultAlignmentSeconds;
        string? container = settings.Get(ExtractionMembers.AnimationContainer, default(ObjectReference)) is { IsNull: false } reference
            ? (sources.Packages.Reference(template.Package, reference.Value) ?? throw new InvalidDataException($"{template.Path}: the animation container is a script object")).Package.Name
            : null;
        return new ExtractionButton(button.Component, button.Role, classPath, type, hold, alignment, container);
    }
}
