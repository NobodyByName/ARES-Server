using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Cooked <c>DA_QuestArea_POI_*</c> entry from <c>next-batch-online-quests-25.json</c>.
/// Absent <c>Name</c> and <c>bLimitInteractionToQuestHavers</c> fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record OnlineQuestBatch25AreaDefinition(
    string Name,
    string DataAssetPath,
    string? DisplayName,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified catalog of all 25 cooked <c>DA_QuestArea_POI_*</c> assets in <c>next-batch-online-quests-25.json</c>
/// (21 <c>Online.Quest.Area.*</c>, 4 <c>Location.POI.*</c>).
/// Absent <c>Name</c> and <c>bLimitInteractionToQuestHavers</c> fields are explicitly <see langword="null"/>.
/// </summary>
public static class OnlineQuestsBatch25Catalog
{
    /// <summary>All 25 quest area definitions in batch 25.</summary>
    public static ImmutableArray<OnlineQuestBatch25AreaDefinition> QuestAreas { get; } =
    [
        new("DA_QuestArea_POI_Spaceport_OutsideWalls", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_OutsideWalls", null, null, "Online.Quest.Area.Spaceport.OutsideWalls", 564523224),
        new("DA_QuestArea_POI_Spaceport_SecurityCheckpoints", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_SecurityCheckpoints", null, null, "Online.Quest.Area.Spaceport.SecurityCheckpoints", -2114264355),
        new("DA_QuestArea_POI_Spaceport_TheSpaceport", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_TheSpaceport", null, null, "Online.Quest.Area.Spaceport.OuterPerimeter", 803547206),
        new("DA_QuestArea_POI_Spaceport_TransitBunker", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_TransitBunker", null, null, "Online.Quest.Area.Spaceport.TransitBunker", 1351551624),
        new("DA_QuestArea_POI_Spaceport_TransitBunkerSouth", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_TransitBunkerSouth", null, null, "Online.Quest.Area.Spaceport.SouthTransitBunker", 172802996),
        new("DA_QuestArea_POI_Spaceport_TransitBunker_West", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_TransitBunker_West", null, null, "Online.Quest.Area.Spaceport.TransitBunkerWest", 1793617740),
        new("DA_QuestArea_POI_Spaceport_Trench", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_Trench", null, null, "Location.POI.Spaceport.Trenches", -598557346),
        new("DA_QuestArea_POI_Spaceport_Tunnels", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_Tunnels", null, null, "Online.Quest.Area.Spaceport.Tunnels", -1242857663),
        new("DA_QuestArea_POI_Spaceport_WasabiWreckage", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_WasabiWreckage", null, null, "Location.POI.Spaceport.WasabiWreckage", -1682833910),
        new("DA_QuestArea_POI_Spaceport_WaterTowers", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_Spaceport_WaterTowers", null, null, "Online.Quest.Area.Spaceport.WaterTowers", -417874112),
        new("DA_QuestArea_POI_TheDam_Admin", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_Admin", null, null, "Online.Quest.Area.Dam.DamControl", 1604883181),
        new("DA_QuestArea_POI_TheDam_Admin_StaffRoom", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_Admin_StaffRoom", null, null, "Online.Quest.Area.Dam.DamControl.LockedStaffRoom", -1416448827),
        new("DA_QuestArea_POI_TheDam_AdministrationReception", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_AdministrationReception", null, null, "Online.Quest.Area.Dam.AdministrationReception", 1439366844),
        new("DA_QuestArea_POI_TheDam_ControlTowerTop", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_ControlTowerTop", null, null, "Location.POI.TheDam.Building.ControlTowerTop", 1971573571),
        new("DA_QuestArea_POI_TheDam_DeploymentTunnelAntenna", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_DeploymentTunnelAntenna", null, null, "Online.Quest.Area.Dam.DeploymentTunnelAntenna", 797142017),
        new("DA_QuestArea_POI_TheDam_DeploymentTunnelBunker", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_DeploymentTunnelBunker", null, null, "Online.Quest.Area.Dam.DeploymentTunnelBunker", -304937803),
        new("DA_QuestArea_POI_TheDam_DeploymentTunnelDam", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_DeploymentTunnelDam", null, null, "Online.Quest.Area.Dam.DeploymentTunnelDam", 1974077546),
        new("DA_QuestArea_POI_TheDam_DrainageTunnel", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_DrainageTunnel", null, null, "Location.POI.TheDam.DrainageTunnels", 265432435),
        new("DA_QuestArea_POI_TheDam_ElectricalSubstation", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_ElectricalSubstation", null, null, "Online.Quest.Area.Dam.ElectricalSubstation", 396965761),
        new("DA_QuestArea_POI_TheDam_FloodAccessTunnel", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_FloodAccessTunnel", null, null, "Online.Quest.Area.Dam.FloodAccessTunnel", 2131074503),
        new("DA_QuestArea_POI_TheDam_FloodAccessTunnel_Water", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_FloodAccessTunnel_Water", null, null, "Online.Quest.Area.Dam.FloodAccessTunnel.Water", 104750310),
        new("DA_QuestArea_POI_TheDam_GeneratorComplex", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_GeneratorComplex", null, null, "Online.Quest.Area.Dam.TurbineHall", 323722405),
        new("DA_QuestArea_POI_TheDam_HatchBensSunroof", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_HatchBensSunroof", null, null, "Online.Quest.Area.Dam.BensSunroof", -518508939),
        new("DA_QuestArea_POI_TheDam_HatchPumphouse", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_HatchPumphouse", null, null, "Online.Quest.Area.Dam.HatchPumphouse", 1368261853),
        new("DA_QuestArea_POI_TheDam_HatchPumphouseBarons", "/Game/Pioneer/Online/Quests/DA_QuestArea_POI_TheDam_HatchPumphouseBarons", null, null, "Online.Quest.Area.Dam.HatchPumphouseBarons", 350647560),
    ];
}
