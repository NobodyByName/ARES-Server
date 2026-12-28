using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OctoberCharacterSkillsBatch1CatalogTests
{
    [Fact]
    public void All_ContainsTwentyFiveDistinctOctoberSkills()
    {
        IReadOnlyList<OctoberCharacterSkillBatch1Entry> all = OctoberCharacterSkillsBatch1Catalog.All;

        Assert.Equal(25, all.Count);
        Assert.Equal(25, all.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        foreach (OctoberCharacterSkillBatch1Entry entry in all)
        {
            Assert.StartsWith("/Game/Pioneer/CharacterSkills/October/", entry.AssetPath, StringComparison.Ordinal);
            Assert.Equal(2, entry.BelongsToSkillTreeVersion);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.NotEmpty(entry.Tags);
        }
    }

    [Fact]
    public void ReleaseVersionsAndCategories_MatchExtractedData()
    {
        IReadOnlyList<OctoberCharacterSkillBatch1Entry> all = OctoberCharacterSkillsBatch1Catalog.All;

        Assert.Equal(19, all.Count(entry => entry.Tags.Contains("Online.Release.Base")));
        Assert.Equal(6, all.Count(entry => entry.Tags.Contains("Online.Release.2.0")));
        Assert.Equal(15, all.Count(entry => entry.MaxLevel == 5));
        Assert.Equal(10, all.Count(entry => entry.MaxLevel is null));
        Assert.Equal(6, all.Count(entry => entry.SkillCategory == 1));
        Assert.Equal(8, all.Count(entry => entry.SkillCategory == 2));
        Assert.Equal(11, all.Count(entry => entry.SkillCategory is null));
    }

    [Fact]
    public void SampleEntries_PreserveExplicitNulls()
    {
        Assert.Null(OctoberCharacterSkillsBatch1Catalog.ArmorBreakFreeDodgeRollOctTree.MaxLevel);
        Assert.Null(OctoberCharacterSkillsBatch1Catalog.ArmorBreakFreeDodgeRollOctTree.SkillCategory);
        Assert.Null(OctoberCharacterSkillsBatch1Catalog.CarryableVaulting.MaxLevel);
        Assert.Null(OctoberCharacterSkillsBatch1Catalog.CarryableVaulting.SkillCategory);
        Assert.Equal(5, OctoberCharacterSkillsBatch1Catalog.EncumberedMoveSpeed.MaxLevel);
        Assert.Null(OctoberCharacterSkillsBatch1Catalog.EncumberedMoveSpeed.SkillCategory);
        Assert.Equal(2, OctoberCharacterSkillsBatch1Catalog.ExpertScavenging.SkillCategory);
        Assert.Equal(1, OctoberCharacterSkillsBatch1Catalog.FallHeightGrabIncrease.SkillCategory);
        Assert.Equal(5, OctoberCharacterSkillsBatch1Catalog.FieldCraftFindOctTree.MaxLevel);
        Assert.Equal(2, OctoberCharacterSkillsBatch1Catalog.FieldCraftFindOctTree.SkillCategory);
    }
}
