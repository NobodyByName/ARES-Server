using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.GameDataExtract.World;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Scripts;
using Ares.Structs.Game.World;
using M = Ares.Structs.Game.World.DoorAnimationMembers;
using static Ares.GameDataExtract.Tests.PropertyBlocks;
using static Ares.GameDataExtract.Tests.SyntheticLevels;

namespace Ares.GameDataExtract.Tests;

/// <summary>Lifts and non-bridge moving platforms read from made-up level cells.</summary>
public sealed class MovableLiftReaderTests
{
    private const string CellPath = "/Game/Synthetic/Maps/Test/_Generated_/CELL";
    private const string AnimationClass = "/Script/Angelscript.SimpleAnimationSequenceComponent";
    private const string SwitchPowerClass = "/Script/Angelscript.PowerComponent";
    private const string LiftActor = "BP_MovablePlatform_MastLift_C_1";
    private const string SwitchActor = "BP_PowerSwitch_C_1";
    private const string LiftMesh = "Mesh";
    private const string CurveName = "Curve";

    private static readonly string[] s_scripts =
    [
        "/Script/Angelscript.MovablePlatform",
        DoorClasses.InteractionClass,
        SceneComponentMembers.ClassPath,
        AnimationClass,
        AnimationClass.Replace(".", ".Default__", StringComparison.Ordinal),
        SwitchPowerClass,
        SwitchPowerClass.Replace(".", ".Default__", StringComparison.Ordinal),
    ];

    [Fact]
    public void Build_returns_empty_when_a_level_has_no_lifts_or_switches()
    {
        CookedPackage level = CookedPackage.Parse(SyntheticArchives.Package(CellPath, WorldAndLevel));
        ImmutableArray<LiftGroup> groups = Read(level);

        Assert.Empty(groups);
    }

    [Fact]
    public void Build_ignores_a_lift_without_a_switch()
    {
        CookedPackage level = Level(includeSwitch: false);
        ImmutableArray<LiftGroup> groups = Read(level);

        Assert.Empty(groups);
    }

    [Fact]
    public void ReadLevel_and_Build_group_a_switch_with_the_lift_it_powers()
    {
        CookedPackage level = Level(includeSwitch: true, startState: MovablePlatformState.End);
        ImmutableArray<LiftGroup> groups = Read(level, dataLayer: "DL_Mast");

        LiftGroup group = Assert.Single(groups);
        Assert.Equal("DL_Mast", group.DataLayer);
        Assert.Equal(MovablePlatformState.End, group.StartState);
        Assert.Equal(2.5, group.MoveSeconds, 6);
        Assert.Equal([new MovableLift(CellPath, LiftActor)], group.Lifts);

        PowerSwitchPlacement sw = Assert.Single(group.Switches);
        Assert.Equal((CellPath, SwitchActor), (sw.Cell, sw.Actor));
        Assert.Equal(new Vector3D(100, 200, 300), sw.InteractionLocation);
    }

    private static ImmutableArray<LiftGroup> Read(CookedPackage level, string? dataLayer = null)
    {
        PackageObjectIndex movablePlatform = PackageObjectIndex.FromScriptPath("/Script/Angelscript.MovablePlatform");
        CookedPackage liftBlueprint = CookedPackage.Parse(SyntheticArchives.Package(
            MovableLiftClasses.Lifts[0],
            [("BP_MovablePlatform_MastLift_C", PackageObjectIndex.Null, PackageObjectIndex.Null, 1UL, [.. ImportReference(0), .. BitConverter.GetBytes(0), .. BitConverter.GetBytes(0)])],
            imports: [movablePlatform],
            supers: new Dictionary<int, PackageObjectIndex> { [0] = movablePlatform }));
        PackageCache packages = new(
            path => path == level.Name ? level : path == liftBlueprint.Name ? liftBlueprint : null,
            s_scripts.ToDictionary(PackageObjectIndex.FromScriptPath).GetValueOrDefault);
        MapRuleSources sources = new(packages, ScriptLayouts.Current);
        SceneResolver scenes = new ComponentReader(packages).Scenes;
        MovableLiftReader reader = new(sources, scenes);
        reader.ReadLevel(new MapCell(CellPath, dataLayer is null ? [] : [dataLayer]), level);
        return reader.Build();
    }

