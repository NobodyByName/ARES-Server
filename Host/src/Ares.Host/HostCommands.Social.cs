using Ares.Common.Terminal;
using Ares.Host.Services.Accounts;
using Ares.Host.Services.Persistence;
using Ares.Host.Services.Social;
using Ares.Structs.Backend.Social;

namespace Ares.Host;

internal sealed partial class HostCommands
{
    private const string ListFriends = "list";
    private const string AddFriend = "add";
    private const string RemoveFriend = "remove";
    private const string RequestFriend = "request";
    private static readonly string[] s_friendCommands = [ListFriends, AddFriend, RemoveFriend, RequestFriend];

    // The friend command: lists, adds and removes friendships between accounts.
    private ConsoleCommand Friends => new("friend",
    [
        "friend list <account>  List the account's friends and friend requests, with who is online",
        "friend add <account> <account>  Make two accounts friends (online players see it at once)",
        "friend remove <account> <account>  End the friendship or friend request between two accounts",
        "friend request <from> <to>  Send a friend request as <from>, or accept the one <to> sent",
    ], (words, _, reply) => RunGuarded("Friend command", reply, services => FriendCommand(services, words, reply)), MinimumWords: 2, MaximumWords: 4,
        Complete: preceding => preceding switch
        {
            [_] => s_friendCommands,
            [_, var subcommand] when s_friendCommands.Contains(subcommand, StringComparer.OrdinalIgnoreCase) => AccountNames(),
            [_, var subcommand, _] when !subcommand.Equals(ListFriends, StringComparison.OrdinalIgnoreCase)
                && s_friendCommands.Contains(subcommand, StringComparer.OrdinalIgnoreCase) => AccountNames(),
            _ => [],
        });

    private static void FriendCommand(HostServices services, string[] words, Action<string> reply)
    {
        if (services.Social is not { } social)
        {
            reply("Friends are unavailable.");
            return;
        }

        switch (words[1].ToLowerInvariant())
        {
            case ListFriends when words.Length == 3:
                if (services.Accounts.Find(words[2]) is not { } account)
                {
                    reply($"No account {OperatorConsole.SafeText(words[2])}.");
                    return;
                }

                IReadOnlyList<FriendshipInfo> friends = social.Friends(account.UserId).Friends;
                foreach (FriendshipInfo friend in friends)
                {
                    reply($"{OperatorConsole.SafeText(friend.Profile.DisplayName.Name)}  {FriendshipLabel(friend.FriendshipType)}  "
                        + (social.PresenceOf(friend.Profile.TenancyUserId).IsOnline ? "online" : "offline"));
                }

                reply($"{account.Name} has {friends.Count} friend(s) and request(s).");
                break;
            case AddFriend or RemoveFriend or RequestFriend when words.Length == 4:
                Account? first = services.Accounts.Find(words[2]);
                Account? second = services.Accounts.Find(words[3]);
                if (first is null || second is null)
                {
                    reply($"No account {OperatorConsole.SafeText(first is null ? words[2] : words[3])}.");
                    return;
                }

                reply(words[1].ToLowerInvariant() switch
                {
                    AddFriend => Befriend(social, first, second),
                    RequestFriend => AskFriend(social, first, second),
                    _ => Unfriend(social, first, second),
                });
                break;
            default:
                reply($"Use friend {ListFriends} <account> | friend {AddFriend}|{RemoveFriend}|{RequestFriend} <account> <account>. Type help for details.");
                break;
        }
    }

    private static string Befriend(SocialService social, Account first, Account second)
    {
        if (first.UserId == second.UserId)
        {
            return "An account cannot be its own friend.";
        }

        return social.AddFriends(first, second) ? $"{first.Name} and {second.Name} are now friends." : $"{first.Name} and {second.Name} already are friends.";
    }

    private static string AskFriend(SocialService social, Account from, Account to)
    {
        return social.RequestFriends(from, to) switch
        {
            FriendRequestResult.Requested => $"{from.Name} asked {to.Name} to be friends.",
            FriendRequestResult.Accepted => $"{from.Name} accepted {to.Name}'s request; they are now friends.",
            FriendRequestResult.AlreadyRequested => $"{from.Name} already asked {to.Name} to be friends.",
            FriendRequestResult.AlreadyFriends => $"{from.Name} and {to.Name} already are friends.",
            FriendRequestResult.Blocked => $"{from.Name} and {to.Name} cannot be friends: one blocks the other.",
            _ => "An account cannot be its own friend.",
        };
    }

    private static string Unfriend(SocialService social, Account first, Account second)
    {
        return social.RemoveFriends(first, second) ? $"{first.Name} and {second.Name} are no longer friends." : $"{first.Name} and {second.Name} are not friends.";
    }

    private static string FriendshipLabel(string friendshipType)
    {
        return friendshipType switch
        {
            FriendshipTypes.Mutual => "friend",
            FriendshipTypes.NonMutualIncoming => "asked to be friends",
            FriendshipTypes.NonMutualOutgoing => "was asked to be friends",
            _ => friendshipType,
        };
    }

    // Every account name, for completion; none while the database is unavailable.
    private IEnumerable<string> AccountNames()
    {
        try
        {
            return Services?.Accounts.List().Select(account => account.Name) ?? [];
        }
        catch (Exception error) when (error is PersistenceException or InvalidDataException)
        {
            return [];
        }
    }
}
