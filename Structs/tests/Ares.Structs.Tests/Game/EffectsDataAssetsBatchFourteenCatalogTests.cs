using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted effects data asset definitions in batch 14.</summary>
public sealed class EffectsDataAssetsBatchFourteenCatalogTests
{
    [Fact]
    public void CatalogCountsAndCategoriesMatchExtractedBatch()
    {
        Assert.Equal(25, EffectsDataAssetsBatchFourteenCatalog.All.Length);
        Assert.Equal(25, EffectsDataAssetsBatchFourteenCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchFourteenCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(2, EffectsDataAssetsBatchFourteenCatalog.All.Count(static x => x.Category == "Impacts"));
        Assert.Equal(23, EffectsDataAssetsBatchFourteenCatalog.All.Count(static x => x.Category == "Items"));
    }

    [Fact]
    public void EmptyAndSpellingVariantEntriesMatchExtractedJson()
    {
        EffectsDataAssetsBatch14Definition ammoCrate = EffectsDataAssetsBatchFourteenCatalog.All.Single(static x => x.Name == "DA_AmmoCrate_Deploy");
        Assert.Null(ammoCrate.NiagaraSettings);
        Assert.Null(ammoCrate.AudioSettings);
        Assert.Null(ammoCrate.DecalSettings);

        EffectsDataAssetsBatch14Definition armourPatcher = EffectsDataAssetsBatchFourteenCatalog.All.Single(static x => x.Name == "DA_ArmourPatcher_Complete");
        Assert.NotNull(armourPatcher.NiagaraSettings);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Items/NS_Armor_Recharge.NS_Armor_Recharge", armourPatcher.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.Equal(3, armourPatcher.AudioSettings!.FadeOutTime);

        EffectsDataAssetsBatch14Definition grabArmorPatcher = EffectsDataAssetsBatchFourteenCatalog.All.Single(static x => x.Name == "DA_Grab_ArmorPatcher");
        Assert.Null(grabArmorPatcher.NiagaraSettings);
        Assert.NotNull(grabArmorPatcher.AudioSettings);
        Assert.Null(grabArmorPatcher.AudioSettings.FadeOutTime);
    }

    [Fact]
    public void ImpactSurfaceMappingsAndDecalSettingsArePreserved()
    {
        EffectsDataAssetsBatch14Definition taser = EffectsDataAssetsBatchFourteenCatalog.All.Single(static x => x.Name == "DA_Impacts_Taser");
        Assert.NotNull(taser.NiagaraSettings);
        Assert.NotNull(taser.NiagaraSettings.SurfaceTypeKeys);
        Assert.Equal(36, taser.NiagaraSettings.SurfaceTypeKeys.Value.Length);
        Assert.Equal(15, taser.AudioSettings!.NormalOffset);
        Assert.Equal(4, taser.AudioSettings.FadeOutTime);
        Assert.NotNull(taser.DecalSettings);
        Assert.False(taser.DecalSettings.AttachToComponent);
        Assert.Equal(new EffectsDataAssetsBatch14Vector3(2, 5, 5), taser.DecalSettings.DecalRadius);
        Assert.Equal(2, taser.DecalSettings.RandomScaleFactor);
        Assert.Equal(25, taser.DecalSettings.LifeTime);
        Assert.Equal(2, taser.DecalSettings.FadeOutTime);
        Assert.NotNull(taser.DecalSettings.SurfaceTypeKeys);
        Assert.Equal(26, taser.DecalSettings.SurfaceTypeKeys.Value.Length);
    }
}
