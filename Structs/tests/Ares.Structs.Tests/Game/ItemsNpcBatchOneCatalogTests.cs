using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsNpcBatchOneCatalogTests
{
    [Fact]
    public void PersistenceEntries_MatchExtractedCountsAndUniqueIdentifiers()
    {
        IReadOnlyList<ItemsNpcBatchOnePersistenceEntry> entries = ItemsNpcBatchOneCatalog.PersistenceEntries;
        Assert.Equal(8, entries.Count);
        Assert.Equal(8, entries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, entries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, entries.Select(e => e.AssetId).Distinct().Count());
        Assert.All(entries, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/NPC/", e.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:3a2e3362c240f94b", e.ExportClass);
        });

        ItemsNpcBatchOnePersistenceEntry apollo = Assert.Single(entries, e => e.NpcFolder == "Apollo");
        Assert.Equal("Online.Item.NPC.Apollo", apollo.IdentifierTag);
        Assert.Equal(-413627600, apollo.AssetId);

        ItemsNpcBatchOnePersistenceEntry lance = Assert.Single(entries, e => e.NpcFolder == "Lance");
        Assert.Equal("Online.Item.NPC.Lance", lance.IdentifierTag);
        Assert.Equal(1308805230, lance.AssetId);
        Assert.Equal(40, lance.SerialSize);
    }

    [Fact]
    public void NpcUiMetaDataEntries_PreserveOptionalFieldsAndNulls()
    {
        IReadOnlyList<ItemsNpcBatchOneUiMetaDataEntry> entries = ItemsNpcBatchOneCatalog.NpcUiMetaDataEntries;
        Assert.Equal(8, entries.Count);
        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:33b8d32791485d48", e.ExportClass);
            Assert.Null(e.PersistenceDataAssetPath);
            Assert.NotNull(e.DisplayName);
            Assert.Null(e.DisplayName.Source);
        });

        ItemsNpcBatchOneUiMetaDataEntry juanito = Assert.Single(entries, e => e.NpcFolder == "Juanito");
        Assert.True(juanito.PreferHiddenDisplayName);
        Assert.Equal("UI.Video.NPC.Juanito.Unlock", juanito.CelebrationVideoTag);
        Assert.Equal("ID_TRADES_JUANITO_SUBTITLE", juanito.CelebrationVideoSubHeader?.Key);
        Assert.Equal("/Game/Pioneer/UI/Assets/Images/NPC/miniature_portraits/T_UI_TRADER_Ermal.T_UI_TRADER_Ermal", juanito.IconPath);

        ItemsNpcBatchOneUiMetaDataEntry posh = Assert.Single(entries, e => e.NpcFolder == "Posh");
        Assert.Null(posh.PreviewImagePath);
        Assert.Null(posh.SceneTag);
        Assert.Null(posh.CloseUpSceneTag);

        ItemsNpcBatchOneUiMetaDataEntry celeste = Assert.Single(entries, e => e.NpcFolder == "Celeste");
        Assert.Null(celeste.LocationName);
    }

    [Fact]
    public void GameplayUnlockAndUndecodedExports_MatchExtractedCounts()
    {
        ItemsNpcBatchOneGameplayMetaDataEntry gameplay = Assert.Single(ItemsNpcBatchOneCatalog.GameplayUiMetaDataEntries);
        Assert.Equal("Juanito", gameplay.NpcFolder);
        Assert.Equal("ScriptImport:ebe6411796c0f47", gameplay.ExportClass);
        Assert.Equal(-8, gameplay.PersistenceDataAssetImportIndex);
        Assert.Null(gameplay.PersistenceDataAssetPath);
        Assert.Equal("ID_JUANITO_NAME", gameplay.ItemName?.Key);
        Assert.Null(gameplay.ItemName?.Source);

        ItemsNpcBatchOneUnlockMetaDataEntry unlock = Assert.Single(ItemsNpcBatchOneCatalog.UnlockUiMetaDataEntries);
        Assert.Equal("Juanito", unlock.NpcFolder);
        Assert.Equal("ScriptImport:25d483b14c588b7a", unlock.ExportClass);
        Assert.True(unlock.ShouldCelebrateUnlock);
        Assert.Null(unlock.PersistenceDataAssetPath);
        Assert.Equal("ID_CHARACTERSCREEN_SKINPROGRESSION_LEVELUP_REWARD", unlock.UnlockDescription?.Key);

        IReadOnlyList<ItemsNpcBatchOneUndecodedExportEntry> undecoded = ItemsNpcBatchOneCatalog.UndecodedExports;
        Assert.Equal(10, undecoded.Count);
        Assert.All(undecoded, u =>
        {
            Assert.Equal("ScriptImport:2b79c39079edd6b7", u.ExportClass);
            Assert.Equal(14, u.SerialSize);
            Assert.Null(u.Properties);
        });
    }
}
