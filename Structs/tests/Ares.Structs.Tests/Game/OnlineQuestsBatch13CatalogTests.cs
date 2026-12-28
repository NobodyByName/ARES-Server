using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch13CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedOnlineQuestsBatch13Packages()
    {
        Assert.Equal(25, OnlineQuestsBatch13Catalog.TotalPackageCount);
        Assert.Equal(OnlineQuestsBatch13Catalog.TotalPackageCount, OnlineQuestsBatch13Catalog.Entries.Length);
    }

    [Fact]
    public void Entries_PreserveExplicitNullsAndSharedSourceNames()
    {
        int withoutName = 0;
        int withoutLimit = 0;

        foreach (OnlineQuestBatch13Entry entry in OnlineQuestsBatch13Catalog.Entries)
        {
            Assert.Equal("complete", entry.SchemaStatus);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTag));

            if (entry.Name is null)
            {
                withoutName++;
                Assert.Equal("DA_InteractQuest_TheDam_LidarDevice", entry.AssetName);
            }

            if (entry.LimitInteractionToQuestHavers is null)
            {
                withoutLimit++;
                Assert.Equal("DA_InteractQuest_Spaceport_PowerOut1_2", entry.AssetName);
            }
        }

        Assert.Equal(1, withoutName);
        Assert.Equal(1, withoutLimit);

        OnlineQuestBatch13Entry journal1 = OnlineQuestsBatch13Catalog.Entries[15];
        OnlineQuestBatch13Entry journal2 = OnlineQuestsBatch13Catalog.Entries[16];
        Assert.Equal("Celeste's Journal", journal1.Name);
        Assert.Equal("Celeste's Journal", journal2.Name);
    }
}
