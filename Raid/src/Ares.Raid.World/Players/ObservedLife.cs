using Ares.Raid.Transport;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.World.Players;

/// <summary>
/// Another player's life state as one client was shown it: the character's life state, the tags its downed, dead,
/// electrified and burning effects grant in its tag counts, its health attributes and whether it is slowed (its attribute set is
/// created on the client when the character shows up) and its knockout, revive and loot interactions' states (named to
/// the client with the character's links).
/// </summary>
/// <param name="Status">The life state shown.</param>
/// <param name="Tags">The tags shown in the character's tag counts.</param>
/// <param name="Health">The health attributes shown.</param>
/// <param name="Interactions">The knockout, revive and loot interactions' states shown.</param>
internal readonly record struct ObservedLife(
    PlayerStateStatus Status,
    IReadOnlyList<string> Tags,
    HealthAttributes Health,
    DownedInteractionStates Interactions)
{
    /// <summary>Whether the client was shown the dead character's carried weight gone.</summary>
    private bool WeightCleared { get; init; }

    /// <summary>Whether the client was shown an electric shock's slow.</summary>
    private bool Slowed { get; init; }

    /// <summary>A character that just showed up alive, with its attribute set created with these health values.</summary>
    /// <param name="health">The health values the attribute set was created with.</param>
    /// <returns>The life state shown.</returns>
    public static ObservedLife Opened(HealthAttributes health) => new(PlayerStateStatus.Alive, [], health, DownedInteractionStates.Disabled);

    /// <summary>
    /// Shows the client another player's life state as it changed, in one bunch on the character's channel, in the order
    /// the game sends it: the character's life state, its attribute set (the health values that changed; once dead, no
    /// carried weight; an electric shock's slow), the tag counts change (the downed status's tags; the crawl's tag while the
    /// character crawls; the dead effect's tags; the tags of an electric shock's stun, then of its immunity), then the
    /// knockout and revive interactions (usable on a downed character, the knockout ongoing while a player holds it) and,
    /// on death, the loot interaction.
    /// </summary>
    /// <param name="raid">The raid.</param>
    /// <param name="sender">The client's sender.</param>
    /// <param name="other">The observed player's actors.</param>
    /// <param name="member">The observed player: their character's vitals and electric shock.</param>
    /// <param name="channel">The character's channel on this client.</param>
    /// <param name="life">What the client was shown.</param>
    /// <param name="now">World time, in seconds.</param>
    /// <returns>What the client is shown now.</returns>
    public static ObservedLife Show(RaidWorld raid, ReliableSender sender, WorldPlayer other, RaidPlayer member, int channel, ObservedLife life, double now)
    {
        ArgumentNullException.ThrowIfNull(raid);
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(member);
        PlayerVitals vitals = member.Vitals;
        PlayerStateStatus status = vitals.Status;
        ElectrifiedPhase shock = member.Electrification.PhaseAt(now);
        bool slowed = shock == ElectrifiedPhase.Stunned;
        string[] tags = TagsOf(raid, vitals, shock);
        if (member.Burning.IsBurning)
        {
            tags = [.. tags, GameNames.BurningTags.Burning];
        }
        string[] removed = [.. life.Tags.Except(tags, StringComparer.Ordinal)];
        string[] added = [.. tags.Except(life.Tags, StringComparer.Ordinal)];
        HealthAttributes health = HealthAttributes.Of(vitals);
        bool clearWeight = status == PlayerStateStatus.Dead && !life.WeightCleared;
        DownedInteractionStates wanted = DownedInteractionStates.Of(vitals);
        DownedInteractionStates shown = life.Interactions;
        if (status == life.Status && removed.Length + added.Length == 0 && health == life.Health && !clearWeight && slowed == life.Slowed
            && wanted == shown)
        {
            return life;
        }

        WorldState state = raid.State;
        DownedInteractions interactions = state.DownedInteractionsOf(other);
        List<Action<BitWriter>> blocks = [];
        if (status != life.Status)
        {
            blocks.Add(state.PawnStatusContent(status).Write);
        }

        if (health != life.Health || clearWeight || slowed != life.Slowed)
        {
            blocks.Add(state.ObservedAttributesContent(other, health, life.Health, clearWeight, slowed != life.Slowed ? slowed : null).Write);
        }

        if (removed.Length + added.Length > 0)
        {
            blocks.Add(state.TagCountChange(other, Resolve(raid, removed), Resolve(raid, added)).Write);
        }

        if (wanted.Knockout != shown.Knockout)
        {
            blocks.Add(state.DownedInteractionContent(interactions.Knockout, false, wanted.Knockout).Write);
        }

        if (wanted.Revive != shown.Revive)
        {
            blocks.Add(state.DownedInteractionContent(interactions.Revive, false, wanted.Revive).Write);
        }

        if (wanted.Loot != shown.Loot)
        {
            blocks.Add(state.DownedInteractionContent(interactions.Loot, true, wanted.Loot).Write);
        }

        sender.Queue(Bunches.Actor(channel, writer => blocks.ForEach(block => block(writer))));
        return new ObservedLife(status, tags, health, wanted) { WeightCleared = life.WeightCleared || clearWeight, Slowed = slowed };
    }

    // The tags the character's downed and dead effects grant: the downed status's while down or dead, the movement
    // bleed's while it crawls, the dead effect's once dead. Up, those of its electric shock's stun or immunity.
    private static string[] TagsOf(RaidWorld raid, PlayerVitals vitals, ElectrifiedPhase shock)
    {
        PlayerDownedDefinition downed = raid.GameData.Data.PlayerDowned;
        return vitals.Status switch
        {
            PlayerStateStatus.Dbno => [.. downed.StatusEffect.GrantedTags.Concat(vitals.Crawling ? downed.MovementBleedEffect.GrantedTags : []).Distinct(StringComparer.Ordinal)],
            PlayerStateStatus.Dead => [.. downed.StatusEffect.GrantedTags.Concat(GameNames.DownedTags.DeadEffectGrantedTags).Distinct(StringComparer.Ordinal)],
            _ => shock switch
            {
                ElectrifiedPhase.Stunned => [.. ElectrifiedEffects.Stun.GrantedTags],
                ElectrifiedPhase.Immune => [.. ElectrifiedEffects.Immunity.GrantedTags],
                _ => [],
            },
        };
    }

    // The tags the game data has, in network form; a tag it lacks is left out.
    private static NetGameplayTag[] Resolve(RaidWorld raid, IEnumerable<string> tags) =>
        [.. tags.Select(raid.GameData.Data.GameplayTags.Find).OfType<NetGameplayTag>()];
}
