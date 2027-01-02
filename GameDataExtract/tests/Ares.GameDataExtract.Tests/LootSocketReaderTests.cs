using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.World;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;
using static Ares.GameDataExtract.Tests.PropertyBlocks;
using static Ares.GameDataExtract.Tests.SyntheticLevels;

namespace Ares.GameDataExtract.Tests;

/// <summary>The loot sockets of a made-up map's instanced meshes.</summary>
public sealed class LootSocketReaderTests
{
    private const string MapPath = "/Game/Synthetic/Maps/Test";
    private const string CellPath = $"{MapPath}/_Generated_/CELL";
    private const string MeshPath = "/Game/Synthetic/SM_Booth";
    private const string MaterialPath = "/Game/Synthetic/MI_Red";
    private const string ContainerTag = "Socket.LootContainer.Electrical.Booth";
    private const string LooseTag = "Socket.Loot.Shelves.02";
    private const int Chain = HierarchicalInstancedStaticMeshComponentMembers.StaticMeshComponentChainStart;

    // Name map of the cell: the package path, the two exports of the level, then the three of the actor.
    private const int ProfileName = 6;

    [Fact]
    public void Every_instance_of_a_mesh_gives_its_sockets_as_a_prop_of_its_own()
    {
        (PackageCache packages, CookedPackage cell) = Map();
        LootSocketReader reader = new(new ComponentReader(packages), packages, MapPath);

        reader.ReadCell(new MapCell(CellPath, []), cell);
        (ImmutableArray<LootSocketMesh> meshes, ImmutableArray<LootSocket> sockets, ImmutableArray<LooseItemSocket> loose) = reader.Build();

        Assert.Equal($"{MeshPath}.SM_Booth", Assert.Single(meshes).Path);
        Assert.Equal(["Booths#0", "Booths#1"], sockets.Select(socket => socket.Component));
        Assert.All(sockets, socket => Assert.Equal(("Scatter_1", "Lid", ContainerTag), (socket.Actor, socket.Socket, socket.ContainerTag)));
        Assert.Equal([new Vector3D(11, 22, 83), new Vector3D(110, 20, 80)], sockets.Select(socket => socket.Location));
        Assert.All(sockets, socket => Assert.Equal([$"{MaterialPath}.MI_Red"], socket.OverrideMaterials));
        Assert.Equal([("Booths#0", LooseTag), ("Booths#1", LooseTag)], loose.Select(socket => (socket.Component, socket.Tag)));
        Assert.Equal([new Vector3D(11, 22, 43), new Vector3D(110, 20, 40)], loose.Select(socket => socket.Location));
    }

    /// <summary>
    /// A map whose only cell has an actor at (10, 20, 30) with two instances of a mesh, at (1, 2, 3) and (100, 0, 0) from it. The
    /// mesh has a container socket 50 cm and a loose item socket 10 cm above it.
    /// </summary>
    private static (PackageCache Packages, CookedPackage Cell) Map()
    {
        byte[] root = [.. Header(SceneComponentMembers.RelativeLocation), .. Vector(10, 20, 30), .. new byte[ComponentNativeData.HeadSize]];
        byte[] booths =
        [
            .. Header(Chain + StaticMeshComponentMembers.StaticMesh, Chain + StaticMeshComponentMembers.OverrideMaterials, Chain + StaticMeshComponentMembers.BodyInstance,
                Chain + StaticMeshComponentMembers.ScenePart + SceneComponentMembers.AttachParent),
            .. ImportReference(0),
            .. BitConverter.GetBytes(1), .. ImportReference(1),
            .. Header(BodyInstanceMembers.CollisionProfileName), .. Name(ProfileName),
            .. ExportReference(FirstExport + 1),
            .. BitConverter.GetBytes(InstancedStaticMeshComponentMembers.InstanceDataElementSize), .. BitConverter.GetBytes(2),
            .. Instance(1, 2, 3), .. Instance(100, 0, 0),
        ];
        CookedPackage cell = CookedPackage.Parse(SyntheticArchives.Package(CellPath,
            [
                .. WorldAndLevel,
                ("Scatter_1", PersistentLevel, PackageObjectIndex.FromScriptPath("/Script/Engine.Actor"), 0, []),
                ("Root", PackageObjectIndex.FromExport(FirstExport), PackageObjectIndex.FromScriptPath(SceneComponentMembers.ClassPath), 0, root),
                ("Booths", PackageObjectIndex.FromExport(FirstExport), PackageObjectIndex.FromScriptPath(HierarchicalInstancedStaticMeshComponentMembers.ClassPath), 0, booths),
            ],
            importedPackages: [MeshPath, MaterialPath],
            importedHashes: [1, 2],
            imports: [Import(0), Import(1, 1)],
            extraNames: ["BlockAll"]));

        // Name map: the package path, the three export names, then the names and tags of the sockets.
        CookedPackage mesh = CookedPackage.Parse(SyntheticArchives.Package(MeshPath,
            [
                ("SM_Booth", PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(CollisionObjectClasses.StaticMesh), 1,
                    [.. Header(StaticMeshMembers.StaticMaterials), .. BitConverter.GetBytes(1), .. Header(StaticMaterialMembers.MaterialSlotName), .. Name(0)]),
                ("Socket_0", PackageObjectIndex.FromExport(0), PackageObjectIndex.FromScriptPath(StaticMeshSocketMembers.GameplayTagSocketClassPath), 0, Socket(4, 5, 50)),
                ("Socket_1", PackageObjectIndex.FromExport(0), PackageObjectIndex.FromScriptPath(StaticMeshSocketMembers.GameplayTagSocketClassPath), 0, Socket(6, 7, 10)),
            ],
            extraNames: ["Lid", ContainerTag, "Shelf", LooseTag]));
        CookedPackage material = CookedPackage.Parse(SyntheticArchives.Package(MaterialPath,
            [("MI_Red", PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath("/Script/Engine.MaterialInstanceConstant"), 2, [])]));
        return (new PackageCache(path => path switch
        {
            CellPath => cell,
            MeshPath => mesh,
            MaterialPath => material,
            _ => null,
        }, _ => null), cell);
    }

    private static byte[] Instance(double x, double y, double z) =>
    [
        .. Vector(1, 0, 0), .. BitConverter.GetBytes(0.0), .. Vector(0, 1, 0), .. BitConverter.GetBytes(0.0), .. Vector(0, 0, 1), .. BitConverter.GetBytes(0.0),
        .. Vector(x, y, z), .. BitConverter.GetBytes(1.0),
    ];

    private static byte[] Socket(int name, int tag, double height) =>
    [
        .. Header(StaticMeshSocketMembers.GameplayTags, 1 + StaticMeshSocketMembers.SocketName, 1 + StaticMeshSocketMembers.RelativeLocation),
        .. BitConverter.GetBytes(1), .. Name(tag), .. Name(name), .. Vector(0, 0, height), .. new byte[StaticMeshSocketMembers.NativeDataSize],
    ];
}
