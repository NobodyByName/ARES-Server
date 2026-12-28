using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 24 cooked interactable definitions from <c>next-batch-interactables.json</c> and explicit nulls.</summary>
public sealed class InteractablesCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_four_interactable_assets_across_five_groups()
    {
        int total =
            InteractablesCatalog.BreachTables.Length +
            InteractablesCatalog.Effects.Length +
            InteractablesCatalog.LadderLogics.Length +
            InteractablesCatalog.InteractionAnimations.Length +
            InteractablesCatalog.RequiredItemTables.Length;

        Assert.Equal(24, total);
        Assert.Equal(8, InteractablesCatalog.BreachTables.Length);
        Assert.Equal(7, InteractablesCatalog.Effects.Length);
        Assert.Equal(2, InteractablesCatalog.LadderLogics.Length);
        Assert.Equal(2, InteractablesCatalog.InteractionAnimations.Length);
        Assert.Equal(5, InteractablesCatalog.RequiredItemTables.Length);
    }

    [Fact]
    public void Breach_tables_preserve_entry_counts_weights_and_unresolved_item_paths()
    {
        foreach (BreachItemSelectionTableDefinition table in InteractablesCatalog.BreachTables)
        {
            Assert.StartsWith("/Game/Pioneer/Interactables/BreachItemSelectionTables/", table.DataAssetPath, StringComparison.Ordinal);
            foreach (BreachItemSelectionEntry entry in table.Entries)
            {
                Assert.True(entry.ItemImport < 0);
                Assert.Null(entry.ItemAssetPath);
                Assert.True(entry.StackSize > 0);
                Assert.True(entry.ProbabilityWeight > 0);
            }
        }

        BreachItemSelectionEntry defaultEntry = Assert.Single(InteractablesCatalog.BreachDefault.Entries);
        Assert.Equal(1, defaultEntry.StackSize);
        BreachItemSelectionEntry doorEntry = Assert.Single(InteractablesCatalog.BreachDoor.Entries);
        Assert.Equal(2, doorEntry.StackSize);
        Assert.Equal(5, InteractablesCatalog.BreachArc.Entries.Length);
        Assert.Equal(5, InteractablesCatalog.BreachElectrical.Entries.Length);
        Assert.Equal(5, InteractablesCatalog.BreachIndustrial.Entries.Length);
        Assert.Equal(5, InteractablesCatalog.BreachMechanical.Entries.Length);
        Assert.Equal(5, InteractablesCatalog.BreachSecurity.Entries.Length);
        Assert.Equal(5, InteractablesCatalog.BreachTechnological.Entries.Length);
    }

    [Fact]
    public void Effects_and_puzzle_tables_match_extracted_settings_and_explicit_nulls()
    {
        foreach (InteractableEffectDefinition effect in InteractablesCatalog.Effects)
        {
            Assert.StartsWith("/Game/Pioneer/Interactables/", effect.DataAssetPath, StringComparison.Ordinal);
            Assert.Null(effect.CameraShakeClassPath);
            Assert.Null(effect.TrailingUnverifiedPayload);
        }

        Assert.Null(InteractablesCatalog.FrigateDropEffect.AudioDefaultSoundPath);
        Assert.Equal(-3, InteractablesCatalog.FrigateImpactEffect.CameraShakeClassImport);
        Assert.Equal(10.0, InteractablesCatalog.FrigateThrustersEffect.AudioFadeOutTime);
        Assert.Null(InteractablesCatalog.FloodedPowerhouseRelayEmpty.AudioDefaultSoundPath);
        Assert.Null(InteractablesCatalog.FloodedPowerhouseRelayFailure.AudioDefaultSoundPath);
        Assert.EndsWith("DoorPuzzle_RelayLight_Success", InteractablesCatalog.FloodedPowerhouseRelayIncremental.AudioDefaultSoundPath, StringComparison.Ordinal);
        Assert.True(InteractablesCatalog.NightclubBrokenEffect.ForceFeedbackLooping);

        Assert.Equal(4, InteractablesCatalog.FloodedPowerhouseRequiredItemsA.Entries.Length);
        Assert.Equal(4, InteractablesCatalog.FloodedPowerhouseRequiredItemsB.Entries.Length);
        Assert.Equal(12, InteractablesCatalog.FloodedPowerhouseRequiredItemsB.Entries[3].MinAmount);
        Assert.Equal(12, InteractablesCatalog.FloodedPowerhouseRequiredItemsB.Entries[3].MaxAmount);
        Assert.Equal(5, InteractablesCatalog.NightclubRequiredItems01.Entries.Length);
        Assert.Equal(5, InteractablesCatalog.NightclubRequiredItems02.Entries.Length);
        Assert.Equal(5, InteractablesCatalog.NightclubRequiredItems03.Entries.Length);
        foreach (RequiredItemTableDefinition table in InteractablesCatalog.RequiredItemTables)
        {
            foreach (RequiredItemEntry entry in table.Entries)
            {
                Assert.Null(entry.RequiredItemAssetPath);
            }
        }
    }

    [Fact]
    public void Ladder_and_interaction_animation_assets_preserve_imports_and_nulls()
    {
        foreach (LadderLogicDefinition ladder in InteractablesCatalog.LadderLogics)
        {
            Assert.Equal(-6, ladder.ClimableLadderBaseBpImport);
            Assert.Null(ladder.ClimableLadderBaseBpPath);
        }

        Assert.Equal(4, InteractablesCatalog.LadderInteractionAnimation.AttachmentAlignmentType);
        Assert.Null(InteractablesCatalog.LadderInteractionAnimation.RequestedLocoState);
        Assert.Null(InteractablesCatalog.LadderInteractionAnimation.HeightThresholdToTriggerCrouch);
        Assert.Single(InteractablesCatalog.LadderInteractionAnimation.InteractionAnimations);

        Assert.Null(InteractablesCatalog.ScavengeHoldInteractionAnimation.AttachmentAlignmentType);
        Assert.Equal("Animation.WeaponLocoState.HoldInteract.Loot", InteractablesCatalog.ScavengeHoldInteractionAnimation.RequestedLocoState);
        Assert.Equal(75.0, InteractablesCatalog.ScavengeHoldInteractionAnimation.HeightThresholdToTriggerCrouch);
        Assert.Equal(4, InteractablesCatalog.ScavengeHoldInteractionAnimation.InteractionAnimations.Length);
    }
}
