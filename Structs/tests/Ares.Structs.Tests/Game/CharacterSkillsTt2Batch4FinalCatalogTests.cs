using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked UI metadata values and explicit <c>null</c> placeholders
/// in <see cref="CharacterSkillsTt2Batch4FinalCatalog"/>.
/// </summary>
public sealed class CharacterSkillsTt2Batch4FinalCatalogTests
{
    [Fact]
    public void All_ContainsTwentyTwoUniqueEntriesWithNullOuterMetaDataAndUnresolvedImports()
    {
        ImmutableArray<CharacterSkillTt2Batch4Entry> all = CharacterSkillsTt2Batch4FinalCatalog.All;

        Assert.Equal(22, all.Length);
        Assert.Equal(22, all.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(22, all.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (CharacterSkillTt2Batch4Entry entry in all)
        {
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.OuterMetaDataProperties);
            Assert.NotNull(entry.TitleKey);
            Assert.NotNull(entry.DescriptionKey);
        }
    }

    [Fact]
    public void UnlockAndSkillExports_MatchExpectedCountsAndIcons()
    {
        ImmutableArray<CharacterSkillTt2Batch4Entry> all = CharacterSkillsTt2Batch4FinalCatalog.All;

        Assert.Equal(1, all.Count(e => e.MetaDataExportName == "UIUnlockMetaDataItem_0"));
        Assert.Equal(21, all.Count(e => e.MetaDataExportName == "UICharacterSkillMetaDataItem_0"));
        Assert.Equal(4, all.Count(e => e.ModifierIconPath is not null));

        CharacterSkillTt2Batch4Entry unlock = CharacterSkillsTt2Batch4FinalCatalog.UnlockCharacterSkillUnlockFieldCrafting;
        Assert.Equal("UIUnlockMetaDataItem_0", unlock.MetaDataExportName);
        Assert.Null(unlock.IconPath);
        Assert.Null(unlock.ModifierIconPath);
        Assert.Equal("ID_SKILL_TITLE_INROUNDCRAFTING", unlock.TitleKey);

        Assert.Equal(
            "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease",
            CharacterSkillsTt2Batch4FinalCatalog.CharacterSkillFallDamage.ModifierIconPath);
        Assert.Equal(
            "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
            CharacterSkillsTt2Batch4FinalCatalog.CharacterSkillSlideFriction.ModifierIconPath);
        Assert.Equal(
            "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
            CharacterSkillsTt2Batch4FinalCatalog.CharacterSkillMeleeDamageToDrones.ModifierIconPath);
        Assert.Equal(
            "/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Increase.T_UI_CharProg_Increase",
            CharacterSkillsTt2Batch4FinalCatalog.CharacterSkillHealingStaminaRegen.ModifierIconPath);
    }
}
