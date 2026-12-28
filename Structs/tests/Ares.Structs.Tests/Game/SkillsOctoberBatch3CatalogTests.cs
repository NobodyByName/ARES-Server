using System.Collections.Immutable;
using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SkillsOctoberBatch3Catalog"/>.
/// </summary>
public sealed class SkillsOctoberBatch3CatalogTests
{
    [Fact]
    public void AllSkills_ContainsSevenSkillsWithSharedMetadataAndExactMaxLevels()
    {
        ImmutableArray<SkillsOctoberBatch3SkillDefinition> skills = SkillsOctoberBatch3Catalog.AllSkills;

        Assert.Equal(7, skills.Length);
        Assert.Equal(7, skills.Select(s => s.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SkillsOctoberBatch3SkillDefinition skill in skills)
        {
            Assert.Equal(2, skill.BelongsToSkillTreeVersion);
            Assert.Equal(2, skill.DevelopmentAvailability);
            Assert.False(string.IsNullOrEmpty(skill.GameplayEffectPath));
            Assert.False(string.IsNullOrEmpty(skill.PersistenceDataAssetPath));
        }

        Assert.Equal(5, SkillsOctoberBatch3Catalog.TraversalStaminaCostOctTree.MaxLevel);
        Assert.Equal(5, SkillsOctoberBatch3Catalog.WallLeapDistanceOctTree.MaxLevel);
        Assert.Null(SkillsOctoberBatch3Catalog.SuperFieldCrafting.MaxLevel);
        Assert.Null(SkillsOctoberBatch3Catalog.UnlockFieldCraftOctTree.MaxLevel);
        Assert.Null(SkillsOctoberBatch3Catalog.VaultSpringOctTree.MaxLevel);
        Assert.Null(SkillsOctoberBatch3Catalog.WalkingStaminaRegenOctTree.MaxLevel);
        Assert.Null(SkillsOctoberBatch3Catalog.WallClimb.MaxLevel);

        Assert.Equal(["Online.Release.2.0"], SkillsOctoberBatch3Catalog.SuperFieldCrafting.Tags);
        Assert.Equal(["Online.Release.2.0"], SkillsOctoberBatch3Catalog.WallClimb.Tags);
        Assert.Equal(2, SkillsOctoberBatch3Catalog.SuperFieldCrafting.SkillCategory);
        Assert.Equal(2, SkillsOctoberBatch3Catalog.UnlockFieldCraftOctTree.SkillCategory);
    }

    [Fact]
    public void AllPersistence_ContainsEighteenEntriesWithUniqueIdsAndTags()
    {
        ImmutableArray<SkillsOctoberBatch3PersistenceDefinition> entries = SkillsOctoberBatch3Catalog.AllPersistence;

        Assert.Equal(18, entries.Length);
        Assert.Equal(18, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(18, entries.Select(e => e.AssetId).Distinct().Count());
        Assert.Equal(18, entries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());

        Assert.Equal(-1103684401, SkillsOctoberBatch3Catalog.PersistenceArmorBreakFreeDodgeRollOctTree.AssetId);
        Assert.Equal("Online.Skills.OctTree.ArmorSpeedReduction", SkillsOctoberBatch3Catalog.PersistenceArmorSpeedCompensationOctTree.IdentifierTag);
        Assert.Equal("Online.Skills.OctTree.BreachGeneratesResources", SkillsOctoberBatch3Catalog.PersistenceBreachGiftOctTree.IdentifierTag);
        Assert.Equal(1974512097, SkillsOctoberBatch3Catalog.PersistenceCarryableVaulting.AssetId);
        Assert.Equal(1818452723, SkillsOctoberBatch3Catalog.PersistenceEncumberedMoveSpeed.AssetId);
    }
}
