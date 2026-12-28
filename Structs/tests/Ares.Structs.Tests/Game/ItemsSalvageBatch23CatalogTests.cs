using Ares.Structs.Game.Items.Salvage;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies the 25 extracted salvage item definitions in batch 23.</summary>
public sealed class ItemsSalvageBatch23CatalogTests
{
    [Fact]
    public void CatalogCountsAndNullInvariantsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsSalvageBatch23Catalog.Entries.Length);
        Assert.Equal(25, ItemsSalvageBatch23Catalog.Entries.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, ItemsSalvageBatch23Catalog.Entries.Select(static x => x.DataAssetPath).Distinct(StringComparer.Ordinal).Count());

        Assert.Equal(14, ItemsSalvageBatch23Catalog.Entries.Count(static x => x.Kind == "Persistence"));
        Assert.Equal(11, ItemsSalvageBatch23Catalog.Entries.Count(static x => x.Kind == "UIMetaData"));

        Assert.All(
            ItemsSalvageBatch23Catalog.Entries,
            static entry =>
            {
                Assert.Null(entry.UndecodedPrimaryMetaData);
                Assert.Null(entry.PersistenceDataAssetImport);
                Assert.Null(entry.ItemNameSource);
                Assert.Null(entry.DescriptionSource);

                if (entry.Kind == "Persistence")
                {
                    Assert.Null(entry.SubExportName);
                    Assert.NotNull(entry.IdentifierTagName);
                    Assert.NotNull(entry.AssetId);
                    Assert.Null(entry.ItemNameNamespace);
                    Assert.Null(entry.ItemNameKey);
                    Assert.Null(entry.DescriptionNamespace);
                    Assert.Null(entry.DescriptionKey);
                    Assert.Null(entry.QualityLevel);
                    Assert.Null(entry.DisplayTags);
                    Assert.Null(entry.IconPath);
                    Assert.Null(entry.BigIconPath);
                }
                else
                {
                    Assert.Equal("UIGameplayItemMetaDataItem_0", entry.SubExportName);
                    Assert.Null(entry.IdentifierTagName);
                    Assert.Null(entry.AssetId);
                    Assert.NotNull(entry.ItemNameNamespace);
                    Assert.NotNull(entry.ItemNameKey);
                    Assert.NotNull(entry.DescriptionNamespace);
                    Assert.NotNull(entry.DescriptionKey);
                    Assert.NotNull(entry.QualityLevel);
                    Assert.NotNull(entry.DisplayTags);
                    Assert.NotNull(entry.IconPath);
                    Assert.NotNull(entry.BigIconPath);
                }
            });
    }

    [Fact]
    public void RiotShieldPreservesVerbatimSheildSpelling()
    {
        ItemsSalvageBatch23Entry persistence = ItemsSalvageBatch23Catalog.Entries
            .Single(static x => x.Name == "DA_Persistence_Salvage_RiotShieldBroken_01");
        Assert.Equal("Online.Item.Salvage.RiotSheildBroken_01", persistence.IdentifierTagName);
        Assert.Equal(-1670118133, persistence.AssetId);

        ItemsSalvageBatch23Entry metadata = ItemsSalvageBatch23Catalog.Entries
            .Single(static x => x.Name == "DA_UIMetaData_Salvage_RiotShieldBroken_01");
        Assert.Equal("ID_ITEMNAMES_SALVAGE_BROKEN_RIOT_SHEILD", metadata.ItemNameKey);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage", metadata.ItemNameNamespace);
        Assert.Equal(3, metadata.QualityLevel);
    }

    [Fact]
    public void HotelKeysShareIconAndDescriptionAndKeyRaritiesMatch()
    {
        Assert.Equal(
            7,
            ItemsSalvageBatch23Catalog.Entries.Count(static x =>
                x.DescriptionKey == "ID_ITEMDESC_RIVENTIDES_HOTELKEY1" &&
                x.QualityLevel == 1 &&
                x.IconPath == "/Game/Pioneer/Items/Shared/RivenTideHotelKey_01/T_UI_Icon_Salvage_RivenTidesHotelKey_Shared.T_UI_Icon_Salvage_RivenTidesHotelKey_Shared"));

        ItemsSalvageBatch23Entry craneKey = ItemsSalvageBatch23Catalog.Entries
            .Single(static x => x.Name == "DA_UIMetaData_Salvage_RivenTidesCraneHouseKey");
        Assert.Equal(2, craneKey.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_RIVENTIDES_CRANEHOUSEKEY", craneKey.ItemNameKey);

        ItemsSalvageBatch23Entry waveKey = ItemsSalvageBatch23Catalog.Entries
            .Single(static x => x.Name == "DA_UIMetaData_Salvage_RivenTidesWaveBreakerKey1");
        Assert.Equal(2, waveKey.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_RIVENTIDES_WAVEBREAKERKEY1", waveKey.ItemNameKey);
    }
}
