using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAvatarBatchThreeCatalogTests
{
    [Fact]
    public void CatalogCountsMatchAll28ExtractedPackages()
    {
        int totalPackages =
            CharactersAvatarBatchThreeCatalog.InteractionAnimations.Length +
            CharactersAvatarBatchThreeCatalog.FrontendAnimations.Length +
            1 + // DA_KnockbackAnimations
            1 + // DA_KnockoutAnimations
            1 + // DA_Ram
            1 + // DA_TagBasedInteractionAnimationContainer
            1 + // DA_FollowCameraBoomAsset
            CharactersAvatarBatchThreeCatalog.UndecodedArrayAssets.Length +
            CharactersAvatarBatchThreeCatalog.VaultErrors.Length;

        Assert.Equal(28, totalPackages);
        Assert.Equal(11, CharactersAvatarBatchThreeCatalog.InteractionAnimations.Length);
        Assert.Equal(4, CharactersAvatarBatchThreeCatalog.FrontendAnimations.Length);
        Assert.Equal(2, CharactersAvatarBatchThreeCatalog.UndecodedArrayAssets.Length);
        Assert.Equal(6, CharactersAvatarBatchThreeCatalog.VaultErrors.Length);
    }

    [Fact]
    public void CompleteExportsPreserveVerbatimValuesAndNullRefs()
    {
        Assert.All(CharactersAvatarBatchThreeCatalog.InteractionAnimations, static item =>
        {
            Assert.NotEmpty(item.InteractionAnimations);
            Assert.All(item.InteractionAnimations, static anim => Assert.Null(anim.SimpleAnimationSequence));
        });

        CharacterAvatarBatchThreeInteractionAnimationDefinition sit = Assert.Single(
            CharactersAvatarBatchThreeCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_InteractionAnimation_SitOnObject");
        Assert.Equal(3, sit.AttachmentAlignmentType);
        Assert.True(sit.AllowFloatingAlignment);
        Assert.Equal("Animation.WeaponLocoState.Default", sit.RequestedLocoState);
        Assert.True(sit.FullBodyInteraction);
        Assert.False(sit.FinishInteractionWhenAnimationsFinished);

        CharacterAvatarBatchThreeInteractionAnimationDefinition doorBreach = Assert.Single(
            CharactersAvatarBatchThreeCatalog.InteractionAnimations,
            static item => item.AssetName == "DA_Onboarding_InteractionAnimation_DoorBreach_01");
        Assert.NotNull(doorBreach.OverrideLocoState);
        Assert.Equal(1, doorBreach.OverrideLocoState.WeaponBodyPosition);
        Assert.Equal(0, doorBreach.OverrideLocoState.DesiredWeaponReadiness);
        Assert.Null(doorBreach.OverrideLocoState.BlendMask);
        Assert.True(doorBreach.OverrideLocoState.KeepPreviousBlendMode);

        Assert.All(CharactersAvatarBatchThreeCatalog.FrontendAnimations, static item =>
        {
            Assert.Contains("/FrontEnd/", item.PackagePath, StringComparison.Ordinal);
            CharacterAvatarBatchThreeFrontendIdleDefinition idle = Assert.Single(item.IdleAnimations);
            Assert.Equal(1, idle.Weight);
            Assert.Null(idle.Sequence);
            Assert.Null(idle.TransitionInSequence);
            Assert.Null(idle.TransitionOutSequence);
        });

        Assert.Equal(4, CharactersAvatarBatchThreeCatalog.KnockbackAnimations.KnockbackAnimations.Length);
        Assert.Equal([0.8, 2.0, 2.5, 4.0], CharactersAvatarBatchThreeCatalog.KnockbackAnimations.KnockbackAnimations.Select(static k => k.Duration));
        Assert.Equal([1, 2, 3, 4], CharactersAvatarBatchThreeCatalog.KnockbackAnimations.KnockbackAnimations.Select(static k => k.MagnitudeLevel));

        Assert.Null(Assert.Single(CharactersAvatarBatchThreeCatalog.KnockoutAnimations.KnockoutAnimations));

        CharacterAvatarBatchThreeRamDefinition ram = CharactersAvatarBatchThreeCatalog.Ram;
        Assert.Equal(300, ram.Distance);
        Assert.Equal(450, ram.SequenceAuthoredDistance);
        Assert.Equal(0.05, ram.HitReactionBlendTime);
        Assert.Null(ram.Sequence);
        Assert.Null(ram.HitSuccessSequence);
        Assert.Null(ram.HitFailSmallSequence);
        Assert.Null(ram.HitFailBigSequence);

        CharacterAvatarBatchThreeTagBasedContainerDefinition tagContainer = CharactersAvatarBatchThreeCatalog.TagBasedInteractionContainer;
        Assert.Equal(8, tagContainer.InteractionContainers.Length);
        Assert.Empty(tagContainer.InteractionContainers[0].SemanticTags);
        Assert.Equal(
            ["Interaction.Semantic.LootContainer.Body", "Interaction.Semantic.LootContainer.Arc"],
            tagContainer.InteractionContainers[4].SemanticTags);
        Assert.Null(Assert.Single(tagContainer.QuickInteractAnimations));
        Assert.Null(tagContainer.DefaultQuickInteractAnimation);

        Assert.Equal(2, CharactersAvatarBatchThreeCatalog.FollowCameraBoom.WidthToHeightKeys.Length);
        Assert.All(CharactersAvatarBatchThreeCatalog.FollowCameraBoom.WidthToHeightKeys, static key =>
        {
            Assert.Equal("Linear", key.Interpolation);
            Assert.Equal(0, key.Value);
        });
    }

    [Fact]
    public void UndecodedAndErroredExportsRemainExplicitlyNull()
    {
        CharacterAvatarBatchThreeUndecodedArrayAssetDefinition slope = Assert.Single(
            CharactersAvatarBatchThreeCatalog.UndecodedArrayAssets,
            static item => item.AssetName == "DA_SlopeBlendProfiles_Hip");
        Assert.Equal(5, slope.Entries.Length);
        Assert.All(slope.Entries, Assert.Null);

        CharacterAvatarBatchThreeUndecodedArrayAssetDefinition synced = Assert.Single(
            CharactersAvatarBatchThreeCatalog.UndecodedArrayAssets,
            static item => item.AssetName == "DA_SyncedAnimationMap");
        Assert.Equal(10, synced.Entries.Length);
        Assert.All(synced.Entries, Assert.Null);

        Assert.Contains(
            CharactersAvatarBatchThreeCatalog.VaultErrors,
            static item => item.AssetName == "DA_VaultDefinition_Weapon");
        Assert.All(CharactersAvatarBatchThreeCatalog.VaultErrors, static item =>
        {
            Assert.Null(item.Properties);
            Assert.Contains("RootMotionAnimMatching_PointAtTime", item.SchemaStatus, StringComparison.Ordinal);
            Assert.True(item.SerialSize > item.ErrorOffset);
        });
    }
}
