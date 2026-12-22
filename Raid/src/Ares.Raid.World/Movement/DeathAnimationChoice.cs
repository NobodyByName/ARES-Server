using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>The latest hit a character took, which picks its death animation (<c>FDamageTakenData</c>).</summary>
/// <param name="ImpactLocation">Where the hit struck.</param>
/// <param name="AttackOrigin">Where the hit came from.</param>
/// <param name="AffectedBone">The bone the hit struck, or null.</param>
/// <param name="TotalDamage">The hit's damage (the sum of the last frame's bullets for a multi-bullet weapon).</param>
/// <param name="DamageTypes">The hit's damage type tags.</param>
/// <param name="DamageCauserTag">The tag of what dealt the hit, or null.</param>
public sealed record DamageTaken(
    Vector3D ImpactLocation,
    Vector3D AttackOrigin,
    string? AffectedBone = null,
    double TotalDamage = 0,
    IReadOnlyList<string>? DamageTypes = null,
    string? DamageCauserTag = null);

/// <summary>What the death node reads when it picks its animation.</summary>
/// <param name="Damage">The latest hit, or null when none is known.</param>
/// <param name="KilledByFall">Whether a fall downed the character; the causer tag is then the heavy-landing tag.</param>
/// <param name="Stance">The action layer's stance before the death node.</param>
/// <param name="Locomotion">The action layer's locomotion before the death node.</param>
/// <param name="Heading">The character's steering heading in radians.</param>
/// <param name="Velocity">The character's velocity.</param>
/// <param name="Seed">The random seed: the simulation time of the death node's first tick.</param>
public readonly record struct DeathAnimationQuery(
    DamageTaken? Damage,
    bool KilledByFall,
    CharacterStance Stance,
    LocoMode Locomotion,
    double Heading,
    Vector3D Velocity,
    int Seed);

/// <summary>
/// Picks the death animation the death node plays (<c>UDeathAnimationsDataAsset.GetSuitableDeathAnimationIndex</c>): the
/// first branch whose required criteria the hit and the character match, in that branch the best-scoring entry (each
/// matched criterion scores one; an entry matching all eight wins at once, ties keep the earlier one), and one of the
/// entry's animations drawn with the game's random stream seeded by the node's start time.
/// </summary>
public static class DeathAnimationChoice
{
    private const int AllCriteria = 8;
    private const double NearlyZeroSquared = 1e-4 * 1e-4;
    private const double DirectionTolerance = 1e-8;

    // The game's random stream (FRandomStream): a linear congruential generator over 32 bits.
    private const uint RandomMultiplier = 196314165;
    private const uint RandomIncrement = 907633515;
    private const int FractionShift = 9;
    private const uint FloatOne = 0x3F800000;

    /// <summary>The index of the animation the death node plays, in <see cref="DeathAnimationTable.Clips"/>.</summary>
    /// <param name="table">The death animation database.</param>
    /// <param name="query">The hit and the character.</param>
    /// <returns>The index, or -1 when the database has no animation to pick.</returns>
    public static int Pick(DeathAnimationTable table, DeathAnimationQuery query)
    {
        ArgumentNullException.ThrowIfNull(table);
        if (table.Branches.Count == 0)
        {
            return -1;
        }

        DamageTaken damage = query.Damage ?? new DamageTaken(default, default);
        string? causer = query.KilledByFall ? DeathMovementParameters.KilledByFallTag : damage.DamageCauserTag;
        Facts facts = new(query.Stance, query.Locomotion, damage.TotalDamage, MoveDirection(query.Velocity, query.Heading),
            HitDirection(damage.ImpactLocation, damage.AttackOrigin, query.Heading), damage.AffectedBone, causer, damage.DamageTypes ?? []);
        DeathAnimationBranch branch = table.Branches.FirstOrDefault(candidate => Matches(candidate.Criteria, candidate.Required, facts, out _))
            ?? table.Branches[^1];
        int best = 0;
        int bestScore = 0;
        for (int index = 0; index < branch.Entries.Count; index++)
        {
            DeathAnimationEntry entry = branch.Entries[index];
            if (!Matches(entry.Criteria, entry.Required, facts, out int score))
            {
                continue;
            }

            if (score <= bestScore && score != AllCriteria)
            {
                continue;
            }

            (best, bestScore) = (index, score);
            if (score == AllCriteria)
            {
                break;
            }
        }

        if (branch.Entries.Count == 0 || branch.Entries[best].Animations.Count == 0)
        {
            return -1;
        }

        IReadOnlyList<int> animations = branch.Entries[best].Animations;
        int animation = animations[RandomRange(query.Seed, animations.Count)];
        return animation < table.Clips.Count ? animation : -1;
    }

