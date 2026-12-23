using System.Collections.Frozen;
using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary><c>arc-damage.json</c> (see <see cref="ArcDamageRules"/>).</summary>
internal sealed record ArcDamageDocument(
    [property: JsonPropertyName("resistances")] ResistanceGroupsDocument<ArcResistancesDocument> Resistances,
    [property: JsonPropertyName("explosive")] ArcExplosiveDocument Explosive,
    [property: JsonPropertyName("propagation")] ResistanceGroupsDocument<ArcPropagationDocument> Propagation,
    [property: JsonPropertyName("preferParentPropagation")] ArcPropagationDocument PreferParentPropagation,
    [property: JsonPropertyName("ineffectiveShare")] double IneffectiveShare,
    [property: JsonPropertyName("maxFalloff")] double MaxFalloff,
    [property: JsonPropertyName("largeArcBlastShare")] double LargeArcBlastShare,
    [property: JsonPropertyName("meleeFrameShare")] double MeleeFrameShare);

/// <summary>A value for each resistance group.</summary>
internal sealed record ResistanceGroupsDocument<T>(
    [property: JsonPropertyName("normal")] T Normal,
    [property: JsonPropertyName("armor")] T Armor,
    [property: JsonPropertyName("sturdy")] T Sturdy,
    [property: JsonPropertyName("weak")] T Weak,
    [property: JsonPropertyName("critical")] T Critical,
    [property: JsonPropertyName("fragile")] T Fragile)
{
    /// <summary>Each group with its value.</summary>
    public IEnumerable<(ArcResistanceGroup Group, T Value)> All =>
    [
        (ArcResistanceGroup.Normal, Normal),
        (ArcResistanceGroup.Armor, Armor),
        (ArcResistanceGroup.Sturdy, Sturdy),
        (ArcResistanceGroup.WeakPoint, Weak),
        (ArcResistanceGroup.Critical, Critical),
        (ArcResistanceGroup.Fragile, Fragile),
    ];
}

/// <summary>A resistance group's resistances (see <see cref="ArcResistances"/>).</summary>
internal sealed record ArcResistancesDocument(
    [property: JsonPropertyName("physical")] double Physical,
    [property: JsonPropertyName("fire")] double Fire,
    [property: JsonPropertyName("electric")] double Electric,
    [property: JsonPropertyName("melee")] double Melee);

/// <summary>The explosive resistance curve (see <see cref="ArcDamageRules.Resistance"/>).</summary>
internal sealed record ArcExplosiveDocument(
    [property: JsonPropertyName("factor")] double Factor,
    [property: JsonPropertyName("scale")] double Scale);

/// <summary>Propagation shares (see <see cref="ArcPropagation"/>).</summary>
internal sealed record ArcPropagationDocument(
    [property: JsonPropertyName("frame")] double Frame,
    [property: JsonPropertyName("parent")] double Parent);

/// <summary>The <c>damage</c> of an ARC's file (see <see cref="ArcDamageProfile"/>).</summary>
internal sealed record ArcDamageProfileDocument(
    [property: JsonPropertyName("collisionDamage")] ArcCollisionDamageDocument CollisionDamage,
    [property: JsonPropertyName("stuckSelfDestructSeconds")] double StuckSelfDestructSeconds,
    [property: JsonPropertyName("upsideDownSelfDestructSeconds")] double UpsideDownSelfDestructSeconds);

/// <summary>Frame damage of each collision class.</summary>
internal sealed record ArcCollisionDamageDocument(
    [property: JsonPropertyName("verySmall")] double VerySmall,
    [property: JsonPropertyName("small")] double Small,
    [property: JsonPropertyName("medium")] double Medium,
    [property: JsonPropertyName("heavy")] double Heavy,
    [property: JsonPropertyName("veryHeavy")] double VeryHeavy);

