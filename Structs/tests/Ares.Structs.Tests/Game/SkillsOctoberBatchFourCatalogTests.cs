using System.Collections.Immutable;
using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="SkillsOctoberBatchFourCatalog"/>.
/// </summary>
public sealed class SkillsOctoberBatchFourCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveDistinctPersistenceDefinitions()
    {
        ImmutableArray<SkillsOctoberBatchFourDefinition> all = SkillsOctoberBatchFourCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(s => s.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(s => s.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(s => s.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(s => s.AssetId).Distinct().Count());

        foreach (SkillsOctoberBatchFourDefinition skill in all)
        {
            Assert.StartsWith("/Game/Pioneer/CharacterSkills/October/DA_Persistence_CharacterSkill", skill.DataAssetPackage, StringComparison.Ordinal);
            Assert.EndsWith(skill.Name, skill.DataAssetPackage, StringComparison.Ordinal);
            Assert.StartsWith("Online.Skills.", skill.IdentifierTag, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void OctTreeAndBaseTagCounts_MatchExtractedValues()
    {
        ImmutableArray<SkillsOctoberBatchFourDefinition> all = SkillsOctoberBatchFourCatalog.All;

        Assert.Equal(15, all.Count(s => s.IdentifierTag.StartsWith("Online.Skills.OctTree.", StringComparison.Ordinal)));
        Assert.Equal(10, all.Count(s => !s.IdentifierTag.StartsWith("Online.Skills.OctTree.", StringComparison.Ordinal)));
    }

    [Fact]
    public void KeyEntries_PreserveExactTagsAndAssetIds()
    {
        Assert.Equal("Online.Skills.EncumberedSprinting", SkillsOctoberBatchFourCatalog.EncumberedSprinting.IdentifierTag);
        Assert.Equal(-2089305208, SkillsOctoberBatchFourCatalog.EncumberedSprinting.AssetId);

        Assert.Equal("Online.Skills.OctTree.CriticalHealthRegen", SkillsOctoberBatchFourCatalog.HealthRegenOctTree.IdentifierTag);
        Assert.Equal(-1304868535, SkillsOctoberBatchFourCatalog.HealthRegenOctTree.AssetId);

        Assert.Equal("Online.Skills.OctTree.ReducedDBNODamage", SkillsOctoberBatchFourCatalog.ReducedDBNODamageOctTree.IdentifierTag);
        Assert.Equal(1521617800, SkillsOctoberBatchFourCatalog.ReducedDBNODamageOctTree.AssetId);
    }
}
