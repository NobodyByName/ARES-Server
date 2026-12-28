using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsWeaponModBatchSixCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedFinalBatch()
    {
        Assert.Equal(5, ItemsWeaponModBatchSixCatalog.AllPersistence.Length);
        Assert.Equal(4, ItemsWeaponModBatchSixCatalog.AllVisuals.Length);
        Assert.Equal(4, ItemsWeaponModBatchSixCatalog.AllMetaData.Length);

        HashSet<int> persistenceIds = [.. ItemsWeaponModBatchSixCatalog.AllPersistence
            .Select(static x => x.AssetId)];
        Assert.Equal(5, persistenceIds.Count);

        HashSet<string> allPackages = [.. ItemsWeaponModBatchSixCatalog.AllPersistence.Select(static x => x.DataAssetPackage)
            .Concat(ItemsWeaponModBatchSixCatalog.AllVisuals.Select(static x => x.DataAssetPackage))
            .Concat(ItemsWeaponModBatchSixCatalog.AllMetaData.Select(static x => x.DataAssetPackage))];
        Assert.Equal(13, allPackages.Count);
    }

    [Fact]
    public void PersistenceAndVisualEntriesPreserveExactCookedValuesAndNulls()
    {
        Assert.Equal(1770709752, ItemsWeaponModBatchSixCatalog.PersistenceMuzzleGatler01.AssetId);
        Assert.Equal(1921518029, ItemsWeaponModBatchSixCatalog.PersistenceMuzzleSilencer02.AssetId);
        Assert.Equal(-621597590, ItemsWeaponModBatchSixCatalog.PersistenceMuzzleSilencer03.AssetId);
        Assert.Equal(-1570319542, ItemsWeaponModBatchSixCatalog.PersistenceShotgunMuzzleChoke01.AssetId);
        Assert.Equal(-1682300422, ItemsWeaponModBatchSixCatalog.PersistenceShotgunMuzzleChoke02.AssetId);

        foreach (ItemsWeaponModBatch6VisualDefinition visual in ItemsWeaponModBatchSixCatalog.AllVisuals)
        {
            Assert.True(visual.Audio);
            Assert.True(visual.VisualPart);
            Assert.Equal("Muzzle", visual.AttachmentSocket);
            Assert.Null(visual.MeshPath);
            Assert.Null(visual.AudioLayerPath);
        }

        Assert.Equal(0.78, ItemsWeaponModBatchSixCatalog.VisualMuzzleSilencer01.Suppressed);
        Assert.Equal(0.9, ItemsWeaponModBatchSixCatalog.VisualMuzzleSilencer02.Suppressed);
        Assert.Equal(1.0, ItemsWeaponModBatchSixCatalog.VisualMuzzleSilencer03.Suppressed);
        Assert.Equal(2, ItemsWeaponModBatchSixCatalog.VisualMuzzleSilencer03.MuzzleVfxType);

        ItemsWeaponModBatch6VisualDefinition chokeVisual = ItemsWeaponModBatchSixCatalog.VisualShotgunMuzzleChoke01;
        Assert.True(chokeVisual.DisableRemoteAudio);
        Assert.Equal(1.0, chokeVisual.MuzzlePitch);
        Assert.Equal(0.15, chokeVisual.Suppressed);
        Assert.Null(chokeVisual.MuzzleVfxType);
    }

    [Fact]
    public void MetaDataEntriesPreserveExactKeysEffectsAndExplicitNulls()
    {
        foreach (ItemsWeaponModBatch6MetaDataDefinition item in ItemsWeaponModBatchSixCatalog.AllMetaData)
        {
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.OuterMetaDataProperties);
        }

        ItemsWeaponModBatch6MetaDataDefinition sil3 = ItemsWeaponModBatchSixCatalog.UiMuzzleSilencer03;
        Assert.Equal(4, sil3.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_FIREARMMODS_SILENCER_III", sil3.ItemNameKey);
        Assert.Equal(2, sil3.ItemEffectData.Length);
        Assert.Equal(60.0, sil3.ItemEffectData[0].ModifierValue);
        Assert.Equal(0, sil3.ItemEffectData[0].EffectType);
        Assert.Equal("ID_ITEMSTATS_MODIFIERS_DURABILITYBURNRATE_NEGATIVE", sil3.ItemEffectData[1].TextFormatKey);
        Assert.Equal(20.0, sil3.ItemEffectData[1].ModifierValue);
        Assert.Equal(1, sil3.ItemEffectData[1].EffectType);

        ItemsWeaponModBatch6MetaDataDefinition chokeUi = ItemsWeaponModBatchSixCatalog.UiShotgunMuzzleChoke01;
        Assert.Equal(1, chokeUi.QualityLevel);
        Assert.Equal("ID_ITEMSTATS_MODIFIERS_BASEDISPERSION_POSITIVE", chokeUi.ItemEffectData[0].TextFormatKey);
        Assert.Equal(10.0, chokeUi.ItemEffectData[0].ModifierValue);
    }
}
