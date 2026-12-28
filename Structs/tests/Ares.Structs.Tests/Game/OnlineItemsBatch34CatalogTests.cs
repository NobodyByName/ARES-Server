using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="OnlineItemsBatch34Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch34CatalogTests
{
    [Fact]
    public void All_ContainsAllNineUnlockGroupsWithExplicitNullUndecodedFields()
    {
        ImmutableArray<OnlineItemBatch34Definition> all = OnlineItemsBatch34Catalog.All;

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
    public void RepresentativeUnlocks_PreserveExactIdsAndAbsentCraftExtendedBarrelCompanions()
    {
        Assert.Equal("Online.Item.Unlock.CraftCompensatorIII", OnlineItemsBatch34Catalog.CraftCompensatorIII.IdentifierTag);
        Assert.Equal(-1822172140, OnlineItemsBatch34Catalog.CraftCompensatorIII.AssetId);
        Assert.Equal(-242574218, OnlineItemsBatch34Catalog.CraftEqualizer.AssetId);
        Assert.Equal("ID_INVENTORY_MISSING_RECIPE", OnlineItemsBatch34Catalog.CraftEqualizer.UnlockDescriptionKey);
        Assert.Null(OnlineItemsBatch34Catalog.CraftExtendedBarrel.PersistencePackage);
        Assert.Null(OnlineItemsBatch34Catalog.CraftExtendedBarrel.IdentifierTag);
        Assert.Null(OnlineItemsBatch34Catalog.CraftExtendedBarrel.AssetId);
        Assert.Null(OnlineItemsBatch34Catalog.CraftExtendedBarrel.UiMetaDataPackage);
    }
}
