using System.Collections.Immutable;
using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SkillsOctoberBatchSevenFinalCatalog"/>.
/// </summary>
public sealed class SkillsOctoberBatchSevenFinalCatalogTests
{
    [Fact]
    public void All_ContainsAllFourteenFinalAssetsWithNullUnresolvedAndUndecodedFields()
    {
        ImmutableArray<SkillsOctoberBatchSevenFinalDefinition> all = SkillsOctoberBatchSevenFinalCatalog.All;

        Assert.Equal(14, all.Length);
        Assert.Equal(14, all.Select(s => s.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(14, all.Select(s => s.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (SkillsOctoberBatchSevenFinalDefinition skill in all)
        {
            Assert.StartsWith("/Game/Pioneer/CharacterSkills/October/DA_UIMetaData_CharacterSkill", skill.DataAssetPackage, StringComparison.Ordinal);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills", skill.DisplayNameNamespace);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions", skill.DescriptionNamespace);
            Assert.False(string.IsNullOrWhiteSpace(skill.DisplayNameKey));
            Assert.False(string.IsNullOrWhiteSpace(skill.DescriptionKey));
            Assert.StartsWith("/Game/Pioneer/", skill.IconPath, StringComparison.Ordinal);
            Assert.Null(skill.PersistenceDataAssetPath);
            Assert.Null(skill.MetaDataAssetPayload);
        }
    }

    [Fact]
    public void ModifierIconPath_MatchesExtractedCounts()
    {
        ImmutableArray<SkillsOctoberBatchSevenFinalDefinition> all = SkillsOctoberBatchSevenFinalCatalog.All;

        Assert.Equal(8, all.Count(s => s.ModifierIconPath is null));
        Assert.Equal(1, all.Count(s => s.ModifierIconPath == "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase"));
        Assert.Equal(3, all.Count(s => s.ModifierIconPath == "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease"));
        Assert.Equal(2, all.Count(s => s.ModifierIconPath == "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_TimeRecharge.T_UI_CharProg_TimeRecharge"));
        Assert.Null(SkillsOctoberBatchSevenFinalCatalog.EncumberedSprinting.ModifierIconPath);
        Assert.Equal("/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase", SkillsOctoberBatchSevenFinalCatalog.HealingStaminaRegenOctTree.ModifierIconPath);
        Assert.Equal("/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease", SkillsOctoberBatchSevenFinalCatalog.FallDamageOctTree.ModifierIconPath);
        Assert.Equal("/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_TimeRecharge.T_UI_CharProg_TimeRecharge", SkillsOctoberBatchSevenFinalCatalog.HealthRegenOctTree.ModifierIconPath);
    }

    [Fact]
    public void RepresentativeKeysAndIcons_MatchCookedAssets()
    {
        Assert.Equal("ID_SKILL_TITLE_ENCUMBEREDSPRINT", SkillsOctoberBatchSevenFinalCatalog.EncumberedSprinting.DisplayNameKey);
        Assert.Equal("ID_ATTRIBUTEDESC_WEAPONBASH", SkillsOctoberBatchSevenFinalCatalog.FirearmBash.DescriptionKey);
        Assert.Equal("/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Raider-Cache.T_UI_Icon_Map_Raider-Cache", SkillsOctoberBatchSevenFinalCatalog.FieldCraftFindOctTree.IconPath);
        Assert.Equal("/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_SecurityBreach.T_UI_CharProg_SecurityBreach", SkillsOctoberBatchSevenFinalCatalog.LevelTwoBreachOctTree.IconPath);
    }
}
