using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatch8CatalogTests
{
    [Fact]
    public void Packages_MatchExtractedCountsAndStatuses()
    {
        IReadOnlyList<FirearmsBatch8PackageEntry> packages = ItemsFirearmsBatch8Catalog.Packages;
        Assert.Equal(25, packages.Count);
        Assert.All(packages, package =>
        {
            Assert.True(package.Found);
            Assert.NotEmpty(package.PackagePath);
            Assert.NotEmpty(package.Exports);
        });

        List<FirearmsBatch8ExportMetadata> exports = [.. packages.SelectMany(package => package.Exports)];
        Assert.Equal(32, exports.Count);
        Assert.Equal(23, exports.Count(export => export.SchemaStatus == "complete"));
        Assert.Equal(
            6,
            exports.Count(export =>
                export.SchemaStatus == "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"));
        Assert.Equal(
            3,
            exports.Count(export => export.SchemaStatus.Contains("BWABlendSettings", StringComparison.Ordinal)));

        foreach (FirearmsBatch8ExportMetadata export in exports)
        {
            Assert.True(export.Index >= 0);
            Assert.NotEmpty(export.Name);
            Assert.NotEmpty(export.ExportPath);
            Assert.NotEmpty(export.Class);
            Assert.True(export.SerialSize > 0);
        }
    }

    [Fact]
    public void PersistenceAndRedirectorEntries_PreserveVerbatimIdsAndNullRefs()
    {
        IReadOnlyList<FirearmsBatch8PersistenceEntry> persistence = ItemsFirearmsBatch8Catalog.PersistenceEntries;
        Assert.Equal(7, persistence.Count);
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_BattleRifle_EnergyBurst_01",
                IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01",
                AssetId: 582868715
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_ItemSkinSlot_BattleRifleEnergyBurst01",
                IdentifierTag: "Online.Item.ItemSkinSlot.BattleRifleEnergyBurst01",
                AssetId: 586879420
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_BattleRifle_EnergyBurst_01_T0",
                IdentifierTag: "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.T0",
                AssetId: -1483497543
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_BattleRifle_LeverAction_01_Ascended",
                IdentifierTag: "Online.Item.Weapon.Rifle.BattleRifle_01.Ascended",
                AssetId: -1941576392
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_BattleRifle_LeverAction_01_MoreReload",
                IdentifierTag: "Online.Item.Weapon.Rifle.BattleRifle_01.Ascended.MoreReload",
                AssetId: 708929135
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_BattleRifle_LeverAction_01_MoreReload_Scoped",
                IdentifierTag: "Online.Item.Weapon.Rifle.BattleRifle_01.Ascended.MoreReload_Scoped",
                AssetId: 1552741460
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_BattleRifle_LeverAction_01_Scoped",
                IdentifierTag: "Online.Item.Weapon.Rifle.BattleRifle_01.Ascended.Scoped",
                AssetId: 765400921
            });

        FirearmsBatch8RedirectorEntry redirector = ItemsFirearmsBatch8Catalog.RedirectorEntry;
        Assert.Equal("DA_Redirector_BattleRifle_EnergyBurst_01_T0", redirector.ExportName);
        Assert.Null(redirector.PersistenceDataAssetRef);
        Assert.Null(redirector.ActualItemRef);
    }

    [Fact]
    public void UiMetaDataAndUpgradeEntries_PreserveVerbatimKeysAndNullOuters()
    {
        IReadOnlyList<FirearmsBatch8UiMetaDataEntry> uiEntries = ItemsFirearmsBatch8Catalog.UiMetaDataEntries;
        Assert.Equal(5, uiEntries.Count);
        Assert.All(uiEntries, entry =>
        {
            Assert.Null(entry.OuterProperties);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.OuterSchemaStatus);
            Assert.All(entry.InnerItems, item =>
            {
                Assert.Null(item.PersistenceDataAssetRef);
                Assert.Null(item.ItemName?.Source);
                Assert.Null(item.Description?.Source);
            });
        });

        FirearmsBatch8UiMetaDataEntry energyBurst = uiEntries.Single(entry => entry.OuterExportName == "DA_UIMetaData_BattleRifle_EnergyBurst_01");
        Assert.Equal(2, energyBurst.InnerItems.Count);
        Assert.All(energyBurst.InnerItems, item =>
        {
            Assert.Equal("ST_ITEMNAME_FIREARM_BATTLERIFLE_ENERGYBURST_01", item.ItemName?.Key);
            Assert.Equal(5, item.QualityLevel);
        });
        Assert.Equal(3, energyBurst.InnerItems[1].Traits.Count);

        FirearmsBatch8UiStatsMetaDataEntry stats = ItemsFirearmsBatch8Catalog.UiStatsMetaDataEntry;
        Assert.Equal("DA_UIMetaData_BattleRifle_EnergyBurst_01_Stats", stats.OuterExportName);
        Assert.Null(stats.OuterProperties);
        Assert.Equal("UIStatsMetaDataItem_0", stats.InnerExportName);
        Assert.Null(stats.PersistenceDataAssetRef);

        IReadOnlyList<FirearmsBatch8UpgradeEntry> upgrades = ItemsFirearmsBatch8Catalog.UpgradeEntries;
        Assert.Equal(3, upgrades.Count);

        FirearmsBatch8UpgradeEntry ascended = upgrades.Single(entry => entry.ExportName == "DA_Upgrade_BattleRifle_LeverAction_01_Ascended");
        Assert.True(ascended.IsAscensionNode);
        Assert.Equal(2, ascended.Children.Count);

        FirearmsBatch8UpgradeEntry moreReload = upgrades.Single(entry => entry.ExportName == "DA_Upgrade_BattleRifle_LeverAction_01_MoreReload");
        Assert.Null(moreReload.WeaponModRef);
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_MORERELOAD", moreReload.DisplayName?.Key);
        Assert.Equal("ST_ITEMDESC_ACSENDEDUPGRADE_MORERELOAD", moreReload.Description?.Key);
        Assert.Single(moreReload.ItemEffectData);

        FirearmsBatch8UpgradeEntry scoped = upgrades.Single(entry => entry.ExportName == "DA_Upgrade_BattleRifle_LeverAction_01_Scoped");
        Assert.Null(scoped.WeaponModRef);
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_SCOPED", scoped.DisplayName?.Key);
        Assert.Equal("ST_ITEMDESC_ACSENDEDUPGRADE_SCOPED", scoped.Description?.Key);
        Assert.Single(scoped.ModSlotModifications);
        Assert.Equal(1, scoped.ModSlotModifications[0].Type);
        Assert.Equal(1, scoped.ModSlotModifications[0].Position);
        Assert.Null(scoped.ModSlotModifications[0].ModSlotAssetRef);
        Assert.Null(scoped.ModSlotModifications[0].DefaultVisualRef);
        Assert.Equal(-1, scoped.ModSlotModifications[0].UnlocksAtQuality);
    }

    [Fact]
    public void DispersionRecoilAnimationsSkinAndUndecodedContainers_MatchExtractedData()
    {
        IReadOnlyList<FirearmsBatch8DispersionStateEntry> dispersions = ItemsFirearmsBatch8Catalog.DispersionStateEntries;
        Assert.Equal(2, dispersions.Count);

        FirearmsBatch8DispersionStateEntry energyDisp = dispersions.Single(entry => entry.ExportName == "DA_DispersionState_BattleRifle_EnergyBurst_01");
        Assert.Equal(2, energyDisp.Crouching?.Dispersion);
        Assert.Equal(2, energyDisp.Crouching?.ModifierMode);
        Assert.Equal(0.65, energyDisp.Crouching?.ZoomRecoveryMultiplier);
        Assert.True(energyDisp.Crouching?.OverrideZoomDispersion);
        Assert.Equal(0.1, energyDisp.Crouching?.ZoomDispersionScale);
        Assert.Equal(1.9, energyDisp.Crouching?.ZoomDuration);
        Assert.Equal(0.8, energyDisp.Crouching?.ZoomFireDispersionMultiplier);
        Assert.Equal(4, energyDisp.FireDispersionGainPatternKeys.Count);
        Assert.Equal(10, energyDisp.SampleCount);
        Assert.Null(energyDisp.LinearRecovery);

        FirearmsBatch8DispersionStateEntry leverDisp = dispersions.Single(entry => entry.ExportName == "DA_DispersionState_BattleRifle_LeverAction_01");
        Assert.Equal(2, leverDisp.Crouching?.Dispersion);
        Assert.Equal(2, leverDisp.Crouching?.ModifierMode);
        Assert.Equal(0.7, leverDisp.Crouching?.ZoomRecoveryMultiplier);
        Assert.True(leverDisp.Crouching?.OverrideZoomDispersion);
        Assert.Equal(0.1, leverDisp.Crouching?.ZoomDispersionScale);
        Assert.Equal(2.7, leverDisp.Crouching?.ZoomDuration);
        Assert.Equal(0.75, leverDisp.Crouching?.ZoomFireDispersionMultiplier);
        Assert.Equal(2, leverDisp.FireDispersionGainPatternKeys.Count);
        Assert.Equal(8, leverDisp.SampleCount);
        Assert.Null(leverDisp.FireDispersionMax);

        FirearmsBatch8RecoilProfileEntry recoil = ItemsFirearmsBatch8Catalog.RecoilProfileEntry;
        Assert.Equal("DA_RecoilProfile_BattleRifle_EnergyBurst_01", recoil.ExportName);
        Assert.Equal(6, recoil.RecoilCurveYawKeys.Count);
        Assert.Equal("Cubic", recoil.RecoilCurveYawKeys[0].Interpolation);
        Assert.Equal(3, recoil.RecoilCurvePitchKeys.Count);
        Assert.Equal(2, recoil.RecoverySpeed);
        Assert.Equal(0.35, recoil.RecoveryDelay);
        Assert.Equal(0.25, recoil.LerpSpeed);
        Assert.Null(recoil.SampleCount);

        FirearmsBatch8WeaponAnimationsEntry anims = ItemsFirearmsBatch8Catalog.WeaponAnimationsEntry;
        Assert.Equal("DA_WeaponAnimations_BattleRifle_EnergyBurst_01", anims.ExportName);
        Assert.Null(anims.GunDownPoseRef);
        Assert.Null(anims.GunUpPoseRef);
        Assert.False(anims.UseGunDownGripAsRestGrip);
        Assert.Equal(3.5, anims.Reload.BlendOutPoint);
        Assert.Equal(3.5, anims.Reload.ReloadActionTriggerTime);
        Assert.True(anims.UseCustomAdsFire);
        Assert.True(anims.UseCustomAdsFireEnd);
        Assert.Single(anims.SpawnInRefs);
        Assert.Null(anims.SpawnInRefs[0]);
        Assert.Single(anims.FireRefs);
        Assert.Null(anims.FireRefs[0]);
        Assert.Single(anims.AdsFireRefs);
        Assert.Null(anims.AdsFireRefs[0]);

        FirearmsBatch8ItemSkinSlotEntry skin = ItemsFirearmsBatch8Catalog.ItemSkinSlotEntry;
        Assert.Equal("DA_ItemSkinSlot_BattleRifleEnergyBurst01", skin.ExportName);
        Assert.Null(skin.PersistenceDataAssetRef);
        Assert.Equal(2, skin.DevelopmentAvailability);
        Assert.Equal(
            ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.BattleRifleEnergyBurst01", "Online.Release.2.0"],
            skin.Tags);

        IReadOnlyList<FirearmsBatch8AnimationContainerEntry> containers = ItemsFirearmsBatch8Catalog.AnimationContainerEntries;
        Assert.Equal(3, containers.Count);
        Assert.All(containers, container =>
        {
            Assert.Null(container.Properties);
            Assert.Contains("BWABlendSettings", container.SchemaStatus, StringComparison.Ordinal);
        });
        Assert.Contains(containers, c => c is { ExportName: "DA_ItemAnimationContainer_BattleRifle_EnergyBurst_01", SerialSize: 4229 });
        Assert.Contains(containers, c => c is { ExportName: "DA_ItemAnimationContainer_BattleRifle_LeverAction_01", SerialSize: 3298 });
        Assert.Contains(containers, c => c is { ExportName: "DA_ItemAnimationContainer_BattleRifle_LeverAction_01_Scoped", SerialSize: 3298 });
    }
}
