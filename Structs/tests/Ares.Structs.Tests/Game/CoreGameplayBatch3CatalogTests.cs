using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class CoreGameplayBatch3CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedCoreGameplayBatch3Packages()
    {
        Assert.Equal(25, CoreGameplayBatch3Catalog.TotalPackageCount);
        Assert.Equal(4, CoreGameplayBatch3Catalog.ExtractionPoints.Length);
        Assert.Equal(21, CoreGameplayBatch3Catalog.PingInfos.Length);
        Assert.Equal(
            CoreGameplayBatch3Catalog.TotalPackageCount,
            CoreGameplayBatch3Catalog.ExtractionPoints.Length + CoreGameplayBatch3Catalog.PingInfos.Length);
    }

    [Fact]
    public void ExtractionPoints_HaveCompleteStringTableAndDialogueValues()
    {
        foreach (CoreGameplayBatch3ExtractionPointEntry entry in CoreGameplayBatch3Catalog.ExtractionPoints)
        {
            Assert.Equal("complete", entry.SchemaStatus);
            Assert.False(string.IsNullOrWhiteSpace(entry.TitleText.Namespace));
            Assert.False(string.IsNullOrWhiteSpace(entry.TitleText.Key));
            Assert.False(string.IsNullOrWhiteSpace(entry.DescriptiveText.Namespace));
            Assert.False(string.IsNullOrWhiteSpace(entry.DescriptiveText.Key));
            Assert.False(string.IsNullOrWhiteSpace(entry.DialogueTag));
        }

        CoreGameplayBatch3ExtractionPointEntry hatch = CoreGameplayBatch3Catalog.ExtractionPoints[0];
        Assert.Equal("DA_ExtractionPoint_TBG_HatchVillage", hatch.AssetName);
        Assert.Equal("ID_EXTRACTIONPOINTS_BLUEGATE_VILLAGEHATCH", hatch.TitleText.Key);
        Assert.Equal("DialogueBucketParameter.POI.Extraction.Hatch.Lucky", hatch.DialogueTag);
    }

    [Fact]
    public void PingInfos_PreserveObjectTagPresenceAndExplicitNulls()
    {
        int withObjectTag = 0;
        int withoutObjectTag = 0;

        foreach (CoreGameplayBatch3PingInfoEntry entry in CoreGameplayBatch3Catalog.PingInfos)
        {
            Assert.Equal("complete", entry.SchemaStatus);
            Assert.False(string.IsNullOrWhiteSpace(entry.Title.Namespace));
            Assert.False(string.IsNullOrWhiteSpace(entry.Title.Key));
            Assert.False(string.IsNullOrWhiteSpace(entry.IconPath));
            Assert.False(string.IsNullOrWhiteSpace(entry.DialogueTag));

            if (entry.ObjectTag is null)
            {
                withoutObjectTag++;
            }
            else
            {
                withObjectTag++;
            }
        }

        Assert.Equal(6, withObjectTag);
        Assert.Equal(15, withoutObjectTag);
    }
}
