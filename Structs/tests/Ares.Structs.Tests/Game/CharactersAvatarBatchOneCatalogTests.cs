using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAvatarBatchOneCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullReferencesMatchExtractedBatch()
    {
        Assert.Equal("DA_CameraState_Standing", CharactersAvatarBatchOneCatalog.CameraStateStanding.AssetName);
        Assert.Equal(235.5, CharactersAvatarBatchOneCatalog.CameraStateStanding.ArmLength);
        Assert.Equal(79.75, CharactersAvatarBatchOneCatalog.CameraStateStanding.RightSideOffset);
        Assert.Equal(52, CharactersAvatarBatchOneCatalog.CameraStateStanding.FieldOfView);
        Assert.Null(CharactersAvatarBatchOneCatalog.CameraStateStanding.BlendInCurve);

        Assert.Equal(2, CharactersAvatarBatchOneCatalog.UndecodedExports.Length);
        Assert.All(CharactersAvatarBatchOneCatalog.UndecodedExports, static item =>
        {
            Assert.Null(item.Properties);
            Assert.StartsWith("error:", item.SchemaStatus, StringComparison.Ordinal);
        });
        Assert.Contains(
            CharactersAvatarBatchOneCatalog.UndecodedExports,
            static item => item.AssetName == "DA_Dispersion_Zoom_Default" && item.SchemaStatus.Contains("CurveFloat", StringComparison.Ordinal));
        Assert.Contains(
            CharactersAvatarBatchOneCatalog.UndecodedExports,
            static item => item.AssetName == "DA_DefaultLocoStates" && item.SchemaStatus.Contains("BWABlendSettings", StringComparison.Ordinal));

        Assert.Equal(6, CharactersAvatarBatchOneCatalog.ContextualEmoteDefinitions.Length);
        Assert.All(CharactersAvatarBatchOneCatalog.ContextualEmoteDefinitions, static item =>
        {
            Assert.Equal(item.AnimationSequenceCount, item.AnimationSequences.Length);
            Assert.All(item.AnimationSequences, static seq => Assert.Null(seq));
        });
        Assert.Equal(46, CharactersAvatarBatchOneCatalog.EmoteConditions.Length);
        Assert.Equal(
            46,
            CharactersAvatarBatchOneCatalog.EmoteConditions.Select(static item => item.ExportIndex).Distinct().Count());

        Assert.Equal(54, CharactersAvatarBatchOneCatalog.DeathAnimationSequenceCount);
        Assert.Equal(8, CharactersAvatarBatchOneCatalog.DeathAnimationBranches.Length);
        Assert.Equal(8, CharactersAvatarBatchOneCatalog.DeathLocationToBoneKeys.Length);
        Assert.All(CharactersAvatarBatchOneCatalog.DeathLocationToBoneKeys, static item => Assert.Null(item.Bones));

        Assert.Null(CharactersAvatarBatchOneCatalog.EquipDefaultTransitions);
        Assert.Equal(35, CharactersAvatarBatchOneCatalog.EquipSpecificTransitions.Length);
        Assert.Equal(13, CharactersAvatarBatchOneCatalog.WeaponSpecificEquips.Length);
        Assert.All(CharactersAvatarBatchOneCatalog.EquipSpecificTransitions, static item =>
        {
            Assert.Null(item.UnequipFromItemAnim);
            Assert.Null(item.EquipToItemAnim);
        });
        Assert.All(CharactersAvatarBatchOneCatalog.WeaponSpecificEquips, static item =>
        {
            Assert.Null(item.EquipToItemAnim);
            Assert.Null(item.EquipToItemAnimMirrored);
        });

        Assert.Equal(4, CharactersAvatarBatchOneCatalog.HeavyLandingAnimations.Length);
        Assert.Single(CharactersAvatarBatchOneCatalog.RecoveryLandingAnimations);
        Assert.Single(CharactersAvatarBatchOneCatalog.CrashPadLandingAnimations);
        Assert.All(CharactersAvatarBatchOneCatalog.HeavyLandingAnimations, static item =>
        {
            Assert.Null(item.NoDirection);
            Assert.Null(item.Forward);
            Assert.Null(item.Left);
            Assert.Null(item.Right);
            Assert.Null(item.Backward);
        });

        Assert.Equal(18, CharactersAvatarBatchOneCatalog.InteractionAnimations.Length);
        Assert.Equal(
            18,
            CharactersAvatarBatchOneCatalog.InteractionAnimations.Select(static item => item.AssetName).Distinct().Count());
        Assert.All(CharactersAvatarBatchOneCatalog.InteractionAnimations, static item =>
        {
            Assert.NotEmpty(item.InteractionAnimations);
            Assert.All(item.InteractionAnimations, static anim => Assert.Null(anim.SimpleAnimationSequence));
        });
    }

    [Fact]
    public void VerbatimFieldsAndFlagsPreserveExtractedValues()
    {
        CharacterAvatarBatchOneContextualEmoteDefinition backpack = CharactersAvatarBatchOneCatalog.ContextualEmoteDefinitions[0];
        Assert.Equal("Ability.Emote.Contextual.BackpackAdjust", backpack.EmoteTag);
        Assert.Equal(1, backpack.FireMode);
        Assert.Equal(0.5, backpack.StartDelaySeconds);
        Assert.Equal(4, backpack.EmoteDuration);
        Assert.Equal(15, backpack.CooldownSeconds);
        Assert.Equal(40, backpack.RepeatCadenceMaxSeconds);
        Assert.Equal(1, backpack.Priority);
        Assert.Equal(["Attribute.Movement.Heavy"], backpack.ActivationQuery.TagDictionary);

        CharacterAvatarBatchOneDeathBranch heavyBranch = Assert.Single(
            CharactersAvatarBatchOneCatalog.DeathAnimationBranches,
            static item => item.Name == "HeavyLanding");
        Assert.Single(heavyBranch.Entries);
        Assert.Equal(["EDeathAssetCriteras::WeaponTag"], heavyBranch.RequiredCriteriasArray);

        CharacterAvatarBatchOneHeavyLandingEntry heavy1200 = Assert.Single(
            CharactersAvatarBatchOneCatalog.HeavyLandingAnimations,
            static item => Math.Abs(item.HeightDistanceThreshold - 1200) < 1e-12);
        Assert.Equal(1200, heavy1200.HeightDistanceThreshold);

        CharacterAvatarBatchOneInteractionAnimationDefinition frigate = Assert.Single(
            CharactersAvatarBatchOneCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_InteractionAnimation_FrigateInteraction");
        Assert.Equal("Animation.WeaponLocoState.HoldInteract.Loot", frigate.RequestedLocoState);
        Assert.NotNull(frigate.OverrideLocoState);
        Assert.Equal(1, frigate.OverrideLocoState.WeaponBodyPosition);
        Assert.Equal(4, frigate.OverrideLocoState.DesiredWeaponReadiness);
        Assert.True(frigate.OverrideLocoState.UseSpecificBlendMask);
        Assert.Equal(7, frigate.OverrideLocoState.BlendMask);

        CharacterAvatarBatchOneInteractionAnimationDefinition skyBucketDbno = Assert.Single(
            CharactersAvatarBatchOneCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_InteractionAnimation_ExtractQuick_SkyBucketDBNO_00");
        Assert.True(skyBucketDbno.AllowFloatingAlignment);
        Assert.True(skyBucketDbno.ForceUnMirror);
        Assert.True(skyBucketDbno.FullBodyInteraction);
        Assert.True(skyBucketDbno.UnendingInteraction);
        Assert.False(skyBucketDbno.FinishInteractionWhenAnimationsFinished);
    }
}
