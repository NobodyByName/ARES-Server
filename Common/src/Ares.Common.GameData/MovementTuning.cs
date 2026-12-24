using System.Collections.Immutable;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Common.GameData;

/// <summary>Movement tuning read from the game: dodge rolls, vaults, landings, graph tags, the snap hook, ziplines, sprint and interaction animations.</summary>
public sealed class MovementTuning
{
    private readonly Dictionary<string, GraphTagBit> _graphTags;
    private readonly int _deathClipStart;
    private readonly int _knockbackClipStart = -1;

    internal MovementTuning(GameDataContent content)
    {
        DodgeRolls = Exactly(content.DodgeRolls, Enum.GetValues<DodgeRollKind>().Length, GameTables.DodgeRolls);
        ImmutableArray<VaultDefinitionSet> vaults = Exactly(content.VaultDefinitions, MovementAssets.VaultPackages.Count, GameTables.VaultDefinitions);
        (ArmedVaults, UnarmedVaults, ArmedExhaustedVaults, UnarmedExhaustedVaults) = (vaults[0], vaults[1], vaults[2], vaults[3]);
        HeavyLandingLevels = content.HeavyLandingLevels;
        RecoveryLandingLevels = content.RecoveryLandingLevels;
        GraphStateTags = content.GraphStateTags;
        _graphTags = GameDataIndex.Unique(GraphStateTags.Select((tag, index) => (tag, new GraphTagBit(tag, index))), "graph state tag", StringComparer.Ordinal);
        SnapHookItem = content.SnapHookItem;
        ZiplineDefaults = content.ZiplineDefaults;
        SprintBurstCurve = content.SprintBurstCurve;
        InteractionAnimationContainers = content.InteractionAnimationContainers;
        TaggedInteractionAnimationContainers = content.TaggedInteractionAnimationContainers;
        InteractNodeContainers = content.InteractNodeContainers;
        DeathAnimations = content.DeathAnimations;
        Graph = new CharacterGraph(content.CharacterGraph);
        AtLeast(CharacterGraphClips.Interact, InteractNodeContainers.Sum(container => container.Animations.Count));
        AtLeast(CharacterGraphClips.Vault, vaults.Sum(set => set.SequenceCount));
        AtLeast(CharacterGraphClips.HeavyLanding, HeavyLandingLevels.Concat(RecoveryLandingLevels).Sum(level => new[] { level.Backward, level.Forward, level.Left, level.Right }.Count(clip => clip is not null) + 1));
        AtLeast(CharacterGraphClips.DodgeRoll, DodgeRolls.Length);
        _deathClipStart = DeathAnimations.Clips.Count == 0 ? -1 : CharacterGraphLayout.DeathClipStart(Graph.Nodes, DeathAnimations.Clips.Count);
        if (DeathAnimations.Clips.Count > 0 && _deathClipStart < 0)
        {
            throw new GameDataException($"{GameTables.CharacterGraph}: no run of {DeathAnimations.Clips.Count} death clips after the synced-animation clips");
        }

        Ram = content.Ram;
        if (Ram is { } ram && (CharacterGraphLayout.RamReactionStart(Graph.Nodes) < 0 || ram.Reactions.Count != RamParameters.Reactions))
        {
            throw new GameDataException($"{GameTables.CharacterGraph}: no run of {RamParameters.Reactions} reactions after the ram's clip");
        }

        KnockbackLevels = content.KnockbackLevels;
        if (KnockbackLevels.IsEmpty)
        {
            return;
        }

        int knockbackClips = KnockbackLevels.Length * KnockbackParameters.ClipsPerLevel;
        _knockbackClipStart = CharacterGraphLayout.KnockbackClipStart(Graph.Nodes, DeathAnimations.Clips.Count, knockbackClips);
        if (_knockbackClipStart < 0 || KnockbackLevels.Any(level => level.Clips.Count != KnockbackParameters.ClipsPerLevel))
        {
            throw new GameDataException($"{GameTables.CharacterGraph}: no run of {knockbackClips} knockback clips after the {DeathAnimations.Clips.Count} death clips");
        }

        return;

        void AtLeast(CharacterGraphClips clips, int count)
        {
            if (Graph.ClipCount(clips) < count)
            {
                throw new GameDataException($"{GameTables.CharacterGraph}: {Graph.ClipCount(clips)} {clips} clips, fewer than the {count} the movement tables give");
            }
        }
    }

