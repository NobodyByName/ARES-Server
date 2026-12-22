namespace Ares.Structs.Game.Movement;

/// <summary>
/// The heavy landing's own blackboard variables: the landing node's and the one of the clip node it plays. A landing
/// adds a transition into it from ground movement (<see cref="PawnTransitionState"/>), its node and its clip node in
/// the three lowest free node slots; the ground node ends with that transition, <see cref="EntryTicks"/> later. The
/// tick after the landing's last step adds a transition back to ground movement and a new ground node; both landing
/// variables end together with that transition.
/// </summary>
public static class PawnHeavyLandingState
{
    /// <summary>Descriptor of the landing node's variable.</summary>
    public const int DescriptorId = 60;

    /// <summary>Descriptor of the landing's clip node variable.</summary>
    public const int ClipDescriptorId = 61;

    /// <summary>Unknown field of the landing node; the client stores <see cref="UnknownField3Value"/> in every landing.</summary>
    public const int UnknownField3 = 3;

    /// <summary>Value of <see cref="UnknownField3"/> in every landing.</summary>
    public const ulong UnknownField3Value = CharacterGraphLayout.IdBias + (ulong)CharacterGraphNode.HeavyLanding;

    /// <summary>Field holding the landing's start: <see cref="PawnSlideState.TimeBias"/> plus the simulation time of its first tick.</summary>
    public const int StartTimeField = 4;

    /// <summary>Field holding the landing node's flags.</summary>
    public const int FlagsField = 5;

    /// <summary>Flag set when the fall downed the character: the landing plays out with it down, then the downed node takes over.</summary>
    public const ulong KilledByFallFlag = 1UL << 0;

    /// <summary>Flag set when a recovery roll softens the landing.</summary>
    public const ulong RecoveryRollFlag = 1UL << 1;

    /// <summary>Field holding the slot of the landing's clip node variable.</summary>
    public const int ClipSlotField = 6;

    /// <summary>Field of the clip node holding the fixed heading the clip's root motion plays along.</summary>
    public const int ClipOrientationField = 0;

    /// <summary>Field of the clip node holding the clip's id (see <see cref="ClipId"/>).</summary>
    public const int ClipIdField = 1;

    /// <summary>
    /// Field of the clip node set when the clip may play faster with the fall recovery skill; a recovery roll's clip
    /// clears it.
    /// </summary>
    public const int ClipSpeedScalingField = 3;

    /// <summary>Ticks the transition into a landing lasts, its first tick included.</summary>
    public const int EntryTicks = 3;

    /// <summary>Ticks the transition out of a landing that played to its end lasts, its first tick included.</summary>
    public const int FinishedExitTicks = 30;

    /// <summary>Ticks the transition out of a landing that ended early lasts, its first tick included.</summary>
    public const int QuickExitTicks = 3;

    /// <summary>
    /// The clip id of a landing clip. The game makes one clip node per animation of each level, the heavy-landing levels
    /// first and then the recovery-roll levels, each level in the order backward, forward, left, right, no direction,
    /// skipping missing ones; the ids count up from the first clip of the graph's <see cref="CharacterGraphClips.HeavyLanding"/> run in that order.
    /// </summary>
    /// <param name="heavy">The heavy-landing levels.</param>
    /// <param name="recovery">The recovery-roll levels.</param>
    /// <param name="clip">The clip, one of the levels' animations.</param>
    /// <param name="firstClipId">The stored id of the run's first clip.</param>
    /// <returns>The id its clip node variable holds.</returns>
    public static ulong ClipId(IReadOnlyList<HeavyLandingLevel> heavy, IReadOnlyList<HeavyLandingLevel> recovery, HeavyLandingClip clip, ulong firstClipId)
    {
        ArgumentNullException.ThrowIfNull(heavy);
        ArgumentNullException.ThrowIfNull(recovery);
        ArgumentNullException.ThrowIfNull(clip);
        ulong id = firstClipId;
        foreach (HeavyLandingLevel level in heavy.Concat(recovery))
        {
            foreach (HeavyLandingClip? candidate in new[] { level.Backward, level.Forward, level.Left, level.Right, level.NoDirection })
            {
                if (candidate is null)
                {
                    continue;
                }

                if (ReferenceEquals(candidate, clip))
                {
                    return id;
                }

                id++;
            }
        }

        throw new ArgumentException("The clip is not one of the landing levels' animations.", nameof(clip));
    }
}
