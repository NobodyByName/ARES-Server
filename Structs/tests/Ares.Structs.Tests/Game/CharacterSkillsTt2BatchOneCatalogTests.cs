using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

public sealed class CharacterSkillsTt2BatchOneCatalogTests
{
    [Fact]
    public void Catalog_contains_the_twenty_five_extracted_tt2_skills()
    {
        Assert.Equal(25, CharacterSkillsTt2BatchOneCatalog.Skills.Count);
        Assert.Equal(25, CharacterSkillsTt2BatchOneCatalog.ByTechnicalName.Count);

        string[] expectedNames =
        [
            "ArmorBreakFreeDodgeRoll",
            "BonusFieldCraftRecipes",
            "BreachGift",
            "BreachVolume",
            "CarryWeightIncrease",
            "CriticalHealthMovementNoise",
            "CriticalHealthStaminaRegen",
            "CrouchedImpairedAIVisibility",
            "CrouchedStaminaRegen",
            "DBNOMovementSpeed",
            "DisableExhaustedVault",
            "DoubleLootReveal",
            "ExplosionIntensity",
            "FallDamage",
            "FieldCraftFind",
            "HealingStaminaRegen",
            "LevelTwoBreach",
            "MeleeDamageToDrones",
            "MeleeOneHitKill",
            "MineDisarm",
            "OverencumberedStaminaRegen",
            "RecoveryRollWindow",
            "ReducedAIAccuracy",
            "ReducedDBNODamage",
            "ReducedWeaponEncumbrance",
        ];

        foreach (string name in expectedNames)
        {
            CharacterSkillTt2BatchOneDefinition skill = Assert.Contains(name, CharacterSkillsTt2BatchOneCatalog.ByTechnicalName);
            Assert.Equal($"/Game/Pioneer/CharacterSkills/TT2/DA_CharacterSkill_{name}", skill.PackagePath);
            Assert.Equal(2, skill.DevelopmentAvailability);
            Assert.Equal(["Online.Release.Base"], skill.Tags);
            Assert.Null(skill.GameplayEffectPath);
            Assert.Null(skill.PersistenceDataAssetPath);
        }
    }

    [Fact]
    public void Max_level_values_match_extraction()
    {
        string[] maxLevelFive =
        [
            "BreachVolume",
            "CarryWeightIncrease",
            "CrouchedImpairedAIVisibility",
            "CrouchedStaminaRegen",
            "DBNOMovementSpeed",
            "DoubleLootReveal",
            "ExplosionIntensity",
            "FallDamage",
            "FieldCraftFind",
            "MeleeDamageToDrones",
            "OverencumberedStaminaRegen",
            "RecoveryRollWindow",
            "ReducedAIAccuracy",
            "ReducedDBNODamage",
        ];

        foreach (string name in maxLevelFive)
        {
            Assert.Equal(5, CharacterSkillsTt2BatchOneCatalog.ByTechnicalName[name].MaxLevel);
        }

        string[] nullMaxLevel =
        [
            "ArmorBreakFreeDodgeRoll",
            "BonusFieldCraftRecipes",
            "BreachGift",
            "CriticalHealthMovementNoise",
            "CriticalHealthStaminaRegen",
            "DisableExhaustedVault",
            "HealingStaminaRegen",
            "LevelTwoBreach",
            "MeleeOneHitKill",
            "MineDisarm",
            "ReducedWeaponEncumbrance",
        ];

        foreach (string name in nullMaxLevel)
        {
            Assert.Null(CharacterSkillsTt2BatchOneCatalog.ByTechnicalName[name].MaxLevel);
        }
    }

    [Fact]
    public void Skill_category_values_match_extraction()
    {
        string[] categoryOne =
        [
            "DBNOMovementSpeed",
            "DisableExhaustedVault",
            "FallDamage",
            "RecoveryRollWindow",
        ];

        foreach (string name in categoryOne)
        {
            Assert.Equal(1, CharacterSkillsTt2BatchOneCatalog.ByTechnicalName[name].SkillCategory);
        }

        string[] categoryTwo =
        [
            "BonusFieldCraftRecipes",
            "CarryWeightIncrease",
            "CriticalHealthMovementNoise",
            "CrouchedImpairedAIVisibility",
            "CrouchedStaminaRegen",
            "DoubleLootReveal",
            "FieldCraftFind",
            "HealingStaminaRegen",
            "LevelTwoBreach",
            "MineDisarm",
            "OverencumberedStaminaRegen",
            "ReducedAIAccuracy",
        ];

        foreach (string name in categoryTwo)
        {
            Assert.Equal(2, CharacterSkillsTt2BatchOneCatalog.ByTechnicalName[name].SkillCategory);
        }

        string[] nullCategory =
        [
            "ArmorBreakFreeDodgeRoll",
            "BreachGift",
            "BreachVolume",
            "CriticalHealthStaminaRegen",
            "ExplosionIntensity",
            "MeleeDamageToDrones",
            "MeleeOneHitKill",
            "ReducedDBNODamage",
            "ReducedWeaponEncumbrance",
        ];

        foreach (string name in nullCategory)
        {
            Assert.Null(CharacterSkillsTt2BatchOneCatalog.ByTechnicalName[name].SkillCategory);
        }
    }
}
