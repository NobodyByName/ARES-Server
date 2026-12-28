using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiMetaDataBatchThreeCatalogTests
{
    [Fact]
    public void CatalogCountsMatchAll25PackagesAnd474Exports()
    {
        int completeExports =
            UiMetaDataBatchThreeCatalog.PromotionGroups.Length +
            UiMetaDataBatchThreeCatalog.QuestImages.Length +
            UiMetaDataBatchThreeCatalog.OnboardingData.Length +
            UiMetaDataBatchThreeCatalog.ProgressionBuckets.Length +
            UiMetaDataBatchThreeCatalog.ProgressionCategories.Length +
            UiMetaDataBatchThreeCatalog.QuestEnemyParameterGroups.Length +
            UiMetaDataBatchThreeCatalog.QuestObjectives.Length +
            UiMetaDataBatchThreeCatalog.QuestObjectiveParameters.Length +
            UiMetaDataBatchThreeCatalog.Scores.Length +
            UiMetaDataBatchThreeCatalog.SessionModifiers.Length +
            UiMetaDataBatchThreeCatalog.WeaponTargetings.Length +
            UiMetaDataBatchThreeCatalog.InfoModals.Length +
            UiMetaDataBatchThreeCatalog.InventoryFilters.Length;

        Assert.Equal(24, UiMetaDataBatchThreeCatalog.OuterErrors.Length);
        Assert.Equal(450, completeExports);
        Assert.Equal(474, completeExports + UiMetaDataBatchThreeCatalog.OuterErrors.Length);
        Assert.Equal(5, UiMetaDataBatchThreeCatalog.PromotionGroups.Length);
        Assert.Equal(301, UiMetaDataBatchThreeCatalog.QuestImages.Length);
        Assert.Single(UiMetaDataBatchThreeCatalog.OnboardingData);
        Assert.Equal(6, UiMetaDataBatchThreeCatalog.ProgressionBuckets.Length);
        Assert.Equal(2, UiMetaDataBatchThreeCatalog.ProgressionCategories.Length);
        Assert.Equal(55, UiMetaDataBatchThreeCatalog.QuestEnemyParameterGroups.Length);
        Assert.Equal(20, UiMetaDataBatchThreeCatalog.QuestObjectives.Length);
        Assert.Equal(2, UiMetaDataBatchThreeCatalog.QuestObjectiveParameters.Length);
        Assert.Equal(21, UiMetaDataBatchThreeCatalog.Scores.Length);
        Assert.Equal(19, UiMetaDataBatchThreeCatalog.SessionModifiers.Length);
        Assert.Equal(4, UiMetaDataBatchThreeCatalog.WeaponTargetings.Length);
        Assert.Single(UiMetaDataBatchThreeCatalog.InfoModals);
        Assert.Equal(13, UiMetaDataBatchThreeCatalog.InventoryFilters.Length);
    }

    [Fact]
    public void KeyDecodedEntriesPreserveVerbatimValues()
    {
        UiMetaDataBatch3PromotionGroupItem promo = Assert.Single(
            UiMetaDataBatchThreeCatalog.PromotionGroups,
            static p => p.ExportName == "UIPromotionGroupMetaDataItem_0");
        Assert.Equal(21, promo.Color);
        Assert.NotNull(promo.DisplayName);
        Assert.Equal("ID_LEADERBOARDS_PROMOTION_2X", promo.DisplayName.Key);
        Assert.Null(promo.DisplayName.Source);

        Assert.Contains(
            UiMetaDataBatchThreeCatalog.QuestEnemyParameterGroups,
            static g => g.GroupTag == "Quest.Groups.Enemies.AllARC" && g.GroupName == "Any ARC");

        Assert.Contains(
            UiMetaDataBatchThreeCatalog.QuestObjectives,
            static o => o.ObjectiveDescriptionTemplate != null && o.ObjectiveDescriptionTemplate.Source == "Deliver {Amount} {Item}");

        UiMetaDataBatch3InfoModalItem modal = Assert.Single(UiMetaDataBatchThreeCatalog.InfoModals);
        Assert.Equal("UI.Notification.InfoModal.Type.MapRotation", modal.Type);
        Assert.Equal(3, modal.SubSections.Length);
        Assert.Equal(0.8, modal.FocalPointX);
        Assert.Equal(0.5, modal.FocalPointY);

        UiMetaDataBatch3InventoryFilterItem allFilter = Assert.Single(
            UiMetaDataBatchThreeCatalog.InventoryFilters,
            static f => f.OuterAssetName == "DA_UIMetaData_InventoryFilter_All");
        Assert.Equal("UI.Inventory.CategoryFilter.All", allFilter.InventoryFilterTag);
        Assert.NotNull(allFilter.FilterQuery);
        Assert.Equal(["UI.ItemClassification"], allFilter.FilterQuery.TagDictionary);
        Assert.Equal([0, 1, 1, 1, 0], allFilter.FilterQuery.QueryTokenStream);
    }

    [Fact]
    public void UndecodedOuterExportsAndUnresolvedRefsRemainNull()
    {
        Assert.Equal(23, UiMetaDataBatchThreeCatalog.OuterErrors.Count(static e => e.SchemaStatus.Contains("UIMetaDataAsset", StringComparison.Ordinal)));
        Assert.Equal(1, UiMetaDataBatchThreeCatalog.OuterErrors.Count(static e => e.SchemaStatus.Contains("UIMetaDataRepository", StringComparison.Ordinal)));
        Assert.All(UiMetaDataBatchThreeCatalog.OuterErrors, static e => Assert.Null(e.Properties));
        Assert.All(UiMetaDataBatchThreeCatalog.QuestImages, static q => Assert.Null(q.PersistenceDataAssetPath));
        Assert.All(UiMetaDataBatchThreeCatalog.OnboardingData, static o =>
        {
            Assert.Equal(12, o.SlideCount);
            Assert.Null(o.Slides);
            Assert.Null(o.DismissInputActionPath);
        });
        Assert.All(UiMetaDataBatchThreeCatalog.ProgressionBuckets, static p => Assert.Null(p.PersistenceDataAssetPath));
        Assert.All(UiMetaDataBatchThreeCatalog.QuestObjectives, static q => Assert.Null(q.ObjectiveDefinitionClassPath));
        Assert.All(UiMetaDataBatchThreeCatalog.QuestObjectiveParameters, static q => Assert.Null(q.AssetPath));
        Assert.All(UiMetaDataBatchThreeCatalog.Scores, static s => Assert.Null(s.PersistenceDataAssetPath));
        Assert.All(UiMetaDataBatchThreeCatalog.SessionModifiers, static s => Assert.Null(s.PersistenceDataAssetPath));
        Assert.All(UiMetaDataBatchThreeCatalog.InventoryFilters, static f => Assert.Null(f.OuterProperties));
    }
}
