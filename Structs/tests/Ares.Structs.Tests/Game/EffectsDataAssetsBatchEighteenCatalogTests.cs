using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 22 extracted effects data asset definitions in batch 18.</summary>
public sealed class EffectsDataAssetsBatchEighteenCatalogTests
{
    [Fact]
    public void CatalogCountsAndCategoriesMatchExtractedBatch()
    {
        Assert.Equal(22, EffectsDataAssetsBatchEighteenCatalog.All.Length);
        Assert.Equal(22, EffectsDataAssetsBatchEighteenCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(22, EffectsDataAssetsBatchEighteenCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(7, EffectsDataAssetsBatchEighteenCatalog.All.Count(static x => x.Category == "Items"));
        Assert.Equal(1, EffectsDataAssetsBatchEighteenCatalog.All.Count(static x => x.Category == "Snow"));
        Assert.Equal(3, EffectsDataAssetsBatchEighteenCatalog.All.Count(static x => x.Category == "Trails"));
        Assert.Equal(3, EffectsDataAssetsBatchEighteenCatalog.All.Count(static x => x.Category == "Water"));
        Assert.Equal(8, EffectsDataAssetsBatchEighteenCatalog.All.Count(static x => x.Category == "Weapons"));
    }

    [Fact]
    public void SettingGroupPresenceAndOptionalFadeOutTimesMatchExtractedJson()
    {
        EffectsDataAssetsBatch18Definition stopUseMoss = EffectsDataAssetsBatchEighteenCatalog.All
            .Single(static x => x.Name == "DA_StopUseMoss");
        Assert.Null(stopUseMoss.NiagaraSettings);
        Assert.NotNull(stopUseMoss.AudioSettings);
        Assert.Equal(1, stopUseMoss.AudioSettings.FadeOutTime);

        EffectsDataAssetsBatch18Definition maglockBeam = EffectsDataAssetsBatchEighteenCatalog.All
            .Single(static x => x.Name == "DA_Maglock_Beam");
        Assert.NotNull(maglockBeam.NiagaraSettings);
        Assert.NotNull(maglockBeam.AudioSettings);
        Assert.Equal(0.10000000149011612, maglockBeam.AudioSettings.FadeOutTime);

        EffectsDataAssetsBatch18Definition whiteFlagPlant = EffectsDataAssetsBatchEighteenCatalog.All
            .Single(static x => x.Name == "DA_WhiteFlagPlant");
        Assert.Null(whiteFlagPlant.NiagaraSettings);
        Assert.NotNull(whiteFlagPlant.AudioSettings);
        Assert.Null(whiteFlagPlant.AudioSettings.FadeOutTime);
    }

    [Fact]
    public void WeaponAndTrailEntriesAreNiagaraOnlyWithVerbatimPaths()
    {
        Assert.All(
            EffectsDataAssetsBatchEighteenCatalog.All.Where(static x => x.Category is "Trails" or "Weapons"),
            static item =>
            {
                Assert.NotNull(item.NiagaraSettings);
                Assert.NotNull(item.NiagaraSettings.DefaultNiagaraSystemPath);
                Assert.Null(item.AudioSettings);
            });

        EffectsDataAssetsBatch18Definition handgun02 = EffectsDataAssetsBatchEighteenCatalog.All
            .Single(static x => x.Name == "DA_Projectile_Trail_HandgunBullets_02");
        Assert.Contains("PSN_Projectile_Trail_SniperBullets", handgun02.NiagaraSettings!.DefaultNiagaraSystemPath, StringComparison.Ordinal);

        EffectsDataAssetsBatch18Definition handgun = EffectsDataAssetsBatchEighteenCatalog.All
            .Single(static x => x.Name == "DA_Projectile_Trail_HandgunBullets");
        Assert.Contains("PSN_Projectile_Trail_RifleBullets", handgun.NiagaraSettings!.DefaultNiagaraSystemPath, StringComparison.Ordinal);
    }
}
