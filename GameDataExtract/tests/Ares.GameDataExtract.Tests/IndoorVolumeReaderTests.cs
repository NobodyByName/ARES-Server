using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.World;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;
using static Ares.GameDataExtract.Tests.PropertyBlocks;

namespace Ares.GameDataExtract.Tests;

/// <summary>The boxes that tell indoors from outdoors, read from made-up levels.</summary>
public sealed class IndoorVolumeReaderTests
{
    private const string Cell = "/Game/Map/_Generated_/Cell";
    private const string Layer = "DataLayer_Snow";
    private const int IndoorScene = BoxComponentMembers.ScenePart;
    private const int OverrideScene = IndoorVolumeClasses.OverrideMembers + BoxComponentMembers.ScenePart;

    private static readonly Rotator s_turned = new(0, 90, 0);

    [Fact]
    public void A_box_takes_its_size_from_its_scale_over_the_small_default()
    {
        byte[] scaled =
        [
            .. Header(IndoorScene + SceneComponentMembers.RelativeLocation, IndoorScene + SceneComponentMembers.RelativeRotation, IndoorScene + SceneComponentMembers.RelativeScale3D),
            .. Vector(100, 200, 300), .. Vector(0, 90, 0), .. Vector(20, -10, 6), .. new byte[ComponentNativeData.HeadSize],
        ];

        IndoorVolumePlacement volume = Assert.Single(Read([], ("House_1", IndoorVolumeClasses.Indoor, scaled)));

        Assert.Equal(new IndoorVolumePlacement(Cell, "House_1", IndoorVolumeKind.Indoor, new Vector3D(100, 200, 300), s_turned, new Vector3D(10, 5, 3)), volume);
    }

    [Fact]
    public void An_override_box_is_of_a_cold_area_unless_it_says_otherwise()
    {
        const int Location = OverrideScene + SceneComponentMembers.RelativeLocation;
        byte[] place = [.. Vector(1, 2, 3), .. Vector(0, 90, 0), .. new byte[ComponentNativeData.HeadSize]];
        byte[] cold = [.. Header(IndoorVolumeClasses.OverrideMembers + BoxComponentMembers.BoxExtent, Location, Location + 1), .. Vector(30, 20, 10), .. place];

        // The first member, the bool, is listed as zero; the mask of zero members follows the fragments.
        byte[] warm =
        [
            .. Fragment(0, 1, zeroes: true), .. Fragment(0, 1), .. Fragment(0x7F, 0), .. Fragment(Location - 2 - 0x7F, 2, last: true), 1,
            .. Vector(30, 20, 10), .. place,
        ];

        ImmutableArray<IndoorVolumePlacement> volumes = Read([Layer], ("Yard_2", IndoorVolumeClasses.Override, warm), ("Yard_1", IndoorVolumeClasses.Override, cold));

        Assert.Equal([("Yard_1", IndoorVolumeKind.ColdOverride), ("Yard_2", IndoorVolumeKind.WarmOverride)], volumes.Select(volume => (volume.Actor, volume.Kind)));
        Assert.All(volumes, volume => Assert.Equal((new Vector3D(1, 2, 3), s_turned, new Vector3D(30, 20, 10), Layer),
            (volume.Center, volume.Rotation, volume.HalfExtent, volume.DataLayer)));
    }

    [Fact]
    public void Other_components_are_left_out() =>
        Assert.Empty(Read([], ("Box_1", BoxComponentMembers.ClassPath, SyntheticLevels.SceneBlock(IndoorScene, Vector(1, 2, 3), Vector(0, 0, 0)))));

    [Theory]
    [InlineData(IndoorVolumeClasses.Indoor, true)]
    [InlineData(IndoorVolumeClasses.Override, true)]
    [InlineData(BoxComponentMembers.ClassPath, false)]
    public void A_box_of_a_blueprint_class_is_refused(string script, bool refused)
    {
        // The component's class derives from another Blueprint class, which derives from the script class.
        const string Child = "/Game/BP_Child";
        const string Parent = "/Game/BP_Parent";
        PackageObjectIndex blueprint = PackageObjectIndex.FromScriptPath("/Script/Engine.BlueprintGeneratedClass");
        CookedPackage parent = CookedPackage.Parse(SyntheticArchives.Package(Parent, [("BP_Parent_C", PackageObjectIndex.Null, blueprint, 1, [])],
            supers: new Dictionary<int, PackageObjectIndex> { [0] = PackageObjectIndex.FromScriptPath(script) }));
        CookedPackage child = CookedPackage.Parse(SyntheticArchives.Package(Child, [("BP_Child_C", PackageObjectIndex.Null, blueprint, 1, [])],
            importedPackages: [Parent], importedHashes: [1], supers: new Dictionary<int, PackageObjectIndex> { [0] = SyntheticLevels.Import(0) }));
        CookedPackage level = CookedPackage.Parse(SyntheticArchives.Package(Cell,
            [
                .. SyntheticLevels.WorldAndLevel,
                ("House_1", SyntheticLevels.PersistentLevel, PackageObjectIndex.FromScriptPath("/Script/Engine.Actor"), 0, []),
                ("Box", PackageObjectIndex.FromExport(SyntheticLevels.FirstExport), SyntheticLevels.Import(0), 0, []),
            ],
            importedPackages: [Child], importedHashes: [1]));
        IndoorVolumeReader reader = Reader(new PackageCache(path => path switch { Child => child, Parent => parent, _ => null }, _ => null));

        if (refused)
        {
            InvalidDataException error = Assert.Throws<InvalidDataException>(() => reader.ReadLevel(new MapCell(Cell, []), level));
            Assert.Contains("BP_Parent_C", error.Message, StringComparison.Ordinal);
        }
        else
        {
            reader.ReadLevel(new MapCell(Cell, []), level);
            Assert.Empty(reader.Build());
        }
    }

    // Reads a level that places actors with one component each.
    private static ImmutableArray<IndoorVolumePlacement> Read(ImmutableArray<string> layers, params (string Actor, string Component, byte[] Block)[] placed)
    {
        List<(string, PackageObjectIndex, PackageObjectIndex, ulong, byte[])> exports = [.. SyntheticLevels.WorldAndLevel];
        foreach ((string actor, string component, byte[] block) in placed)
        {
            PackageObjectIndex owner = PackageObjectIndex.FromExport(exports.Count);
            exports.Add((actor, SyntheticLevels.PersistentLevel, PackageObjectIndex.FromScriptPath("/Script/Engine.Actor"), 0, []));
            exports.Add(("Box", owner, PackageObjectIndex.FromScriptPath(component), 0, block));
        }

        IndoorVolumeReader reader = Reader(new PackageCache(_ => null, _ => null));
        reader.ReadLevel(new MapCell(Cell, layers), CookedPackage.Parse(SyntheticArchives.Package(Cell, exports)));
        return reader.Build();
    }

    private static IndoorVolumeReader Reader(PackageCache packages) => new(packages, new ComponentReader(packages));
}
