using Ares.Structs.Game.Characters;

namespace Ares.Common.GameData;

/// <summary>Checks the raider character's downed and death settings (<see cref="GameTables.PlayerDowned"/>) when game data loads.</summary>
internal static class PlayerDownedData
{
    /// <summary>
    /// <paramref name="downed"/> when it holds a positive revive time, periodic bleed effects with a positive period and at
    /// least one modifier, positive transform amounts, and transform outputs and destroyed items that
    /// <paramref name="items"/> has.
    /// </summary>
    /// <exception cref="GameDataException">The table breaks one of these rules.</exception>
    public static PlayerDownedDefinition Checked(PlayerDownedDefinition downed, ItemCatalog items)
    {
        bool valid = downed.TimeToReviveFromDbno is > 0 and < double.PositiveInfinity
            && Bleeds(downed.BleedEffect) && Bleeds(downed.MovementBleedEffect)
            && downed.StatusEffect.DurationPolicy == GameplayEffectDurationPolicy.Infinite
            && downed.DeathBrokenItemTransforms.Concat(downed.DeathDirectItemTransforms)
                .Concat(downed.ExtractionBrokenItemTransforms).Concat(downed.ExtractionDirectItemTransforms)
                .All(transform => transform.OutputAmount > 0 && items.ByTechnicalName.ContainsKey(transform.OutputItem))
            && downed.ItemsDestroyedWithOwner.All(items.ByTechnicalName.ContainsKey);
        return valid
            ? downed
            : throw new GameDataException(
                $"Game data table {GameTables.PlayerDowned} needs a positive revive time, infinite periodic bleed effects with modifiers, an infinite downed status, positive transform amounts and known items. Run the ARES-GameDataExtract of this ARES version again.");

        static bool Bleeds(GameplayEffectDefinition effect) =>
            effect is { DurationPolicy: GameplayEffectDurationPolicy.Infinite, Period: > 0 and < double.PositiveInfinity, Modifiers.Count: > 0 };
    }
}
