using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatch2CatalogTests
{
    [Fact]
    public void Packages_MatchExtractedCountsAndStatuses()
    {
        IReadOnlyList<FirearmsBatch2PackageEntry> packages = ItemsFirearmsBatch2Catalog.Packages;
        Assert.Equal(25, packages.Count);
        Assert.All(packages, package =>
        {
            Assert.True(package.Found);
            Assert.NotEmpty(package.PackagePath);
            Assert.NotEmpty(package.Exports);
        });

        List<FirearmsBatch2ExportMetadata> exports = [.. packages.SelectMany(package => package.Exports)];
        Assert.Equal(29, exports.Count);
        Assert.Equal(24, exports.Count(export => export.SchemaStatus == "complete"));
        Assert.Equal(
            4,
            exports.Count(export =>
                export.SchemaStatus == "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"));
        Assert.Equal(
            1,
            exports.Count(export => export.SchemaStatus.Contains("BWABlendSettings", StringComparison.Ordinal)));

        foreach (FirearmsBatch2ExportMetadata export in exports)
        {
            Assert.True(export.Index >= 0);
            Assert.NotEmpty(export.Name);
            Assert.NotEmpty(export.ExportPath);
            Assert.NotEmpty(export.Class);
            Assert.True(export.SerialSize > 0);
        }
    }

    [Fact]
    public void PersistenceAndRedirectorEntries_PreserveVerbatimIdsAndNullUnresolvedRefs()
    {
        IReadOnlyList<FirearmsBatch2PersistenceEntry> persistence = ItemsFirearmsBatch2Catalog.PersistenceEntries;
        Assert.Equal(8, persistence.Count);
        Assert.Contains(
            persistence,
            entry => entry is
            {
                PackagePath: "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T0",
                ExportName: "DA_Persistence_AssaultRifle_Burst_01_T0",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Burst_01.T0",
                AssetId: -1174500500
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Burst_01_T1",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Burst_01.T1",
                AssetId: -1010165368
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Burst_01_T2",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Burst_01.T2",
                AssetId: -868064320
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Burst_01_T3",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Burst_01.T3",
                AssetId: 1657712312
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Heavy_01_Ascended",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.Ascended",
                AssetId: 1543921826
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Heavy_01_BiggerMag",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.Ascended.BiggerMag",
                AssetId: 1690849950
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Heavy_01_SemiAuto",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.Ascended.SemiAuto",
                AssetId: 1298944170
            });
        Assert.Contains(
            persistence,
            entry => entry is
            {
                ExportName: "DA_Persistence_AssaultRifle_Heavy_01_SemiAuto_XRounds",
                IdentifierTag: "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.Ascended.SemiAuto_XRounds",
                AssetId: 1979977597
            });

        IReadOnlyList<FirearmsBatch2RedirectorEntry> redirectors = ItemsFirearmsBatch2Catalog.RedirectorEntries;
        Assert.Equal(4, redirectors.Count);
        Assert.All(redirectors, entry =>
        {
            Assert.NotEmpty(entry.PackagePath);
            Assert.NotEmpty(entry.ExportName);
            Assert.Null(entry.PersistenceDataAssetRef);
            Assert.Null(entry.ActualItemRef);
        });
        Assert.Null(redirectors.Single(entry => entry.ExportName.EndsWith("_T0", StringComparison.Ordinal)).QualityLevel);
        Assert.Equal(1, redirectors.Single(entry => entry.ExportName.EndsWith("_T1", StringComparison.Ordinal)).QualityLevel);
        Assert.Equal(2, redirectors.Single(entry => entry.ExportName.EndsWith("_T2", StringComparison.Ordinal)).QualityLevel);
        Assert.Equal(3, redirectors.Single(entry => entry.ExportName.EndsWith("_T3", StringComparison.Ordinal)).QualityLevel);
    }

    [Fact]
    public void UiMetaDataAndUpgradeEntries_PreserveVerbatimKeysAndNullUndecodedOuterExports()
    {
        IReadOnlyList<FirearmsBatch2UiMetaDataEntry> uiEntries = ItemsFirearmsBatch2Catalog.UiMetaDataEntries;
        Assert.Equal(4, uiEntries.Count);
        Assert.All(uiEntries, entry =>
        {
            Assert.NotEmpty(entry.PackagePath);
            Assert.NotEmpty(entry.OuterExportName);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.OuterSchemaStatus);
            Assert.Null(entry.OuterProperties);

            FirearmsBatch2UiMetaDataItem item = entry.InnerItem;
            Assert.Null(item.PersistenceDataAssetRef);
            Assert.Equal(6, item.QualityLevel);
            Assert.Equal(5, item.UpgradeLevel);
            Assert.Equal(["UI.ItemClassification.Category.Firearm.AssaultRifle"], item.DisplayTags);
            Assert.Equal("ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_HEAVY_01", item.ItemName?.Key);
            Assert.Equal("StringTableEntry", item.ItemName?.History);
            Assert.NotEmpty(item.ItemName?.Namespace ?? string.Empty);
            Assert.Null(item.ItemName?.Source);
            Assert.Equal("ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_HEAVY_01", item.Description?.Key);
            Assert.Null(item.Description?.Source);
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
            Assert.Equal(2, item.Traits.Count);
            Assert.All(item.Traits, trait =>
            {
                Assert.Equal(0, trait.DisplayType);
                Assert.NotNull(trait.HeaderText?.Key);
                Assert.NotNull(trait.DescriptionText?.Key);
                Assert.Equal(0, trait.ModifierValue);
            });
            Assert.Equal(2, item.ItemEffectData.Count);
            Assert.All(item.ItemEffectData, effect =>
            {
                Assert.False(effect.UseStaticTitle);
                Assert.Equal("None", effect.StaticTitle?.History);
                Assert.NotNull(effect.TextFormat?.Key);
                Assert.NotNull(effect.ModifierValue);
                Assert.False(effect.AlwaysShowSign);
                Assert.Equal(0, effect.EffectType);
            });
        });

        Assert.Equal(
            "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYSTRONG",
            uiEntries.Single(entry => entry.OuterExportName.EndsWith("_XRounds", StringComparison.Ordinal))
                .InnerItem.Traits[1].DescriptionText?.Key);

        IReadOnlyList<FirearmsBatch2UpgradeEntry> upgrades = ItemsFirearmsBatch2Catalog.UpgradeEntries;
        Assert.Equal(4, upgrades.Count);

        FirearmsBatch2UpgradeEntry ascended = upgrades.Single(entry =>
            entry.ExportName == "DA_Upgrade_AssaultRifle_Heavy_01_Ascended");
        Assert.True(ascended.IsAscensionNode);
        Assert.Null(ascended.WeaponModRef);
        Assert.Equal(2, ascended.Children.Count);
        Assert.Single(ascended.IncompatibleNodeGroups);
        Assert.Equal(2, ascended.IncompatibleNodeGroups[0].Count);
        Assert.Equal("ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", ascended.DisplayName?.Key);
        Assert.Equal("ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", ascended.Description?.Key);
        Assert.NotNull(ascended.Icon?.Path);

        FirearmsBatch2UpgradeEntry biggerMag = upgrades.Single(entry =>
            entry.ExportName == "DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_BIGGERMAG", biggerMag.DisplayName?.Key);
        Assert.Equal("ST_ITEMDESC_ACSENDEDUPGRADE_BIGGERMAG", biggerMag.Description?.Key);
        Assert.Null(biggerMag.IsAscensionNode);
        Assert.Single(biggerMag.ItemEffectData);

        FirearmsBatch2UpgradeEntry semiAuto = upgrades.Single(entry =>
            entry.ExportName == "DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_SEMIAUTO", semiAuto.DisplayName?.Key);
        Assert.Equal("ST_ITEMDESC_ACSENDEDUPGRADE_SEMIAUTO", semiAuto.Description?.Key);
        Assert.Single(semiAuto.Children);
        Assert.Equal(3, semiAuto.ItemEffectData.Count);

        FirearmsBatch2UpgradeEntry xRounds = upgrades.Single(entry =>
            entry.ExportName == "DA_Upgrade_AssaultRifle_Heavy_01_XRounds");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_XROUNDS", xRounds.DisplayName?.Key);
        Assert.Equal("ST_ITEMDESC_ACSENDEDUPGRADE_XROUNDS", xRounds.Description?.Key);
        Assert.Equal(6, xRounds.ItemEffectData.Count);
    }

    [Fact]
    public void StandaloneEntries_PreserveDecodedValuesAndNullUndecodedAnimationContainer()
    {
        FirearmsBatch2VisualsEntry visuals = ItemsFirearmsBatch2Catalog.VisualsEntry;
        Assert.Equal("DA_Visuals_AssaultRifle_Heavy_01_SingleFire", visuals.ExportName);
        Assert.NotEmpty(visuals.PackagePath);
        Assert.Null(visuals.WeaponAnimationsRef);

        FirearmsBatch2WeaponAnimationsModEntry animMod = ItemsFirearmsBatch2Catalog.WeaponAnimationsModEntry;
        Assert.Equal("DA_WeaponAnimations_Mod_AssaultRifle_Heavy_01_SingleFire", animMod.ExportName);
        Assert.NotEmpty(animMod.PackagePath);
        Assert.True(animMod.UseCustomAdsFire);
        Assert.Single(animMod.FireRefs);
        Assert.Null(animMod.FireRefs[0]);
        Assert.Single(animMod.AdsFireRefs);
        Assert.Null(animMod.AdsFireRefs[0]);

        FirearmsBatch2DispersionStateEntry dispersion = ItemsFirearmsBatch2Catalog.DispersionStateEntry;
        Assert.Equal("DA_DispersionState_AssaultRifle_Heavy_01", dispersion.ExportName);
        Assert.NotEmpty(dispersion.PackagePath);
        Assert.Equal(1.4, dispersion.Crouching?.Dispersion);
        Assert.Equal(2, dispersion.Crouching?.ModifierMode);
        Assert.Equal(0.75, dispersion.Crouching?.ZoomRecoveryMultiplier);
        Assert.True(dispersion.Crouching?.OverrideZoomDispersion);
        Assert.Equal(0.1, dispersion.Crouching?.ZoomDispersionScale);
        Assert.Equal(2.2, dispersion.Crouching?.ZoomDuration);
        Assert.Equal(0.65, dispersion.Crouching?.ZoomFireDispersionMultiplier);
        Assert.Equal(1.4, dispersion.CrouchMoving?.Dispersion);
        Assert.Equal(1.9, dispersion.Standing?.Dispersion);
        Assert.Equal(1.9, dispersion.StandMoving?.Dispersion);
        Assert.Equal(3, dispersion.Sprinting?.Dispersion);
        Assert.Equal(3, dispersion.Uncontrollable?.Dispersion);
        Assert.Equal(3, dispersion.Falling?.Dispersion);
        Assert.Null(dispersion.Falling?.ModifierMode);
        Assert.Equal(4, dispersion.FireDispersionGainPatternKeys.Count);
        Assert.Equal(0, dispersion.FireDispersionGainPatternKeys[0].Time);
        Assert.Equal(0.025, dispersion.FireDispersionGainPatternKeys[0].Value);
        Assert.Equal("Linear", dispersion.FireDispersionGainPatternKeys[0].Interpolation);
        Assert.Equal(0.045833334, dispersion.FireDispersionGainPatternKeys[1].ArriveTangent);
        Assert.Equal(0.045833334, dispersion.FireDispersionGainPatternKeys[1].LeaveTangent);
        Assert.Equal(20, dispersion.SampleCount);
        Assert.Equal(2, dispersion.FireDispersionMax);
        Assert.Equal(6, dispersion.MaxDispersion);
        Assert.Equal(0.05, dispersion.MinDispersion);
        Assert.Equal(2.5, dispersion.RecoverySpeed);
        Assert.True(dispersion.LinearRecovery);
        Assert.Equal(0.4, dispersion.ZoomDispersionScale);
        Assert.Equal(2.2, dispersion.ZoomDuration);
        Assert.Equal(0.85, dispersion.ZoomRecoveryMultiplier);
        Assert.Equal(3.25, dispersion.VelocityDispersionMax);
        Assert.Equal(2.75, dispersion.VelocityDispersion);
        Assert.Equal(5.75, dispersion.VelocityDispersionRecovery);
        Assert.Equal(0.3, dispersion.DispersionPopMax);
        Assert.Equal(0.05, dispersion.PopRecoverySpeed);

        FirearmsBatch2ItemSkinSlotEntry skinSlot = ItemsFirearmsBatch2Catalog.ItemSkinSlotEntry;
        Assert.Equal("DA_ItemSkinSlot_AssaultRifleHeavy01", skinSlot.ExportName);
        Assert.NotEmpty(skinSlot.PackagePath);
        Assert.Null(skinSlot.PersistenceDataAssetRef);
        Assert.Equal(2, skinSlot.DevelopmentAvailability);
        Assert.Equal(
            ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.AssaultRifleHeavy01", "Online.Release.2.0"],
            skinSlot.Tags);

        FirearmsBatch2AnimationContainerEntry animContainer = ItemsFirearmsBatch2Catalog.AnimationContainerEntry;
        Assert.Equal("DA_ItemAnimationContainer_AssaultRifle_Heavy_01", animContainer.ExportName);
        Assert.NotEmpty(animContainer.PackagePath);
        Assert.Equal(4544, animContainer.SerialSize);
        Assert.Contains("BWABlendSettings", animContainer.SchemaStatus, StringComparison.Ordinal);
        Assert.Null(animContainer.Properties);
    }
}
