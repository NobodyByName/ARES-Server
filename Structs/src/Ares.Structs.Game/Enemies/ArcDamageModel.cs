namespace Ares.Structs.Game.Enemies;

/// <summary>
/// How an ARC class takes damage: its parts with their health and resistance, the health groups that break together, and
/// the speed classes of its collisions.
/// </summary>
/// <param name="ArcClass">The ARC's Blueprint class path.</param>
/// <param name="FramePartId">The frame part: its health is the ARC's life, and the ARC is destroyed when it breaks.</param>
/// <param name="Parts">Every part, by part id from 0.</param>
/// <param name="HealthGroups">
/// The health groups, by group id: group 0 is the base group (the frame's), each later group a subgroup of its
/// <see cref="ArcHealthGroup.ParentGroupId"/>.
/// </param>
/// <param name="Collisions">The collision classes the ARC reacts to, lowest threshold first.</param>
/// <param name="CanFly">Whether the game counts it as a flying ARC, which a skill makes melee hits stronger against.</param>
public sealed record ArcDamageModel(
    string ArcClass,
    int FramePartId,
    IReadOnlyList<ArcDamagePart> Parts,
    IReadOnlyList<ArcHealthGroup> HealthGroups,
    IReadOnlyList<ArcCollisionClass> Collisions,
    bool CanFly);

/// <summary>A part of an ARC: a bone of its skeletal mesh.</summary>
/// <param name="PartId">The part id, which is the bone's index in the mesh's reference skeleton.</param>
/// <param name="Bone">The bone name, which a bullet hit names.</param>
/// <param name="Tags">The part's gameplay tags, in stored order.</param>
/// <param name="ResistanceGroup">Its resistance group.</param>
/// <param name="ParentPartId">The part its bone hangs from; -1 for the root (the frame).</param>
/// <param name="MaxHealth">Its health when the ARC spawns.</param>
/// <param name="Indestructible">Whether damage leaves it at a sliver of health instead of breaking it.</param>
/// <param name="Thruster">Whether it is a thruster.</param>
/// <param name="Critical">Whether it is a core or a weak point, which makes its hits critical.</param>
/// <param name="PreferParent">Whether it passes damage mainly to its parent part rather than the frame.</param>
public sealed record ArcDamagePart(
    int PartId,
    string Bone,
    IReadOnlyList<string> Tags,
    ArcResistanceGroup ResistanceGroup,
    int ParentPartId,
    double MaxHealth,
    bool Indestructible,
    bool Thruster,
    bool Critical,
    bool PreferParent);

/// <summary>
/// A health group: parts that break together. A part counts for the last group that matches it (the base group when
/// none does); when the share of the group's parts that are broken and count for it reaches
/// <paramref name="DestructionMaxLevel"/>, every part of the group and of its direct subgroups breaks.
/// </summary>
/// <param name="PartIds">The parts matching the group, by part id.</param>
/// <param name="ParentGroupId">The group whose destruction takes this one along; -1 for the base group.</param>
/// <param name="DestructionMaxLevel">Share of the group's parts that breaks it when broken.</param>
public sealed record ArcHealthGroup(IReadOnlyList<int> PartIds, int ParentGroupId, double DestructionMaxLevel)
{
    /// <summary>The damage the frame takes when the group breaks.</summary>
    public double DestructionDamage { get; init; }
}

/// <summary>
/// A collision class of an ARC: a collision whose impulse per kilogram of the ARC's mass (a speed change, in centimetres per
/// second) is above <paramref name="Threshold"/> and below every higher class's threshold.
/// </summary>
/// <param name="Type">The class.</param>
/// <param name="Threshold">The impulse per kilogram above which a collision is of this class.</param>
/// <param name="Effect">Class path of the gameplay effect the collision applies, or null when the class applies none.</param>
/// <param name="SelfDamage">Whether the effect damages the ARC itself as well as what it hits.</param>
public sealed record ArcCollisionClass(ArcCollisionType Type, double Threshold, string? Effect, bool SelfDamage);

/// <summary>A part's resistance group (<c>EPartResistanceGroup</c>), which sets its resistances and how it passes damage on.</summary>
public enum ArcResistanceGroup
{
    /// <summary>Ordinary part.</summary>
    Normal = 1,

    /// <summary>Armor plate.</summary>
    Armor = 2,

    /// <summary>Sturdy part.</summary>
    Sturdy = 3,

    /// <summary>Weak part.</summary>
    WeakPoint = 4,

    /// <summary>Critical part (a core).</summary>
    Critical = 5,

    /// <summary>Fragile part.</summary>
    Fragile = 6,
}

/// <summary>A collision class (<c>EConstructableCollisionType</c>).</summary>
public enum ArcCollisionType
{
    /// <summary>A very small bump.</summary>
    VerySmall = 1,

    /// <summary>A small bump.</summary>
    Small = 2,

    /// <summary>A medium crash.</summary>
    Medium = 3,

    /// <summary>A heavy crash.</summary>
    Heavy = 4,

    /// <summary>A very heavy crash.</summary>
    VeryHeavy = 5,
}
