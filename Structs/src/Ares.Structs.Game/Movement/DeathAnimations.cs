namespace Ares.Structs.Game.Movement;

/// <summary>A criterion of the death animation database (<c>EDeathAssetCriteras</c>).</summary>
public enum DeathCriterion : byte
{
    /// <summary>No criterion.</summary>
    Default = 0,

    /// <summary>Editor display only.</summary>
    DisplayAll = 1,

    /// <summary>The action layer's stance.</summary>
    Stance = 2,

    /// <summary>The action layer's locomotion.</summary>
    LocoMode = 3,

    /// <summary>The direction the character moves in, relative to its facing.</summary>
    MoveDirection = 4,

    /// <summary>The bone the killing hit struck.</summary>
    BodyLocation = 5,

    /// <summary>The direction the killing hit came from, relative to the character's facing.</summary>
    HitDirection = 6,

    /// <summary>The tag of what dealt the killing hit.</summary>
    WeaponTag = 7,

    /// <summary>The damage type tags of the killing hit.</summary>
    DamageType = 8,

    /// <summary>The damage of the killing hit.</summary>
    MinDamage = 9,
}

/// <summary>Where a killing hit came from, relative to the character's facing (<c>EHitDirection</c>).</summary>
public enum DeathHitDirection : byte
{
    /// <summary>From the front.</summary>
    Front = 0,

    /// <summary>From behind.</summary>
    Behind = 1,

    /// <summary>From the left.</summary>
    Left = 2,

    /// <summary>From the right.</summary>
    Right = 3,

    /// <summary>A criterion value that matches every direction.</summary>
    Any = 4,
}

/// <summary>Where the character moved when killed, relative to its facing (<c>EMoveDirection</c>).</summary>
public enum DeathMoveDirection : byte
{
    /// <summary>Not moving.</summary>
    None = 0,

    /// <summary>Forward.</summary>
    Forward = 1,

    /// <summary>Backward.</summary>
    Backward = 2,

    /// <summary>To the left.</summary>
    Left = 3,

    /// <summary>To the right.</summary>
    Right = 4,

    /// <summary>A criterion value that matches every direction.</summary>
    Any = 5,
}

/// <summary>
/// The consolidated values of a death animation branch's or entry's criteria (<c>FDeathCriterias</c>): an empty list
/// matches nothing for its criterion.
/// </summary>
/// <param name="Stances">Action-layer stances that match.</param>
/// <param name="LocoModes">Action-layer locomotions that match.</param>
/// <param name="MoveDirections">Movement directions that match.</param>
/// <param name="BoneNames">Bones whose hit matches.</param>
/// <param name="HitDirections">Hit directions that match.</param>
/// <param name="WeaponTags">Damage causer tags that match (a tag matches its parents too).</param>
/// <param name="DamageTypes">Damage type tags that match.</param>
/// <param name="MinDamage">Damage from which the damage criterion matches; zero never matches.</param>
public sealed record DeathCriteria(
    IReadOnlyList<CharacterStance> Stances,
    IReadOnlyList<LocoMode> LocoModes,
    IReadOnlyList<DeathMoveDirection> MoveDirections,
    IReadOnlyList<string> BoneNames,
    IReadOnlyList<DeathHitDirection> HitDirections,
    IReadOnlyList<string> WeaponTags,
    IReadOnlyList<string> DamageTypes,
    double MinDamage)
{
    /// <summary>Criteria that match nothing.</summary>
    public static DeathCriteria None { get; } = new([], [], [], [], [], [], [], 0);
}

/// <summary>An entry of a death animation branch (<c>FDeathAnimationEntry</c>).</summary>
/// <param name="Name">Entry name.</param>
/// <param name="Animations">Indices into <see cref="DeathAnimationTable.Clips"/> the entry picks from.</param>
/// <param name="Criteria">The entry's scored criteria.</param>
/// <param name="Required">Criteria the entry must match.</param>
public sealed record DeathAnimationEntry(string Name, IReadOnlyList<int> Animations, DeathCriteria Criteria, IReadOnlyList<DeathCriterion> Required);

/// <summary>A branch of the death animation database (<c>FDeathAnimationBranch</c>).</summary>
/// <param name="Name">Branch name.</param>
/// <param name="Entries">The branch's entries.</param>
/// <param name="Criteria">The branch's criteria.</param>
/// <param name="Required">Criteria the branch must match.</param>
public sealed record DeathAnimationBranch(string Name, IReadOnlyList<DeathAnimationEntry> Entries, DeathCriteria Criteria, IReadOnlyList<DeathCriterion> Required);

/// <summary>A span of a death animation during which it raises a transient movement state.</summary>
/// <param name="State">The raised state id (3 is the finished state the death node hands over on).</param>
/// <param name="Start">Start, in animation seconds.</param>
/// <param name="End">End, in animation seconds.</param>
public readonly record struct DeathAnimationWindow(byte State, float Start, float End);

/// <summary>One death animation.</summary>
/// <param name="Name">Animation name.</param>
/// <param name="SampleRate">Root frames per animation second.</param>
/// <param name="Length">Play length in seconds.</param>
/// <param name="Root">Horizontal root position at each frame; empty when the animation does not move the character.</param>
/// <param name="Windows">Transient-state spans of the animation.</param>
public sealed record DeathAnimationClip(string Name, double SampleRate, double Length, IReadOnlyList<HeavyLandingRootPoint> Root,
    IReadOnlyList<DeathAnimationWindow> Windows);

/// <summary>
/// The death animation database (<c>UDeathAnimationsDataAsset</c>): the branches the death node picks a clip by, and
/// every animation they name, in the order the death node makes one clip node per animation.
/// </summary>
/// <param name="Branches">Branches in match order.</param>
/// <param name="Clips">The animations, in clip node order.</param>
public sealed record DeathAnimationTable(IReadOnlyList<DeathAnimationBranch> Branches, IReadOnlyList<DeathAnimationClip> Clips)
{
    /// <summary>An empty database.</summary>
    public static DeathAnimationTable Empty { get; } = new([], []);
}
