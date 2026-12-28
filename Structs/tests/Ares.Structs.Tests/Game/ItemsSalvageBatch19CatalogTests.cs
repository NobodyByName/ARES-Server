using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatch19CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsSalvageBatch19Catalog.PackageCount);
        Assert.Equal(37, ItemsSalvageBatch19Catalog.ExportCount);
        Assert.Equal(25, ItemsSalvageBatch19Catalog.CompleteExportCount);
        Assert.Equal(12, ItemsSalvageBatch19Catalog.UndecodedExportCount);

        Assert.Equal(12, ItemsSalvageBatch19Catalog.PersistenceEntries.Count);
        Assert.Equal(12, ItemsSalvageBatch19Catalog.UiMetadataEntries.Count);
        Assert.Single(ItemsSalvageBatch19Catalog.EffectEntries);
        Assert.Equal(12, ItemsSalvageBatch19Catalog.UndecodedExports.Count);

        int completeCount = ItemsSalvageBatch19Catalog.PersistenceEntries.Count
            + ItemsSalvageBatch19Catalog.UiMetadataEntries.Count
            + ItemsSalvageBatch19Catalog.EffectEntries.Count;
        Assert.Equal(ItemsSalvageBatch19Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsSalvageBatch19Catalog.ExportCount,
            completeCount + ItemsSalvageBatch19Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceAndQualityLevelEntriesPreserveExactValuesAndNulls()
    {
        Assert.All(ItemsSalvageBatch19Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        int qualityPresent = ItemsSalvageBatch19Catalog.UiMetadataEntries.Count(e => e.QualityLevel is not null);
        int qualityAbsent = ItemsSalvageBatch19Catalog.UiMetadataEntries.Count(e => e.QualityLevel is null);
        Assert.Equal(10, qualityPresent);
        Assert.Equal(2, qualityAbsent);

        ItemsSalvageBatch19UiMetadataEntry blueprint = ItemsSalvageBatch19Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Salvage_PurificationSystemBlueprint");
        Assert.Null(blueprint.QualityLevel);

        ItemsSalvageBatch19UiMetadataEntry questPatch = ItemsSalvageBatch19Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Salvage_Quest_AivasPatch");
        Assert.Null(questPatch.QualityLevel);
    }

    [Fact]
    public void EffectAndTraitsPreserveDecodedValuesAndNullUnresolvedRefs()
    {
        ItemsSalvageBatch19EffectEntry effect = ItemsSalvageBatch19Catalog.EffectEntries
            .Single(e => e.AssetName == "DA_Effect_Salvage_PopPart_PreExplosion");
        Assert.NotNull(effect.NiagaraSettings);
        Assert.Null(effect.NiagaraSettings.AttachToComponent);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Items/SalvagedPopPart/NS_SalvagePopPart_PreExplosion.NS_SalvagePopPart_PreExplosion", effect.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.NotNull(effect.AudioSettings);
        Assert.Equal("/Game/Pioneer/Audio/Drones/RollBot/RollBot_PrepareSelfDestruct.RollBot_PrepareSelfDestruct", effect.AudioSettings.DefaultSoundPath);
        Assert.NotNull(effect.CameraShakeSettings);
        Assert.Null(effect.CameraShakeSettings.EnableCameraShake);
        Assert.Null(effect.CameraShakeSettings.CameraShakeClass);
        Assert.Equal(5000, effect.CameraShakeSettings.CameraShakeInnerRadius);
        Assert.Equal(20000, effect.CameraShakeSettings.CameraShakeOuterRadius);

        ItemsSalvageBatch19UiMetadataEntry popPart = ItemsSalvageBatch19Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Salvage_PopPart");
        Assert.Single(popPart.Traits);
        Assert.Equal(1, popPart.Traits[0].DisplayType);
        Assert.Equal("ID_ITEMDESC_USEINDICATORS_POPPART", popPart.Traits[0].DescriptionText!.Key);
        Assert.Equal(0, popPart.Traits[0].ModifierValue);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullFields()
    {
        Assert.All(ItemsSalvageBatch19Catalog.UiMetadataEntries, entry =>
        {
            Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.NotNull(entry.Description);
            Assert.Null(entry.Description.Source);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.BigIconPath);
        });

        Assert.All(ItemsSalvageBatch19Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.Equal(14, entry.SerialSize);
        });
    }
}
