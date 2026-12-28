using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestsBatch4CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedOnlineQuestsBatch4Packages()
    {
        Assert.Equal(25, OnlineQuestsBatch4Catalog.TotalPackageCount);
        Assert.Equal(OnlineQuestsBatch4Catalog.TotalPackageCount, OnlineQuestsBatch4Catalog.Entries.Length);
    }

    [Fact]
    public void Entries_PreserveExplicitNullsAndExactSourceSpellings()
    {
        int withoutName = 0;
        int withoutLimit = 0;

        foreach (OnlineQuestBatch4Entry entry in OnlineQuestsBatch4Catalog.Entries)
        {
            Assert.Equal("complete", entry.SchemaStatus);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTag));

            if (entry.Name is null)
            {
                withoutName++;
            }

            if (entry.LimitInteractionToQuestHavers is null)
            {
                withoutLimit++;
            }
        }

        Assert.Equal(4, withoutName);
        Assert.Equal(7, withoutLimit);

        OnlineQuestBatch4Entry pharmacy = OnlineQuestsBatch4Catalog.Entries[3];
        Assert.Equal("DA_InteractQuest_BuriedCity_Pharmacy1_1", pharmacy.AssetName);
        Assert.Equal("Online.Quest.Interact.BuriedCity.PiazaRosa.Pharmacy1_1", pharmacy.IdentifierTag);

        OnlineQuestBatch4Entry tampering1 = OnlineQuestsBatch4Catalog.Entries[8];
        OnlineQuestBatch4Entry tampering2 = OnlineQuestsBatch4Catalog.Entries[9];
        Assert.Equal("Solar tampering 1", tampering1.Name);
        Assert.Equal("Solar tampering 1", tampering2.Name);
    }
}
