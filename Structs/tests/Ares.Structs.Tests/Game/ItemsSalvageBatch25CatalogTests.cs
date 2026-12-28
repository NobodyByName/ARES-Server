using System.Collections.Immutable;
using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="ItemsSalvageBatch25Catalog"/>.
/// </summary>
public sealed class ItemsSalvageBatch25CatalogTests
{
    [Fact]
    public void PersistenceEntries_ContainsThirteenEntriesWithVerbatimAssetIds()
    {
        ImmutableArray<ItemsSalvageBatch25PersistenceEntry> entries = ItemsSalvageBatch25Catalog.PersistenceEntries;

        Assert.Equal(13, entries.Length);
        Assert.Equal(13, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(866985065, entries.Single(e => e.Name == "DA_Persistence_Salvage_RustedBolts").AssetId);
        Assert.Equal(-700849739, entries.Single(e => e.Name == "DA_Persistence_Salvage_SecurityCode").AssetId);
        Assert.Equal(731997966, entries.Single(e => e.Name == "DA_Persistence_Salvage_SignalAmplifier").AssetId);
    }

    [Fact]
    public void UiMetaDataEntries_ContainsTwelveEntriesWithVerbatimQuirksAndNullUndecodedFields()
    {
        ImmutableArray<ItemsSalvageBatch25UiMetaDataEntry> entries = ItemsSalvageBatch25Catalog.UiMetaDataEntries;

        Assert.Equal(12, entries.Length);
        Assert.Equal(12, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.DoesNotContain(entries, e => e.Name.Contains("SignalAmplifier", StringComparison.Ordinal));

        foreach (ItemsSalvageBatch25UiMetaDataEntry entry in entries)
        {
            Assert.Null(entry.OuterMetaDataAssetProperties);
            Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Null(entry.ItemName.Source);
            Assert.Null(entry.Description.Source);
            Assert.Null(entry.TinyIconPath);
            Assert.Equal(entry.IconPath, entry.BigIconPath);
        }

        Assert.Equal("ID_ITEMNAMES_UNUSABLE_WEAPON", entries.Single(e => e.Name == "DA_UIMetaData_Salvage_RustedWeapon").ItemName.Key);
        Assert.Equal("ID_ITEMNAMES_METAL_PARTS", entries.Single(e => e.Name == "DA_UIMetaData_Salvage_ScrapMetal").ItemName.Key);
        Assert.Null(entries.Single(e => e.Name == "DA_UIMetaData_Salvage_SecurityCode").QualityLevel);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage", entries.Single(e => e.Name == "DA_UIMetaData_Salvage_Seeds").ItemName.Namespace);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_SpecialTrinkets.ST_SpecialTrinkets", entries.Single(e => e.Name == "DA_UIMetaData_Salvage_Sextant").ItemName.Namespace);
        Assert.Equal("/Game/Pioneer/Items/Shared/SecurityCode_01/T_UI_Icon_Salvage_AncientFortSecurityCode.T_UI_Icon_Salvage_AncientFortSecurityCode", entries.Single(e => e.Name == "DA_UIMetaData_Salvage_SecurityCode").IconPath);
    }
}
