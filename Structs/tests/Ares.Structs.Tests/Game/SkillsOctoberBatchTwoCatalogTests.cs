using System.Collections.Immutable;
using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SkillsOctoberBatchTwoCatalog"/>.
/// </summary>
public sealed class SkillsOctoberBatchTwoCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveExtractedSkillsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<SkillsOctoberBatchTwoDefinition> all = SkillsOctoberBatchTwoCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(s => s.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SkillsOctoberBatchTwoDefinition skill in all)
        {
            Assert.Equal(2, skill.BelongsToSkillTreeVersion);
            Assert.Equal(2, skill.DevelopmentAvailability);
            Assert.Null(skill.GameplayEffectPath);
            Assert.Null(skill.PersistenceDataAssetPath);
            Assert.Null(skill.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void MaxLevelAndSkillCategory_PreserveExplicitNullsAndValues()
    {
        Assert.Equal(11, SkillsOctoberBatchTwoCatalog.All.Count(s => s.MaxLevel == 5));
        Assert.Equal(14, SkillsOctoberBatchTwoCatalog.All.Count(s => s.MaxLevel is null));
        Assert.Equal(8, SkillsOctoberBatchTwoCatalog.All.Count(s => s.SkillCategory is null));
        Assert.Equal(9, SkillsOctoberBatchTwoCatalog.All.Count(s => s.SkillCategory == 1));
        Assert.Equal(8, SkillsOctoberBatchTwoCatalog.All.Count(s => s.SkillCategory == 2));

        Assert.Null(SkillsOctoberBatchTwoCatalog.FirearmBash.MaxLevel);
        Assert.Null(SkillsOctoberBatchTwoCatalog.FirearmBash.SkillCategory);
        Assert.Equal(5, SkillsOctoberBatchTwoCatalog.LootRevealSpeedOctTree.MaxLevel);
        Assert.Equal(2, SkillsOctoberBatchTwoCatalog.LootRevealSpeedOctTree.SkillCategory);
    }

    [Fact]
    public void ReleaseTags_MatchExtractedValues()
    {
        Assert.Equal(10, SkillsOctoberBatchTwoCatalog.All.Count(s => s.Tags.Contains("Online.Release.2.0")));
        Assert.Equal(15, SkillsOctoberBatchTwoCatalog.All.Count(s => s.Tags.Contains("Online.Release.Base")));
        Assert.Equal(["Online.Release.2.0"], SkillsOctoberBatchTwoCatalog.FieldRepair.Tags);
        Assert.Equal(["Online.Release.2.0"], SkillsOctoberBatchTwoCatalog.SprintBoostDuration.Tags);
        Assert.Equal(["Online.Release.Base"], SkillsOctoberBatchTwoCatalog.StaminaFreeVaultOctTree.Tags);
    }
}
