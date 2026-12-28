using System.Collections.Immutable;
using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="ItemsSharedBatch1Catalog"/>.
/// </summary>
public sealed class ItemsSharedBatch1CatalogTests
{
    [Fact]
    public void Packages_CoversAllEighteenAssetsWithExactExportCounts()
    {
        ImmutableArray<ItemsSharedBatch1PackageEntry> packages = ItemsSharedBatch1Catalog.Packages;

        Assert.Equal(ItemsSharedBatch1Catalog.PackageCount, packages.Length);
        Assert.Equal(18, packages.Length);
        Assert.Equal(18, packages.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(ItemsSharedBatch1Catalog.ExportCount, packages.Sum(p => p.ExportCount));
        Assert.Equal(ItemsSharedBatch1Catalog.CompleteExportCount, packages.Sum(p => p.CompleteExportCount));
        Assert.Equal(ItemsSharedBatch1Catalog.ErrorExportCount, packages.Sum(p => p.ErrorExportCount));
        Assert.Equal(0, ItemsSharedBatch1Catalog.RemainingUnextractedCount);

        foreach (ItemsSharedBatch1PackageEntry pkg in packages)
        {
            Assert.StartsWith("/Game/Pioneer/Items/Shared/", pkg.DataAssetPackage, StringComparison.Ordinal);
            Assert.Equal(pkg.ExportCount, pkg.CompleteExportCount + pkg.ErrorExportCount);
        }
    }

    [Fact]
    public void AnimationContainersAndGadgetAnimations_PreserveTagsAndNullImportRefs()
    {
        Assert.Equal(4, ItemsSharedBatch1Catalog.AnimationContainers.Length);
        Assert.Equal(8, ItemsSharedBatch1Catalog.GadgetAnimationAssetNames.Length);

        foreach (ItemsSharedBatch1AnimationContainerEntry ac in ItemsSharedBatch1Catalog.AnimationContainers)
        {
            Assert.StartsWith("Animation.Item.Gadget.Handheld.", ac.AnimationTagName, StringComparison.Ordinal);
            Assert.Equal(1, ac.CombatLocomotionStyle);
            Assert.Null(ac.BasePoseRef);
            Assert.Null(ac.PrimaryUseAnimationsRef);
            Assert.Null(ac.SecondaryUseAnimationsRef);
        }

        ItemsSharedBatch1AnimationContainerEntry bandage =
            ItemsSharedBatch1Catalog.AnimationContainers.Single(a => a.Name == "DA_Animation_Container_Bandage_01");
        Assert.True(bandage.HasPrimaryUseAnimations);
        Assert.True(bandage.HasSecondaryUseAnimations);
        Assert.Equal(3f, bandage.RightHandItemSize);
    }

    [Fact]
    public void PersistenceUiMetaDataAndHitEffects_PreserveVerbatimValuesAndNulls()
    {
        Assert.Equal(2, ItemsSharedBatch1Catalog.PersistenceAssets.Length);
        ItemsSharedBatch1PersistenceEntry broken =
            ItemsSharedBatch1Catalog.PersistenceAssets.Single(p => p.Name == "DA_Persistence_Salvage_BrokenTransmitter");
        Assert.Equal("Online.Item.Salvage.BrokenTransmitter", broken.IdentifierTagName);
        Assert.Equal(85698488, broken.AssetId);

        ItemsSharedBatch1PersistenceEntry cloud =
            ItemsSharedBatch1Catalog.PersistenceAssets.Single(p => p.Name == "DA_Persistence_HealthCloud");
        Assert.Equal("Online.Item.Gadget.Throwable.HealthCloud", cloud.IdentifierTagName);
        Assert.Equal(-1662947648, cloud.AssetId);

        Assert.Equal(2, ItemsSharedBatch1Catalog.UiMetaDataAssets.Length);
        foreach (ItemsSharedBatch1UiMetaDataEntry ui in ItemsSharedBatch1Catalog.UiMetaDataAssets)
        {
            Assert.Null(ui.OuterMetaDataAssetProperties);
            Assert.Null(ui.PersistenceDataAssetRef);
            Assert.Null(ui.ItemName.Source);
        }

        ItemsSharedBatch1UiMetaDataEntry brokenUi =
            ItemsSharedBatch1Catalog.UiMetaDataAssets.Single(u => u.Name == "DA_UIMetaData_Salvage_BrokenTransmitter");
        Assert.Null(brokenUi.QualityLevel);
        Assert.NotNull(brokenUi.Description);
        Assert.Null(brokenUi.Description.Source);

        ItemsSharedBatch1UiMetaDataEntry cloudUi =
            ItemsSharedBatch1Catalog.UiMetaDataAssets.Single(u => u.Name == "DA_UIMetaData_HealthCloud");
        Assert.Equal(2, cloudUi.QualityLevel);
        Assert.Null(cloudUi.Description);

        Assert.Equal(2, ItemsSharedBatch1Catalog.HitEffects.Length);
        ItemsSharedBatch1HitEffectEntry melee =
            ItemsSharedBatch1Catalog.HitEffects.Single(h => h.Name == "DA_BasicMeleeWeapon_Hit");
        Assert.Equal(37, melee.AudioSurfaceMappings.Length);
        Assert.Equal(3, melee.NiagaraSurfaceMappingCount);
        Assert.Null(melee.NiagaraSurfaceMappingsDecoded);
        Assert.Null(melee.OverrideDefaultSoundRef);
        Assert.Equal(15f, melee.NormalOffset);
        Assert.Equal(2f, melee.FadeOutTime);

        ItemsSharedBatch1HitEffectEntry bash =
            ItemsSharedBatch1Catalog.HitEffects.Single(h => h.Name == "DA_WeaponBash_Hit_Rifle");
        Assert.Equal(36, bash.AudioSurfaceMappings.Length);
        Assert.Equal(2, bash.NiagaraSurfaceMappingCount);
        Assert.Null(bash.NiagaraSurfaceMappingsDecoded);
        Assert.Null(bash.OverrideDefaultSoundRef);
    }
}
