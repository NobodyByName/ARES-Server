using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <see langword="null"/> placeholders
/// in <see cref="ItemsItemSkinsBatchThreeCatalog"/>.
/// </summary>
public sealed class ItemsItemSkinsBatchThreeCatalogTests
{
    [Fact]
    public void CatalogEntries_MatchFinalBatchCountsAndNullInvariants()
    {
        ImmutableArray<ItemSkinBatchThreePersistenceDefinition> persistence = ItemsItemSkinsBatchThreeCatalog.PersistenceEntries;
        ImmutableArray<ItemSkinBatchThreeDefinition> skins = ItemsItemSkinsBatchThreeCatalog.SkinEntries;
        ImmutableArray<ItemSkinBatchThreeMetaDataDefinition> metaData = ItemsItemSkinsBatchThreeCatalog.MetaDataEntries;

        Assert.Equal(5, persistence.Length);
        Assert.Equal(4, skins.Length);
        Assert.Equal(4, metaData.Length);
        Assert.Equal(5, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(4, skins.Select(s => s.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(4, metaData.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());

        Assert.All(skins, s =>
        {
            Assert.Equal(2, s.DevelopmentAvailability);
            Assert.Null(s.PersistenceDataAssetPath);
        });

        Assert.All(metaData, m =>
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils", m.DisplayNameNamespace);
            Assert.Null(m.DisplayNameSource);
            Assert.Null(m.PersistenceDataAssetPath);
            Assert.Null(m.OuterMetaDataProperties);
        });

        Assert.DoesNotContain(skins, s => s.Name.Contains("Fulgurite", StringComparison.Ordinal));
        Assert.DoesNotContain(metaData, m => m.Name.Contains("Outlander", StringComparison.Ordinal));
    }

    [Fact]
    public void RepresentativeEntries_PreserveVerbatimKeysReleaseTagsAndAssetIds()
    {
        Assert.Equal("ID_CUSTOMIZATION_STENCIL_TAURUS", ItemsItemSkinsBatchThreeCatalog.UiGreasedIndex.DisplayNameKey);
        Assert.Contains("Online.Release.2.6", ItemsItemSkinsBatchThreeCatalog.SkinGreasedIndex.Tags);
        Assert.Equal("ID_CUSTOMIZATION_STENCIL_ORGANIC_ISLANDS", ItemsItemSkinsBatchThreeCatalog.UiOrganicIsland.DisplayNameKey);
        Assert.Contains("Online.Release.2.0", ItemsItemSkinsBatchThreeCatalog.SkinMuralTree.Tags);
        Assert.Equal(8, ItemsItemSkinsBatchThreeCatalog.SkinMuralTree.VisualAssetPackages.Length);
        Assert.Equal(6, ItemsItemSkinsBatchThreeCatalog.SkinOrganicIsland.VisualAssetPackages.Length);
        Assert.Single(ItemsItemSkinsBatchThreeCatalog.SkinOutlander.VisualAssetPackages);

        Assert.Equal(1311825285, ItemsItemSkinsBatchThreeCatalog.PersistenceFulgurite.AssetId);
        Assert.Equal(673413428, ItemsItemSkinsBatchThreeCatalog.PersistenceGreasedIndex.AssetId);
        Assert.Equal(-842559056, ItemsItemSkinsBatchThreeCatalog.PersistenceMuralTree.AssetId);
        Assert.Equal(794012045, ItemsItemSkinsBatchThreeCatalog.PersistenceOrganicIsland.AssetId);
        Assert.Equal(118780215, ItemsItemSkinsBatchThreeCatalog.PersistenceOutlander.AssetId);
    }
}
