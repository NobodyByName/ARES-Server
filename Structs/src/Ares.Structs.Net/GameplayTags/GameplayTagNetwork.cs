using System.Globalization;

namespace Ares.Structs.Net.GameplayTags;

/// <summary>
/// How the engine builds the network tag list that numbers gameplay tags (<see cref="GameplayTagNetIndex"/>) from the
/// tags its sources declare.
/// </summary>
/// <remarks>
/// Every declared tag and each of its parents is one tag ("A.B.C" also makes "A" and "A.B"; empty segments between
/// dots make no tag). Tag names are names: they ignore case, so two spellings that differ only in case are one tag. The
/// list is sorted by <see cref="CompareNames"/>, then each commonly replicated tag in turn is swapped with the tag at
/// that tag's position in the commonly replicated list, which puts them first. A tag's index is its position.
/// </remarks>
public static class GameplayTagNetwork
{
    private const int MaxNumberDigits = 10;

    /// <summary>The network tag list.</summary>
    /// <param name="declared">The declared tags, in the order the engine reads their sources (it keeps the first spelling of a name).</param>
    /// <param name="commonlyReplicated">The commonly replicated tags; names that are not tags of the list are left out, as the engine does.</param>
    /// <returns>The tags, index order.</returns>
    /// <exception cref="ArgumentException">The list would be empty or hold more than <see cref="GameplayTagNetIndex.MaxTags"/> tags.</exception>
    public static IReadOnlyList<string> Order(IEnumerable<string> declared, IEnumerable<string> commonlyReplicated)
    {
        ArgumentNullException.ThrowIfNull(declared);
        ArgumentNullException.ThrowIfNull(commonlyReplicated);
        Dictionary<string, string> tags = new(StringComparer.OrdinalIgnoreCase);
        foreach (string tag in declared)
        {
            ArgumentNullException.ThrowIfNull(tag, nameof(declared));
            foreach (string node in Nodes(tag))
            {
                tags.TryAdd(node, node);
            }
        }

        if (tags.Count is 0 or > GameplayTagNetIndex.MaxTags)
        {
            throw new ArgumentException($"A network tag list holds 1 to {GameplayTagNetIndex.MaxTags} tags, not {tags.Count}", nameof(declared));
        }

        string[] order = [.. tags.Values];
        Array.Sort(order, CompareNames);
        int common = 0;
        foreach (string name in commonlyReplicated)
        {
            if (!tags.TryGetValue(name, out string? tag))
            {
                continue;
            }

            int found = Array.FindIndex(order, candidate => string.Equals(candidate, tag, StringComparison.OrdinalIgnoreCase));
            if (found < common)
            {
                continue;
            }

            (order[found], order[common]) = (order[common], order[found]);
            common++;
        }

        return order;
    }

    /// <summary>
    /// Compares two tag names the way the engine compares names: a name ending in an underscore and a number (no leading
    /// zero unless the number is 0, at most ten digits) is the text before the underscore plus that number; texts compare
    /// letter by letter ignoring the case of ASCII letters, then by length, and names with the same text by their number
    /// (none before 0).
    /// </summary>
    /// <param name="first">A tag name.</param>
    /// <param name="second">Another tag name.</param>
    /// <returns>Negative when <paramref name="first"/> sorts first, zero when both are the same name, positive otherwise.</returns>
    public static int CompareNames(string? first, string? second)
    {
        (string firstText, long firstNumber) = SplitNumber(first ?? "");
        (string secondText, long secondNumber) = SplitNumber(second ?? "");
        int length = Math.Min(firstText.Length, secondText.Length);
        for (int index = 0; index < length; index++)
        {
            char a = firstText[index];
            char b = secondText[index];
            if (a == b)
            {
                continue;
            }

            if (!char.IsAscii(a) || !char.IsAscii(b))
            {
                return a - b;
            }

            int difference = char.ToLowerInvariant(a) - char.ToLowerInvariant(b);
            if (difference != 0)
            {
                return difference;
            }
        }

        return firstText.Length != secondText.Length ? firstText.Length - secondText.Length : firstNumber.CompareTo(secondNumber);
    }

    /// <summary>The tag and its parents, as the engine splits a declared tag.</summary>
    private static List<string> Nodes(string tag)
    {
        List<string> nodes = [];
        string remainder = tag;
        while (remainder.Length > 0)
        {
            string current = remainder;
            int dot = remainder.LastIndexOf('.');
            string segment = remainder[(dot + 1)..];
            remainder = remainder[..(dot + 1)].TrimEnd('.');
            if (segment.Length > 0)
            {
                nodes.Add(current);
            }
        }

        nodes.Reverse();
        return nodes;
    }

    /// <summary>The name's text and number: 0 for no number, the number plus one otherwise.</summary>
    private static (string Text, long Number) SplitNumber(string name)
    {
        int digits = 0;
        while (digits < name.Length && char.IsAsciiDigit(name[name.Length - 1 - digits]))
        {
            digits++;
        }

        int underscore = name.Length - digits - 1;
        if (digits == 0 || digits > MaxNumberDigits || underscore < 0 || name[underscore] != '_' || (digits > 1 && name[underscore + 1] == '0'))
        {
            return (name, 0);
        }

        long number = long.Parse(name.AsSpan(underscore + 1), CultureInfo.InvariantCulture);
        return number < int.MaxValue ? (name[..underscore], number + 1) : (name, 0);
    }
}
