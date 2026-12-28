using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="ItemsConsumablesBatchOneCatalog"/>.
/// </summary>
public sealed class ItemsConsumablesBatchOneCatalogTests
{
    [Fact]
    public void All_ContainsAllEighteenConsumableGroupsWithExplicitNullUndecodedPayloads()
    {
        ImmutableArray<ItemConsumableBatchOneDefinition> all = ItemsConsumablesBatchOneCatalog.All;

        Assert.Equal(18, all.Length);
        Assert.Equal(18, all.Select(i => i.PersistencePackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(18, all.Select(i => i.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(18, all.Select(i => i.AssetId).Distinct().Count());
        Assert.Equal(16, all.Count(i => i.UiMetaDataPackage is not null));
        Assert.Equal(1, all.Count(i => i.UiStatsMetaDataPackage is not null));
        Assert.Equal(1, all.Count(i => i.AnimationContainerPackage is not null));
        Assert.All(all, i => Assert.Null(i.UiMetaDataOuterPayload));
    }

    [Fact]
    public void RepresentativeConsumables_PreserveVerbatimTagsIdsAndAbsentCompanions()
    {
        Assert.Equal("Online.Item.Gadget.Consumable.Consumable.Agave", ItemsConsumablesBatchOneCatalog.Agave.IdentifierTag);
        Assert.Equal(-127927282, ItemsConsumablesBatchOneCatalog.Agave.AssetId);
        Assert.Equal("Online.Item.Gadget.Consumable.Consumable.Resin", ItemsConsumablesBatchOneCatalog.Resin.IdentifierTag);
        Assert.Equal("Online.Item.Gadget.Consumable.PocketTrumpet", ItemsConsumablesBatchOneCatalog.SonicLure.IdentifierTag);
        Assert.Equal(83535496, ItemsConsumablesBatchOneCatalog.SonicLure.AssetId);
        Assert.Equal("Online.Item.Gadget.Consumable.HealingHoT_Improvised", ItemsConsumablesBatchOneCatalog.HealingHoTImprovised.IdentifierTag);
        Assert.Null(ItemsConsumablesBatchOneCatalog.Flowers.UiMetaDataPackage);
        Assert.Null(ItemsConsumablesBatchOneCatalog.SonicLure.UiMetaDataPackage);
        Assert.NotNull(ItemsConsumablesBatchOneCatalog.Defib.UiStatsMetaDataPackage);
        Assert.NotNull(ItemsConsumablesBatchOneCatalog.SterilizedBandage01.AnimationContainerPackage);
    }
}
