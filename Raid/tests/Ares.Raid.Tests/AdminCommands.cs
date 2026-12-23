using Ares.Common.Control;
using Ares.Common.Control.Server;
using Ares.Raid.Tests.World;

namespace Ares.Raid.Tests;

/// <summary>Runs admin commands in a test, which takes the game loop's part.</summary>
internal static class AdminCommands
{
    /// <summary>The admin service of a raid with one player. Its commands wait without a limit, so a busy machine fails none.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The service.</returns>
    public static RaidAdmin For(ScriptedPlayer player) => new(TestGameData.Loot, () => [player.Channels], () => player.Raid, timeout: Timeout.InfiniteTimeSpan);

    /// <summary>Gives a command and runs it as the game loop would.</summary>
    /// <param name="admin">The service.</param>
    /// <param name="name">The command.</param>
    /// <param name="arguments">Its arguments.</param>
    /// <returns>The outcome.</returns>
    public static async Task<AdminResult> Run(RaidAdmin admin, string name, params string[] arguments)
    {
        Task<AdminResult> running = admin.RunAsync(new AdminCommand(name, arguments), TestContext.Current.CancellationToken);
        admin.RunPending();
        return await running;
    }
}
