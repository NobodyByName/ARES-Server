using System.Collections.Frozen;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Pendulum;

/// <summary>
/// The values name fields (<see cref="PendulumNameField"/>) hold: a built-in name's index, or a hash of any other name's text
/// and number. A name goes out as its text, so only the names listed here can be sent.
/// </summary>
public static class PendulumNames
{
    private const ulong HashSeed = 14695981039346656037UL;
    private const ulong HashFactor = 1099511628211UL;
    private const ulong TextFlag = 1UL << 63;

    private static readonly FrozenDictionary<ulong, string> s_texts = GameNames.MeleeAttackTags.All.ToFrozenDictionary(text => Value(text));

    /// <summary>The value a name field holds for a name that is not built in.</summary>
    /// <param name="text">The name's text.</param>
    /// <param name="number">The name's number.</param>
    /// <returns>The value.</returns>
    public static ulong Value(string text, uint number = 0)
    {
        ArgumentNullException.ThrowIfNull(text);
        ulong hash = HashSeed;
        foreach (char character in text.AsSpan())
        {
            hash = (hash ^ character) * HashFactor;
        }

        return ((hash ^ number) * HashFactor) | TextFlag;
    }

    /// <summary>The name a value stands for.</summary>
    /// <param name="value">The value of a name field.</param>
    /// <returns>The name.</returns>
    /// <exception cref="InvalidPacketException">The value is of a name that is not listed.</exception>
    internal static NetworkName Name(ulong value) =>
        value == 0 ? NetworkName.None
        : s_texts.TryGetValue(value, out string? text) ? new NetworkName(text, 0)
        : throw new InvalidPacketException("The name of a changed name value is not known");
}
