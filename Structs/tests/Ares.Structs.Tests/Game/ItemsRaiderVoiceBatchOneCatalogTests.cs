using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsRaiderVoiceBatchOneCatalogTests
{
    [Fact]
    public void Entries_MatchExtractedCountsAndCategories()
    {
        IReadOnlyList<ItemsRaiderVoiceBatchOneEntry> entries = ItemsRaiderVoiceBatchOneCatalog.Entries;
        Assert.Equal(12, entries.Count);
        Assert.Equal(12, entries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, entries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, entries.Select(e => e.AssetId).Distinct().Count());
        Assert.All(entries, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/RaiderVoice/", e.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:3a2e3362c240f94b", e.ExportClass);
            Assert.Equal(24, e.SerialSize);
        });

        Assert.Equal(2, entries.Count(e => e.CategoryFolder == "Root"));
        Assert.Equal(10, entries.Count(e => e.CategoryFolder.StartsWith("Voice", StringComparison.Ordinal)));
    }

    [Fact]
    public void Entries_ContainExpectedRootAndBoundaryVoices()
    {
        IReadOnlyList<ItemsRaiderVoiceBatchOneEntry> entries = ItemsRaiderVoiceBatchOneCatalog.Entries;

        ItemsRaiderVoiceBatchOneEntry slot = Assert.Single(entries, e => e.AssetName == "DA_RaiderVoiceSlot_Persistence");
        Assert.Equal("Online.Item.RaiderVoice.Slot", slot.IdentifierTag);
        Assert.Equal(997147605, slot.AssetId);

        ItemsRaiderVoiceBatchOneEntry treeRoot = Assert.Single(entries, e => e.AssetName == "DA_RaiderVoiceTreeRoot_Persistence");
        Assert.Equal("Online.Item.RaiderVoice.TreeRoot", treeRoot.IdentifierTag);
        Assert.Equal(-1660874047, treeRoot.AssetId);

        ItemsRaiderVoiceBatchOneEntry voice01 = Assert.Single(entries, e => e.AssetName == "DA_Persistence_RaiderVoice_Voice01");
        Assert.Equal("Online.Item.RaiderVoice.Voice01", voice01.IdentifierTag);
        Assert.Equal(-737796246, voice01.AssetId);

        ItemsRaiderVoiceBatchOneEntry voice10 = Assert.Single(entries, e => e.AssetName == "DA_Persistence_RaiderVoice_Voice10");
        Assert.Equal("Online.Item.RaiderVoice.Voice10", voice10.IdentifierTag);
        Assert.Equal(33405188, voice10.AssetId);
    }
}
