using Ares.Raid.World.Actors;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>When the raid's extraction points shut down, as the game state lists it, and the warnings of it.</summary>
public sealed partial class WorldState
{
    /// <summary>The game state's component that lists when extraction points shut down.</summary>
    public ulong ShutdownInfo { get; }

    /// <summary>Names the game state's component that lists when extraction points shut down.</summary>
    /// <returns>The exports; the component is their root.</returns>
    public ObjectExports ShutdownTimesExports() => new([
        new DynamicActorExport(GameState.Guid),
        new StableSubobjectExport(ShutdownInfo, GameState.Guid, ExtractionShutdowns.InfoComponentName,
            Replication.Catalog.Class(ClassPaths.ExtractionPointInfoComponent).Checksum),
    ]);

    /// <summary>Lists when each extraction point shuts down: clients show the time left until then on their map.</summary>
    /// <param name="shutdowns">The shutdowns, whose extraction points the client must know.</param>
    /// <returns>The content.</returns>
    public StableSubobjectContent ShutdownTimes(IReadOnlyList<ExtractionPointShutdown> shutdowns)
    {
        ArgumentNullException.ThrowIfNull(shutdowns);
        object?[] list = [.. shutdowns.Select(shutdown => new Dictionary<string, object?>
        {
            [PropertyNames.ExtractionPoint] = shutdown.Point.Guid,
            [PropertyNames.TimeLeftAfterShutdown] = shutdown.TimeLeft,
        })];
        return new StableSubobjectContent(ShutdownInfo, Replication.Encode(ClassPaths.ExtractionPointInfoComponent,
            new Dictionary<string, object?> { [PropertyNames.ExtractionPointInfoList] = list },
            shutdowns.ToDictionary(shutdown => shutdown.Point.Guid, shutdown => shutdown.Point.ActorClass)));
    }

    /// <summary>Warns a player that an extraction point is about to shut down: their client shows it and plays its sound and voice line.</summary>
    /// <param name="player">The player.</param>
    /// <param name="shutdown">The shutdown.</param>
    /// <param name="sound">The warning's sound, which the client must know, or 0 for none.</param>
    /// <returns>The content.</returns>
    public StableSubobjectContent ShutdownWarned(WorldPlayer player, ExtractionPointShutdown shutdown, ulong sound)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(shutdown);
        Dictionary<ulong, string> objects = sound == 0 ? [] : new Dictionary<ulong, string> { [sound] = WorldImports.SoundClass(Replication.Catalog) };
        return new StableSubobjectContent(player.Announcements, Replication.Calls(objects).Call(ClassPaths.GameModeAnnouncementComponent,
            FunctionNames.ClientOnWorldActivityAnnouncement, new Dictionary<string, object?>
            {
                [PropertyNames.AnnouncementData] = new Dictionary<string, object?>
                {
                    [PropertyNames.DisplayTime] = ExtractionShutdowns.DisplaySeconds,
                    [PropertyNames.Title] = ExtractionShutdowns.WarningTitle,
                    [PropertyNames.TextFormat] = ExtractionShutdowns.WarningText(shutdown.Point.Placement.TitleKey),
                    [PropertyNames.Audio] = sound,
                    [PropertyNames.Tag] = new GameplayTag(ExtractionShutdowns.WarningTag),

                    // The extraction points' data assets name no tag for this.
                    [PropertyNames.AdditionalTag] = new GameplayTag(""),
                    [PropertyNames.PlayDialogue] = true,
                    [PropertyNames.Eta] = ExtractionShutdowns.WarningSeconds,
                    [PropertyNames.DisplayTimeInSeconds] = true,
                },
            }, RpcDirection.Client));
    }
}
