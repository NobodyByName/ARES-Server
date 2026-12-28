using Ares.Structs.Game.UI;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies the final 14 extracted quest area UI metadata definitions in batch 12.</summary>
public sealed class UiQuestAreasBatch12CatalogTests
{
    [Fact]
    public void CatalogCountsAndNullInvariantsMatchExtractedBatch()
    {
        Assert.Equal(14, UiQuestAreasBatch12Catalog.Entries.Length);
        Assert.Equal(14, UiQuestAreasBatch12Catalog.Entries.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(14, UiQuestAreasBatch12Catalog.Entries.Select(static x => x.DataAssetPath).Distinct(StringComparer.Ordinal).Count());

        Assert.All(
            UiQuestAreasBatch12Catalog.Entries,
            static entry =>
            {
                Assert.Null(entry.UndecodedPrimaryMetaData);
                Assert.Null(entry.WorldQuestDataAssetImport);
                Assert.Null(entry.WorldQuestDataAssetPath);
                Assert.Null(entry.PoiNameSource);
                Assert.Null(entry.PoiDescriptionSource);
                Assert.NotNull(entry.PoiNameNamespace);
                Assert.NotNull(entry.PoiNameKey);
            });
    }

    [Fact]
    public void MedicalResearchHasNullDescriptionAndGeneratorRoomUsesSuffixThree()
    {
        UiQuestAreasBatch12Entry medicalResearch = UiQuestAreasBatch12Catalog.Entries
            .Single(static x => x.Name == "DA_UIMetaData_QuestArea_StellaMontis_MedicalResearch");
        Assert.Equal("UIQuestAreaMetaDataItem_0", medicalResearch.SubExportName);
        Assert.Equal("ID_LOCATION_MOUNTAINCOMPOUND_MEDICAL_RESEARCH", medicalResearch.PoiNameKey);
        Assert.Null(medicalResearch.PoiDescriptionNamespace);
        Assert.Null(medicalResearch.PoiDescriptionKey);
        Assert.Equal(13, UiQuestAreasBatch12Catalog.Entries.Count(static x => x.PoiDescriptionKey is not null));

        UiQuestAreasBatch12Entry generatorRoom = UiQuestAreasBatch12Catalog.Entries
            .Single(static x => x.Name == "DA_UIMetaData_QuestArea_TheDam_GeneratorRoom");
        Assert.Equal("UIQuestAreaMetaDataItem_3", generatorRoom.SubExportName);
        Assert.Equal("ID_LOCATION_DAM_GENERATORHALL", generatorRoom.PoiNameKey);
        Assert.Equal(13, UiQuestAreasBatch12Catalog.Entries.Count(static x => x.SubExportName == "UIQuestAreaMetaDataItem_0"));
    }

    [Fact]
    public void LocalizationNamespacesMatchExtractedBreakdown()
    {
        Assert.Equal(
            4,
            UiQuestAreasBatch12Catalog.Entries.Count(static x =>
                x.PoiNameNamespace == "/Game/Pioneer/UI/Localization/ST_Location_MountainCompound.ST_Location_MountainCompound"));
        Assert.Equal(
            9,
            UiQuestAreasBatch12Catalog.Entries.Count(static x =>
                x.PoiNameNamespace == "/Game/Pioneer/UI/Localization/ST_Location.ST_Location"));
        Assert.Equal(
            1,
            UiQuestAreasBatch12Catalog.Entries.Count(static x =>
                x.PoiNameNamespace == "/Game/Pioneer/UI/Localization/ST_Onboarding_Tooltips.ST_Onboarding_Tooltips"));
    }
}
