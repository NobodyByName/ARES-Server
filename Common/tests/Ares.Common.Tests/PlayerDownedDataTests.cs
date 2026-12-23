using System.Text.Json;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;

namespace Ares.Common.Tests;

/// <summary>
/// The raider's downed and death settings: their JSON form and checks on made-up data, and the extracted values
/// (<see cref="RealGameData.DirectoryVariable"/>).
/// </summary>
public sealed class PlayerDownedDataTests
{
    [Fact]
    public void Downed_settings_read_back_from_their_json()
    {
        PlayerDownedDefinition downed = SyntheticGameData.Create().PlayerDowned with
        {
            DeathBrokenItemTransforms = [new ItemTransform(["Inventory.ItemType.Augment"], GameNames.Items.Coins, 2)],
            ExtractionDirectItemTransforms = [new ItemTransform(["Inventory.ItemType.Misc.KeyCode"], GameNames.Items.Coins, 1)],
        };

        PlayerDownedDefinition read = JsonSerializer.Deserialize(JsonSerializer.Serialize(downed, GameDataJsonContext.Default.PlayerDownedDefinition),
            GameDataJsonContext.Default.PlayerDownedDefinition)!;

        Assert.Equal(downed.BleedEffect.Modifiers, read.BleedEffect.Modifiers);
        Assert.Equal((downed.BleedEffect.Period, downed.BleedEffect.PeriodInhibitionPolicy), (read.BleedEffect.Period, read.BleedEffect.PeriodInhibitionPolicy));
        Assert.Equal(downed.DeathBrokenItemTransforms[0].TargetItemTags, read.DeathBrokenItemTransforms[0].TargetItemTags);
        Assert.Equal(downed.ExtractionDirectItemTransforms[0].TargetItemTags, Assert.Single(read.ExtractionDirectItemTransforms).TargetItemTags);
        Assert.Empty(read.ExtractionBrokenItemTransforms);
        Assert.Equal(downed.ItemsDestroyedWithOwner, read.ItemsDestroyedWithOwner);
    }

    [Fact]
    public void Downed_settings_with_unknown_items_or_a_bleed_without_period_are_refused()
    {
        SyntheticGameData unknownItem = new SyntheticGameData()
            .With(content => content with { PlayerDowned = content.PlayerDowned with { ItemsDestroyedWithOwner = ["DA_Item_Missing"] } });
        SyntheticGameData noPeriod = new SyntheticGameData()
            .With(content => content with { PlayerDowned = content.PlayerDowned with { BleedEffect = content.PlayerDowned.BleedEffect with { Period = 0 } } });

        Assert.Contains(GameTables.PlayerDowned, Assert.Throws<GameDataException>(unknownItem.Build).Message, StringComparison.Ordinal);
        Assert.Contains(GameTables.PlayerDowned, Assert.Throws<GameDataException>(noPeriod.Build).Message, StringComparison.Ordinal);
    }

    [RealDataFact]
    public void The_extracted_raider_bleeds_and_goes_down_with_its_cooked_effects()
    {
        PlayerDownedDefinition downed = RealGameData.Data.PlayerDowned;

        Assert.Equal(PlayerClasses.Pawn.Class, downed.CharacterClass);
        Assert.Equal((6.0, false), (downed.TimeToReviveFromDbno, downed.CanReviveFromDead));
        Assert.EndsWith(GameNames.DownedEffects.Bleed, downed.BleedEffect.EffectClass, StringComparison.Ordinal);
        Assert.Equal((GameplayEffectDurationPolicy.Infinite, 1.0, false, GameplayPeriodInhibitionPolicy.NeverReset),
            (downed.BleedEffect.DurationPolicy, downed.BleedEffect.Period, downed.BleedEffect.ExecutePeriodicOnApplication, downed.BleedEffect.PeriodInhibitionPolicy));
        GameplayEffectModifier bleed = Assert.Single(downed.BleedEffect.Modifiers);
        Assert.Equal(("DBNOHealth", GameplayModifierOperation.AddBase, GameplayMagnitudeKind.AttributeBased, "DBNOBleedRateHealthPerSecond"),
            (bleed.Attribute, bleed.Operation, bleed.MagnitudeKind, bleed.BackingAttribute));
        Assert.Equal(-1.75, bleed.Magnitude(1), 1e-6);
        Assert.Equal(-0.35, Assert.Single(downed.MovementBleedEffect.Modifiers).Magnitude(1), 1e-6);
        Assert.Equal([GameNames.DownedTags.DbnoBleedBlock], downed.BleedEffect.OngoingIgnoredTags);
        Assert.Equal([GameNames.DownedTags.DbnoBleedBlock], downed.MovementBleedEffect.OngoingIgnoredTags);
        Assert.Equal([GameNames.DownedTags.MovementIncreasedDbnoBleedout], downed.MovementBleedEffect.GrantedTags);
        Assert.Contains(GameNames.DownedTags.DbnoStatus, downed.StatusEffect.GrantedTags);
        Assert.Equal(17, downed.StatusEffect.GrantedTags.Count(tag => tag.StartsWith("Ability.Block.", StringComparison.Ordinal)));
        Assert.Equal([GameNames.DownedTags.HealingOverTime], downed.StatusEffect.RemovesEffectsWithTags);
        Assert.Equal([GameNames.DownedTags.DbnoBleedBlock], downed.BleedBlockEffect.GrantedTags);
        ItemTransform augment = Assert.Single(downed.DeathBrokenItemTransforms);
        Assert.Equal((GameNames.DeathItems.RuinedAugment, 1), (augment.OutputItem, augment.OutputAmount));
        Assert.Equal(["Inventory.ItemType.Augment"], augment.TargetItemTags);
        Assert.Empty(downed.DeathDirectItemTransforms);
        Assert.Empty(downed.ExtractionBrokenItemTransforms);
        Assert.Equal(
            [
                ("Inventory.ItemType.Misc.KeyCode", "DA_Item_Salvage_ExpiredSecurityCode", 1),
                ("Inventory.ItemType.Misc.Transmitter", "DA_Item_Salvage_BrokenTransmitter", 1),
                ("Inventory.ItemType.Misc.BlizzardKey", "DA_Item_Salvage_BlizzardKeyItem_Expired", 1),
            ],
            downed.ExtractionDirectItemTransforms.Select(transform => (Assert.Single(transform.TargetItemTags), transform.OutputItem, transform.OutputAmount)));
        Assert.Contains(GameNames.Items.Unarmed, downed.ItemsDestroyedWithOwner);
    }
}
