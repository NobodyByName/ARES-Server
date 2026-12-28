using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class FirearmsBatchTwoCatalogTests
{
    [Fact]
    public void All_contains_the_eight_unique_base_firearms()
    {
        Assert.Equal(8, FirearmsBatchTwoCatalog.All.Count);
        Assert.Equal(8, FirearmsBatchTwoCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, FirearmsBatchTwoCatalog.All.Select(e => e.DisplayName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, FirearmsBatchTwoCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());

        foreach (FirearmBatchTwoEntry e in FirearmsBatchTwoCatalog.All)
        {
            Assert.StartsWith("/Game/Pioneer/Items/Firearms/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemActorClass, StringComparison.Ordinal);
            Assert.StartsWith("/Game/Pioneer/Items/Firearms/", e.DefaultPickupMesh, StringComparison.Ordinal);
            Assert.StartsWith("DialogueBucketParameter.Item.Weapon.", e.DialogueObjectTag, StringComparison.Ordinal);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.NotEmpty(e.DisplayTags);
            Assert.NotEmpty(e.Tags);
            Assert.NotEmpty(e.QuestTags);
            Assert.True(e.BasePhysicalDamage > 0.0);
            Assert.True(e.BaseClipSize > 0);
            Assert.True(e.BaseFireRate > 0.0);
            Assert.True(e.Weight > 0.0);
            Assert.True(e.EquipTimeSeconds > 0.0);
            Assert.True(e.UnequipTimeSeconds > 0.0);
            Assert.True(e.UnequipTimeToItemsSeconds > 0.0);
            Assert.Equal(e.BasePhysicalDamage, e.VisualStats.Damage);
            Assert.True(e.VisualStats.FireRate > 0.0);
            Assert.True(e.VisualStats.Range > 0.0);
            Assert.True(e.VisualStats.Stability > 0.0);
            Assert.True(e.VisualStats.Agility > 0.0);
            Assert.True(e.VisualStats.Stealth > 0.0);
        }
    }

    [Fact]
    public void AssaultRifles_match_extracted_stats_and_nulls()
    {
        FirearmBatchTwoEntry rattler = FirearmsBatchTwoCatalog.Rattler;
        Assert.Equal("Rattler", rattler.DisplayName);
        Assert.Equal(6.0, rattler.Weight);
        Assert.Equal(9.0, rattler.BasePhysicalDamage);
        Assert.Null(rattler.BaseFirePower);
        Assert.Equal(16, rattler.BaseClipSize);
        Assert.Equal(500.0, rattler.BaseFireRate);
        Assert.Null(rattler.BaseReloadTimeSeconds);
        Assert.Equal(2.0, rattler.CriticalDamageMultiplier);
        Assert.Equal(0.001945, rattler.BaseBurnRate);
        Assert.Equal(0.4, rattler.GamepadTriggerDepth);
        Assert.True(rattler.LoopingReloads);
        Assert.Null(rattler.PartialReload);
        Assert.Equal(0.6, rattler.BaseCameraZoomTimeSeconds);
        Assert.Equal(3, rattler.ModSlotCount);
        Assert.Null(rattler.CanDrop);
        Assert.Null(rattler.AiArmorDamageMultiplier);
        Assert.Null(rattler.AiArmorPropagationMultiplier);
        Assert.Null(rattler.FiringMode);
        Assert.Null(rattler.BurstSize);
        Assert.Null(rattler.BaseCooldownTimeSeconds);
        Assert.Null(rattler.OneAmmoReloadsFullClip);
        Assert.Null(rattler.WeaponType);
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Type.Equipment.Weapon.Firearm.MediumAmmo", "Item.Drop.Rarity.01Common"], rattler.DropTags);
        Assert.Equal(["Item.Drop.Type.Equipment.Weapon.Firearm"], rattler.StaticLootAvoidGroups);

        FirearmBatchTwoEntry kettle = FirearmsBatchTwoCatalog.Kettle;
        Assert.Equal("Kettle", kettle.DisplayName);
        Assert.Equal(7.0, kettle.Weight);
        Assert.Equal(8.5, kettle.BasePhysicalDamage);
        Assert.Equal(40000.0, kettle.BaseFirePower);
        Assert.Equal(20, kettle.BaseClipSize);
        Assert.Equal(450.0, kettle.BaseFireRate);
        Assert.Equal(4.5, kettle.BaseReloadTimeSeconds);
        Assert.Equal(2.5, kettle.CriticalDamageMultiplier);
        Assert.Equal(0.001607, kettle.BaseBurnRate);
        Assert.Equal(0.2, kettle.GamepadTriggerDepth);
        Assert.Equal(0.2, kettle.AiArmorDamageMultiplier);
        Assert.Equal(0.1, kettle.AiArmorPropagationMultiplier);
        Assert.Equal(0, kettle.FiringMode);
        Assert.True(kettle.PartialReload);
        Assert.Equal(0.6, kettle.BaseCameraZoomTimeSeconds);
        Assert.Equal(4, kettle.ModSlotCount);
    }

    [Fact]
    public void BattleRifles_match_extracted_stats_and_aphelion_has_empty_drop_tags()
    {
        FirearmBatchTwoEntry ferro = FirearmsBatchTwoCatalog.Ferro;
        Assert.Equal("Ferro", ferro.DisplayName);
        Assert.Equal(8.0, ferro.Weight);
        Assert.Equal(40.0, ferro.BasePhysicalDamage);
        Assert.Equal(50000.0, ferro.BaseFirePower);
        Assert.Equal(1, ferro.BaseClipSize);
        Assert.Equal(50.0, ferro.BaseFireRate);
        Assert.Equal(2.5, ferro.BaseReloadTimeSeconds);
        Assert.Null(ferro.CriticalDamageMultiplier);
        Assert.Equal(1.5, ferro.AiArmorDamageMultiplier);
        Assert.Equal(1.0, ferro.AiArmorPropagationMultiplier);
        Assert.False(ferro.LoopingReloads);
        Assert.True(ferro.PartialReload);
        Assert.Equal(1.0, ferro.BaseCameraZoomTimeSeconds);
        Assert.Equal(3, ferro.ModSlotCount);

        FirearmBatchTwoEntry aphelion = FirearmsBatchTwoCatalog.Aphelion;
        Assert.Equal("Aphelion", aphelion.DisplayName);
        Assert.Equal(10.0, aphelion.Weight);
        Assert.False(aphelion.CanDrop);
        Assert.Empty(aphelion.DropTags);
        Assert.Empty(aphelion.StaticLootAvoidGroups);
        Assert.Equal(25.0, aphelion.BasePhysicalDamage);
        Assert.Equal(5000000.0, aphelion.BaseFirePower);
        Assert.Equal(10, aphelion.BaseClipSize);
        Assert.Equal(700.0, aphelion.BaseFireRate);
        Assert.Null(aphelion.BaseReloadTimeSeconds);
        Assert.Equal(2.0, aphelion.CriticalDamageMultiplier);
        Assert.Equal(2.5, aphelion.AiArmorDamageMultiplier);
        Assert.Equal(1.0, aphelion.AiArmorPropagationMultiplier);
        Assert.Equal(1, aphelion.FiringMode);
        Assert.Equal(2, aphelion.BurstSize);
        Assert.Equal(0.7, aphelion.BaseCooldownTimeSeconds);
        Assert.True(aphelion.OneAmmoReloadsFullClip);
        Assert.Equal(2, aphelion.ModSlotCount);

        FirearmBatchTwoEntry renegade = FirearmsBatchTwoCatalog.Renegade;
        Assert.Equal("Renegade", renegade.DisplayName);
        Assert.Equal(10.0, renegade.Weight);
        Assert.Equal(35.0, renegade.BasePhysicalDamage);
        Assert.Equal(90000.0, renegade.BaseFirePower);
        Assert.Equal(8, renegade.BaseClipSize);
        Assert.Equal(60.0, renegade.BaseFireRate);
        Assert.Equal(3.5, renegade.BaseReloadTimeSeconds);
        Assert.Equal(2.25, renegade.CriticalDamageMultiplier);
        Assert.Equal(0.8, renegade.AiArmorDamageMultiplier);
        Assert.Null(renegade.AiArmorPropagationMultiplier);
        Assert.Equal(1, renegade.BurstSize);
        Assert.True(renegade.LoopingReloads);
        Assert.Equal(7, renegade.WeaponType);
        Assert.Equal(3, renegade.ModSlotCount);

        FirearmBatchTwoEntry stiletto = FirearmsBatchTwoCatalog.Stiletto;
        Assert.Equal("Stiletto", stiletto.DisplayName);
        Assert.Equal(6.0, stiletto.Weight);
        Assert.Equal(19.0, stiletto.BasePhysicalDamage);
        Assert.Equal(75000.0, stiletto.BaseFirePower);
        Assert.Equal(12, stiletto.BaseClipSize);
        Assert.Equal(190.0, stiletto.BaseFireRate);
        Assert.Equal(2.8, stiletto.BaseReloadTimeSeconds);
        Assert.Equal(1.8, stiletto.CriticalDamageMultiplier);
        Assert.Null(stiletto.BaseBurnRate);
        Assert.Null(stiletto.GamepadTriggerDepth);
        Assert.Equal(0.4, stiletto.AiArmorDamageMultiplier);
        Assert.Equal(0.2, stiletto.AiArmorPropagationMultiplier);
        Assert.False(stiletto.LoopingReloads);
        Assert.True(stiletto.PartialReload);
        Assert.Equal(3, stiletto.ModSlotCount);
    }

    [Fact]
    public void HandCannons_match_extracted_stats_and_mod_slot_counts()
    {
        FirearmBatchTwoEntry bantam = FirearmsBatchTwoCatalog.Bantam;
        Assert.Equal("Bantam", bantam.DisplayName);
        Assert.Equal(3.0, bantam.Weight);
        Assert.Empty(bantam.StaticLootAvoidGroups);
        Assert.Equal(24.0, bantam.BasePhysicalDamage);
        Assert.Equal(37000.0, bantam.BaseFirePower);
        Assert.Equal(8, bantam.BaseClipSize);
        Assert.Equal(300.0, bantam.BaseFireRate);
        Assert.Equal(2.9, bantam.BaseReloadTimeSeconds);
        Assert.Equal(1.5, bantam.CriticalDamageMultiplier);
        Assert.Null(bantam.BaseBurnRate);
        Assert.Equal(0.065, bantam.GamepadTriggerDepth);
        Assert.Equal(1.5, bantam.AiArmorDamageMultiplier);
        Assert.Equal(1.0, bantam.AiArmorPropagationMultiplier);
        Assert.Equal(1, bantam.BurstSize);
        Assert.True(bantam.PartialReload);
        Assert.Equal(0.25, bantam.BaseCameraZoomTimeSeconds);
        Assert.Equal(8, bantam.WeaponType);
        Assert.Equal(0, bantam.ModSlotCount);

        FirearmBatchTwoEntry anvil = FirearmsBatchTwoCatalog.Anvil;
        Assert.Equal("Anvil", anvil.DisplayName);
        Assert.Equal(5.0, anvil.Weight);
        Assert.Equal(40.0, anvil.BasePhysicalDamage);
        Assert.Equal(50000.0, anvil.BaseFirePower);
        Assert.Equal(6, anvil.BaseClipSize);
        Assert.Equal(50.0, anvil.BaseFireRate);
        Assert.Equal(2.5, anvil.BaseReloadTimeSeconds);
        Assert.Equal(2.5, anvil.CriticalDamageMultiplier);
        Assert.Equal(0.005333, anvil.BaseBurnRate);
        Assert.Equal(0.8, anvil.GamepadTriggerDepth);
        Assert.Equal(1.5, anvil.AiArmorDamageMultiplier);
        Assert.Equal(1.0, anvil.AiArmorPropagationMultiplier);
        Assert.Equal(1, anvil.BurstSize);
        Assert.True(anvil.LoopingReloads);
        Assert.Equal(0.4, anvil.BaseCameraZoomTimeSeconds);
        Assert.Equal(8, anvil.WeaponType);
        Assert.Equal(1, anvil.ModSlotCount);
    }
}
