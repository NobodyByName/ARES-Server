using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsPlayerCardsBatchOneCatalogTests
{
    [Fact]
    public void Entries_MatchExtractedCountsAndCategories()
    {
        IReadOnlyList<ItemsPlayerCardsBatchOneEntry> entries = ItemsPlayerCardsBatchOneCatalog.Entries;
        Assert.Equal(16, entries.Count);
        Assert.Equal(16, entries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(16, entries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(16, entries.Select(e => e.AssetId).Distinct().Count());
        Assert.All(entries, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/PlayerCards/", e.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:3a2e3362c240f94b", e.ExportClass);
            Assert.Equal(24, e.SerialSize);
        });

        Assert.Equal(3, entries.Count(e => e.CategoryFolder == "Backgrounds"));
        Assert.Equal(2, entries.Count(e => e.CategoryFolder == "Badges"));
        Assert.Equal(4, entries.Count(e => e.CategoryFolder == "Frames"));
        Assert.Equal(2, entries.Count(e => e.CategoryFolder == "Poses"));
        Assert.Equal(5, entries.Count(e => e.CategoryFolder == "Slot"));
    }

    [Fact]
    public void Entries_PreserveVerbatimDoubleUnderscoreSlotNames()
    {
        IReadOnlyList<ItemsPlayerCardsBatchOneEntry> entries = ItemsPlayerCardsBatchOneCatalog.Entries;
        Assert.Equal(4, entries.Count(e => e.AssetName.Contains("__Persistence", StringComparison.Ordinal)));

        ItemsPlayerCardsBatchOneEntry badge01Slot = Assert.Single(entries, e => e.AssetName == "DA_OI_PlayerCard_Slot_Badge_01__Persistence");
        Assert.Equal("Online.Item.PlayerCard.Slot.Badge01", badge01Slot.IdentifierTag);
        Assert.Equal(-1227990648, badge01Slot.AssetId);

        ItemsPlayerCardsBatchOneEntry bgSlot = Assert.Single(entries, e => e.AssetName == "DA_OI_PlayerCard_Slot_Background_Persistence");
        Assert.Equal("Online.Item.PlayerCard.Slot.Background", bgSlot.IdentifierTag);
        Assert.Equal(1495432647, bgSlot.AssetId);
    }
}
