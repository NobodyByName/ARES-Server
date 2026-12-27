using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Scripts;
using Ares.GameDataExtract.World;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;
using static Ares.GameDataExtract.Tests.PropertyBlocks;
using static Ares.GameDataExtract.Tests.SyntheticLevels;

namespace Ares.GameDataExtract.Tests;

/// <summary>The areas quests refer to, read from a made-up cell.</summary>
public sealed class QuestPlaceReaderTests
{
    private const string CellPath = "/Game/Synthetic/Maps/Test/_Generated_/CELL";
    private const string TriggerBoxClass = "/Script/Engine.TriggerBox";
    private const string Area = "DA_QuestArea_Yard";
    private const string AssetPath = "/Game/Synthetic/" + Area;

    private static readonly int s_quests = ScriptLayouts.Current.ReflectedChain("UWorldQuestComponent", out _)
        .Index().Single(member => member.Item.Name == InteractQuestMembers.Quests).Index;

    private static readonly byte[] s_asOneArea = [.. Header(s_quests), .. BitConverter.GetBytes(1), .. ImportReference(0)];

    [Fact]
    public void A_box_is_read_with_its_shape()
    {
        QuestArea area = Assert.Single(Read(TriggerBoxClass, s_asOneArea));

        Assert.Equal((CellPath, "Yard"), (area.Cell, area.Actor));
        Assert.Equal([Area], area.Quests);
        LootVolumePlane[] planes = [.. Assert.Single(area.Hulls!).Planes];
        Assert.Equal(6, planes.Length);

        // 30 by 20 by 10 to each side of (100, 200, 300).
        Assert.Equal([-290, -180, -70, 130, 220, 310], planes.Select(plane => Math.Round(plane.Distance, 3)).Order());
    }

    [Fact]
    public void A_point_of_interest_keeps_the_shape_it_has_as_one() =>
        Assert.Null(Assert.Single(Read(QuestPlaceMembers.PointOfInterestClassPath, s_asOneArea)).Hulls);

    [Fact]
    public void A_volume_that_counts_for_nothing_is_none() => Assert.Empty(Read(TriggerBoxClass, Header()));

    private static IReadOnlyList<QuestArea> Read(string actorClass, byte[] quests)
    {
        PackageObjectIndex actor = PackageObjectIndex.FromExport(FirstExport);
        PackageObjectIndex boxDefaults = PackageObjectIndex.FromScriptPath(BoxComponentMembers.DefaultObject);
        const int Scene = BoxComponentMembers.ScenePart;
        byte[] box =
        [
            .. Header(BoxComponentMembers.BoxExtent, Scene + SceneComponentMembers.RelativeLocation), .. Vector(30, 20, 10), .. Vector(100, 200, 300),
            .. new byte[ComponentNativeData.HeadSize],
        ];
        CookedPackage cell = CookedPackage.Parse(SyntheticArchives.Package(CellPath,
            [
                .. WorldAndLevel,
                ("Yard", PersistentLevel, PackageObjectIndex.FromScriptPath(actorClass), 0, []),
                ("CollisionComp", actor, PackageObjectIndex.FromScriptPath(BoxComponentMembers.ClassPath), 0, box),
                ("WorldQuestComponent", actor, PackageObjectIndex.FromScriptPath(QuestPlaceMembers.AreaClassPath), 0, quests),
            ],
            importedPackages: [AssetPath],
            importedHashes: [1],
            imports: [Import(0)],
            templates: new Dictionary<int, PackageObjectIndex> { [FirstExport + 1] = boxDefaults }));
        CookedPackage asset = CookedPackage.Parse(SyntheticArchives.Package(AssetPath,
            [(Area, PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(QuestPlaceMembers.AreaTargetClassPath), 1, Header())]));
        Dictionary<PackageObjectIndex, string> scripts = new[] { actorClass, QuestPlaceMembers.AreaClassPath, QuestPlaceMembers.AreaTargetClassPath, BoxComponentMembers.ClassPath }
            .Append(BoxComponentMembers.DefaultObject).ToDictionary(PackageObjectIndex.FromScriptPath);
        PackageCache cache = new(path => path == AssetPath ? asset : null, scripts.GetValueOrDefault);
        QuestPlaceReader reader = new(new MapRuleSources(cache, ScriptLayouts.Current), new ComponentReader(cache));
        reader.ReadLevel(CellPath, cell);
        Assert.Empty(reader.PhotoTargets());
        return reader.Areas();
    }
}
