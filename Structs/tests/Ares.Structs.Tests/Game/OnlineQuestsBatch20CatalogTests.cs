using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch20CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedOnlineQuestsBatch20Packages()
    {
        Assert.Equal(25, OnlineQuestsBatch20Catalog.TotalPackageCount);
        Assert.Equal(OnlineQuestsBatch20Catalog.TotalPackageCount, OnlineQuestsBatch20Catalog.Entries.Length);
    }

    [Fact]
    public void Entries_PreserveExplicitNullsAndVerbatimSourceNames()
    {
        int areaCount = 0;
        int sharedProjectEcho4Count = 0;
        int stableHousingCount = 0;

        foreach (OnlineQuestBatch20Entry entry in OnlineQuestsBatch20Catalog.Entries)
        {
            Assert.Equal("complete", entry.SchemaStatus);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTag));

            if (entry.AssetName.StartsWith("DA_QuestArea_", StringComparison.Ordinal))
            {
                areaCount++;
                Assert.Null(entry.Name);
                Assert.Null(entry.LimitInteractionToQuestHavers);
            }
            else
            {
                Assert.NotNull(entry.Name);
                Assert.True(entry.LimitInteractionToQuestHavers);
            }

            if (entry.AssetName.StartsWith("DA_InteractionQuest_StableHouseing", StringComparison.Ordinal))
            {
                stableHousingCount++;
                Assert.Equal("Stable Housing", entry.Name);
                Assert.Contains("StableHousing", entry.IdentifierTag, StringComparison.Ordinal);
            }

            if (entry.AssetName.StartsWith("DA_InteractionQuest_ProjectEcho2_", StringComparison.Ordinal)
                && !entry.AssetName.EndsWith("_roof", StringComparison.Ordinal))
            {
                sharedProjectEcho4Count++;
                Assert.Equal("Project Echostride 4", entry.Name);
            }
        }

        Assert.Equal(3, areaCount);
        Assert.Equal(3, stableHousingCount);
        Assert.Equal(4, sharedProjectEcho4Count);
    }
}