    /// <summary>The game's random stream seeded with a value: its first integer from 0 to <paramref name="count"/> - 1.</summary>
    /// <param name="seed">The seed.</param>
    /// <param name="count">The number of values.</param>
    /// <returns>The value.</returns>
    public static int RandomRange(int seed, int count)
    {
        if (count <= 0)
        {
            return 0;
        }

        uint mutated = unchecked(((uint)seed * RandomMultiplier) + RandomIncrement);
        float fraction = BitConverter.UInt32BitsToSingle(FloatOne | (mutated >> FractionShift)) - 1.0f;
        return Math.Min((int)(fraction * count), count - 1);
    }

    /// <summary>Where a hit came from relative to a heading (<c>ConvertImpactVectorToDirection</c>).</summary>
    /// <param name="impact">Where the hit struck.</param>
    /// <param name="origin">Where it came from.</param>
    /// <param name="heading">The character's heading in radians.</param>
    /// <returns>The direction.</returns>
    public static DeathHitDirection HitDirection(Vector3D impact, Vector3D origin, double heading)
    {
        (double x, double y) = Local(Flat(impact.X - origin.X, impact.Y - origin.Y), heading);
        (x, y) = (-x, -y);
        if (Math.Abs(x) > Math.Abs(y))
        {
            return x <= 0 ? DeathHitDirection.Behind : DeathHitDirection.Front;
        }

        return y > 0 ? DeathHitDirection.Right : DeathHitDirection.Left;
    }

    /// <summary>Where a velocity goes relative to a heading (<c>ConvertVelocityToMoveDirection</c>).</summary>
    /// <param name="velocity">The velocity.</param>
    /// <param name="heading">The character's heading in radians.</param>
    /// <returns>The direction.</returns>
    public static DeathMoveDirection MoveDirection(Vector3D velocity, double heading)
    {
        if ((velocity.X * velocity.X) + (velocity.Y * velocity.Y) + (velocity.Z * velocity.Z) <= NearlyZeroSquared)
        {
            return DeathMoveDirection.None;
        }

        (double x, double y) = Local((velocity.X, velocity.Y), heading);
        if (Math.Abs(x) > Math.Abs(y))
        {
            return x > 0 ? DeathMoveDirection.Forward : DeathMoveDirection.Backward;
        }

        return y > 0 ? DeathMoveDirection.Right : DeathMoveDirection.Left;
    }

    // Each criterion in the game's order; a missed criterion fails only when it is required.
    private static bool Matches(DeathCriteria criteria, IReadOnlyList<DeathCriterion> required, Facts facts, out int score)
    {
        int scored = 0;
        bool matches = Score(criteria.Stances.Contains(facts.Stance), DeathCriterion.Stance)
            && Score(criteria.LocoModes.Contains(facts.Locomotion), DeathCriterion.LocoMode)
            && Score(criteria.MinDamage > 0 && facts.Damage >= criteria.MinDamage, DeathCriterion.MinDamage)
            && Score(criteria.MoveDirections.Contains(DeathMoveDirection.Any) || criteria.MoveDirections.Contains(facts.Move), DeathCriterion.MoveDirection)
            && Score(criteria.HitDirections.Contains(DeathHitDirection.Any) || criteria.HitDirections.Contains(facts.Hit), DeathCriterion.HitDirection)
            && Score(facts.Bone is { } bone && criteria.BoneNames.Contains(bone), DeathCriterion.BodyLocation)
            && Score(facts.Causer is { } causer && criteria.WeaponTags.Any(tag => TagMatches(causer, tag)), DeathCriterion.WeaponTag)
            && Score(facts.DamageTypes.Any(type => criteria.DamageTypes.Any(tag => TagMatches(type, tag))), DeathCriterion.DamageType);
        score = scored;
        return matches;

        bool Score(bool matched, DeathCriterion criterion)
        {
            scored += matched ? 1 : 0;
            return matched || !required.Contains(criterion);
        }
    }

    // A tag matches another when it is the same tag or one of its children.
    private static bool TagMatches(string tag, string other) =>
        tag == other || (tag.Length > other.Length && tag.StartsWith(other, StringComparison.Ordinal) && tag[other.Length] == '.');

    private static (double X, double Y) Flat(double x, double y)
    {
        double length = Math.Sqrt((x * x) + (y * y));
        return length < DirectionTolerance ? (0, 0) : (x / length, y / length);
    }

    // A horizontal world vector in the frame of a heading: x ahead, y to the right.
    private static (double X, double Y) Local((double X, double Y) vector, double heading) =>
        ((vector.X * Math.Cos(heading)) + (vector.Y * Math.Sin(heading)), (vector.Y * Math.Cos(heading)) - (vector.X * Math.Sin(heading)));

    private readonly record struct Facts(
        CharacterStance Stance,
        LocoMode Locomotion,
        double Damage,
        DeathMoveDirection Move,
        DeathHitDirection Hit,
        string? Bone,
        string? Causer,
        IReadOnlyList<string> DamageTypes);
}
