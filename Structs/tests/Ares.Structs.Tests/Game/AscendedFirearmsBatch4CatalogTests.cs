using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted Ascended firearm definitions from <c>next-batch-ascended-4.json</c> and explicit nulls.</summary>
public sealed class AscendedFirearmsBatch4CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_firearms_with_shared_metadata_and_explicit_nulls()
    {
        Assert.Equal(10, AscendedFirearmsBatch4Catalog.All.Length);
        Assert.Equal(10, AscendedFirearmsBatch4Catalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch4Catalog.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch4Catalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(AscendedFirearmsBatch4Catalog.All, item =>
        {
            Assert.True(item.IsUpgradedVariation);
            Assert.Equal(3, item.BaseQualityLevel);
            Assert.True(item.EnablesZoom);
            Assert.True(item.EnablesPrediction);
            Assert.Equal(1, item.ItemCategory);
            Assert.Equal(8, item.Purpose);
            Assert.Equal(0.25, item.UnequipTimeToItems);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Equal(["Item.Classification.Rifle"], item.Classifications);
            Assert.Null(item.DropTags);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], item.InventoryItemTypeTags);
            Assert.Contains("Item.Flag.Upgraded", item.Tags);
            Assert.Contains("Online.Release.2.0", item.Tags);
            Assert.Equal(-7, item.PickupEffectsImport);
            Assert.Equal(-6, item.DropEffectsImport);
            Assert.Equal(-22, item.ItemAnimationContainerImport);
            Assert.Equal(-10, item.SkinSlotImport);
            Assert.Equal(-19, item.PersistenceDataAssetImport);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Anvil_and_Hairpin_preserve_decoded_equip_and_unequip_timings()
    {
        AscendedFirearmBatch4Definition anvil = AscendedFirearmsBatch4Catalog.HandCannonSingleAction01XRounds;
        Assert.Equal(5, anvil.Weight);
        Assert.Equal(0.65, anvil.EquipTime);
        Assert.Equal(0.4, anvil.UnequipTime);
        Assert.Equal("DialogueBucketParameter.Item.Weapon.Anvil", anvil.DialogueObjectTag);
        Assert.Equal(["UI.Crosshair.Firearm.RifleAndHandCannon"], anvil.DisplayTags);
        Assert.Contains("Quest.Groups.Items.HeavyAmmoWeapon", anvil.QuestTags);
        Assert.Contains("Quest.Groups.Items.SpecificWeapon.Anvil", anvil.QuestTags);

        AscendedFirearmBatch4Definition hairpin = AscendedFirearmsBatch4Catalog.PistolSilenced01Ascended;
        Assert.Equal(3, hairpin.Weight);
        Assert.Equal(0.55, hairpin.EquipTime);
        Assert.Equal(0.35, hairpin.UnequipTime);
        Assert.Equal("DialogueBucketParameter.Item.Weapon.Hairpin", hairpin.DialogueObjectTag);
        Assert.Equal(["UI.Crosshair.Firearm.Pistol"], hairpin.DisplayTags);
        Assert.Contains("Quest.Groups.Items.LightAmmoWeapon", hairpin.QuestTags);
        Assert.Contains("Quest.Groups.Items.SpecificWeapon.Hairpin", hairpin.QuestTags);
    }

    [Fact]
    public void Burletta_variants_leave_equip_and_unequip_times_null_and_distinguish_burst_research_tags()
    {
        AscendedFirearmBatch4Definition[] baseQuestBurlettas =
        [
            AscendedFirearmsBatch4Catalog.Pistol01Ascended,
            AscendedFirearmsBatch4Catalog.Pistol01FullAuto,
            AscendedFirearmsBatch4Catalog.Pistol01FullAutoSprintShooting,
            AscendedFirearmsBatch4Catalog.Pistol01SprintShooting,
        ];

        Assert.All(baseQuestBurlettas, item =>
        {
            Assert.Equal(4, item.Weight);
            Assert.Null(item.EquipTime);
            Assert.Null(item.UnequipTime);
            Assert.Equal("DialogueBucketParameter.Item.Weapon.Burletta", item.DialogueObjectTag);
            Assert.Equal(["UI.Crosshair.Firearm.Pistol"], item.DisplayTags);
            Assert.DoesNotContain("Quest.Groups.Items.WeaponBurstResearch", item.QuestTags);
        });

        AscendedFirearmBatch4Definition[] burstBurlettas =
        [
            AscendedFirearmsBatch4Catalog.Pistol01Burst,
            AscendedFirearmsBatch4Catalog.Pistol01BurstIncreasedBurst,
            AscendedFirearmsBatch4Catalog.Pistol01BurstIncreasedBurstSprintShooting,
            AscendedFirearmsBatch4Catalog.Pistol01BurstSprintShooting,
        ];

        Assert.All(burstBurlettas, item =>
        {
            Assert.Equal(4, item.Weight);
            Assert.Null(item.EquipTime);
            Assert.Null(item.UnequipTime);
            Assert.Equal("DialogueBucketParameter.Item.Weapon.Burletta", item.DialogueObjectTag);
            Assert.Equal(["UI.Crosshair.Firearm.Pistol"], item.DisplayTags);
            Assert.Contains("Quest.Groups.Items.WeaponBurstResearch", item.QuestTags);
        });
    }
}
