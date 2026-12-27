using Ares.Common.Game.Plugins;
using Ares.Common.Logging;
using Ares.Common.Terminal;
using Ares.Host.Services.Inventory;

namespace Ares.Host.Services.Plugins;

/// <summary>A console command of a plugin.</summary>
/// <param name="Plugin">The plugin's id.</param>
/// <param name="Command">The command. What it throws is logged and does not reach the console.</param>
public sealed record PluginCommand(string Plugin, ConsoleCommand Command);

/// <summary>The code of the plugins in Host: calls each hook on the plugins that override it.</summary>
public sealed class HostPlugins
{
    private readonly IReadOnlyList<HostPlugin> _plugins;
    private readonly PluginFailures _failures;
    private readonly PluginHook<HostPlugin> _changeFreeLoadout;

    /// <summary>Creates the hooks.</summary>
    /// <param name="plugins">The loaded plugins, in load order.</param>
    /// <param name="log">Host's log.</param>
    public HostPlugins(IReadOnlyList<HostPlugin> plugins, JsonEventLog log)
    {
        _plugins = plugins;
        _failures = new PluginFailures(log);
        _changeFreeLoadout = new PluginHook<HostPlugin>(nameof(HostPlugin.ChangeFreeLoadout), plugins, _failures);
    }

    /// <summary>The commands of the plugins, once they are started.</summary>
    public IReadOnlyList<PluginCommand> Commands { get; private set; } = [];

    /// <summary>Loads the Host DLLs of the plugins.</summary>
    /// <param name="plugins">The plugins to run.</param>
    /// <param name="log">Host's log.</param>
    /// <exception cref="PluginException">A plugin cannot be loaded.</exception>
    public static HostPlugins Load(InstalledPlugins plugins, JsonEventLog log) => new(PluginLoader.Load<HostPlugin>(plugins, manifest => manifest.Host, log), log);

    /// <summary>Tells the plugins that Host is ready, and reads their commands.</summary>
    /// <param name="services">Host's services.</param>
    /// <exception cref="PluginException">A plugin threw.</exception>
    public void Start(IServiceProvider services)
    {
        List<PluginCommand> commands = [];
        foreach (HostPlugin plugin in _plugins)
        {
            string at = nameof(HostPlugin.OnStarted);
            try
            {
                plugin.OnStarted(services);
                at = nameof(HostPlugin.Commands);
                commands.AddRange(plugin.Commands.Select(command => new PluginCommand(plugin.Plugin.Id, Guarded(plugin, command))));
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                throw PluginLoader.Threw(plugin.Plugin.Id, at, error);
            }
        }

        Commands = commands;
    }

    /// <summary>Has the plugins change a free loadout (<see cref="HostPlugin.ChangeFreeLoadout"/>).</summary>
    public PlayerLoadoutState ChangeFreeLoadout(PlayerLoadoutState loadout, DateTimeOffset now) =>
        _changeFreeLoadout.Change(loadout, now, static (plugin, loadout, now) => plugin.ChangeFreeLoadout(loadout, now));

    // The console runs a command, and completes one, under its lock: an exception there would end the console.
    private ConsoleCommand Guarded(HostPlugin plugin, ConsoleCommand command)
    {
        return command with
        {
            Run = (words, line, reply) => Try(() =>
            {
                command.Run(words, line, reply);
                return true;
            }, () =>
            {
                reply($"The command of the plugin {plugin.Plugin.Id} failed. Host's log says why.");
                return false;
            }),
            Complete = command.Complete is { } complete ? preceding => Try(() => [.. complete(preceding)], () => (IReadOnlyList<string>)[]) : null,
            Describe = command.Describe is { } describe ? (preceding, name) => Try(() => describe(preceding, name), () => null) : null,
        };

        T Try<T>(Func<T> run, Func<T> failed)
        {
            try
            {
                return run();
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                _failures.Add(plugin, command.Name, error);
                return failed();
            }
        }
    }
}
