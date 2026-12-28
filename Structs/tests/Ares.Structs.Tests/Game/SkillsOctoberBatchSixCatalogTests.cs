using System.Collections.Immutable;
using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SkillsOctoberBatchSixCatalog"/>.
/// </summary>
public sealed class SkillsOctoberBatchSixCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveExtractedAssetsWithNullUnresolvedAndUndecodedFields()
    {
        ImmutableArray<SkillsOctoberBatchSixDefinition> all = SkillsOctoberBatchSixCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(s => s.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(s => s.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (SkillsOctoberBatchSixDefinition skill in all)
        {
            Assert.StartsWith("/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkill", skill.DataAssetPackage, StringComparison.Ordinal);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills", skill.DisplayNameNamespace);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions", skill.DescriptionNamespace);
            Assert.False(string.IsNullOrWhiteSpace(skill.DisplayNameKey));
            Assert.False(string.IsNullOrWhiteSpace(skill.DescriptionKey));
            Assert.StartsWith("/Game/Pioneer/UI/Assets/", skill.IconPath, StringComparison.Ordinal);
            Assert.Null(skill.PersistenceDataAssetPath);
            Assert.Null(skill.MetaDataAssetPayload);
        }
    }

    [Fact]
    public void ModifierIconPath_MatchesExtractedIncreaseDecreaseAndNullCounts()
    {
        ImmutableArray<SkillsOctoberBatchSixDefinition> all = SkillsOctoberBatchSixCatalog.All;

        Assert.Equal(16, all.Count(s => s.ModifierIconPath is null));
        Assert.Equal(4, all.Count(s => s.ModifierIconPath == "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase"));
        Assert.Equal(5, all.Count(s => s.ModifierIconPath == "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease"));
        Assert.Null(SkillsOctoberBatchSixCatalog.WallLeapDistanceOctTree.ModifierIconPath);
        Assert.Equal("/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase", SkillsOctoberBatchSixCatalog.LootRevealSpeedOctTree.ModifierIconPath);
        Assert.Equal("/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease", SkillsOctoberBatchSixCatalog.TraversalStaminaCostOctTree.ModifierIconPath);
    }

    [Fact]
    public void RepresentativeKeysAndIcons_MatchCookedAssets()
    {
        Assert.Equal("ID_SKILL_TITLE_WALLLEAPDISTANCE", SkillsOctoberBatchSixCatalog.WallLeapDistanceOctTree.DisplayNameKey);
        Assert.Equal("ID_ATTRIBUTEDESC_WALLCLIMB_ALT", SkillsOctoberBatchSixCatalog.WallClimb.DescriptionKey);
        Assert.Equal("/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Stroll.T_UI_CharProg_Stroll", SkillsOctoberBatchSixCatalog.WalkingStaminaRegenOctTree.IconPath);
        Assert.Equal("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Mine.T_UI_Utility_Mine", SkillsOctoberBatchSixCatalog.MineDisarmOctTree.IconPath);
    }
}
