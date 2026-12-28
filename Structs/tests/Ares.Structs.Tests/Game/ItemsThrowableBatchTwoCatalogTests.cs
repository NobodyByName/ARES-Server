using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsThrowableBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedFinalBatch()
    {
        Assert.Equal(8, ItemsThrowableBatchTwoCatalog.AllPersistence.Length);
        Assert.Equal(7, ItemsThrowableBatchTwoCatalog.AllAnimations.Length);
        Assert.Equal(14, ItemsThrowableBatchTwoCatalog.AllMetaData.Length);

        HashSet<int> persistenceIds = ItemsThrowableBatchTwoCatalog.AllPersistence
            .Select(static x => x.AssetId)
            .ToHashSet();
        Assert.Equal(8, persistenceIds.Count);

        HashSet<string> allPackages = ItemsThrowableBatchTwoCatalog.AllPersistence.Select(static x => x.DataAssetPackage)
            .Concat(ItemsThrowableBatchTwoCatalog.AllAnimations.Select(static x => x.DataAssetPackage))
            .Concat(ItemsThrowableBatchTwoCatalog.AllMetaData.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(29, allPackages.Count);
    }

    [Fact]
    public void PersistenceAndAnimationEntriesPreserveExactCookedValuesAndNulls()
    {
        ItemsThrowableBatch2PersistenceDefinition tarragon = ItemsThrowableBatchTwoCatalog.PersistenceSalvageTarragonPart;
        Assert.Equal("Online.Item.Salvage.Mat_Tarragon_Part", tarragon.IdentifierTag);
        Assert.Equal(545423693, tarragon.AssetId);

        Assert.Equal(-153748567, ItemsThrowableBatchTwoCatalog.PersistenceTrailblazer.AssetId);
        Assert.Equal(731672158, ItemsThrowableBatchTwoCatalog.PersistenceTempPhysicsSpread.AssetId);
        Assert.Equal(866643291, ItemsThrowableBatchTwoCatalog.PersistenceStaminaDoTGrenade.AssetId);
        Assert.Equal(-1268138127, ItemsThrowableBatchTwoCatalog.PersistenceSmokeGrenadeSmall.AssetId);
        Assert.Equal(984123027, ItemsThrowableBatchTwoCatalog.PersistenceSmokeGrenade.AssetId);
        Assert.Equal(2121538320, ItemsThrowableBatchTwoCatalog.PersistenceShrapnelGrenade.AssetId);
        Assert.Equal(-1074160440, ItemsThrowableBatchTwoCatalog.PersistenceScatterMissileGrenade.AssetId);

        ItemsThrowableBatch2AnimationDefinition tarragonAnim = ItemsThrowableBatchTwoCatalog.AnimationContainerSalvageTarragonPart;
        Assert.Equal("Animation.Item.Gadget.Throwable.Grenade", tarragonAnim.AnimationTag);
        Assert.Equal(6.0, tarragonAnim.RightHandItemSize);
        Assert.Equal(3, tarragonAnim.LeftHandItemShape);
        Assert.Null(tarragonAnim.LeftHandItemSize);
        Assert.Null(tarragonAnim.BasePosePath);
        Assert.Null(tarragonAnim.PrimaryUseAnimationsPath);

        ItemsThrowableBatch2AnimationDefinition gadgetAnim = ItemsThrowableBatchTwoCatalog.AnimationGadgetGrenadePrimary;
        Assert.Equal(1, gadgetAnim.GadgetBlendMode);
        Assert.Null(gadgetAnim.AnimationTag);
        Assert.Null(gadgetAnim.RightHandItemSize);
    }

    [Fact]
    public void MetaDataEntriesPreserveExactKeysTraitsEffectsAndExplicitNulls()
    {
        Assert.All(ItemsThrowableBatchTwoCatalog.AllMetaData, static item =>
        {
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.OuterMetaDataProperties);
        });

        ItemsThrowableBatch2MetaDataDefinition shrapnel = ItemsThrowableBatchTwoCatalog.UiShrapnelGrenade;
        Assert.Equal("ST_ITEMDESC_SHRAPNELGRENADE", shrapnel.DescriptionKey);
        Assert.Equal(2, shrapnel.QualityLevel);
        Assert.NotNull(shrapnel.Traits);
        Assert.Equal("ID_INFOROW_DMGBONUS_LIGHTAMMO", shrapnel.Traits.Value[0].DescriptionKey);
        Assert.NotNull(shrapnel.ItemEffectData);
        Assert.Equal(60.0, shrapnel.ItemEffectData.Value[0].ModifierValue);
        Assert.Equal(6.0, shrapnel.ItemEffectData.Value[1].ModifierValue);

        ItemsThrowableBatch2MetaDataDefinition stats = ItemsThrowableBatchTwoCatalog.UiTaggingGrenadeStats;
        Assert.Null(stats.ItemNameKey);
        Assert.Null(stats.DescriptionKey);
        Assert.Null(stats.QualityLevel);
        Assert.Null(stats.DisplayTags);
        Assert.Null(stats.IconPath);
        Assert.Null(stats.BigIconPath);

        ItemsThrowableBatch2MetaDataDefinition snowball = ItemsThrowableBatchTwoCatalog.UiSnowball;
        Assert.Null(snowball.QualityLevel);
        Assert.Null(snowball.ItemEffectData);

        ItemsThrowableBatch2MetaDataDefinition tarragonUi = ItemsThrowableBatchTwoCatalog.UiSalvageTarragonPart;
        Assert.Equal("ID_ITEMNAMES_TARRAGON_PART_ALT2", tarragonUi.ItemNameKey);
        Assert.NotNull(tarragonUi.Traits);
        Assert.Equal("ID_ITEMDESCRIPTIONS_SALVAGE_TARRAGON_PART", tarragonUi.Traits.Value[0].DescriptionKey);
    }
}
