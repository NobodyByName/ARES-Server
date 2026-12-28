using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAvatarBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullReferencesMatchExtractedBatch()
    {
        Assert.Equal(25, CharactersAvatarBatchTwoCatalog.InteractionAnimations.Length);
        Assert.Equal(
            25,
            CharactersAvatarBatchTwoCatalog.InteractionAnimations.Select(static item => item.AssetName).Distinct().Count());
        Assert.All(CharactersAvatarBatchTwoCatalog.InteractionAnimations, static item =>
        {
            Assert.NotEmpty(item.InteractionAnimations);
            Assert.All(item.InteractionAnimations, static anim => Assert.Null(anim.SimpleAnimationSequence));
        });
    }

    [Fact]
    public void VerbatimFieldsAndFlagsPreserveExtractedValues()
    {
        CharacterAvatarBatchTwoInteractionAnimationDefinition lootChimney = Assert.Single(
            CharactersAvatarBatchTwoCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_InteractionAnimation_LootChimney");
        Assert.Equal(80, lootChimney.HeightThresholdToTriggerCrouch);
        Assert.Equal("Animation.WeaponLocoState.HoldInteract.Loot", lootChimney.RequestedLocoState);
        Assert.Null(lootChimney.AttachmentAlignmentType);
        Assert.Null(lootChimney.FinishInteractionWhenAnimationsFinished);
        Assert.NotNull(lootChimney.OverrideLocoState);
        Assert.Equal(1, lootChimney.OverrideLocoState.WeaponBodyPosition);
        Assert.Equal(1, lootChimney.OverrideLocoState.DesiredWeaponReadiness);
        Assert.Null(lootChimney.OverrideLocoState.BlendMask);

        CharacterAvatarBatchTwoInteractionAnimationDefinition lootChimney01 = Assert.Single(
            CharactersAvatarBatchTwoCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_InteractionAnimation_LootChimney_01");
        Assert.Equal(110, lootChimney01.HeightThresholdToTriggerCrouch);

        CharacterAvatarBatchTwoInteractionAnimationDefinition pickUp = Assert.Single(
            CharactersAvatarBatchTwoCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_InteractionAnimation_PickUpCarryObject");
        Assert.Equal("None", pickUp.RequestedLocoState);
        Assert.True(pickUp.OverrideLocoStateFlag);

        CharacterAvatarBatchTwoInteractionAnimationDefinition pryFromBelow = Assert.Single(
            CharactersAvatarBatchTwoCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_InteractionAnimation_PryFromBelow");
        Assert.True(pryFromBelow.ForceUnMirror);
        Assert.False(pryFromBelow.FinishInteractionWhenAnimationsFinished);
        Assert.Equal(9, pryFromBelow.InteractionAnimations.Length);
        Assert.Contains(
            pryFromBelow.InteractionAnimations,
            static anim => anim.SimpleValidations.Contains("EInteractionValidationType::AboveHead"));
        Assert.Contains(
            pryFromBelow.InteractionAnimations,
            static anim => anim.SimpleValidations.Contains("EInteractionValidationType::BelowCharacterKneeHeight"));

        CharacterAvatarBatchTwoInteractionAnimationDefinition probeCrashed = Assert.Single(
            CharactersAvatarBatchTwoCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_InteractionAnimation_ProbeCrashedBreach");
        Assert.Contains(
            probeCrashed.InteractionAnimations,
            static anim => Math.Abs(anim.TimeThreshold - 0.001) < 1e-12);

        CharacterAvatarBatchTwoInteractionAnimationDefinition questTerminal = Assert.Single(
            CharactersAvatarBatchTwoCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_InteractionAnimation_Quest_Terminal");
        Assert.True(questTerminal.FullBodyInteraction);
        Assert.Equal(70, questTerminal.HeightThresholdToTriggerCrouch);
        Assert.Equal(1, questTerminal.AttachmentAlignmentType);
        Assert.False(questTerminal.FinishInteractionWhenAnimationsFinished);
    }
}
