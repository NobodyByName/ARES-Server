using Ares.Host.Services.Persistence;
using Ares.Host.Services.Progression;

namespace Ares.Host.Tests;

public sealed class QuestAreaTests
{
    private static readonly string[] s_expectedAreaIds =
    [
        "DA_QuestArea_POI_TheDam_OldBattleground",
        "DA_QuestArea_POI_TheDam_RedLakes",
        "DA_QuestArea_TheDam_Swamp",
        "DA_QuestArea_BuriedCity_MarketCorrection",
        "DA_QuestArea_BuriedCity_OldTown",
        "DA_QuestArea_POI_Spaceport",
        "DA_QuestArea_POI_Spaceport_InsideWalls",
        "DA_QuestArea_POI_Spaceport_LaunchTowers",
        "DA_QuestArea_Spaceport_HiddenBunker_Sphere",
        "DA_QuestArea_BlueGate",
        "DA_QuestArea_POI_BG_MantikorSiteEntrance",
        "DA_QuestArea_RivenTides_Beaches",
        "DA_QuestArea_RivenTides_Hotel",
        "DA_QuestArea_RT_POI_Wave_Breaker_Compound",
        "DA_QuestArea_FrozenTrails_IndustrialEastBank_GasStation",
        "DA_QuestArea_FrozenTrails_IndustrialEastBank_SubStation",
        "DA_QuestArea_FrozenTrails_NorthenTracks_ResearcherLodgings",
        "DA_QuestArea_FrozenTrails_Observatory",
        "DA_QuestArea_FrozenTrails_RadioTower",
        "DA_QuestArea_FrozenTrails_Railyard",
        "DA_QuestArea_FrozenTrails_Village_CentralStation",
        "DA_QuestArea_FrozenTrails_Village_OldTown",
        "DA_QuestArea_FrozenTrails_Village_Supermarket",
        "DA_QuestArea_StellaMontis_MedicalResearch",
        "DA_QuestArea_Harvester",
        "DA_QuestArea_POI_PracticeRange",
        "DA_QuestArea_LockedGate_TunnelInterior",
    ];

    [Fact]
    public void Catalog_contains_all_27_unreferenced_quest_areas_with_unique_ids_and_valid_map_groups()
    {
        Assert.Equal(27, QuestAreaCatalog.UnreferencedAreas.Count);
        Assert.Equal(s_expectedAreaIds, QuestAreaCatalog.UnreferencedAreas.Select(entry => entry.AreaId));
        Assert.Equal(27, QuestAreaCatalog.UnreferencedAreas.Select(entry => entry.AreaId).Distinct(StringComparer.Ordinal).Count());
        Assert.All(s_expectedAreaIds, id => Assert.True(QuestAreaCatalog.IsKnown(id)));
        Assert.False(QuestAreaCatalog.IsKnown("DA_QuestArea_DoesNotExist"));
        Assert.False(QuestAreaCatalog.IsKnown(null));

        Assert.Equal(3, QuestAreaCatalog.ForMapGroup(QuestAreaCatalog.DamBattlegrounds).Count);
        Assert.Equal(2, QuestAreaCatalog.ForMapGroup(QuestAreaCatalog.BuriedCity).Count);
        Assert.Equal(4, QuestAreaCatalog.ForMapGroup(QuestAreaCatalog.Spaceport).Count);
        Assert.Equal(2, QuestAreaCatalog.ForMapGroup(QuestAreaCatalog.BlueGate).Count);
        Assert.Equal(3, QuestAreaCatalog.ForMapGroup(QuestAreaCatalog.RivenTides).Count);
        Assert.Equal(9, QuestAreaCatalog.ForMapGroup(QuestAreaCatalog.PendolaPass).Count);
        Assert.Equal(1, QuestAreaCatalog.ForMapGroup(QuestAreaCatalog.StellaMontis).Count);
        Assert.Equal(3, QuestAreaCatalog.ForMapGroup(QuestAreaCatalog.AnyMapOrUnresolved).Count);

        QuestAreaEntry? observatory = QuestAreaCatalog.Find("DA_QuestArea_FrozenTrails_Observatory");
        Assert.NotNull(observatory);
        Assert.Equal(QuestAreaCatalog.PendolaPass, observatory.MapGroup);
        Assert.Equal("Frozen Trails Observatory", observatory.DisplayName);
        Assert.Null(QuestAreaCatalog.Find("unknown"));
    }

    [Fact]
    public void Service_rejects_unknown_area_ids_without_touching_database()
    {
        QuestAreaService service = new(null!, TimeProvider.System);
        ArgumentException error = Assert.Throws<ArgumentException>(() => service.RecordVisit(TestDatabase.UserId, "DA_QuestArea_Invented"));
        Assert.Equal("areaId", error.ParamName);
    }

    [Fact]
    public void Quest_area_visits_persist_increment_isolate_players_and_delete_with_account()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 17, 0, 0, TimeSpan.Zero));
        QuestAreaService service = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;
        const string Swamp = "DA_QuestArea_TheDam_Swamp";
        const string Harvester = "DA_QuestArea_Harvester";

        Assert.True(service.RecordVisit(First, Swamp, "Dam_Battlegrounds"));
        time.Advance(TimeSpan.FromMinutes(10));
        Assert.False(service.RecordVisit(First, Swamp, "Dam_Battlegrounds"));
        Assert.True(service.RecordVisit(First, Harvester));
        Assert.True(service.RecordVisit(Second, Swamp, "Dam_Battlegrounds"));

        Assert.True(service.HasVisited(First, Swamp));
        Assert.False(service.HasVisited(Second, Harvester));

        IReadOnlyList<QuestAreaVisitRecord> firstVisits = service.Visits(First);
        Assert.Equal([Swamp, Harvester], firstVisits.Select(record => record.AreaId));
        Assert.Equal(2, firstVisits[0].VisitCount);
        Assert.Equal("Dam_Battlegrounds", firstVisits[0].MapId);
        Assert.Equal(600, firstVisits[0].LastVisitedAt - firstVisits[0].FirstVisitedAt);
        Assert.Equal(1, firstVisits[1].VisitCount);
        Assert.Null(firstVisits[1].MapId);

        Assert.Equal(25, service.UnvisitedAreas(First).Count);
        Assert.Equal(2, service.UnvisitedAreas(First, QuestAreaCatalog.DamBattlegrounds).Count);

        database.Store.DeleteAccount(First);
        Assert.Empty(service.Visits(First));
        Assert.Single(service.Visits(Second));
    }

    private sealed class ManualTime(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan by) => now = now.Add(by);
    }
}
