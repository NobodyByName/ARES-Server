using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchThirteenCatalogTests
{
    [Fact]
    public void ContainsAllTwentyFivePackagesWithExpectedExportCounts()
    {
        Assert.Equal(12, ItemsSalvageBatchThirteenCatalog.PersistenceEntries.Count);
        Assert.Equal(10, ItemsSalvageBatchThirteenCatalog.UiMetadataEntries.Count);
        Assert.Equal(3, ItemsSalvageBatchThirteenCatalog.EffectEntries.Count);
        Assert.All(
            ItemsSalvageBatchThirteenCatalog.UiMetadataEntries,
            entry =>
            {
                Assert.Null(entry.OuterExportImportRef);
                Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.OuterExportStatus);
                Assert.Null(entry.ItemName.Source);
                Assert.Null(entry.Description.Source);
            });
    }

    [Fact]
    public void PreservesExactPersistenceAndUiMetadataValues()
    {
        ItemsSalvageBatchThirteenPersistenceEntry hornetPersist =
            ItemsSalvageBatchThirteenCatalog.PersistenceEntries.Single(e => e.AssetName == "DA_Persistence_Salvage_Mat_Hornet_Part");
        Assert.Equal("Online.Item.Salvage.Mat_Hornet_Part", hornetPersist.IdentifierTagName);
        Assert.Equal(1004483718, hornetPersist.AssetId);

        ItemsSalvageBatchThirteenPersistenceEntry heavyGunPersist =
            ItemsSalvageBatchThirteenCatalog.PersistenceEntries.Single(e => e.AssetName == "DA_Persistence_Salvage_Mat_HeavyGunParts");
        Assert.Equal("Online.Item.Salvage.Mat_HeavyGunParts", heavyGunPersist.IdentifierTagName);
        Assert.Equal(-1903407680, heavyGunPersist.AssetId);

        ItemsSalvageBatchThirteenUiMetadataEntry hornetUi =
            ItemsSalvageBatchThirteenCatalog.UiMetadataEntries.Single(e => e.AssetName == "DA_UIMetaData_Salvage_Mat_Hornet_Part");
        Assert.Equal(3, hornetUi.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_HORNET_DRIVER", hornetUi.ItemName.Key);
        Assert.NotNull(hornetUi.Traits);
        Assert.Single(hornetUi.Traits);
        Assert.Null(hornetUi.Traits[0].HeaderText.Namespace);
        Assert.NotNull(hornetUi.ItemEffectData);
        Assert.Equal(3, hornetUi.ItemEffectData.Count);
        Assert.Equal(0.5d, hornetUi.ItemEffectData[1].ModifierValue);

        ItemsSalvageBatchThirteenUiMetadataEntry waspUi =
            ItemsSalvageBatchThirteenCatalog.UiMetadataEntries.Single(e => e.AssetName == "DA_UIMetaData_Salvage_Mat_Damaged_Wasp_Part");
        Assert.Equal(1, waspUi.QualityLevel);
        Assert.Null(waspUi.Traits);
        Assert.Null(waspUi.ItemEffectData);
    }

    [Fact]
    public void PreservesExactEffectPropertiesAndNullAbsentFields()
    {
        ItemsSalvageBatchThirteenEffectEntry activeStun =
            ItemsSalvageBatchThirteenCatalog.EffectEntries.Single(e => e.AssetName == "DA_Effect_Salvage_Mat_Hornet_Part_ActiveStun");
        Assert.True(activeStun.NiagaraAttachToComponent);
        Assert.Null(activeStun.NiagaraAttachmentRule);
        Assert.Equal(0.25d, activeStun.AudioFadeOutTime);
        Assert.Null(activeStun.CameraShakeClassImportIndex);
        Assert.Equal(300d, activeStun.CameraShakeInnerRadius);
        Assert.Null(activeStun.CameraShakeOuterRadius);

        ItemsSalvageBatchThirteenEffectEntry endExplosion =
            ItemsSalvageBatchThirteenCatalog.EffectEntries.Single(e => e.AssetName == "DA_Effect_Salvage_Mat_Hornet_Part_EndExplosion");
        Assert.Equal(-2, endExplosion.CameraShakeClassImportIndex);
        Assert.Equal(3000d, endExplosion.CameraShakeOuterRadius);
        Assert.Equal(2d, endExplosion.DefaultDecalRandomScaleFactor);

        ItemsSalvageBatchThirteenEffectEntry zap =
            ItemsSalvageBatchThirteenCatalog.EffectEntries.Single(e => e.AssetName == "DA_Effect_Salvage_Mat_Hornet_Part_Zap");
        Assert.Equal(2, zap.NiagaraAttachmentRule);
        Assert.Null(zap.DefaultNiagaraSystemPath);
        Assert.Equal(-2, zap.CameraShakeClassImportIndex);
    }
}
