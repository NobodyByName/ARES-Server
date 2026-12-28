using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 5 remaining cooked <c>DA_PingAction_*</c> assets from <c>next-batch-core-blueprints-2.json</c> and explicit nulls.</summary>
public sealed class CoreBlueprintsBatch2CatalogTests
{
    [Fact]
    public void Catalog_contains_all_five_ping_actions_with_null_sources()
    {
        Assert.Equal(5, CoreBlueprintsBatch2Catalog.PingActions.Length);
        Assert.Equal(5, CoreBlueprintsBatch2Catalog.PingActions.Select(p => p.Name).Distinct().Count());
        Assert.Equal(5, CoreBlueprintsBatch2Catalog.PingActions.Select(p => p.PingIntent).Distinct().Count());
        Assert.All(CoreBlueprintsBatch2Catalog.PingActions, p => Assert.Null(p.TextSource));
    }

    [Fact]
    public void Ping_action_fields_match_extracted_json_verbatim()
    {
        CoreBlueprintsBatch2PingActionDefinition removeOwn = CoreBlueprintsBatch2Catalog.PingActions
            .Single(p => p.Name == "DA_PingAction_RemoveOwnPing");
        Assert.Equal(3, removeOwn.PingIntent);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Ping.ST_Ping", removeOwn.TextNamespace);
        Assert.Equal("ID_PING_REMOVE", removeOwn.TextKey);
        Assert.Equal("T_UI_Ping_Player_Interaction_RemovePing", removeOwn.IconAssetName);

        CoreBlueprintsBatch2PingActionDefinition waypoint = CoreBlueprintsBatch2Catalog.PingActions
            .Single(p => p.Name == "DA_PingAction_Waypoint");
        Assert.Equal(18, waypoint.PingIntent);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Map.ST_Map", waypoint.TextNamespace);
        Assert.Equal("ID_MARKER_WAYPOINT", waypoint.TextKey);
        Assert.Equal("T_UI_Icon_General-Map-Pin", waypoint.IconAssetName);
    }
}
