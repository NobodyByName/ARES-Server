using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (36 exports) from <c>next-batch-items-salvage-12.json</c> and explicit nulls.</summary>
public sealed class ItemsSalvageBatch12CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(12, ItemsSalvageBatch12Catalog.PersistenceEntries.Length);
        Assert.Equal(11, ItemsSalvageBatch12Catalog.UiMetaDataAssets.Length);
        Assert.Equal(2, ItemsSalvageBatch12Catalog.EffectAssets.Length);
        Assert.Equal(25, ItemsSalvageBatch12Catalog.PersistenceEntries.Length + ItemsSalvageBatch12Catalog.UiMetaDataAssets.Length + ItemsSalvageBatch12Catalog.EffectAssets.Length);
        Assert.Equal(11, ItemsSalvageBatch12Catalog.UiMetaDataAssets.Sum(static a => a.Items.Length));
        Assert.Equal(12, ItemsSalvageBatch12Catalog.PersistenceEntries.Select(static e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_keys_effects_and_explicit_nulls_match_extracted_json()
    {
        Assert.All(ItemsSalvageBatch12Catalog.UiMetaDataAssets, static asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, static item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
            });
        });

        ItemsSalvageBatch12EffectAsset chargeUp = ItemsSalvageBatch12Catalog.EffectAssets
            .Single(static e => e.Name == "DA_Effect_Salvage_Mat_Bison_Part_ChargeUp");
        Assert.Contains("NS_BullCrab_Part_Shockwave_Windup", chargeUp.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.Null(chargeUp.CameraShakeSettings.CameraShakeClassImport);
        Assert.Null(chargeUp.CameraShakeSettings.CameraShakeClassPath);

        ItemsSalvageBatch12EffectAsset explosion = ItemsSalvageBatch12Catalog.EffectAssets
            .Single(static e => e.Name == "DA_Effect_Salvage_Mat_Bison_Part_Explosion");
        Assert.Contains("NS_BullCrab_Part_Shockwave", explosion.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.Equal(-2, explosion.CameraShakeSettings.CameraShakeClassImport);
        Assert.Null(explosion.CameraShakeSettings.CameraShakeClassPath);
    }
}
