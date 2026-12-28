using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsDeployablesBatchFiveCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedFinalBatch()
    {
        Assert.Equal(5, ItemsDeployablesBatchFiveCatalog.AllPersistence.Length);
        Assert.Equal(4, ItemsDeployablesBatchFiveCatalog.AllAnimations.Length);
        Assert.Equal(3, ItemsDeployablesBatchFiveCatalog.AllPingInfos.Length);
        Assert.Single(ItemsDeployablesBatchFiveCatalog.AllEffects);
        Assert.Equal(4, ItemsDeployablesBatchFiveCatalog.AllMetaData.Length);

        HashSet<int> persistenceIds = ItemsDeployablesBatchFiveCatalog.AllPersistence
            .Select(static x => x.AssetId)
            .ToHashSet();
        Assert.Equal(5, persistenceIds.Count);

        HashSet<string> allPackages = ItemsDeployablesBatchFiveCatalog.AllPersistence.Select(static x => x.DataAssetPackage)
            .Concat(ItemsDeployablesBatchFiveCatalog.AllAnimations.Select(static x => x.DataAssetPackage))
            .Concat(ItemsDeployablesBatchFiveCatalog.AllPingInfos.Select(static x => x.DataAssetPackage))
            .Concat(ItemsDeployablesBatchFiveCatalog.AllEffects.Select(static x => x.DataAssetPackage))
            .Concat(ItemsDeployablesBatchFiveCatalog.AllMetaData.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(17, allPackages.Count);
    }

    [Fact]
    public void PersistenceAnimationPingAndEffectPreserveExactCookedValuesAndNulls()
    {
        ItemsDeployablesBatch5PersistenceDefinition meerkat = ItemsDeployablesBatchFiveCatalog.PersistenceSalvageMeerkatPart;
        Assert.Equal("Online.Item.Salvage.Mat_Meercat_Part", meerkat.IdentifierTag);
        Assert.Equal(-1407886517, meerkat.AssetId);

        Assert.Equal(1117674957, ItemsDeployablesBatchFiveCatalog.PersistenceLaserTrapSmokeGrenade.AssetId);
        Assert.Equal(-871523219, ItemsDeployablesBatchFiveCatalog.PersistenceLaserTrapStaminaDoT.AssetId);
        Assert.Equal(305351814, ItemsDeployablesBatchFiveCatalog.PersistenceLaserTrapThrowableDecoy.AssetId);
        Assert.Equal(1071164706, ItemsDeployablesBatchFiveCatalog.PersistenceLaunchPad.AssetId);

        ItemsDeployablesBatch5AnimationDefinition smokeAnim = ItemsDeployablesBatchFiveCatalog.AnimationLaserTrapSmokeGrenade;
        Assert.Equal(6.800001, smokeAnim.RightHandItemSize);
        Assert.Null(smokeAnim.SwagWeightScale);
        Assert.Null(smokeAnim.SwagRotFrequency);
        Assert.Null(smokeAnim.BasePosePath);
        Assert.Null(smokeAnim.PrimaryUseAnimationsPath);
        Assert.Null(smokeAnim.ArchetypeLocoStateAssetPath);

        ItemsDeployablesBatch5AnimationDefinition turretAnim = ItemsDeployablesBatchFiveCatalog.AnimationSalvageMeerkatPartTurret;
        Assert.Equal(0.3, turretAnim.SwagWeightScale);
        Assert.Equal(3.0, turretAnim.SwagRotFrequency);
        Assert.Equal(0.7, turretAnim.SwagRotationAlpha);

        Assert.All(ItemsDeployablesBatchFiveCatalog.AllPingInfos, static ping => Assert.Null(ping.TitleSource));
        Assert.Equal("DialogueBucketParameter.Item.LaserTrapSmoke", ItemsDeployablesBatchFiveCatalog.PingLaserTrapSmokeGrenade.DialogueTag);

        ItemsDeployablesBatch5EffectAssetDefinition effect = ItemsDeployablesBatchFiveCatalog.EffectMeerkatPartDeployed;
        Assert.True(effect.AttachToComponent);
        Assert.Equal(25.0, effect.NormalOffset);
        Assert.Equal(1.0, effect.FadeOutTime);
    }

    [Fact]
    public void MetaDataEntriesPreserveExactKeysEffectsAndExplicitNulls()
    {
        Assert.All(ItemsDeployablesBatchFiveCatalog.AllMetaData, static item =>
        {
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.OuterMetaDataProperties);
        });

        ItemsDeployablesBatch5MetaDataDefinition meerkatUi = ItemsDeployablesBatchFiveCatalog.UiSalvageMeerkatPart;
        Assert.Equal(":ID_ITEMDESCRIPTIONS_SALVAGE_MEERKAT_DRIVER", meerkatUi.DescriptionKey);
        Assert.Equal(3, meerkatUi.QualityLevel);
        Assert.Null(meerkatUi.ItemEffectData);

        ItemsDeployablesBatch5MetaDataDefinition staminaUi = ItemsDeployablesBatchFiveCatalog.UiLaserTrapStaminaDoT;
        Assert.NotNull(staminaUi.ItemEffectData);
        Assert.Equal(3, staminaUi.ItemEffectData.Value.Length);
        Assert.Equal(25.0, staminaUi.ItemEffectData.Value[0].ModifierValue);
        Assert.Equal(20.0, staminaUi.ItemEffectData.Value[1].ModifierValue);
        Assert.Equal(7.5, staminaUi.ItemEffectData.Value[2].ModifierValue);
    }
}
