using System.Collections.Immutable;
using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="CharacterSkillsRootBatch2FinalCatalog"/>.
/// </summary>
public sealed class CharacterSkillsRootBatch2FinalCatalogTests
{
    [Fact]
    public void AllPersistence_ContainsFifteenEntriesWithUniqueIdsAndTags()
    {
        ImmutableArray<CharacterSkillsRootBatch2PersistenceDefinition> entries = CharacterSkillsRootBatch2FinalCatalog.AllPersistence;

        Assert.Equal(15, entries.Length);
        Assert.Equal(15, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(15, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(15, entries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(15, entries.Select(e => e.AssetId).Distinct().Count());

        foreach (CharacterSkillsRootBatch2PersistenceDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/CharacterSkills/DA_Persistence_CharacterSkill", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.StartsWith("Online.Skills.", entry.IdentifierTag, StringComparison.Ordinal);
        }

        CharacterSkillsRootBatch2PersistenceDefinition traversal = entries.Single(e => e.Name == "DA_Persistence_CharacterSkillTraversalStaminaCost");
        Assert.Equal("Online.Skills.TraversalStaminaCost", traversal.IdentifierTag);
        Assert.Equal(-1006467082, traversal.AssetId);

        CharacterSkillsRootBatch2PersistenceDefinition healthRegen = entries.Single(e => e.Name == "DA_Persistence_CharacterSkillHealthRegen");
        Assert.Equal("Online.Skills.CriticalHealthRegen", healthRegen.IdentifierTag);
        Assert.Equal(-758926874, healthRegen.AssetId);

        CharacterSkillsRootBatch2PersistenceDefinition powerRecharge = entries.Single(e => e.Name == "DA_Persistence_CharacterSkillGadgetPowerRechargeRate");
        Assert.Equal("Online.Skills.PowerRechargeRate", powerRecharge.IdentifierTag);
        Assert.Equal(-802963611, powerRecharge.AssetId);

        CharacterSkillsRootBatch2PersistenceDefinition exhausted = entries.Single(e => e.Name == "DA_Persistence_CharacterSkillExhaustedStateExitThreshold");
        Assert.Equal("Online.Skills.ExhaustedStateExitThreshold", exhausted.IdentifierTag);
        Assert.Equal(260984402, exhausted.AssetId);
    }

    [Fact]
    public void AllUiMetaData_ContainsSixteenEntriesWithExplicitNullsAndVerbatimKeys()
    {
        ImmutableArray<CharacterSkillsRootBatch2UiMetaDataDefinition> entries = CharacterSkillsRootBatch2FinalCatalog.AllUiMetaData;

        Assert.Equal(16, entries.Length);
        Assert.Equal(16, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(16, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(16, entries.Select(e => e.DisplayNameKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(16, entries.Select(e => e.DescriptionKey).Distinct(StringComparer.Ordinal).Count());

        foreach (CharacterSkillsRootBatch2UiMetaDataDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/CharacterSkills/DA_UIMetaData_CharacterSkill", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterUiMetaDataAsset);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Null(entry.DisplayNameSource);
            Assert.Null(entry.DescriptionSource);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_CharacterSkills.ST_CharacterSkills", entry.DisplayNameNamespace);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_CharacterAttributeDescriptions.ST_CharacterAttributeDescriptions", entry.DescriptionNamespace);
            Assert.StartsWith("/Game/Pioneer/UI/Assets/CharacterProgression/", entry.ModifierIconPath, StringComparison.Ordinal);
        }

        CharacterSkillsRootBatch2UiMetaDataDefinition armor = entries.Single(e => e.Name == "DA_UIMetaData_CharacterSkillArmorSpeedCompensation");
        Assert.Equal("ID_SKILL_TITLE_ARMORSPEEDPENALITY", armor.DisplayNameKey);
        Assert.Equal("ID_ATTRIBUTEDESC_ARMORSPEEDPENALTY", armor.DescriptionKey);
        Assert.Equal("/Game/Pioneer/UI/Assets/Icons/Progression/T_UI_CharProg_UsedToTheWeight.T_UI_CharProg_UsedToTheWeight", armor.IconPath);
        Assert.Equal("/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Decrease.T_UI_CharProg_Decrease", armor.ModifierIconPath);

        CharacterSkillsRootBatch2UiMetaDataDefinition crouch = entries.Single(e => e.Name == "DA_UIMetaData_CharacterSkillCrouchSpeed");
        Assert.Equal("/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Crouch.T_UI_CharProg_Crouch", crouch.IconPath);

        CharacterSkillsRootBatch2UiMetaDataDefinition climb = entries.Single(e => e.Name == "DA_UIMetaData_CharacterSkillClimbSpeed");
        Assert.Equal("/Game/Pioneer/UI/Assets/CharacterProgression/T_UI_CharProg_Climb.T_UI_CharProg_Climb", climb.IconPath);
    }
}
