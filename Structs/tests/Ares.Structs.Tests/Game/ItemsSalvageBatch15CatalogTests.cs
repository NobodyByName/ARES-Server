using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatch15CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsSalvageBatch15Catalog.PackageCount);
        Assert.Equal(33, ItemsSalvageBatch15Catalog.ExportCount);
        Assert.Equal(25, ItemsSalvageBatch15Catalog.CompleteExportCount);
        Assert.Equal(8, ItemsSalvageBatch15Catalog.UndecodedExportCount);

        Assert.Equal(14, ItemsSalvageBatch15Catalog.PersistenceEntries.Count);
        Assert.Equal(8, ItemsSalvageBatch15Catalog.UiMetadataEntries.Count);
        Assert.Equal(3, ItemsSalvageBatch15Catalog.EffectEntries.Count);
        Assert.Equal(8, ItemsSalvageBatch15Catalog.UndecodedExports.Count);

        int completeCount = ItemsSalvageBatch15Catalog.PersistenceEntries.Count
            + ItemsSalvageBatch15Catalog.UiMetadataEntries.Count
            + ItemsSalvageBatch15Catalog.EffectEntries.Count;
        Assert.Equal(ItemsSalvageBatch15Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsSalvageBatch15Catalog.ExportCount,
            completeCount + ItemsSalvageBatch15Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimTagsAndAssetIds()
    {
        Assert.All(ItemsSalvageBatch15Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        ItemsSalvageBatch15PersistenceEntry first = ItemsSalvageBatch15Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Salvage_Mat_Snitch_Part");
        Assert.Equal("Online.Item.Salvage.Mat_Snitch_Part", first.IdentifierTagName);
        Assert.Equal(-943023152, first.AssetId);
    }

    [Fact]
    public void EffectsAndTraitsPreserveDecodedValuesAndNullUnresolvedRefs()
    {
        ItemsSalvageBatch15EffectEntry begin = ItemsSalvageBatch15Catalog.EffectEntries
            .Single(e => e.AssetName == "DA_CallReinforcements_Snitch_Part_Begin");
        Assert.NotNull(begin.NiagaraSettings);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Enemies/Snitch/NS_SnitchSkybeam.NS_SnitchSkybeam", begin.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.NotNull(begin.AudioSettings);
        Assert.Equal(2, begin.AudioSettings.FadeOutTime);
        Assert.Null(begin.CameraShakeSettings);

        ItemsSalvageBatch15EffectEntry end = ItemsSalvageBatch15Catalog.EffectEntries
            .Single(e => e.AssetName == "DA_CallReinforcements_Snitch_Part_End");
        Assert.Null(end.NiagaraSettings);
        Assert.NotNull(end.AudioSettings);
        Assert.Equal(0, end.AudioSettings.FadeOutTime);

        ItemsSalvageBatch15EffectEntry wasp = ItemsSalvageBatch15Catalog.EffectEntries
            .Single(e => e.AssetName == "DA_Explosion_Salvage_Mat_Wasp_Part");
        Assert.NotNull(wasp.NiagaraSettings);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Explosion/NS_Explosion_HEGrenade_Medium.NS_Explosion_HEGrenade_Medium", wasp.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.NotNull(wasp.CameraShakeSettings);
        Assert.True(wasp.CameraShakeSettings.EnableCameraShake);
        Assert.Null(wasp.CameraShakeSettings.CameraShakeClass);
        Assert.Equal(300, wasp.CameraShakeSettings.CameraShakeInnerRadius);
        Assert.Equal(3000, wasp.CameraShakeSettings.CameraShakeOuterRadius);

        ItemsSalvageBatch15UiMetadataEntry waspUi = ItemsSalvageBatch15Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Salvage_Mat_Wasp_Part");
        Assert.Single(waspUi.Traits);
        Assert.Equal(2, waspUi.ItemEffectData.Count);
        Assert.Equal(80, waspUi.ItemEffectData[0].ModifierValue);
        Assert.Equal(5, waspUi.ItemEffectData[1].ModifierValue);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullFields()
    {
        Assert.All(ItemsSalvageBatch15Catalog.UiMetadataEntries, entry =>
        {
            Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.NotNull(entry.Description);
            Assert.Null(entry.Description.Source);
            Assert.NotNull(entry.QualityLevel);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.BigIconPath);
        });

        Assert.All(ItemsSalvageBatch15Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.True(entry.SerialSize > 0);
        });
    }
}
