using System.Collections.Immutable;
using Ares.Structs.Game.Experience;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="OnlineXpBatch1Catalog"/>.
/// </summary>
public sealed class OnlineXpBatch1CatalogTests
{
    [Fact]
    public void CategoryEntries_ContainsElevenEntriesWithVerbatimAssetIds()
    {
        ImmutableArray<OnlineXpBatch1CategoryEntry> entries = OnlineXpBatch1Catalog.CategoryEntries;

        Assert.Equal(11, entries.Length);
        Assert.Equal(11, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(855087851, entries.Single(e => e.Name == "DA_XPEventCategory_DamageARC").AssetId);
        Assert.Equal(-223802250, entries.Single(e => e.Name == "DA_XPEventCategory_KillAssistRaider").AssetId);
        Assert.Equal(-1572594887, entries.Single(e => e.Name == "DA_XPEventCategory_TimeOnSurface").AssetId);
    }

    [Fact]
    public void CategoryUiMetaDataEntries_ContainsElevenEntriesWithNullUndecodedFields()
    {
        ImmutableArray<OnlineXpBatch1CategoryUiMetaDataEntry> entries = OnlineXpBatch1Catalog.CategoryUiMetaDataEntries;

        Assert.Equal(11, entries.Length);
        Assert.All(entries, entry =>
        {
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Null(entry.XpEventCategoryDataAsset);
            Assert.Null(entry.XpEventCategoryName.Source);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_XPScoreActions.ST_XPScoreActions", entry.XpEventCategoryName.Namespace);
        });
        Assert.Equal("UIXPEventCategoryMetaDataItem_0", entries.Single(e => e.Name == "DA_UIMetaData_XPEventCategory_QuestObjective").ExportName);
        Assert.Equal("UIXPEventCategoryMetaDataItem_2", entries.Single(e => e.Name == "DA_UIMetaData_XPEventCategory_DamageARC").ExportName);
    }

    [Fact]
    public void PointsEntries_PreserveVerbatimIdsIconsAndNullUndecodedFields()
    {
        OnlineXpBatch1PointsPersistenceEntry persistence = Assert.Single(OnlineXpBatch1Catalog.PointsPersistenceEntries);
        Assert.Equal("Online.Item.CraftingPart.Currency.XP", persistence.IdentifierTagName);
        Assert.Equal(1672558715, persistence.AssetId);

        OnlineXpBatch1PointsUiMetaDataEntry ui = Assert.Single(OnlineXpBatch1Catalog.PointsUiMetaDataEntries);
        Assert.Null(ui.OuterMetaDataAssetProperties);
        Assert.Null(ui.PersistenceDataAsset);
        Assert.Null(ui.ItemName.Source);
        Assert.Null(ui.Description.Source);
        Assert.Null(ui.QualityLevel);
        Assert.Equal("ID_CURRENCY_XP", ui.ItemName.Key);
        Assert.Equal("ID_CURRENCY_XP_LONG", ui.Description.Key);
        Assert.Equal("UI.ItemClassification.Category.Currency", Assert.Single(ui.DisplayTags));
        Assert.Equal(ui.IconPath, ui.TinyIconPath);
        Assert.Equal(ui.IconPath, ui.BigIconPath);
    }
}
