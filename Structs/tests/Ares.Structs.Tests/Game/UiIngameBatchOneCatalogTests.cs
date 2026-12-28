using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiIngameBatchOneCatalogTests
{
    [Fact]
    public void Map_widget_mappings_keeps_unresolved_fallback_path_null()
    {
        UiIngameBatchOneMapWidgetMappingsDefinition mappings = UiIngameBatchOneCatalog.MapWidgetMappings;
        Assert.Equal("DA_MapWidgetMappings", mappings.Name);
        Assert.StartsWith("/Game/Pioneer/UI/Ingame/", mappings.PackagePath);
        Assert.Equal(12, mappings.ComponentTemplateEntries.Length);
        Assert.Equal(-25, mappings.FallbackWidgetClassImport);
        Assert.Null(mappings.FallbackWidgetClassPath);
    }

    [Fact]
    public void Map_markers_keep_outer_exports_and_empty_sources_null()
    {
        Assert.Equal(24, UiIngameBatchOneCatalog.MapMarkers.Length);
        foreach (UiIngameBatchOneMapMarkerDefinition marker in UiIngameBatchOneCatalog.MapMarkers)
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
    public void Specific_markers_preserve_verbatim_tags_and_optional_styles()
    {
        UiIngameBatchOneMapMarkerDefinition elevator = Assert.Single(
            UiIngameBatchOneCatalog.MapMarkers,
            m => m.Name == "DA_UIMetaData_MapMarker_Elevator");
        Assert.Equal("UI.HUD.Map.Markers.ExtractionPoint.Elevator", elevator.MapMarkerTag);
        Assert.Equal("ID_MARKER_EXTRACTION_ELEVATOR", elevator.DisplayNameKey);
        Assert.Equal(1, elevator.MapMarkerStyle);

        UiIngameBatchOneMapMarkerDefinition door = Assert.Single(
            UiIngameBatchOneCatalog.MapMarkers,
            m => m.Name == "DA_UIMetaData_MapMarker_Access_Controlled_Door");
        Assert.Equal("UI.HUD.Map.Markers.StrongRoom", door.MapMarkerTag);
        Assert.Null(door.MapMarkerStyle);
    }
}
