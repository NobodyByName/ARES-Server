using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets from <c>next-batch-core-blueprints-1.json</c> and explicit nulls.</summary>
public sealed class CoreBlueprintsBatch1CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(12, CoreBlueprintsBatch1Catalog.PingActions.Length);
        Assert.Equal(13, CoreBlueprintsBatch1Catalog.CoreAssets.Length);
        Assert.Equal(25, CoreBlueprintsBatch1Catalog.PingActions.Length + CoreBlueprintsBatch1Catalog.CoreAssets.Length);
        Assert.Equal(12, CoreBlueprintsBatch1Catalog.PingActions.Select(p => p.PingIntent).Distinct().Count());
        Assert.All(CoreBlueprintsBatch1Catalog.PingActions, p => Assert.Null(p.TextSource));
        Assert.All(CoreBlueprintsBatch1Catalog.CoreAssets, a => Assert.Null(a.UnresolvedImportSummary));
    }

    [Fact]
    public void Ping_actions_and_core_assets_preserve_verbatim_values()
    {
        CoreBlueprintsBatch1PingActionDefinition accept = CoreBlueprintsBatch1Catalog.PingActions
            .Single(p => p.Name == "DA_PingAction_AcceptOtherPing");
        Assert.Equal(1, accept.PingIntent);
        Assert.Equal("ID_PING_ACCEPT", accept.TextKey);
        Assert.Equal("T_UI_Ping_Player_Interaction_Yes", accept.IconAssetName);

        CoreBlueprintsBatch1PingActionDefinition decline = CoreBlueprintsBatch1Catalog.PingActions
            .Single(p => p.Name == "DA_PingAction_DeclineOtherPing");
        Assert.Equal(24, decline.PingIntent);
        Assert.Equal("ID_PING_DECLINE", decline.TextKey);

        CoreBlueprintsBatch1AssetDefinition deathTable = CoreBlueprintsBatch1Catalog.CoreAssets
            .Single(a => a.Name == "DA_PlayerDeathItemtransmutationTable");
        Assert.Equal(32, deathTable.SerialSize);
        Assert.Equal(["BrokenItemTransforms"], deathTable.PropertyKeys);

        Assert.Equal(2, CoreBlueprintsBatch1Catalog.CoreAssets.Count(a => a.PropertyKeys.IsEmpty));
    }
}
