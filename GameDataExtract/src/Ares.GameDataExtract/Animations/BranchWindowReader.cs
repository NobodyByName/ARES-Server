using Ares.GameDataExtract.Packages;

namespace Ares.GameDataExtract.Animations;

/// <summary>A span of an animation during which a branch tag raises a transient state.</summary>
/// <param name="State">The transient state id the tag raises.</param>
/// <param name="Start">Start, in animation seconds.</param>
/// <param name="End">End, in animation seconds (the notify's end link).</param>
internal readonly record struct BranchWindow(byte State, float Start, float End);

/// <summary>
/// Reads the branch-tag notify windows of an animation sequence (<see cref="NotifyWindowReader"/>): those whose notify-state
/// object is one of the package's branch tag exports (named with a given prefix; each stores the state it raises as a byte
/// at a given chain index, or nothing for a tag that raises none).
/// </summary>
internal static class BranchWindowReader
{
    private const int Trailer = 4;

    /// <summary>The windows of the tags that raise a state, ordered by start, then state.</summary>
    /// <param name="package">The animation's package.</param>
    /// <param name="sequence">The animation sequence export.</param>
    /// <param name="tagPrefix">Name prefix of the branch tag exports.</param>
    /// <param name="stateIndex">Chain index of a branch tag's state byte.</param>
    /// <exception cref="InvalidDataException">A branch tag or a window does not have the expected layout, or a tag has no notify event.</exception>
    public static IReadOnlyList<BranchWindow> Read(CookedPackage package, ZenExport sequence, string tagPrefix, int stateIndex)
    {
        Dictionary<int, byte?> tags = BranchTags(package, tagPrefix, stateIndex);
        IReadOnlyList<NotifyWindow> windows = NotifyWindowReader.Read(package, sequence, tags.Keys);
        if (windows.Count != tags.Count)
        {
            throw new InvalidDataException($"{package.Name}: {windows.Count} notify events for {tags.Count} branch tags");
        }

        return
        [
            .. windows
                .Where(window => tags[window.StateClass] is not null)
                .Select(window => new BranchWindow(tags[window.StateClass]!.Value, window.Start, window.End))
                .OrderBy(window => window.Start).ThenBy(window => window.State),
        ];
    }

    /// <summary>The branch tag exports by object reference value (export index + 1), with the state each raises.</summary>
    private static Dictionary<int, byte?> BranchTags(CookedPackage package, string tagPrefix, int stateIndex)
    {
        Dictionary<int, byte?> tags = [];
        foreach (ZenExport export in package.Exports.Where(export => export.Name.StartsWith(tagPrefix, StringComparison.Ordinal)))
        {
            int start = CookedPackage.StartOf(export);
            int end = CookedPackage.EndOf(export);
            UnversionedHeader header = UnversionedHeader.Read(package.Data, start);
            if (header.Members.Any(member => !member.IsNonZero) || package.Data.AsSpan(end - Trailer, Trailer).ContainsAnyExcept((byte)0))
            {
                throw new InvalidDataException($"{package.Name}: branch tag {export.Name} does not have the expected layout");
            }

            tags[export.Index + 1] = header.Members.Select(member => member.Index).ToArray() switch
            {
                [] => null,
                [var index] when index == stateIndex => package.ReadByte(header.ValuesOffset),
                _ => throw new InvalidDataException($"{package.Name}: branch tag {export.Name} stores unexpected members"),
            };
        }

        return tags;
    }
}
