using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineItemsBatch18Catalog"/>.
/// </summary>
public sealed class OnlineItemsBatch18CatalogTests
{
    [Fact]
    public void Objects_ContainAllNineItemsWithExpectedReleaseTagsAndNullPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch18ObjectDefinition> objects = OnlineItemsBatch18Catalog.Objects;

        Assert.Equal(9, objects.Length);
        Assert.Equal(9, objects.Select(o => o.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch18ObjectDefinition o in objects)
        {
            Assert.Equal(2, o.DevelopmentAvailability);
            Assert.Null(o.PersistenceDataAssetPath);
            Assert.Contains("Item.Flag.Unlock", o.Tags);
            Assert.Contains("Item.Flag.Persistent", o.Tags);
            Assert.Contains("Item.Flag.Unique", o.Tags);
            Assert.Contains("ItemSkin.ItemType.Unlock", o.Tags);
        }

        Assert.Equal(6, objects.Count(o => o.Tags.Contains("Online.Release.2.0")));
        Assert.Equal(2, objects.Count(o => o.Tags.Contains("Online.Release.2.6")));
        Assert.Equal(1, objects.Count(o => o.Tags.Contains("Online.Release.2.9")));
        Assert.Contains("ItemSkin.Identity.Corto", OnlineItemsBatch18Catalog.OiCorto01.Tags);
    }

    [Fact]
    public void Persistence_ContainsAllEightUniqueAssetIdsAndVerbatimIdentifiers()
    {
        ImmutableArray<OnlineItemBatch18PersistenceDefinition> persistence = OnlineItemsBatch18Catalog.Persistence;

        Assert.Equal(8, persistence.Length);
        Assert.Equal(8, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(8, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("Online.Item.Unlock.ItemSkin_Corto01", OnlineItemsBatch18Catalog.PersistenceCorto01.IdentifierTag);
        Assert.Equal(-497538030, OnlineItemsBatch18Catalog.PersistenceCorto01.AssetId);
        Assert.Equal("Online.Item.Unlock.ItemSkin.Fulgurite", OnlineItemsBatch18Catalog.PersistenceFulgurite.IdentifierTag);
        Assert.Equal(-154697233, OnlineItemsBatch18Catalog.PersistenceFulgurite.AssetId);
        Assert.Equal("Online.Item.Unlock.ItemSkin.CommonYellow", OnlineItemsBatch18Catalog.PersistenceCommonYellow.IdentifierTag);
        Assert.Equal(-65836248, OnlineItemsBatch18Catalog.PersistenceCommonYellow.AssetId);
    }

    [Fact]
    public void MetaData_ContainsAllEightItemsWithNullOuterWrapperSourceAndPersistenceRefs()
    {
        ImmutableArray<OnlineItemBatch18MetaDataDefinition> metaData = OnlineItemsBatch18Catalog.MetaData;

        Assert.Equal(8, metaData.Length);
        Assert.Equal(8, metaData.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch18MetaDataDefinition m in metaData)
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins", m.UnlockDescriptionNamespace);
            Assert.Null(m.UnlockDescriptionSource);
            Assert.Null(m.PersistenceDataAssetPath);
            Assert.Null(m.OuterMetaDataProperties);
        }

        Assert.Equal("ID_ITEMSKINS_CORTO_UNLOCK_REQUIREMENT", OnlineItemsBatch18Catalog.UiCorto01.UnlockDescriptionKey);
    }
}
