using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <see langword="null"/> placeholders
/// in <see cref="ItemsDeployablesBatchThreeCatalog"/>.
/// </summary>
public sealed class ItemsDeployablesBatchThreeCatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedPackageBreakdown()
    {
        ImmutableArray<ItemDeployableBatchThreePersistenceDefinition> persistence = ItemsDeployablesBatchThreeCatalog.PersistenceAssets;
        ImmutableArray<ItemDeployableBatchThreeUiMetaDataDefinition> uiMetaData = ItemsDeployablesBatchThreeCatalog.UiMetaDataAssets;
        ImmutableArray<ItemDeployableBatchThreeEffectDefinition> effects = ItemsDeployablesBatchThreeCatalog.EffectAssets;
        ImmutableArray<ItemDeployableBatchThreePingInfoDefinition> pingInfos = ItemsDeployablesBatchThreeCatalog.PingInfoAssets;
        ImmutableArray<ItemDeployableBatchThreeAnimationContainerDefinition> animations = ItemsDeployablesBatchThreeCatalog.AnimationContainerAssets;

        Assert.Equal(4, persistence.Length);
        Assert.Equal(5, uiMetaData.Length);
        Assert.Equal(11, effects.Length);
        Assert.Equal(4, pingInfos.Length);
        Assert.Single(animations);
        Assert.Equal(25, persistence.Length + uiMetaData.Length + effects.Length + pingInfos.Length + animations.Length);
        Assert.Equal(4, persistence.Select(i => i.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(4, persistence.Select(i => i.AssetId).Distinct().Count());
        Assert.All(uiMetaData, i => Assert.Null(i.OuterPayload));
        Assert.All(uiMetaData, i => Assert.Null(i.PersistenceDataAsset));
        Assert.All(pingInfos, i => Assert.Null(i.TitleSource));
        Assert.All(pingInfos, i => Assert.Null(i.ObjectTag));
    }

    [Fact]
    public void RepresentativeAssets_PreserveVerbatimTagsKeysIdsAndFractionalSizes()
    {
        ItemDeployableBatchThreePingInfoDefinition gasMinePing = ItemsDeployablesBatchThreeCatalog.PingInfoAssets
            .Single(i => i.AssetName == "DA_PingInfo_JumpMine_StaminaDoT");
        ItemDeployableBatchThreePingInfoDefinition joltMinePing = ItemsDeployablesBatchThreeCatalog.PingInfoAssets
            .Single(i => i.AssetName == "DA_PingInfo_JoltMine");
        ItemDeployableBatchThreeUiMetaDataDefinition joltStats = ItemsDeployablesBatchThreeCatalog.UiMetaDataAssets
            .Single(i => i.InnerExportName == "UIStatsMetaDataItem_1");
        ItemDeployableBatchThreeAnimationContainerDefinition laserAnim = ItemsDeployablesBatchThreeCatalog.AnimationContainerAssets.Single();

        Assert.Equal("DialogueBucketParameter.Item.GasMine", gasMinePing.DialogueTag);
        Assert.Equal("ID_ITEMNAMES_THROWABLES_JOLT_MINE", joltMinePing.TitleKey);
        Assert.Null(joltStats.ItemNameKey);
        Assert.Null(joltStats.QualityLevel);
        Assert.Equal("Animation.Item.Gadget.TwoHanded.Deployable", laserAnim.AnimationTag);
        Assert.Equal(6.8, laserAnim.RightHandItemSize);
        Assert.Equal(4.2, laserAnim.LeftHandItemSize);
    }
}