    private static CookedPackage Level(bool includeSwitch, MovablePlatformState startState = MovablePlatformState.Start)
    {
        int liftIndex = FirstExport;
        int meshIndex = liftIndex + 1;
        int animIndex = liftIndex + 2;
        int curveIndex = liftIndex + 3;
        int switchIndex = liftIndex + 4;
        int interactionIndex = liftIndex + 5;
        int powerIndex = liftIndex + 6;

        byte[] liftProps = startState == MovablePlatformState.Start
            ? []
            : [.. Header(LiftStartStateIndex()), (byte)startState];

        string[] exportNames = includeSwitch
            ? ["World", "PersistentLevel", LiftActor, LiftMesh, MovableLiftClasses.Animation, CurveName, SwitchActor, PowerCircuitClasses.InteractionComponent, PowerCircuitClasses.SwitchPower]
            : ["World", "PersistentLevel", LiftActor, LiftMesh, MovableLiftClasses.Animation, CurveName];

        int curveNameIndex = Array.IndexOf(exportNames, CurveName) + 1;
        int meshNameIndex = Array.IndexOf(exportNames, LiftMesh) + 1;

        List<(string Name, PackageObjectIndex Outer, PackageObjectIndex Class, ulong PublicHash, byte[] Payload)> exports =
        [
            .. WorldAndLevel,
            (LiftActor, PersistentLevel, Import(0), 0, liftProps),
            (LiftMesh, PackageObjectIndex.FromExport(liftIndex), PackageObjectIndex.FromScriptPath(SceneComponentMembers.ClassPath), 0, SceneBlock(0, Vector(0, 0, 0), rotation: Vector(0, 0, 0))),
            (MovableLiftClasses.Animation, PackageObjectIndex.FromExport(liftIndex), PackageObjectIndex.FromScriptPath(AnimationClass), 0, Animation(Track(meshNameIndex, curveIndex))),
            (CurveName, PackageObjectIndex.Null, PackageObjectIndex.Null, 0, Curves(2.5f)),
        ];

        Dictionary<int, PackageObjectIndex> templates = new()
        {
            [animIndex] = PackageObjectIndex.FromScriptPath(AnimationClass.Replace(".", ".Default__", StringComparison.Ordinal)),
        };

        if (includeSwitch)
        {
            int interactionScene = ScriptLayouts.Current.ReflectedChain("UStandardInteractionComponent", out _).Count + SceneComponentMembers.ScenePart;
            byte[] powerPayload =
            [
                .. Header(PowerIndex()),
                .. BitConverter.GetBytes(1),
                .. ExportReference(liftIndex),
            ];
            exports.Add((SwitchActor, PersistentLevel, Import(1), 0, []));
            exports.Add((PowerCircuitClasses.InteractionComponent, PackageObjectIndex.FromExport(switchIndex), PackageObjectIndex.FromScriptPath(DoorClasses.InteractionClass), 0, SceneBlock(interactionScene, Vector(100, 200, 300), rotation: Vector(0, 0, 0))));
            exports.Add((PowerCircuitClasses.SwitchPower, PackageObjectIndex.FromExport(switchIndex), PackageObjectIndex.FromScriptPath(SwitchPowerClass), 0, powerPayload));
            templates[powerIndex] = PackageObjectIndex.FromScriptPath(SwitchPowerClass.Replace(".", ".Default__", StringComparison.Ordinal));
        }

        string[] importedPackages = includeSwitch
            ? [MovableLiftClasses.Lifts[0], MovableLiftClasses.Switches[0]]
            : [MovableLiftClasses.Lifts[0]];
        ulong[] importedHashes = includeSwitch ? [1UL, 2UL] : [1UL];

        _ = curveNameIndex;
        return CookedPackage.Parse(SyntheticArchives.Package(
            CellPath,
            [.. exports],
            importedPackages: importedPackages,
            importedHashes: importedHashes,
            templates: templates));
    }

    private static int LiftStartStateIndex() =>
        ScriptLayouts.Current.ReflectedChain("AMovablePlatform", out _)
            .ToList()
            .FindIndex(member => member.Name == MovableLiftClasses.StartState);

    private static int PowerIndex() =>
        ScriptLayouts.Current.ReflectedChain("UPowerComponent", out _)
            .ToList()
            .FindIndex(member => member.Name == HiddenBunkerClasses.Powers);

    private static byte[] Animation(byte[] track)
    {
        ScriptTypeSchemas schemas = ScriptLayouts.Current.Schemas(new Dictionary<string, StructSchema>(StringComparer.Ordinal)
        {
            [LootContainerBlueprintMembers.ComponentSelectionStruct] = LootContainerBlueprintMembers.ComponentSelection,
        });
        return [.. Header(SchemaPrefix.IndexOf(schemas.ForPath(AnimationClass)!, M.Tracks)), .. BitConverter.GetBytes(1), .. track, 0, 0, 0, 0];
    }

    private static byte[] Track(int meshNameIndex, int curveIndex)
    {
        string[] members = [.. ScriptTypes.ByName["FSimpleAnimationSequenceTrack"].Members.Select(member => member.Name)];
        (string Member, byte[] Value)[] stored =
        [
            (M.IdentifiedBy, [M.ByPicker]),
            (M.Picker, [.. Header(1), .. Name(meshNameIndex)]),
            (M.Curve, ExportReference(curveIndex)),
            (M.Mode, [M.Replaces]),
        ];
        return [.. Header([.. stored.Select(member => Array.IndexOf(members, member.Member))]), .. stored.SelectMany(member => member.Value)];
    }

    private static byte[] Curves(float durationSeconds) =>
        [.. Header(0), .. Curve(durationSeconds), .. new byte[AnimationFormats.TranslateRotateCurveTrailer]];

    private static byte[] Curve(float durationSeconds) =>
        [.. Header(0), .. BitConverter.GetBytes(2), .. Key(0, 0), .. Key(durationSeconds, 100)];

    private static byte[] Key(float time, float value) =>
        [0, 0, 0, .. AnimationReaderTests.Floats(time, value, 0f, 0f, 0f, 0f)];
}
