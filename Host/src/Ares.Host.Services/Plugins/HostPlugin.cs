using Ares.Common.Game.Plugins;
using Ares.Common.Terminal;
using Ares.Host.Services.Inventory;

namespace Ares.Host.Services.Plugins;

/// <summary>
/// A plugin's code in Host. A plugin overrides the hooks it needs; the others cost nothing. There is one object of the class for as long as
/// Host runs, and several requests can call its hooks at the same time, some of them while Host holds a player's lock: a hook must be quick
/// and must not wait for another player. When a hook throws, Host logs it and goes on as if the plugin had not answered.
/// </summary>
public abstract class HostPlugin : AresPlugin
{
    /// <summary>
    /// Commands the plugin adds to Host's console and operator API. Read once, after <see cref="OnStarted"/>. A name that is taken stops Host.
    /// </summary>
    public virtual IReadOnlyList<ConsoleCommand> Commands => [];

    /// <summary>
    /// Host is ready and lets nobody in yet: the place to read and check the settings. What it throws stops Host, with the plugin's id; a
    /// <see cref="PluginException"/> shows only its message.
    /// </summary>
    /// <param name="services">Host's services, such as the <see cref="InventoryCatalog"/>.</param>
    public virtual void OnStarted(IServiceProvider services)
    {
    }

    /// <summary>
    /// Changes the free loadout a player gets. Host asks each time the player's game asks for the state of their matchmaking, until the raid
    /// has the loadout, so it can ask more than once for one raid.
    /// </summary>
    /// <param name="loadout">The loadout so far.</param>
    /// <param name="now">The time now.</param>
    /// <returns>The loadout to give.</returns>
    public virtual PlayerLoadoutState ChangeFreeLoadout(PlayerLoadoutState loadout, DateTimeOffset now) => loadout;
}
