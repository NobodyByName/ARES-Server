using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="ItemsAnimationBatch2FinalCatalog"/>.
/// </summary>
public sealed class ItemsAnimationBatch2FinalCatalogTests
{
    [Fact]
    public void AllGadgetContainers_ContainsElevenEntriesWithExactMetricsAndNullRefs()
    {
        ImmutableArray<ItemsAnimationBatch2ContainerDefinition> entries = ItemsAnimationBatch2FinalCatalog.AllGadgetContainers;

        Assert.Equal(11, entries.Length);
        Assert.Equal(11, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(11, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (ItemsAnimationBatch2ContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.BasePose);
            Assert.Null(entry.ArchetypeLocoStateAsset);
            Assert.Equal(1, entry.CombatLocomotionStyle);
        }

        ItemsAnimationBatch2ContainerDefinition pricklyPear = entries.Single(e => e.Name == "DA_Animation_Container_PricklyPear_01");
        Assert.Equal("Animation.Item.Gadget.Handheld.Food", pricklyPear.AnimationTag);
        Assert.Equal(1, pricklyPear.RightHandItemShape);
        Assert.Equal(7.5d, pricklyPear.RightHandItemSize);
        Assert.Equal(8d, pricklyPear.LeftHandItemSize);
        Assert.Null(pricklyPear.LeftHandItemShape);
        Assert.Null(pricklyPear.ForceStrafe);

        ItemsAnimationBatch2ContainerDefinition remoteTrigger = entries.Single(e => e.Name == "DA_Animation_Container_RemoteTrigger");
        Assert.Equal("Animation.Item.Gadget.Throwable.Grenade.Remote", remoteTrigger.AnimationTag);
        Assert.Equal(0.76d, remoteTrigger.RightHandItemSize);
        Assert.Null(remoteTrigger.LeftHandItemSize);

        ItemsAnimationBatch2ContainerDefinition zipline = entries.Single(e => e.Name == "DA_Animation_Container_Zipline");
        Assert.Equal("Animation.Item.Gadget.TwoHanded.Deployable.Zipline", zipline.AnimationTag);
        Assert.Equal(10.72d, zipline.RightHandItemSize);
        Assert.Equal(1, zipline.LeftHandItemShape);
        Assert.Equal(4.5d, zipline.LeftHandItemSize);
        Assert.True(zipline.ForceStrafe);
    }

    [Fact]
    public void AllAssetRefs_ContainElevenGadgetAndFiveModWeaponEntriesIncludingHorizontalGlrip()
    {
        ImmutableArray<ItemsAnimationBatch2AssetRefDefinition> gadgets = ItemsAnimationBatch2FinalCatalog.AllGadgetAnimations;
        ImmutableArray<ItemsAnimationBatch2AssetRefDefinition> modWeapons = ItemsAnimationBatch2FinalCatalog.AllModAndWeaponAnimations;

        Assert.Equal(11, gadgets.Length);
        Assert.Equal(11, gadgets.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (ItemsAnimationBatch2AssetRefDefinition entry in gadgets)
        {
            Assert.Null(entry.UnresolvedAnimations);
            Assert.StartsWith("/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_", entry.DataAssetPackage, StringComparison.Ordinal);
        }

        Assert.Equal(5, modWeapons.Length);
        Assert.Equal(5, modWeapons.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Contains(modWeapons, e => e.Name == "DA_Animation_HorizontalGlrip");
        foreach (ItemsAnimationBatch2AssetRefDefinition entry in modWeapons)
        {
            Assert.Null(entry.UnresolvedAnimations);
            Assert.StartsWith("/Game/Pioneer/Items/Animation/", entry.DataAssetPackage, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void ThirdPersonLeanAndUndecodedAssets_MatchExtractedData()
    {
        ItemsAnimationBatch2ThirdPersonLeanDefinition lean = ItemsAnimationBatch2FinalCatalog.ThirdPersonLean;
        Assert.Equal("DA_Animation_ThirdPersonLean", lean.Name);
        Assert.Equal(0d, lean.MaxWorldOffset);
        Assert.Equal(3, lean.WorldOffsetCurveKeys.Length);
        Assert.Equal("Linear", lean.WorldOffsetCurveKeys[0].Interpolation);
        Assert.Equal("Cubic", lean.WorldOffsetCurveKeys[1].Interpolation);
        Assert.Equal(4, lean.States.Length);

        ItemsAnimationBatch2LeanState spam = lean.States.Single(s => s.StateName == "Spam");
        Assert.Equal(1d, spam.TransitionTime);
        Assert.Null(spam.WorldOffsetFrequency);
        Assert.Equal(0d, spam.WorldOffsetResponse);

        ItemsAnimationBatch2LeanState start = lean.States.Single(s => s.StateName == "Start");
        Assert.Equal(4d, start.WorldOffsetFrequency);
        Assert.Null(start.WorldOffsetResponse);

        ImmutableArray<ItemsAnimationBatch2UndecodedDefinition> undecoded = ItemsAnimationBatch2FinalCatalog.UndecodedAssets;
        Assert.Equal(2, undecoded.Length);
        Assert.Contains(undecoded, e => e.Name == "DA_Animation_Container_BasicMeleeWeapon_01");
        Assert.Contains(undecoded, e => e.Name == "DA_Animation_Container_DefaultRifle");
        foreach (ItemsAnimationBatch2UndecodedDefinition entry in undecoded)
        {
            Assert.Null(entry.DecodedData);
            Assert.Contains("BWABlendSettings", entry.DecodeError, StringComparison.Ordinal);
        }
    }
}
