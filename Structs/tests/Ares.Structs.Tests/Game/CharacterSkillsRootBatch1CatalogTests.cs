using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <see langword="null"/> placeholders
/// in <see cref="CharacterSkillsRootBatch1Catalog"/>.
/// </summary>
public sealed class CharacterSkillsRootBatch1CatalogTests
{
    [Fact]
    public void CatalogEntries_MatchExtractedCountsAndNullInvariants()
    {
        ImmutableArray<CharacterSkillRootBatch1Definition> skills = CharacterSkillsRootBatch1Catalog.SkillEntries;
        ImmutableArray<CharacterSkillRootBatch1PersistenceDefinition> persistence = CharacterSkillsRootBatch1Catalog.PersistenceEntries;

        Assert.Equal(16, skills.Length);
        Assert.Equal(9, persistence.Length);
        Assert.Equal(16, skills.Select(s => s.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(16, skills.Select(s => s.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(9, persistence.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(9, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(9, persistence.Select(p => p.AssetId).Distinct().Count());

        foreach (CharacterSkillRootBatch1Definition skill in skills)
        {
            Assert.Equal(2, skill.DevelopmentAvailability);
            Assert.Single(skill.Tags);
            Assert.Contains("Online.Release.Base", skill.Tags);
            Assert.Null(skill.GameplayEffectPath);
            Assert.Null(skill.PersistenceDataAssetPath);
        }

        Assert.Equal(13, skills.Count(s => s.MaxLevel == 5));
        Assert.Equal(3, skills.Count(s => s.MaxLevel is null));
        Assert.Equal(5, skills.Count(s => s.SkillCategory == 1));
        Assert.Equal(4, skills.Count(s => s.SkillCategory == 2));
        Assert.Equal(7, skills.Count(s => s.SkillCategory is null));
    }

    [Fact]
    public void RepresentativeEntries_PreserveVerbatimTagsAndAbsentFields()
    {
        Assert.Null(CharacterSkillsRootBatch1Catalog.SkillArmorSpeedCompensation.MaxLevel);
        Assert.Null(CharacterSkillsRootBatch1Catalog.SkillArmorSpeedCompensation.SkillCategory);
        Assert.Null(CharacterSkillsRootBatch1Catalog.SkillHealthRegen.MaxLevel);
        Assert.Null(CharacterSkillsRootBatch1Catalog.SkillMaxStamina.MaxLevel);
        Assert.Equal(1, CharacterSkillsRootBatch1Catalog.SkillMaxStamina.SkillCategory);

        Assert.Equal("Online.Skills.ArmorSpeedReduction", CharacterSkillsRootBatch1Catalog.PersistenceArmorSpeedCompensation.IdentifierTag);
        Assert.Equal(1789653302, CharacterSkillsRootBatch1Catalog.PersistenceArmorSpeedCompensation.AssetId);
        Assert.Equal(500016598, CharacterSkillsRootBatch1Catalog.PersistenceAiTargetAcquisition.AssetId);
        Assert.Equal(-1964366385, CharacterSkillsRootBatch1Catalog.PersistenceClimbSpeed.AssetId);
        Assert.Equal(782183256, CharacterSkillsRootBatch1Catalog.PersistenceDodgeRollStaminaCost.AssetId);
    }
}
