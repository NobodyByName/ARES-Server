using System.Globalization;
using Ares.Common.Terminal;
using Ares.Host.Services.Inventory;

namespace Ares.Host;

internal sealed partial class HostCommands
{
    private const string SetExperience = "set";
    private static readonly string[] s_experienceCommands = [SetExperience];

    // The experience command: a player's total experience and level, and changing the total.
    private ConsoleCommand Experience => new("experience",
    [
        "experience <account>  Show the player's total experience and level",
        "experience <account> set <total>  Replace the player's total experience (the client shows it from its next sign-in or raid)",
    ], (words, _, reply) => RunGuarded("Experience command", reply, services => ExperienceCommand(services, words, reply)), MinimumWords: 2,
        Complete: preceding => preceding.Length == 2 ? s_experienceCommands : []);

    private static void ExperienceCommand(HostServices services, string[] words, Action<string> reply)
    {
        if (services.Accounts.Find(words[1]) is not { } account || services.Players.Find(account.UserId) is not { } player)
        {
            reply($"No account {words[1]}.");
            return;
        }

        InventoryStore inventory = player.Inventory;
        switch (words)
        {
            case [_, _]:
                reply($"{account.Name} has {ExperienceText(inventory)}.");
                break;
            case [_, _, { } command, { } amount] when command.Equals(SetExperience, StringComparison.OrdinalIgnoreCase)
                && long.TryParse(amount, NumberStyles.None, CultureInfo.InvariantCulture, out long total):
                inventory.SetExperience(total);
                reply($"{account.Name} now has {ExperienceText(inventory)}. The client shows it from its next sign-in or raid.");
                break;
            default:
                reply("Use experience <account> [set <total>]. Type help for details.");
                break;
        }
    }

    private static string ExperienceText(InventoryStore inventory)
    {
        long total = inventory.Inventory.Experience;
        (int level, long? next) = inventory.Catalog.Levels.PlayerLevel(total);
        return $"{total} experience, level {level}" + (next is { } needed ? $" ({needed - total} more for level {level + 1})" : " (the last)");
    }
}
