using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchTwentyTwoCatalogTests
{
    [Fact]
    public void BatchCountsAndPersistenceEntriesMatchExtractedData()
    {
        Assert.Equal(25, ItemsSalvageBatchTwentyTwoCatalog.PackageCount);
        Assert.Equal(41, ItemsSalvageBatchTwentyTwoCatalog.TotalExportCount);
        Assert.Equal(25, ItemsSalvageBatchTwentyTwoCatalog.CompleteExportCount);
        Assert.Equal(16, ItemsSalvageBatchTwentyTwoCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(235, ItemsSalvageBatchTwentyTwoCatalog.RemainingUnextractedCount);

        ImmutableArray<SalvageBatchTwentyTwoPersistenceDefinition> persistence = ItemsSalvageBatchTwentyTwoCatalog.PersistenceItems;
        Assert.Equal(9, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetName).Distinct().Count());

        SalvageBatchTwentyTwoPersistenceDefinition reciever = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_Salvage_Reciever_01");
        Assert.Equal("Online.Item.Salvage.Reciever_01", reciever.IdentifierTagName);
        Assert.Equal(31945888, reciever.AssetId);

        SalvageBatchTwentyTwoPersistenceDefinition rareModule = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_Salvage_RareAscensionModule");
        Assert.Equal(1461131489, rareModule.AssetId);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveNullsAndExactValues()
    {
        ImmutableArray<SalvageBatchTwentyTwoUiMetaDataDefinition> items = ItemsSalvageBatchTwentyTwoCatalog.UiMetaDataItems;
        Assert.Equal(16, items.Length);
        Assert.All(items, item =>
        {
            Assert.Equal("UIGameplayItemMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Null(item.TinyIconPath);
            Assert.NotEmpty(item.DisplayTags);
            Assert.NotEmpty(item.SmallIconPath);
            Assert.NotEmpty(item.LargeIconPath);
        });

        Assert.Equal(8, items.Count(i => i.QualityLevel is null));
        Assert.Equal(6, items.Count(i => i.QualityLevel == 3));
        Assert.Single(items, i => i.QualityLevel == 2);
        Assert.Single(items, i => i.QualityLevel == 6);

        SalvageBatchTwentyTwoUiMetaDataDefinition tape = Assert.Single(items, i => i.PackagePath.EndsWith("/DA_UIMetaData_Salvage_Quest_RecordingTape", StringComparison.Ordinal));
        Assert.Equal("/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Currency_Scrap.T_UI_Icon_System_Currency_Scrap", tape.LargeIconPath);
        Assert.Equal("ID_WORLDOBJECT_DUSTYFILMREEL", tape.DisplayNameKey);

        SalvageBatchTwentyTwoUiMetaDataDefinition securityCode = Assert.Single(items, i => i.PackagePath.EndsWith("/DA_UIMetaData_Salvage_RaidersRefugeSecurityCode", StringComparison.Ordinal));
        Assert.Null(securityCode.QualityLevel);
        Assert.Equal("/Game/Pioneer/Items/Shared/SecurityCode_01/T_UI_Icon_Salvage_AncientFortSecurityCode.T_UI_Icon_Salvage_AncientFortSecurityCode", securityCode.SmallIconPath);
    }
}