/// <summary>Turns <c>arc-damage.json</c> and the <c>damage</c> of each ARC's file into damage rules, refusing values out of range.</summary>
internal static class ArcDamageContent
{
    /// <summary>Checks the rules every ARC shares: finite values in range.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static ArcDamageRules Rules(ArcDamageDocument document, Func<string, AresContentException> invalid)
    {
        Dictionary<ArcResistanceGroup, ArcResistances> resistances = [];
        foreach ((ArcResistanceGroup group, ArcResistancesDocument? row) in document.Resistances.All)
        {
            ArcResistancesDocument value = row ?? throw invalid($"resistances: {Name(group)} is null");
            if (new[] { value.Physical, value.Fire, value.Electric, value.Melee }.Any(resistance => !double.IsFinite(resistance) || resistance > 1))
            {
                throw invalid($"resistances: {Name(group)} needs finite resistances of at most 1");
            }

            resistances[group] = new ArcResistances(value.Physical, value.Fire, value.Electric, value.Melee);
        }

        Dictionary<ArcResistanceGroup, ArcPropagation> propagation = [];
        foreach ((ArcResistanceGroup group, ArcPropagationDocument? row) in document.Propagation.All)
        {
            propagation[group] = Propagation(row, $"propagation: {Name(group)}", invalid);
        }

        ArcExplosiveDocument explosive = document.Explosive;
        if (!double.IsFinite(explosive.Factor) || !double.IsFinite(explosive.Scale))
        {
            throw invalid("explosive: factor and scale must be finite");
        }

        if (document.IneffectiveShare is not (>= 0 and <= 1) || !(document.MaxFalloff > 0) || !double.IsFinite(document.MaxFalloff))
        {
            throw invalid("ineffectiveShare must be from 0 to 1 and maxFalloff finite and positive");
        }

        if (document.LargeArcBlastShare is not (>= 0 and <= 1))
        {
            throw invalid("largeArcBlastShare must be from 0 to 1");
        }

        if (document.MeleeFrameShare is not (>= 0 and <= 1))
        {
            throw invalid("meleeFrameShare must be from 0 to 1");
        }

        return new ArcDamageRules(resistances.ToFrozenDictionary(), propagation.ToFrozenDictionary(),
            Propagation(document.PreferParentPropagation, "preferParentPropagation", invalid), explosive.Factor, explosive.Scale, document.IneffectiveShare,
            document.MaxFalloff, document.LargeArcBlastShare, document.MeleeFrameShare);
    }

    /// <summary>Checks an ARC's damage profile: finite collision damage of zero or more, positive self-destruct times.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its damage block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcDamageProfile Profile(string name, ArcDamageProfileDocument row, Func<string, AresContentException> invalid)
    {
        (double verySmall, double small, double medium, double heavy, double veryHeavy) = row.CollisionDamage;
        (ArcCollisionType Type, double Damage)[] damage =
        [
            (ArcCollisionType.VerySmall, verySmall),
            (ArcCollisionType.Small, small),
            (ArcCollisionType.Medium, medium),
            (ArcCollisionType.Heavy, heavy),
            (ArcCollisionType.VeryHeavy, veryHeavy),
        ];
        return damage.Any(pair => pair.Damage < 0 || !double.IsFinite(pair.Damage))
            || !(row.StuckSelfDestructSeconds > 0) || !double.IsFinite(row.StuckSelfDestructSeconds)
            || !(row.UpsideDownSelfDestructSeconds > 0) || !double.IsFinite(row.UpsideDownSelfDestructSeconds)
            ? throw invalid($"{name} damage needs finite collision damage of zero or more and positive finite self-destruct times")
            : new ArcDamageProfile(damage.ToFrozenDictionary(pair => pair.Type, pair => pair.Damage), row.StuckSelfDestructSeconds, row.UpsideDownSelfDestructSeconds);
    }

    private static ArcPropagation Propagation(ArcPropagationDocument? row, string where, Func<string, AresContentException> invalid)
    {
        ArcPropagationDocument value = row ?? throw invalid($"{where} is null");
        return value.Frame is >= 0 and <= 1 && value.Parent is >= 0 and <= 1
            ? new ArcPropagation(value.Frame, value.Parent)
            : throw invalid($"{where} needs frame and parent shares from 0 to 1");
    }

    private static string Name(ArcResistanceGroup group) => group switch
    {
        ArcResistanceGroup.Normal => "normal",
        ArcResistanceGroup.Armor => "armor",
        ArcResistanceGroup.Sturdy => "sturdy",
        ArcResistanceGroup.WeakPoint => "weak",
        ArcResistanceGroup.Critical => "critical",
        _ => "fragile",
    };
}
