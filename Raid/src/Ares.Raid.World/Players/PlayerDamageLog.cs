using System.Globalization;
using Ares.Common.Game.Players;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Players;

/// <summary>The damage the raid's players took: one log line per hit with damage, whatever its source.</summary>
public sealed class PlayerDamageLog
{
    /// <summary>Name of the log line of each hit.</summary>
    public const string EventName = "raid_player_damage";

    private readonly List<string> _events = [];

    /// <summary>The raid's player damage events, oldest first.</summary>
    public IReadOnlyList<string> Events => _events;

    /// <summary>
    /// Applies a hit to a player's vitals (<see cref="PlayerVitals.ApplyDamage"/>); when it had damage, logs it and adds it to
    /// the player's <see cref="RaidPlayer.Hits"/> for the clients to show.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="hit">The hit.</param>
    /// <param name="source">What dealt it, for the log: an ARC, or an operator.</param>
    /// <param name="shown">Where it came from and where it landed, as clients are shown it.</param>
    /// <returns>What the hit did.</returns>
    public PlayerDamageOutcome Apply(RaidPlayer player, PlayerHit hit, string source, PlayerHitSource shown)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(hit);
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(shown);
        PlayerDamageOutcome outcome = player.Vitals.ApplyDamage(hit);
        if (outcome.RawDamage <= 0)
        {
            return outcome;
        }

        player.Hits.Add(new PlayerHitReport(outcome, shown, hit.Zone == ArmorZone.Head));
        string zone = hit.Zone?.ToString() ?? "area";
        string damage = string.Join(" + ", hit.Damage.Select(part => string.Create(CultureInfo.InvariantCulture, $"{part.Type} {part.Amount:0.###}")));
        _events.Add(string.Create(CultureInfo.InvariantCulture,
            $"player {player.Id} hit by {source} on {zone} with {damage} (dominant {outcome.DamageType}): raw {outcome.RawDamage:0.###} health {outcome.PreviousHealth:0.###} -> {outcome.CurrentHealth:0.###} shield {outcome.PreviousShieldHealth:0.###} -> {outcome.CurrentShieldHealth:0.###} durability -{outcome.DurabilityLost:0.#####}{(outcome.FloorClamped ? " (health floor)" : "")}{(outcome.ShieldBroke ? " (shield broke)" : "")}"));

        return outcome;
    }
}
