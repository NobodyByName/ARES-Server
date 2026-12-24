using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>What players are told about the Hidden Bunker (<see cref="HiddenBunkerAnnouncements"/>), and what of it they may not use.</summary>
public sealed partial class WorldState
{
    /// <summary>Announces an activated antenna or the opening of the Hidden Bunker to a player.</summary>
    /// <param name="player">The player.</param>
    /// <param name="antenna">The antenna's direction, or null for the bunker that is about to open.</param>
    /// <returns>The content.</returns>
    public StableSubobjectContent BunkerAnnounced(WorldPlayer player, BunkerDirection? antenna)
    {
        ArgumentNullException.ThrowIfNull(player);
        return new StableSubobjectContent(player.Announcements, Replication.Calls().Call(ClassPaths.GameModeAnnouncementComponent,
            FunctionNames.ClientOnGameModeAnnouncement, new Dictionary<string, object?>
            {
                [PropertyNames.AnnouncementData] = new Dictionary<string, object?>
                {
                    [PropertyNames.Text] = antenna is { } direction ? HiddenBunkerAnnouncements.Activated(direction) : HiddenBunkerAnnouncements.Opening,
                    [PropertyNames.Header] = HiddenBunkerAnnouncements.Header,
                    [PropertyNames.Tag] = new GameplayTag(HiddenBunkerAnnouncements.Tag),
                    [PropertyNames.AdditionalTag] = new GameplayTag(antenna is null ? HiddenBunkerAnnouncements.OpeningTag : ""),
                },
                [PropertyNames.Priority] = (ulong)AnnouncementPriority.Critical,
            }, RpcDirection.Client));
    }
}
