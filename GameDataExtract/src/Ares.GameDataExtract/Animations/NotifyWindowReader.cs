using System.Buffers.Binary;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Animations;

/// <summary>A span of an animation a notify state covers.</summary>
/// <param name="StateClass">Object reference value of the notify-state object.</param>
/// <param name="Start">Start, in animation seconds.</param>
/// <param name="End">End, in animation seconds (the notify's end link).</param>
internal readonly record struct NotifyWindow(int StateClass, float Start, float End);

/// <summary>
/// Finds the notify events (<see cref="AnimationFormats.AnimNotifyEvent"/> blocks stored with header
/// <see cref="AnimationFormats.NotifyEventHeader"/>) of an animation sequence that belong to given notify-state objects of
/// its package. Every such object must have an event, and each event's end link must lie at its start plus its duration.
/// </summary>
internal static class NotifyWindowReader
{
    private const double EndTolerance = 1e-4;

    /// <summary>The windows of the notify-state objects, in the order they are stored.</summary>
    /// <param name="package">The animation's package.</param>
    /// <param name="sequence">The animation sequence export.</param>
    /// <param name="stateClasses">Object reference values (export index + 1) of the notify-state objects.</param>
    /// <exception cref="InvalidDataException">A window does not have the expected layout, or an object has no notify event.</exception>
    public static IReadOnlyList<NotifyWindow> Read(CookedPackage package, ZenExport sequence, IReadOnlyCollection<int> stateClasses)
    {
        int start = CookedPackage.StartOf(sequence);
        ReadOnlySpan<byte> export = package.Data.AsSpan(start, (int)sequence.SerialSize);
        List<NotifyWindow> windows = [];
        for (int at = 4; at < export.Length - 2; at++)
        {
            if (BinaryPrimitives.ReadUInt16LittleEndian(export[at..]) != AnimationFormats.NotifyEventHeader
                || TryReadEvent(package, start + at) is not { } notify)
            {
                continue;
            }

            int stateClass = notify.Get("NotifyStateClass", new ObjectReference(0)).Value;
            if (!stateClasses.Contains(stateClass))
            {
                continue;
            }

            float begin = notify.Get("LinkValue", 0f);
            float duration = notify.Get("Duration", 0f);
            float end = EndLink(notify).Get("LinkValue", 0f);
            if (Math.Abs(end - ((double)begin + duration)) > EndTolerance)
            {
                throw new InvalidDataException($"{package.Name}: a notify window's end differs from its end link");
            }

            windows.Add(new NotifyWindow(stateClass, begin, end));
        }

        return windows.Select(window => window.StateClass).Distinct().Count() == stateClasses.Count
            ? windows
            : throw new InvalidDataException($"{package.Name}: {windows.Count} notify events for {stateClasses.Count} notify states");
    }

    private static PropertyBag? TryReadEvent(CookedPackage package, int offset)
    {
        try
        {
            return PropertyReader.Read(package, offset, AnimationFormats.AnimNotifyEvent, out _);
        }
        catch (InvalidDataException)
        {
            return null;
        }
    }

    /// <summary>The notify's end link; a link the block marks as zero is not a window.</summary>
    private static PropertyBag EndLink(PropertyBag notify)
    {
        PropertyBag link = notify.Get("EndLink", new PropertyBag(AnimationFormats.AnimLinkableElement, []));
        return link.IsZero ? throw new InvalidDataException("A notify window has no end link") : link;
    }
}
