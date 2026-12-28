using System.Collections.Immutable;
using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

public sealed class SkillsOctoberBatch5CatalogTests
{
    [Fact]
    public void AllPersistenceContainsSevenDistinctEntries()
    {
        ImmutableArray<SkillOctoberBatch5PersistenceEntry> all = SkillsOctoberBatch5Catalog.AllPersistence;

        Assert.Equal(7, all.Length);
        Assert.Equal(7, all.Select(entry => entry.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(7, all.Select(entry => entry.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(7, all.Select(entry => entry.AssetId).Distinct().Count());
        foreach (SkillOctoberBatch5PersistenceEntry entry in all)
        {
            Assert.Equal(24, entry.SerialSize);
            Assert.StartsWith("Online.Skills.", entry.IdentifierTag, StringComparison.Ordinal);
        }

        Assert.Equal(737221938, SkillsOctoberBatch5Catalog.ReducedLootingNoisePersistence.AssetId);
        Assert.Equal(-991373569, SkillsOctoberBatch5Catalog.ReducedWeaponEncumbrancePersistence.AssetId);
        Assert.Equal(-668164034, SkillsOctoberBatch5Catalog.SlideFrictionPersistence.AssetId);
    }

    [Fact]
    public void AllMetaDataContainsEighteenEntriesWithNullUndecodedWrappers()
    {
        ImmutableArray<SkillOctoberBatch5MetaDataEntry> all = SkillsOctoberBatch5Catalog.AllMetaData;

        Assert.Equal(18, all.Length);
        Assert.Equal(18, all.Select(entry => entry.AssetName).Distinct(StringComparer.Ordinal).Count());
        foreach (SkillOctoberBatch5MetaDataEntry entry in all)
        {
            Assert.Equal(14, entry.WrapperSerialSize);
            Assert.Equal(-9, entry.PersistenceDataAssetImportIndex);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.WrapperSchemaStatus);
            Assert.Null(entry.WrapperProperties);
            Assert.False(string.IsNullOrEmpty(entry.DisplayName.Key));
            Assert.False(string.IsNullOrEmpty(entry.Description.Key));
            Assert.False(string.IsNullOrEmpty(entry.IconPath));
        }

        Assert.Equal(12, all.Count(entry => entry.ModifierIconPath is not null));
        Assert.Equal(6, all.Count(entry => entry.ModifierIconPath is null));
        Assert.Equal("ID_SKILL_TITLE_ARMORSPEEDPENALITY", SkillsOctoberBatch5Catalog.ArmorSpeedCompensationMetaData.DisplayName.Key);
        Assert.Equal("ID_ATTRIBUTEDESC_ARMORSPEEDPENALTY", SkillsOctoberBatch5Catalog.ArmorSpeedCompensationMetaData.Description.Key);
        Assert.Null(SkillsOctoberBatch5Catalog.ArmorBreakFreeDodgeRollMetaData.ModifierIconPath);
        Assert.Null(SkillsOctoberBatch5Catalog.BonusFieldCraftRecipesMetaData.ModifierIconPath);
        Assert.Null(SkillsOctoberBatch5Catalog.BreachGiftMetaData.ModifierIconPath);
        Assert.Null(SkillsOctoberBatch5Catalog.CarryableVaultingMetaData.ModifierIconPath);
        Assert.Null(SkillsOctoberBatch5Catalog.DbnoMovementSpeedMetaData.ModifierIconPath);
        Assert.Null(SkillsOctoberBatch5Catalog.DisableExhaustedVaultMetaData.ModifierIconPath);
    }
}
