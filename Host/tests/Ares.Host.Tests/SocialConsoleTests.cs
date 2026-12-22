using Ares.Common.Logging;
using Ares.Host.Services.Accounts;
using Ares.Host.Services.Matchmaking;
using Ares.Host.Services.Players;
using Ares.Host.Services.Social;

namespace Ares.Host.Tests;

public sealed class SocialConsoleTests
{
    [Fact]
    public void Friend_commands_add_list_and_remove_friendships()
    {
        using TestDatabase database = new();
        using StringWriter output = new();
        using HostConsole console = new("plain", output);
        using PlayerRegistry players = Attach(console, database);
        Assert.Equal(AccountCreateResult.Created, new AccountDirectory(database.Store, TimeProvider.System).Create("Alice", "secret-password"));

        console.ExecuteCommand("friend add tester alice", () => { });
        console.ExecuteCommand("FRIEND ADD alice tester", () => { });
        console.ExecuteCommand("friend add tester tester", () => { });
        console.ExecuteCommand("friend add tester nobody", () => { });
        console.ExecuteCommand("friend list alice", () => { });
        console.ExecuteCommand("friend remove alice tester", () => { });
        console.ExecuteCommand("friend remove alice tester", () => { });
        console.ExecuteCommand("friend list tester", () => { });
        console.ExecuteCommand("friend befriend tester alice", () => { });
        console.ExecuteCommand("friend request tester alice", () => { });
        console.ExecuteCommand("friend request tester alice", () => { });
        console.ExecuteCommand("friend list alice", () => { });
        console.ExecuteCommand("friend request alice tester", () => { });

        string log = output.ToString();
        Assert.Contains("tester and Alice are now friends.", log, StringComparison.Ordinal);
        Assert.Contains("Alice and tester already are friends.", log, StringComparison.Ordinal);
        Assert.Contains("An account cannot be its own friend.", log, StringComparison.Ordinal);
        Assert.Contains("No account nobody.", log, StringComparison.Ordinal);
        Assert.Contains("tester  friend  offline", log, StringComparison.Ordinal);
        Assert.Contains("Alice has 1 friend(s) and request(s).", log, StringComparison.Ordinal);
        Assert.Contains("Alice and tester are no longer friends.", log, StringComparison.Ordinal);
        Assert.Contains("Alice and tester are not friends.", log, StringComparison.Ordinal);
        Assert.Contains("tester has 0 friend(s) and request(s).", log, StringComparison.Ordinal);
        Assert.Contains("Use friend list <account> | friend add|remove|request <account> <account>.", log, StringComparison.Ordinal);
        Assert.Contains("tester asked Alice to be friends.", log, StringComparison.Ordinal);
        Assert.Contains("tester already asked Alice to be friends.", log, StringComparison.Ordinal);
        Assert.Contains("tester  asked to be friends  offline", log, StringComparison.Ordinal);
        Assert.Contains("Alice accepted tester's request; they are now friends.", log, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("friend a", "friend add")]
    [InlineData("friend rem", "friend remove")]
    [InlineData("friend req", "friend request")]
    [InlineData("friend list te", "friend list tester")]
    [InlineData("friend add tester al", "friend add tester Alice")]
    [InlineData("friend list tester al", "friend list tester al")]
    public void Friend_commands_complete_subcommands_and_account_names(string input, string expected)
    {
        using TestDatabase database = new();
        using HostConsole console = new("plain", TextWriter.Null);
        using PlayerRegistry players = Attach(console, database);
        Assert.Equal(AccountCreateResult.Created, new AccountDirectory(database.Store, TimeProvider.System).Create("Alice", "secret-password"));
        foreach (char character in input)
        {
            console.HandleKey(new ConsoleKeyInfo(character, ConsoleKey.NoName, false, false, false), () => { }, 24);
        }

        console.HandleKey(new ConsoleKeyInfo('\0', ConsoleKey.Tab, false, false, false), () => { }, 24);
        Assert.Contains("> " + expected + "\e[0m", console.Render(120, 24), StringComparison.Ordinal);
    }

    private static PlayerRegistry Attach(HostConsole console, TestDatabase database)
    {
        JsonEventLog log = new(TextWriter.Null);
        AccountDirectory accounts = new(database.Store, TimeProvider.System);
        PlayerRegistry players = new(database.Store, accounts, SyntheticHost.Catalog(Path.Combine(database.Directory, "content")), new RaidScenarios([]), null, log, TimeProvider.System);
        console.Attach(new HostServices(accounts, players, null, Social: new SocialService(database.Store, accounts, players, log, TimeProvider.System)));
        return players;
    }
}
