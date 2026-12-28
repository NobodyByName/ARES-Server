using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch9CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedOnlineQuestsBatch9Packages()
    {
        Assert.Equal(25, OnlineQuestsBatch9Catalog.TotalPackageCount);
        Assert.Equal(OnlineQuestsBatch9Catalog.TotalPackageCount, OnlineQuestsBatch9Catalog.Entries.Length);
    }

    [Fact]
    public void Entries_PreserveExplicitNullsAndVerbatimSourceNames()
    {
        int areaCount = 0;
        int interactionCount = 0;

        foreach (OnlineQuestBatch9Entry entry in OnlineQuestsBatch9Catalog.Entries)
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
                interactionCount++;
                Assert.False(string.IsNullOrWhiteSpace(entry.Name));
                Assert.True(entry.LimitInteractionToQuestHavers);
            }
        }

        Assert.Equal(3, areaCount);
        Assert.Equal(22, interactionCount);

        OnlineQuestBatch9Entry courier = OnlineQuestsBatch9Catalog.Entries[4];
        Assert.Equal("DA_InteractionQuest_Skybucket_ScanCrashedARC_Courier", courier.AssetName);
        Assert.Equal("Scan Crashed ARC Probe", courier.Name);
    }
}