    /// <summary>The dodge-roll variants, in <see cref="DodgeRollKind"/> order.</summary>
    public ImmutableArray<DodgeRollSequence> DodgeRolls { get; }

    /// <summary>Vaults with a weapon.</summary>
    public VaultDefinitionSet ArmedVaults { get; }

    /// <summary>Vaults without a weapon.</summary>
    public VaultDefinitionSet UnarmedVaults { get; }

    /// <summary>Vaults with a weapon while exhausted.</summary>
    public VaultDefinitionSet ArmedExhaustedVaults { get; }

    /// <summary>Vaults without a weapon while exhausted.</summary>
    public VaultDefinitionSet UnarmedExhaustedVaults { get; }

    /// <summary>Levels of an ordinary heavy landing, lowest fall height first.</summary>
    public ImmutableArray<HeavyLandingLevel> HeavyLandingLevels { get; }

    /// <summary>Levels of a heavy landing softened by a recovery roll.</summary>
    public ImmutableArray<HeavyLandingLevel> RecoveryLandingLevels { get; }

    /// <summary>
    /// The gameplay tags the character graph tracks, in bit order; <see cref="FindGraphTag"/> gives a tag's bit.
    /// </summary>
    public ImmutableArray<string> GraphStateTags { get; }

    /// <summary>The snap hook item's class defaults.</summary>
    public SnapHookItemDefaults SnapHookItem { get; }

    /// <summary>What every rideable zipline shares.</summary>
    public ZiplineLineDefaults ZiplineDefaults { get; }

    /// <summary>The sprint burst alpha curve over elapsed seconds.</summary>
    public ImmutableArray<WeightedCurveKey> SprintBurstCurve { get; }

    /// <summary>The interaction animation containers that change character movement.</summary>
    public ImmutableArray<InteractionAnimationContainer> InteractionAnimationContainers { get; }

    /// <summary>
    /// The character's fallback interaction animation containers, in list order: the first is used when no entry's tags
    /// match.
    /// </summary>
    public ImmutableArray<TaggedInteractionAnimationContainer> TaggedInteractionAnimationContainers { get; }

    /// <summary>The ids of the character graph's nodes.</summary>
    public CharacterGraph Graph { get; }

    /// <summary>The interaction animation containers the interact node supports, in its list order.</summary>
    public ImmutableArray<InteractNodeContainer> InteractNodeContainers { get; }

    /// <summary>The death animation database the character graph's death node picks its clip from; empty when not extracted.</summary>
    public DeathAnimationTable DeathAnimations { get; }

    /// <summary>The stored id of a death animation's clip node, or null without the death animation database.</summary>
    /// <param name="animation">The animation's index in <see cref="DeathAnimationTable.Clips"/>.</param>
    /// <returns>The id.</returns>
    public ulong? DeathClipId(int animation) =>
        _deathClipStart >= 0 && animation >= 0 && animation < DeathAnimations.Clips.Count ? CharacterGraphLayout.IdBias + (ulong)(_deathClipStart + animation) : null;

    /// <summary>The knockback levels; empty when not extracted, and no push then moves a character.</summary>
    public ImmutableArray<KnockbackLevel> KnockbackLevels { get; }

    /// <summary>The stored id of a knockback animation's clip node, or null without that level.</summary>
    /// <param name="level">The level's index in <see cref="KnockbackLevels"/>.</param>
    /// <param name="side">The side.</param>
    /// <returns>The id.</returns>
    public ulong? KnockbackClipId(int level, KnockbackSide side) =>
        level >= 0 && level < KnockbackLevels.Length ? CharacterGraphLayout.IdBias + (ulong)(_knockbackClipStart + PawnKnockbackState.ClipIndex(level, side)) : null;

