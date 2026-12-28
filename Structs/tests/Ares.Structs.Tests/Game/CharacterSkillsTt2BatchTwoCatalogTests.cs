using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted TT2 character skill assets from <c>next-batch-skills-tt2-2.json</c> and explicit nulls.</summary>
public sealed class CharacterSkillsTt2BatchTwoCatalogTests
{
    [Fact]
    public void Skills_contains_seven_distinct_tt2_character_skills_with_shared_metadata()
    {
        Assert.Equal(7, CharacterSkillsTt2BatchTwoCatalog.Skills.Length);
        Assert.Equal(7, CharacterSkillsTt2BatchTwoCatalog.Skills.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(7, CharacterSkillsTt2BatchTwoCatalog.Skills.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());

        Assert.All(CharacterSkillsTt2BatchTwoCatalog.Skills, skill =>
        {
            Assert.Equal(2, skill.DevelopmentAvailability);
            Assert.Equal(["Online.Release.Base"], skill.Tags);
            Assert.True(skill.DataAssetReadComplete);
            Assert.Null(skill.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Leveled_and_single_tier_skills_preserve_max_level_categories_and_unresolved_imports()
    {
        CharacterSkillTt2BatchTwoDefinition[] leveled =
        [
            CharacterSkillsTt2BatchTwoCatalog.SlideFriction,
            CharacterSkillsTt2BatchTwoCatalog.WallLeapDistance,
        ];

        foreach (CharacterSkillTt2BatchTwoDefinition skill in leveled)
        {
            Assert.Equal(5, skill.MaxLevel);
            Assert.Equal(1, skill.SkillCategory);
            Assert.Equal(-3, skill.GameplayEffectImport);
            Assert.Equal(-10, skill.PersistenceDataAssetImport);
        }

        CharacterSkillTt2BatchTwoDefinition[] singleTier =
        [
            CharacterSkillsTt2BatchTwoCatalog.SprintDodgeRollSprintStamina,
            CharacterSkillsTt2BatchTwoCatalog.StaminaFreeVault,
            CharacterSkillsTt2BatchTwoCatalog.UnlockFieldCraft,
            CharacterSkillsTt2BatchTwoCatalog.VaultSpring,
            CharacterSkillsTt2BatchTwoCatalog.WalkingStaminaRegen,
        ];

        Assert.All(singleTier, skill =>
        {
            Assert.Null(skill.MaxLevel);
            Assert.Equal(-4, skill.GameplayEffectImport);
            Assert.Equal(-11, skill.PersistenceDataAssetImport);
        });

        Assert.Equal(2, CharacterSkillsTt2BatchTwoCatalog.UnlockFieldCraft.SkillCategory);
    }

    [Fact]
    public void PersistenceAssets_contains_eighteen_distinct_identifiers_and_asset_ids()
    {
        Assert.Equal(18, CharacterSkillsTt2BatchTwoCatalog.PersistenceAssets.Length);
        Assert.Equal(18, CharacterSkillsTt2BatchTwoCatalog.PersistenceAssets.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(18, CharacterSkillsTt2BatchTwoCatalog.PersistenceAssets.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(18, CharacterSkillsTt2BatchTwoCatalog.PersistenceAssets.Select(item => item.Identifier).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(18, CharacterSkillsTt2BatchTwoCatalog.PersistenceAssets.Select(item => item.AssetId).Distinct().Count());

        foreach (CharacterSkillPersistenceTt2BatchTwoDefinition item in CharacterSkillsTt2BatchTwoCatalog.PersistenceAssets)
        {
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        }

        Assert.Equal("Online.Skills.BreachGeneratesResources", CharacterSkillsTt2BatchTwoCatalog.PersistenceBreachGift.Identifier);
        Assert.Equal(338113108, CharacterSkillsTt2BatchTwoCatalog.PersistenceBreachGift.AssetId);
        Assert.Equal("Online.Skills.MeleeOneHitKill", CharacterSkillsTt2BatchTwoCatalog.PersistenceMeleeOneHitKill.Identifier);
        Assert.Equal(1223432054, CharacterSkillsTt2BatchTwoCatalog.PersistenceMeleeOneHitKill.AssetId);
    }
}
