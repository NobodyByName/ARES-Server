using System.Diagnostics;
using System.Text.Json.Nodes;
using Ares.Common.Logging;

namespace Ares.Common.Game.Plugins;

/// <summary>
/// Logs what the code of plugins throws while the server runs. A hook can be called many times a second, so one that keeps throwing is logged once a
/// minute, with how often it threw since.
/// </summary>
/// <param name="log">The server's log.</param>
public sealed class PluginFailures(JsonEventLog log)
{
    private static readonly TimeSpan s_quiet = TimeSpan.FromMinutes(1);

    private readonly Lock _lock = new();
    private readonly Dictionary<(string Plugin, string Hook), (long LoggedAt, int Since)> _failures = [];

    /// <summary>Logs a failure.</summary>
    /// <param name="plugin">The plugin.</param>
    /// <param name="hook">The hook or command that threw.</param>
    /// <param name="error">What it threw.</param>
    public void Add(AresPlugin plugin, string hook, Exception error)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentNullException.ThrowIfNull(error);
        string id = plugin.Plugin.Id;
        int times;
        lock (_lock)
        {
            bool before = _failures.TryGetValue((id, hook), out (long LoggedAt, int Since) last);
            times = last.Since + 1;
            if (before && Stopwatch.GetElapsedTime(last.LoggedAt) < s_quiet)
            {
                _failures[(id, hook)] = last with { Since = times };
                return;
            }

            _failures[(id, hook)] = (Stopwatch.GetTimestamp(), 0);
        }

        // The exception may hold the plugin's data, so it has a field of its own, which a shared log leaves out.
        log.Write(new JsonObject { ["level"] = "ERROR", ["plugin"] = id, ["hook"] = hook, ["times"] = times, ["plugin_exception"] = error.ToString() });
    }
}