    /// <summary>The ram, or null when not extracted, and nobody then rams.</summary>
    public RamSequence? Ram { get; }

    /// <summary>The vault definition set for the character's equipment and condition.</summary>
    /// <param name="armed">Whether an item other than empty hands is held.</param>
    /// <param name="exhausted">Whether the character is exhausted (and exhausted vaults are not disabled) or carries a heavy load.</param>
    public VaultDefinitionSet Vaults(bool armed, bool exhausted) => (armed, exhausted) switch
    {
        (true, false) => ArmedVaults,
        (false, false) => UnarmedVaults,
        (true, true) => ArmedExhaustedVaults,
        (false, true) => UnarmedExhaustedVaults,
    };

    /// <summary>The id of a vault clip's clip node (see <see cref="PawnVaultState.ClipId"/>).</summary>
    /// <param name="set">The set the clip comes from, one of this tuning's vault sets.</param>
    /// <param name="clip">The clip.</param>
    /// <returns>The clip id.</returns>
    public ulong VaultClipId(VaultDefinitionSet set, VaultClip clip) =>
        PawnVaultState.ClipId([ArmedVaults, UnarmedVaults, ArmedExhaustedVaults, UnarmedExhaustedVaults], set, clip, Graph.FirstClip(CharacterGraphClips.Vault));

    /// <summary>The id of a heavy or recovery landing clip's clip node (see <see cref="PawnHeavyLandingState.ClipId"/>).</summary>
    /// <param name="clip">The clip, one of this tuning's landing animations.</param>
    /// <returns>The clip id.</returns>
    public ulong HeavyLandingClipId(HeavyLandingClip clip) =>
        PawnHeavyLandingState.ClipId(HeavyLandingLevels, RecoveryLandingLevels, clip, Graph.FirstClip(CharacterGraphClips.HeavyLanding));

    /// <summary>The id of the first clip of an interact node container's animations, by its index in <see cref="InteractNodeContainers"/>.</summary>
    /// <param name="index">The container's index.</param>
    /// <returns>The clip id.</returns>
    public ulong InteractClipId(int index) =>
        Graph.FirstClip(CharacterGraphClips.Interact) + (ulong)InteractNodeContainers.Take(index).Sum(container => container.Animations.Count);

    /// <summary>The dodge roll of a kind.</summary>
    public DodgeRollSequence DodgeRoll(DodgeRollKind kind) => DodgeRolls[(int)kind];

    /// <summary>The bit of a graph state tag, or null when the graph does not track it.</summary>
    /// <param name="tag">Tag name, for example <c>Ability.Crouch</c>.</param>
    public GraphTagBit? FindGraphTag(string tag) => _graphTags.TryGetValue(tag, out GraphTagBit bit) ? bit : null;

    /// <summary>
    /// The interaction animation container with the given object or package path, or null.
    /// </summary>
    /// <param name="path">Object path, or package path of a data asset named like its package.</param>
    public InteractionAnimationContainer? FindInteractionAnimation(string path) => InteractionAnimationContainers.FirstOrDefault(container =>
        container.Path == path || container.Path.StartsWith(path + ".", StringComparison.Ordinal));

    /// <summary>
    /// The index in <see cref="InteractNodeContainers"/> of the container with the given object or package path (the first
    /// such entry, as the node looks it up), or -1.
    /// </summary>
    /// <param name="path">Object path, or package path of a data asset named like its package.</param>
    public int InteractNodeIndex(string path) => InteractNodeContainers.Select((container, index) => (container, index))
        .FirstOrDefault(entry => entry.container.Path == path || entry.container.Path.StartsWith(path + ".", StringComparison.Ordinal), (null!, -1)).index;

    private static ImmutableArray<TRow> Exactly<TRow>(ImmutableArray<TRow> rows, int count, string table) => rows.Length == count ? rows
        : throw new GameDataException($"Game data table {table} holds {rows.Length} rows, but ARES expects {count}. Run the ARES-GameDataExtract of this ARES version again.");
}
