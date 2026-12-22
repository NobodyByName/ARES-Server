using Ares.Common.Terminal;
using Ares.Host.Services.Inventory;

namespace Ares.Host;

internal sealed partial class HostCommands
{
    private const string ResetSkills = "reset";
    private static readonly string[] s_skillsCommands = [ResetSkills];

    // The skills command: a player's unlocked skills and points left, and taking every point back for free.
    private ConsoleCommand Skills => new("skills",
    [
        "skills <account>  Show the player's skills and the points left to spend",
        "skills <account> reset  Take back every point the player spent, for free (the client shows it from its next sign-in or raid)",
    ], (words, _, reply) => RunGuarded("Skills command", reply, services => SkillsCommand(services, words, reply)), MinimumWords: 2,
        Complete: preceding => preceding.Length == 2 ? s_skillsCommands : []);

    private static void SkillsCommand(HostServices services, string[] words, Action<string> reply)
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
                PlayerSkillState skills = inventory.Skills;
                reply($"{account.Name} has {skills.Ranks.Count} skills and {skills.PointsLeft} points left.");
                foreach (string line in skills.Ranks.Select(skill => $"  {inventory.Catalog.Skills.NameOf(skill.SkillAssetId)}: {skill.Rank}").Order(StringComparer.Ordinal))
                {
                    reply(line);
                }

                break;
            case [_, _, { } command] when command.Equals(ResetSkills, StringComparison.OrdinalIgnoreCase):
                reply(inventory.ResetSkills() is { } points
                    ? $"Took back {points} points. {account.Name} now has {inventory.Skills.PointsLeft} to spend. The client shows it from its next sign-in or raid."
                    : $"{account.Name} is in a raid with these skills. Reset them once the raid is over.");
                break;
            default:
                reply("Use skills <account> [reset]. Type help for details.");
                break;
        }
    }
}
