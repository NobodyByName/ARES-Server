using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="ItemsSkinsBatchTwoCatalog"/>.
/// </summary>
public sealed class ItemsSkinsBatchTwoCatalogTests
{
    [Fact]
    public void All_ContainsNineSkinGroupsWithExplicitNullUndecodedPayloads()
    {
        ImmutableArray<ItemSkinBatchTwoDefinition> all = ItemsSkinsBatchTwoCatalog.All;

        Assert.Equal(9, all.Length);
        Assert.Equal(8, all.Count(s => s.PersistencePackage is not null));
        Assert.Equal(8, all.Count(s => s.ItemSkinPackage is not null));
        Assert.Equal(8, all.Where(s => s.IdentifierTag is not null).Select(s => s.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, all.Where(s => s.AssetId is not null).Select(s => s.AssetId).Distinct().Count());
        Assert.All(all, s => Assert.Null(s.UiMetaDataOuterPayload));
        Assert.All(all, s => Assert.Null(s.UiMetaDataPersistenceDataAsset));
        Assert.All(all, s => Assert.Null(s.ItemSkinPersistenceDataAsset));
        Assert.All(all, s => Assert.Null(s.DisplayNameSource));
    }

    [Fact]
    public void RepresentativeSkins_PreserveVerbatimTagsIdsAndAbsentOutlanderEntries()
    {
        Assert.Null(ItemsSkinsBatchTwoCatalog.Outlander.PersistencePackage);
        Assert.Null(ItemsSkinsBatchTwoCatalog.Outlander.ItemSkinPackage);
        Assert.Null(ItemsSkinsBatchTwoCatalog.Outlander.IdentifierTag);
        Assert.Null(ItemsSkinsBatchTwoCatalog.Outlander.AssetId);
        Assert.Equal("ID_CUSTOMIZATION_STENCIL_OUTLANDER", ItemsSkinsBatchTwoCatalog.Outlander.DisplayNameKey);

        Assert.Equal("Online.Item.ItemSkin.Tortoise01", ItemsSkinsBatchTwoCatalog.Tortoiseshell.IdentifierTag);
        Assert.Equal(-253593691, ItemsSkinsBatchTwoCatalog.Tortoiseshell.AssetId);
        Assert.Equal("Online.Release.2.0", ItemsSkinsBatchTwoCatalog.Tortoiseshell.ReleaseTag);
        Assert.Equal(2, ItemsSkinsBatchTwoCatalog.Tortoiseshell.SkinnableItemTags!.Value.Length);

        Assert.Equal("Online.Release.2.6", ItemsSkinsBatchTwoCatalog.ShrineViridian.ReleaseTag);
        Assert.Equal("Online.Release.2.6", ItemsSkinsBatchTwoCatalog.RelicTerracotta.ReleaseTag);
        Assert.Equal("Online.Release.2.9", ItemsSkinsBatchTwoCatalog.Theraphosa.ReleaseTag);
        Assert.Equal("Online.Release.2.9", ItemsSkinsBatchTwoCatalog.RustScrape.ReleaseTag);
    }
}
