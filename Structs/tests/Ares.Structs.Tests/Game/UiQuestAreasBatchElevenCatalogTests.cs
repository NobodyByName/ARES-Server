using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class UiQuestAreasBatchElevenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(25, UiQuestAreasBatchElevenCatalog.QuestAreas.Length);
        Assert.Equal(25, UiQuestAreasBatchElevenCatalog.UndecodedExports.Length);

        Assert.All(UiQuestAreasBatchElevenCatalog.UndecodedExports, static item =>
        {
            Assert.StartsWith("DA_UIMetaData_QuestArea_", item.ExportName);
            Assert.Null(item.DecodedPayload);
        });
        Assert.All(UiQuestAreasBatchElevenCatalog.QuestAreas, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.WorldQuestDataAsset);
            Assert.Null(item.PoiNameSource);
            Assert.Null(item.PoiDescriptionSource);
            Assert.Equal("UIQuestAreaMetaDataItem_0", item.InnerExportName);
        });
    }

    [Fact]
    public void VerbatimLocalizationKeysAndAbsentDescriptionMatchExtractedValues()
    {
        Assert.Equal(
            25,
            UiQuestAreasBatchElevenCatalog.QuestAreas.Select(static item => item.OuterExportName).Distinct().Count());

        UiQuestAreaBatchElevenDefinition securityBooth = Assert.Single(
            UiQuestAreasBatchElevenCatalog.QuestAreas,
            static item => item.OuterExportName == "DA_UIMetaData_QuestArea_RustBeltMutiny5_Photo_SecurityBooth");
        Assert.Equal("ID_LOCATION_ACERRA", securityBooth.PoiNameKey);
        Assert.Equal("ID_LOCATION_ACERRA", securityBooth.PoiDescriptionKey);

        UiQuestAreaBatchElevenDefinition departureLobby = Assert.Single(
            UiQuestAreasBatchElevenCatalog.QuestAreas,
            static item => item.OuterExportName == "DA_UIMetaData_QuestArea_Spaceport_DepartureBuilding_Lobby");
        Assert.Equal("ID_LOCATION_DEPARTUREBUILDING", departureLobby.PoiNameKey);
        Assert.Null(departureLobby.PoiDescriptionNamespace);
        Assert.Null(departureLobby.PoiDescriptionKey);

        UiQuestAreaBatchElevenDefinition stellaMontis = Assert.Single(
            UiQuestAreasBatchElevenCatalog.QuestAreas,
            static item => item.OuterExportName == "DA_UIMetaData_QuestArea_StellaMontis");
        Assert.Equal("ID_LOCATION_MOUNTAINCOMPOUND", stellaMontis.PoiNameKey);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Location_MountainCompound.ST_Location_MountainCompound", stellaMontis.PoiNameNamespace);
    }
}
