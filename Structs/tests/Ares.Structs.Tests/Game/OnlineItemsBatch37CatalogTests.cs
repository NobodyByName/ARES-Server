using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="OnlineItemsBatch37Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch37CatalogTests
{
    [Fact]
    public void All_ContainsAllNineUnlockGroupsWithExplicitNullUndecodedFields()
    {
        ImmutableArray<OnlineItemBatch37Definition> all = OnlineItemsBatch37Catalog.All;

        Assert.Equal(9, all.Length);
        Assert.Equal(9, all.Select(i => i.OnlineItemPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, all.Count(i => i.PersistencePackage is not null));
        Assert.Equal(8, all.Count(i => i.UiMetaDataPackage is not null));
        Assert.All(all, i =>
        {
            Assert.Null(i.UiMetaDataOuterPayload);
            Assert.Null(i.PersistenceDataAssetRef);
            Assert.Null(i.UnlockDescriptionSource);
        });
    }

    [Fact]
    public void RepresentativeUnlocks_PreserveExactReleaseTagsIdsAndAbsentHullcrackerCompanions()
    {
        Assert.Contains("Online.Release.1.7", OnlineItemsBatch37Catalog.CraftFireworksBox.Tags);
        Assert.Contains("Online.Release.Base", OnlineItemsBatch37Catalog.CraftHullcracker.Tags);
        Assert.Equal(302973322, OnlineItemsBatch37Catalog.CraftFireworksBox.AssetId);
        Assert.Equal(-2025344611, OnlineItemsBatch37Catalog.CraftExtendedShotgunMagIII.AssetId);
        Assert.Equal("ID_INVENTORY_MISSING_RECIPE", OnlineItemsBatch37Catalog.CraftGasMine.UnlockDescriptionKey);
        Assert.Null(OnlineItemsBatch37Catalog.CraftHullcracker.PersistencePackage);
        Assert.Null(OnlineItemsBatch37Catalog.CraftHullcracker.IdentifierTag);
        Assert.Null(OnlineItemsBatch37Catalog.CraftHullcracker.AssetId);
        Assert.Null(OnlineItemsBatch37Catalog.CraftHullcracker.UiMetaDataPackage);
    }
}
