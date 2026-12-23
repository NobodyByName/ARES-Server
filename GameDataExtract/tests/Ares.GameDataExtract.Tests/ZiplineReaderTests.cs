using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.World;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;
using static Ares.GameDataExtract.Tests.PropertyBlocks;
using static Ares.GameDataExtract.Tests.SyntheticLevels;

namespace Ares.GameDataExtract.Tests;

/// <summary>Placed ziplines and launchers read from made-up level packages.</summary>
public sealed class ZiplineReaderTests
{
    private const string MapPath = "/Game/Synthetic/Maps/Test";
    private const string OtherBlueprint = "/Game/Synthetic/BP_Other";
    private const int Actor = FirstExport;

    [Fact]
    public void A_line_of_the_persistent_level_is_read_with_any_rotation()
    {
        ZiplinePlacement line = Assert.Single(Read(ZiplineClasses.LineBlueprintPackage, ZiplineClasses.LineComponents, Line()).Lines);

        Assert.Equal((MapPath, "Zipline_1"), (line.Cell, line.Actor));
        Assert.Equal((new Vector3D(1, 2, 3), new Rotator(4, 275, -6), new Vector3D(0, 0, -900)), (line.Location, line.Rotation, line.EndAttachPosition));
        Assert.Empty(line.ExitPoints);
    }

    [Fact]
    public void A_launcher_with_a_locked_anchor_is_read()
    {
        ActivatableZiplinePlacement launcher = Assert.Single(Read(ZiplineClasses.LauncherBlueprintPackage, ZiplineClasses.LauncherComponents, Launcher()).Launchers);

        Assert.Equal((new Vector3D(1, 2, 3), new Vector3D(0, 50, 1200)), (launcher.Location, launcher.AnchorLocation));
        Assert.True(launcher.StartDeployed);
        Assert.False(launcher.TwoSideActivation);
    }

    [Fact]
    public void A_line_and_a_launcher_have_the_data_layer_of_their_cell()
    {
        const string Layer = "DataLayer_A";

        Assert.Equal(Layer, Assert.Single(Read(ZiplineClasses.LineBlueprintPackage, ZiplineClasses.LineComponents, Line(), Layer).Lines).DataLayer);
        Assert.Equal(Layer, Assert.Single(Read(ZiplineClasses.LauncherBlueprintPackage, ZiplineClasses.LauncherComponents, Launcher(), Layer).Launchers).DataLayer);
        Assert.Null(Assert.Single(Read(ZiplineClasses.LineBlueprintPackage, ZiplineClasses.LineComponents, Line()).Lines).DataLayer);
    }

    [Fact]
    public void Another_class_with_a_ziplines_components_and_a_zipline_without_them_are_rejected()
    {
        Assert.Throws<InvalidDataException>(() => Read(OtherBlueprint, ZiplineClasses.LineComponents, Line()));
        Assert.Throws<InvalidDataException>(() => Read(OtherBlueprint, ZiplineClasses.LauncherComponents, Launcher()));
        Assert.Throws<InvalidDataException>(() => Read(ZiplineClasses.LineBlueprintPackage, [ZiplineClasses.DefaultSceneRoot], Line()));
        Assert.Throws<InvalidDataException>(() => Read(ZiplineClasses.LauncherBlueprintPackage, [ZiplineClasses.DefaultSceneRoot], Launcher()));
        (ImmutableArray<ZiplinePlacement> lines, ImmutableArray<ActivatableZiplinePlacement> launchers) = Read(OtherBlueprint, [ZiplineClasses.DefaultSceneRoot], []);
        Assert.Empty(lines);
        Assert.Empty(launchers);
    }

    /// <summary>The ziplines of a level, of the data layers <paramref name="layers"/>, that places one actor of the class of <paramref name="blueprint"/>.</summary>
    private static (ImmutableArray<ZiplinePlacement> Lines, ImmutableArray<ActivatableZiplinePlacement> Launchers) Read(
        string blueprint, IReadOnlyList<string> components, byte[] actor, params string[] layers)
    {
        CookedPackage level = CookedPackage.Parse(SyntheticArchives.Package(MapPath,
            [
                .. WorldAndLevel,
                ("Zipline_1", PersistentLevel, Import(0), 0, actor),
                .. components.Select(name => (name, PackageObjectIndex.FromExport(Actor), PackageObjectIndex.FromScriptPath(SceneComponentMembers.ClassPath), 0UL,
                    SceneBlock(SceneComponentMembers.ScenePart, Vector(1, 2, 3), Vector(4, 275, -6)))),
            ],
            importedPackages: [blueprint],
            importedHashes: [1]));
        CookedPackage type = CookedPackage.Parse(SyntheticArchives.Package(blueprint,
            [($"{blueprint[(blueprint.LastIndexOf('/') + 1)..]}_C", PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath("/Script/Engine.BlueprintGeneratedClass"), 1, [])]));
        ZiplineReader reader = new(new PackageCache(path => path == blueprint ? type : path == MapPath ? level : null, _ => null));
        reader.ReadCell(new MapCell(MapPath, [.. layers]), level);
        return reader.Build();
    }

    private static byte[] Line() =>
    [
        .. Header(PlaceableZiplineMembers.DefaultSceneRoot, PlaceableZiplineMembers.EndAttachPosition, PlaceableZiplineMembers.AttachInteraction, PlaceableZiplineMembers.RootComponent),
        .. Component(ZiplineClasses.LineComponents, ZiplineClasses.DefaultSceneRoot),
        .. Vector(0, 0, -900),
        .. Component(ZiplineClasses.LineComponents, ZiplineClasses.AttachInteraction),
        .. Component(ZiplineClasses.LineComponents, ZiplineClasses.DefaultSceneRoot),
        .. ActorTrailer("BP_PlaceableZipline"),
    ];

    private static byte[] Launcher() =>
    [
        .. Header(ActivatableZiplineMembers.StartDeployed, ActivatableZiplineMembers.ActivationInteraction, ActivatableZiplineMembers.AnchorLocation,
            ActivatableZiplineMembers.LockAnchorLocation, ActivatableZiplineMembers.DefaultSceneRoot, ActivatableZiplineMembers.RootComponent),
        1,
        .. Component(ZiplineClasses.LauncherComponents, ZiplineClasses.ActivationInteraction),
        .. Vector(0, 50, 1200),
        1,
        .. Component(ZiplineClasses.LauncherComponents, ZiplineClasses.DefaultSceneRoot),
        .. Component(ZiplineClasses.LauncherComponents, ZiplineClasses.DefaultSceneRoot),
        .. ActorTrailer("BP_ActivatableZipline"),
    ];

    /// <summary>The reference to the component <paramref name="name"/> of an actor with <paramref name="components"/>.</summary>
    private static byte[] Component(IReadOnlyList<string> components, string name) => ExportReference(Actor + 1 + components.ToList().IndexOf(name));
}
