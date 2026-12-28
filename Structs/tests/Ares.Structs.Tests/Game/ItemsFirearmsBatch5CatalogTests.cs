using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatch5CatalogTests
{
    [Fact]
    public void Packages_MatchExtractedCountsAndStatuses()
    {
        IReadOnlyList<FirearmsBatch5PackageEntry> packages = ItemsFirearmsBatch5Catalog.Packages;
        Assert.Equal(25, packages.Count);
        Assert.All(packages, package =>
        {
            Assert.True(package.Found);
            Assert.NotEmpty(package.PackagePath);
            Assert.NotEmpty(package.Exports);
        });

        List<FirearmsBatch5ExportMetadata> exports = [.. packages.SelectMany(package => package.Exports)];
        Assert.Equal(35, exports.Count);
        Assert.Equal(28, exports.Count(export => export.SchemaStatus == "complete"));
        Assert.Equal(
            6,
            exports.Count(export =>
                export.SchemaStatus == "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"));
        Assert.Equal(
            1,
            exports.Count(export => export.SchemaStatus.Contains("BWABlendSettings", StringComparison.Ordinal)));

        foreach (FirearmsBatch5ExportMetadata export in exports)
        {
            Assert.True(export.Index >= 0);
            Assert.NotEmpty(export.Name);
            Assert.NotEmpty(export.ExportPath);
            Assert.NotEmpty(export.Class);
            Assert.True(export.SerialSize > 0);
        }
    }

    [Fact]
    public void PersistenceEntries_PreserveVerbatimIds()
    {
        IReadOnlyList<FirearmsBatch5PersistenceEntry> persistence = ItemsFirearmsBatch5Catalog.PersistenceEntries;
        Assert.Equal(10, persistence.Count);
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Pneumatic_01",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01",
                AssetId: 287628378
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_ItemSkinSlot_AssaultRiflePneumatic01",
                IdentifierTag: "Online.Item.ItemSkinSlot.AssaultRiflePneumatic01",
                AssetId: -306187180
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Pneumatic_01_T0",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.T0",
                AssetId: 209734646
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Pneumatic_01_T1",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.T1",
                AssetId: -624801890
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Pneumatic_01_T2",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.T2",
                AssetId: -1374119783
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Pneumatic_01_T3",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.T3",
                AssetId: 1349673826
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended.AntiShield",
                AssetId: 1427950994
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield_FullAuto",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended.AntiShield_FullAuto",
                AssetId: -1554462158
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Pneumatic_01_FullAuto",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended.FullAuto",
                AssetId: 650412891
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Pneumatic_01_XRounds",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended.XRounds",
                AssetId: 1276485143
            });
        Assert.All(persistence, entry => Assert.NotEmpty(entry.PackagePath));
    }

    [Fact]
    public void UiMetaDataAndUpgradeEntries_PreserveVerbatimKeysAndNullUndecodedOuterExports()
    {
        IReadOnlyList<FirearmsBatch5UiMetaDataEntry> uiEntries = ItemsFirearmsBatch5Catalog.UiMetaDataEntries;
        Assert.Equal(5, uiEntries.Count);
        Assert.All(uiEntries, entry =>
        {
            Assert.NotEmpty(entry.PackagePath);
            Assert.NotEmpty(entry.OuterExportName);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.OuterSchemaStatus);
            Assert.Null(entry.OuterProperties);
            Assert.NotEmpty(entry.InnerItems);
            Assert.All(entry.InnerItems, item =>
            {
                Assert.NotEmpty(item.ExportName);
                Assert.Null(item.PersistenceDataAssetRef);
                Assert.Equal("StringTableEntry", item.ItemName?.History);
                Assert.NotEmpty(item.ItemName?.Namespace ?? string.Empty);
                Assert.NotEmpty(item.ItemName?.Key ?? string.Empty);
                Assert.Null(item.ItemName?.Source);
                Assert.NotEmpty(item.Description?.Key ?? string.Empty);
                Assert.Null(item.Description?.Source);
                Assert.Equal(["UI.ItemClassification.Category.Firearm.AssaultRifle"], item.DisplayTags);
                Assert.NotNull(item.TinyIcon?.Path);
                Assert.NotNull(item.Icon?.PackageName);
                Assert.NotNull(item.Icon?.AssetName);
                Assert.Null(item.Icon?.SubPath);
                Assert.NotNull(item.BigIcon?.Path);
                Assert.NotNull(item.ItemCaptureCameraTransformSmall?.Rotation);
                Assert.NotNull(item.ItemCaptureCameraTransformSmall?.Translation);
                Assert.Null(item.ItemCaptureCameraTransformSmall?.Scale3D);
                Assert.NotNull(item.ItemCaptureCameraTransformBig?.Rotation);
                Assert.NotNull(item.ItemCaptureActorTransformSmall?.Scale3D);
                Assert.NotNull(item.ItemCaptureActorTransformBig?.Scale3D);
                foreach (FirearmsBatch5ItemTrait trait in item.Traits)
                {
                    Assert.Equal(0, trait.DisplayType);
                    Assert.NotNull(trait.HeaderText?.Key);
                    Assert.NotNull(trait.DescriptionText?.Key);
                    Assert.Equal(0, trait.ModifierValue);
                }

                foreach (FirearmsBatch5ItemEffect effect in item.ItemEffectData)
                {
                    Assert.False(effect.UseStaticTitle);
                    Assert.Equal("None", effect.StaticTitle?.History);
                    Assert.NotNull(effect.TextFormat?.Key);
                    Assert.NotNull(effect.ModifierValue);
                    Assert.False(effect.AlwaysShowSign);
                    Assert.NotNull(effect.EffectType);
                }
            });
        });

        FirearmsBatch5UiMetaDataEntry baseUi = uiEntries.Single(entry =>
            entry.OuterExportName == "DA_UIMetaData_AssaultRifle_Pneumatic_01");
        Assert.Equal(5, baseUi.InnerItems.Count);
        Assert.Null(baseUi.InnerItems[0].QualityLevel);
        Assert.Null(baseUi.InnerItems[0].UpgradeLevel);
        Assert.Equal(1, baseUi.InnerItems[4].QualityLevel);
        Assert.Equal(4, baseUi.InnerItems[4].UpgradeLevel);

        FirearmsBatch5UiStatsMetaDataEntry statsUi = ItemsFirearmsBatch5Catalog.UiStatsMetaDataEntry;
        Assert.Equal("DA_UIMetaData_AssaultRifle_Pneumatic_01_Stats", statsUi.OuterExportName);
        Assert.NotEmpty(statsUi.PackagePath);
        Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", statsUi.OuterSchemaStatus);
        Assert.Null(statsUi.OuterProperties);
        Assert.Equal("UIStatsMetaDataItem_0", statsUi.InnerExportName);
        Assert.Null(statsUi.PersistenceDataAssetRef);

        IReadOnlyList<FirearmsBatch5UpgradeEntry> upgrades = ItemsFirearmsBatch5Catalog.UpgradeEntries;
        Assert.Equal(4, upgrades.Count);
        Assert.All(upgrades, upgrade =>
        {
            Assert.NotEmpty(upgrade.PackagePath);
            Assert.NotEmpty(upgrade.ExportName);
            Assert.Null(upgrade.WeaponModRef);
            Assert.NotNull(upgrade.DisplayName?.Key);
            Assert.NotNull(upgrade.Description?.Key);
            Assert.NotNull(upgrade.Icon?.Path);
        });

        FirearmsBatch5UpgradeEntry antiShield = upgrades.Single(entry =>
            entry.ExportName == "DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_ANTISHIELD", antiShield.DisplayName?.Key);
        FirearmsBatch5UpgradeEntry fullAuto = upgrades.Single(entry =>
            entry.ExportName == "DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_FULLAUTO", fullAuto.DisplayName?.Key);
        FirearmsBatch5UpgradeEntry xRounds = upgrades.Single(entry =>
            entry.ExportName == "DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_XROUNDS", xRounds.DisplayName?.Key);
        FirearmsBatch5UpgradeEntry ascended = upgrades.Single(entry =>
            entry.ExportName == "DA_Upgrade_AssaultRifle_Pneumatic_01_Ascended");
        Assert.True(ascended.IsAscensionNode);
        Assert.NotEmpty(ascended.Children);
        Assert.NotEmpty(ascended.IncompatibleNodeGroups);
    }

    [Fact]
    public void StandaloneEntries_PreserveDispersionRecoilAnimationsAndNullUndecodedContainer()
    {
        FirearmsBatch5DispersionStateEntry dispersion = ItemsFirearmsBatch5Catalog.DispersionStateEntry;
        Assert.Equal("DA_DispersionState_AssaultRifle_Pneumatic_01", dispersion.ExportName);
        Assert.NotEmpty(dispersion.PackagePath);
        Assert.Equal(1.5, dispersion.Crouching?.Dispersion);
        Assert.Equal(2, dispersion.Crouching?.ModifierMode);
        Assert.Null(dispersion.Crouching?.RecoverySpeed);
        Assert.Equal(0.625, dispersion.Crouching?.ZoomRecoveryMultiplier);
        Assert.True(dispersion.Crouching?.OverrideZoomDispersion);
        Assert.Equal(0.1, dispersion.Crouching?.ZoomDispersionScale);
        Assert.Equal(1.7, dispersion.Crouching?.ZoomDuration);
        Assert.Equal(0.7, dispersion.Crouching?.ZoomFireDispersionMultiplier);
        Assert.Equal(3, dispersion.CrouchMoving?.RecoverySpeed);
        Assert.Equal(2.5, dispersion.Standing?.Dispersion);
        Assert.Equal(3, dispersion.StandMoving?.RecoverySpeed);
        Assert.Equal(3, dispersion.Sprinting?.Dispersion);
        Assert.Equal(3, dispersion.Uncontrollable?.Dispersion);
        Assert.Equal(3, dispersion.Falling?.Dispersion);
        Assert.Equal(4, dispersion.FireDispersionGainPatternKeys.Count);
        Assert.Equal(20, dispersion.SampleCount);
        Assert.Equal(2, dispersion.FireDispersionMax);
        Assert.Equal(6, dispersion.MaxDispersion);
        Assert.Equal(0.05, dispersion.MinDispersion);
        Assert.Equal(3.5, dispersion.RecoverySpeed);
        Assert.True(dispersion.LinearRecovery);
        Assert.Equal(0.4000000059604645, dispersion.ZoomDispersionScale);
        Assert.Equal(1.7, dispersion.ZoomDuration);
        Assert.Equal(0.725, dispersion.ZoomRecoveryMultiplier);
        Assert.Equal(3, dispersion.VelocityDispersionMax);
        Assert.Equal(2.5, dispersion.VelocityDispersion);
        Assert.Equal(6, dispersion.VelocityDispersionRecovery);
        Assert.Equal(0.1, dispersion.DispersionPopMax);
        Assert.Equal(0.05, dispersion.PopRecoverySpeed);

        FirearmsBatch5RecoilProfileEntry recoil = ItemsFirearmsBatch5Catalog.RecoilProfileEntry;
        Assert.Equal("DA_RecoilProfile_AssaultRifle_Pneumatic_01", recoil.ExportName);
        Assert.NotEmpty(recoil.PackagePath);
        Assert.Equal(5, recoil.RecoilCurveYawKeys.Count);
        Assert.Equal(0, recoil.RecoilCurveYawKeys[0].Time);
        Assert.Equal(0, recoil.RecoilCurveYawKeys[0].Value);
        Assert.Equal("Cubic", recoil.RecoilCurveYawKeys[0].Interpolation);
        Assert.Equal(-0.009839253, recoil.RecoilCurveYawKeys[0].ArriveTangent);
        Assert.Equal(-0.009840206, recoil.RecoilCurveYawKeys[0].LeaveTangent);
        Assert.Equal(2, recoil.YawProceduralRange.Count);
        Assert.Equal(5, recoil.RecoilCurvePitchKeys.Count);
        Assert.Equal(2, recoil.PitchProceduralRange.Count);
        Assert.Equal(0.6, recoil.RecoverySpeed);
        Assert.Equal(0.6, recoil.AdsGainMultiplier);
        Assert.Equal(0.4000000059604645, recoil.LerpSpeed);
        Assert.Equal(25, recoil.SampleCount);

        FirearmsBatch5WeaponAnimationsEntry anims = ItemsFirearmsBatch5Catalog.WeaponAnimationsEntry;
        Assert.Equal("DA_WeaponAnimations_AssaultRifle_Pneumatic_01", anims.ExportName);
        Assert.NotEmpty(anims.PackagePath);
        Assert.Null(anims.GunUpPoseRef);
        Assert.Null(anims.LeftHandWeaponGripRef);
        Assert.Null(anims.RightHandWeaponGripRef);
        Assert.Null(anims.WeaponGripGunDownRef);
        Assert.Null(anims.WeaponGripGunDownBlendMaskRef);
        Assert.Null(anims.GunDownToAdsRef);
        Assert.Null(anims.AdsToGunUpRef);
        Assert.Null(anims.GunDownToRestPoseRef);
        Assert.Null(anims.RestPoseToGunDownRef);
        Assert.Null(anims.Reload.BaseReloadAnimSequenceRef);
        Assert.Equal(4.5, anims.Reload.BlendOutPoint);
        Assert.Equal(3.2, anims.Reload.ReloadActionTriggerTime);
        Assert.Equal([1.28, 1.28], anims.Reload.PreferredSpeedScaleRange);
        Assert.Equal(6, anims.Reload.ReloadActionRefs.Count);
        Assert.All(anims.Reload.ReloadActionRefs, Assert.Null);
        Assert.Single(anims.SpawnInRefs);
        Assert.All(anims.SpawnInRefs, Assert.Null);
        Assert.Equal(5, anims.FireRefs.Count);
        Assert.All(anims.FireRefs, Assert.Null);
        Assert.Equal(5, anims.AdsFireRefs.Count);
        Assert.All(anims.AdsFireRefs, Assert.Null);
        Assert.Null(anims.FireEndAnimSequenceRef);
        Assert.Null(anims.AdsFireEndAnimSequenceRef);
        Assert.Null(anims.HitWallRef);

        FirearmsBatch5ItemSkinSlotEntry skinSlot = ItemsFirearmsBatch5Catalog.ItemSkinSlotEntry;
        Assert.Equal("DA_ItemSkinSlot_AssaultRiflePneumatic01", skinSlot.ExportName);
        Assert.NotEmpty(skinSlot.PackagePath);
        Assert.Null(skinSlot.PersistenceDataAssetRef);
        Assert.Equal(2, skinSlot.DevelopmentAvailability);
        Assert.Equal(
            ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01", "Online.Release.2.0"],
            skinSlot.Tags);

        FirearmsBatch5AnimationContainerEntry animContainer = ItemsFirearmsBatch5Catalog.AnimationContainerEntry;
        Assert.Equal("DA_ItemAnimationContainer_AssaultRifle_Pneumatic_01", animContainer.ExportName);
        Assert.NotEmpty(animContainer.PackagePath);
        Assert.Equal(4150, animContainer.SerialSize);
        Assert.Contains("BWABlendSettings", animContainer.SchemaStatus, StringComparison.Ordinal);
        Assert.Null(animContainer.Properties);
    }
}
