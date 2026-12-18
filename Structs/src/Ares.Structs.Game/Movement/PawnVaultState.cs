namespace Ares.Structs.Game.Movement;

/// <summary>
/// The vault's own blackboard variables: the vault node's and the one of the clip node it plays. A vault adds a
/// transition into it from ground movement (<see cref="PawnTransitionState"/>), its node and its clip node in the three
/// lowest free node slots; the ground node ends with that transition. The vault's last tick adds a transition back to
/// ground movement and a new ground node; both vault variables end together with that transition.
/// </summary>
public static class PawnVaultState
{
    /// <summary>Descriptor of the vault node's variable.</summary>
    public const int DescriptorId = 96;

    /// <summary>Descriptor of the vault's clip node variable.</summary>
    public const int ClipDescriptorId = 97;

    /// <summary>Field of the vault node holding the heading of the vault's placement (the clip's root path forward axis).</summary>
    public const int OrientationField = 0;

    /// <summary>Field of the vault node holding the X of the vault's placement (the obstacle edge); Y and Z follow.</summary>
    public const int LocationXField = 4;

    /// <summary>Unknown field of the vault node; the client stores <see cref="UnknownField7Value"/> in every vault.</summary>
    public const int UnknownField7 = 7;

    /// <summary>Value of <see cref="UnknownField7"/> in every vault.</summary>
    public const ulong UnknownField7Value = CharacterGraphLayout.IdBias + (ulong)CharacterGraphNode.Vault;

    /// <summary>Field holding the vault's start: <see cref="PawnSlideState.TimeBias"/> plus the simulation time of its first tick.</summary>
    public const int StartTimeField = 8;

    /// <summary>Field holding the vault node's flags.</summary>
    public const int FlagsField = 9;

    /// <summary>Flag set for a vault over the obstacle (else onto it).</summary>
    public const ulong OverFlag = 1UL << 0;

    /// <summary>Flag set when the vault's clip is a step up.</summary>
    public const ulong StepUpFlag = 1UL << 1;

    /// <summary>Field holding the slot of the vault's clip node variable.</summary>
    public const int ClipSlotField = 10;

    /// <summary>Field holding the physical surface type of the vault's placement.</summary>
    public const int SurfaceTypeField = 11;

    /// <summary>Field of the clip node holding the vault's heading.</summary>
    public const int ClipOrientationField = 0;

    /// <summary>Field of the clip node holding the clip's id (see <see cref="ClipId"/>).</summary>
    public const int ClipIdField = 1;

    /// <summary>
    /// Field of the clip node holding the animation time the clip starts at, in time units (<see cref="PawnBlackboard.TimePerSecond"/>)
    /// added to the field's default.
    /// </summary>
    public const int ClipTimeOffsetField = 2;

    /// <summary>Field of the clip node holding the X of the vault's placement; Y and Z follow.</summary>
    public const int ClipLocationXField = 7;

    /// <summary>Unknown field of the clip node; the client stores <see cref="ClipUnknownField13Value"/> in every vault.</summary>
    public const int ClipUnknownField13 = 13;

    /// <summary>Value of <see cref="ClipUnknownField13"/> in every vault.</summary>
    public const ulong ClipUnknownField13Value = 1;

    /// <summary>
    /// The vault definition packages in the order the game makes their clip nodes: armed, armed exhausted, unarmed,
    /// unarmed exhausted. Each set makes one clip node per entry of its animation list, so the ids run on from set to set.
    /// </summary>
    public static IReadOnlyList<string> ClipPackageOrder { get; } =
    [
        MovementAssets.ArmedVaultPackage, MovementAssets.ArmedExhaustedVaultPackage, MovementAssets.UnarmedVaultPackage,
        MovementAssets.UnarmedExhaustedVaultPackage,
    ];

    /// <summary>The clip id of a vault clip.</summary>
    /// <param name="sets">The vault definition sets, in <see cref="MovementAssets.VaultPackages"/> order.</param>
    /// <param name="set">The set the clip comes from (one of <paramref name="sets"/>).</param>
    /// <param name="clip">The clip.</param>
    /// <param name="firstClipId">The stored id of the first clip of the graph's <see cref="CharacterGraphClips.Vault"/> run.</param>
    /// <returns>The id its clip node variable holds.</returns>
    public static ulong ClipId(IReadOnlyList<VaultDefinitionSet> sets, VaultDefinitionSet set, VaultClip clip, ulong firstClipId)
    {
        ArgumentNullException.ThrowIfNull(sets);
        ArgumentNullException.ThrowIfNull(clip);
        ulong first = firstClipId;
        foreach (string package in ClipPackageOrder)
        {
            VaultDefinitionSet candidate = sets[MovementAssets.VaultPackages.Select((name, index) => (name, index)).First(entry => entry.name == package).index];
            if (ReferenceEquals(candidate, set))
            {
                return first + (ulong)clip.SequenceIndex;
            }

            first += (ulong)candidate.SequenceCount;
        }

        throw new ArgumentException("The set is not one of the vault definition sets.", nameof(set));
    }
}
