using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="ItemsDeployablesBatchOneCatalog"/>.
/// </summary>
public sealed class ItemsDeployablesBatchOneCatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedPackageBreakdown()
    {
        ImmutableArray<ItemDeployablePersistenceDefinition> persistence = ItemsDeployablesBatchOneCatalog.PersistenceAssets;
        ImmutableArray<ItemDeployableUiMetaDataDefinition> uiMetaData = ItemsDeployablesBatchOneCatalog.UiMetaDataAssets;
        ImmutableArray<ItemDeployableEffectDefinition> effects = ItemsDeployablesBatchOneCatalog.EffectAssets;
        ImmutableArray<ItemDeployablePingInfoDefinition> pingInfos = ItemsDeployablesBatchOneCatalog.PingInfoAssets;
        ImmutableArray<ItemDeployableAnimationContainerDefinition> animations = ItemsDeployablesBatchOneCatalog.AnimationContainerAssets;

        Assert.Equal(7, persistence.Length);
        Assert.Equal(6, uiMetaData.Length);
        Assert.Equal(8, effects.Length);
        Assert.Equal(3, pingInfos.Length);
        Assert.Single(animations);
        Assert.Equal(25, persistence.Length + uiMetaData.Length + effects.Length + pingInfos.Length + animations.Length);
        Assert.Equal(7, persistence.Select(i => i.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(7, persistence.Select(i => i.AssetId).Distinct().Count());
        Assert.All(uiMetaData, i => Assert.Null(i.OuterPayload));
        Assert.All(uiMetaData, i => Assert.Null(i.PersistenceDataAsset));
        Assert.All(pingInfos, i => Assert.Null(i.TitleSource));
    }

    [Fact]
    public void RepresentativeAssets_PreserveVerbatimTagsIdsAndAbsentFields()
    {
        ItemDeployablePersistenceDefinition doorBlocker = ItemsDeployablesBatchOneCatalog.PersistenceAssets
            .Single(i => i.AssetName == "DA_Persistence_DoorBlocker");
        ItemDeployablePersistenceDefinition barricade = ItemsDeployablesBatchOneCatalog.PersistenceAssets
            .Single(i => i.AssetName == "DA_Persistence_DeployableBarricade");
        ItemDeployablePingInfoDefinition barricadePing = ItemsDeployablesBatchOneCatalog.PingInfoAssets
            .Single(i => i.AssetName == "DA_PingInfo_BarricadeKit");
        ItemDeployablePingInfoDefinition teslaPing = ItemsDeployablesBatchOneCatalog.PingInfoAssets
            .Single(i => i.AssetName == "DA_PingInfo_EmitterTrap_TeslaCoil");
        ItemDeployableAnimationContainerDefinition teslaAnim = ItemsDeployablesBatchOneCatalog.AnimationContainerAssets.Single();

        Assert.Equal("Online.Item.Deployables.DoorBlocker", doorBlocker.IdentifierTag);
        Assert.Equal(-699310837, doorBlocker.AssetId);
        Assert.Equal("Online.Item.Gadget.Deployable.Barricade_01", barricade.IdentifierTag);
        Assert.Equal(1671732587, barricade.AssetId);
        Assert.Equal("Item.Deployable.Defense.Barricade", barricadePing.ObjectTag);
        Assert.Null(teslaPing.ObjectTag);
        Assert.Equal("Animation.Item.Gadget.TwoHanded.Deployable.Barricade", teslaAnim.AnimationTag);
        Assert.Equal(18, teslaAnim.RightHandItemSize);
    }
}
