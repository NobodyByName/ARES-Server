using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiIngameBatchTwoCatalogTests
{
    [Fact]
    public void All_nine_final_markers_keep_outer_exports_and_empty_sources_null()
    {
        Assert.Equal(9, UiIngameBatchTwoCatalog.MapMarkers.Length);
        foreach (UiIngameBatchTwoMapMarkerDefinition marker in UiIngameBatchTwoCatalog.MapMarkers)
        {
            Assert.StartsWith("/Game/Pioneer/UI/Ingame/", marker.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", marker.OuterClassImport);
            Assert.Null(marker.OuterProperties);
            Assert.NotNull(marker.MapMarkerTag);
            Assert.NotNull(marker.DisplayNameKey);
            Assert.Null(marker.DisplayNameSource);
            Assert.NotEmpty(marker.DecodedPayloadJson);
        }
    }

    [Fact]
    public void Specific_final_markers_preserve_verbatim_tags_and_keys()
    {
        UiIngameBatchTwoMapMarkerDefinition squad = Assert.Single(
            UiIngameBatchTwoCatalog.MapMarkers,
            m => m.Name == "DA_UIMetaData_MapMarker_SquadPlayer");
        Assert.Equal("UI.HUD.Map.Markers.Player.CurrentSquad", squad.MapMarkerTag);
        Assert.Equal("ID_MARKER_SQUAD_MEMBER", squad.DisplayNameKey);

        UiIngameBatchTwoMapMarkerDefinition waypoint = Assert.Single(
            UiIngameBatchTwoCatalog.MapMarkers,
            m => m.Name == "DA_UIMetaData_MapMarker_Waypoint");
        Assert.Equal("UI.HUD.Map.Markers.Waypoint", waypoint.MapMarkerTag);
        Assert.Equal("ID_MARKER_WAYPOINT", waypoint.DisplayNameKey);

        UiIngameBatchTwoMapMarkerDefinition tube = Assert.Single(
            UiIngameBatchTwoCatalog.MapMarkers,
            m => m.Name == "DA_UIMetaData_MapMarker_TubeSupplyDrop");
        Assert.Equal("UI.HUD.Map.Markers.TubeDeliveryStation", tube.MapMarkerTag);
        Assert.Equal("ID_WORLDOBJECT_TUBEDELIVERYTERMINAL", tube.DisplayNameKey);
    }
}
