using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class PioneerTailBatchThreeCatalogTests
{
    [Fact]
    public void Assets_MatchSixteenSweptOneAssetFolders()
    {
        IReadOnlyList<PioneerTailBatchThreeAssetEntry> assets = PioneerTailBatchThreeCatalog.Assets;
        Assert.Equal(16, assets.Count);
        Assert.Equal(16, assets.Select(a => a.FolderKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(16, assets.Select(a => a.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, assets.Count(a => a.SchemaStatus == "complete"));
        Assert.Equal(4, assets.Count(a => a.SchemaStatus == "error"));
        Assert.Equal(24, assets.Sum(a => a.ExportCount));

        PioneerTailBatchThreeAssetEntry unlock = Assert.Single(assets, a => a.AssetName == "DA_Persistence_Unlock_EqualizerTradeAccess");
        Assert.Equal("Online.Item.Unlock.EqualizerTradeAccess", unlock.IdentifierTag);
        Assert.Equal(842082737, unlock.AssetId);

        PioneerTailBatchThreeAssetEntry activity = Assert.Single(assets, a => a.AssetName == "DA_Activity_AirPurifier");
        Assert.Equal("Online.Activity.AirPurifier", activity.IdentifierTag);
        Assert.Equal(515086123, activity.AssetId);
    }

    [Fact]
    public void DodgeRollMetrics_MatchExtractedValuesAndUnresolvedRefsAreNull()
    {
        IReadOnlyList<DodgeRollMetricEntry> metrics = PioneerTailBatchThreeCatalog.DodgeRollMetrics;
        Assert.Equal(4, metrics.Count);
        Assert.All(metrics, m => Assert.Null(m.SequencePath));

        DodgeRollMetricEntry sprint = Assert.Single(metrics, m => m.Variant == "SprintDodgeRoll");
        Assert.Equal(545f, sprint.Distance);
        Assert.Equal(40f, sprint.StaminaCost);
        Assert.Equal(0.57f, sprint.ContactAnimationTime);

        DodgeRollMetricEntry ninja = Assert.Single(metrics, m => m.Variant == "NinjaDodgeRoll");
        Assert.Equal(300f, ninja.Distance);
        Assert.Equal(1.25f, ninja.Speed);
        Assert.Equal(10f, ninja.StaminaCost);
        Assert.Equal(0.38f, ninja.ContactAnimationTime);

        Assert.Equal("/Game/Pioneer/Items/LootSpawners/Transmitter/BP_TransmitterDrop_SpawnOrchestrator.BP_TransmitterDrop_SpawnOrchestrator_C", PioneerTailBatchThreeCatalog.TransmitterDropOrchestratorPath);
        Assert.Equal("/Game/Pioneer/Items/LootSpawners/Transmitter/BP_TransmitterDrop.BP_TransmitterDrop_C", PioneerTailBatchThreeCatalog.TransmitterDropActorClassPath);
        Assert.Equal(1, PioneerTailBatchThreeCatalog.OptionalMusicFtueMaxUseCount);
        Assert.Equal(2, PioneerTailBatchThreeCatalog.OptionalMusicFtueDevelopmentAvailability);
    }
}
