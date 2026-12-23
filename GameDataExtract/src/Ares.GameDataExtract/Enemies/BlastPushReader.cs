using Ares.Common.GameData;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Physics;

namespace Ares.GameDataExtract.Enemies;

/// <summary>Reads how the abilities of ARCs push characters. Values no object stores take those of the ability scripts.</summary>
internal static class BlastPushReader
{
    // Someone half hidden counts as further away, up to twice as far, so the last strength of a curve has to hold up to there.
    private const double Furthest = 2;

    /// <summary>The strength <paramref name="member"/> of <paramref name="values"/> holds.</summary>
    /// <exception cref="InvalidDataException">It holds no strength.</exception>
    public static ForceMagnitude Strength(PropertyBag values, string member, ForceMagnitude otherwise) => values.Get<object?>(member, null) switch
    {
        null => otherwise,
        byte value => (ForceMagnitude)value,
        string name when Enum.TryParse(name[(name.LastIndexOf(':') + 1)..], out ForceMagnitude value) => value,
        { } other => throw new InvalidDataException($"{member} holds {other}"),
    };

    /// <summary>The push of an explode service's settings, which weakens evenly over a share of the blast's radius; null when it has none.</summary>
    public static BlastPush? Explosion(PropertyBag settings, double radius) => settings.Get("bCausePlayerKnockback", false)
        ? BlastPush.Even(radius * ArcDamageModelReader.Number(settings, "KnockbackRadiusFraction", 0.75),
            Strength(settings, "MaximumPlayerKnockbackAmount", ForceMagnitude.VeryHeavy), Strength(settings, "MinimumPlayerKnockbackAmount", ForceMagnitude.Small))
        : null;

    /// <summary>The push of a shockwave, of one strength or by distance; null for one that does not move characters.</summary>
    public static BlastPush? Shockwave(PropertyBag wave, double radius)
    {
        if (ArcDamageModelReader.Number(wave, "LaunchCharactersForce", 0) <= 0)
        {
            return null;
        }

        return wave.Get("bUseNormalizedDistanceToForceCurve", false)
            ? Curve(wave, "NormalizedDistanceToForceCurve", radius)
            : new BlastPush(radius, [new BlastPushStep(Furthest, Strength(wave, "ShockwaveForceMagnitude", ForceMagnitude.Medium))]);
    }

    /// <summary>The push of the curve <paramref name="member"/>: each entry holds from its distance up to the next one's.</summary>
    /// <exception cref="InvalidDataException">The curve has no entries, or two for the same distance.</exception>
    public static BlastPush Curve(PropertyBag values, string member, double radius)
    {
        if (values.Get<PropertyBag?>(member, null) is not { } curve)
        {
            return new BlastPush(radius, [new BlastPushStep(Furthest, ForceMagnitude.Medium)]);
        }

        // A block leaves zeros out: the entry without a distance is the one that starts at the middle.
        (double From, ForceMagnitude Strength)[] entries =
        [
            .. curve.Get<object[]>("Entries", []).Cast<PropertyBag>()
                .Select(entry => (From: ArcDamageModelReader.Number(entry, "Value", 0), Strength(entry, "Magnitude", ForceMagnitude.VerySmall)))
                .OrderBy(entry => entry.From),
        ];
        if (entries.Length == 0 || entries.DistinctBy(entry => entry.From).Count() < entries.Length)
        {
            throw new InvalidDataException($"{member} holds {entries.Length} strengths, from {string.Join(", ", entries.Select(entry => entry.From))}");
        }

        return new BlastPush(radius, [.. entries.Select((entry, index) => new BlastPushStep(index + 1 < entries.Length ? entries[index + 1].From : Furthest, entry.Strength))]);
    }

    /// <summary>The push of a jump's landing, each strength up to its distance on the level.</summary>
    /// <exception cref="InvalidDataException">The object stores no strengths, or one without a distance.</exception>
    public static BlastPush Landing(PropertyBag ability, double radius)
    {
        const string Member = "NormalizedMaxDistanceToKnockbackForce";
        BlastPushStep[] steps = ability.Get<object[]?>(Member, null) is { } stored
            ? [.. stored.Cast<PropertyBag>().Select(step => new BlastPushStep(ArcDamageModelReader.Number(step, "Distance", 0), Strength(step, "Magnitude", ForceMagnitude.VerySmall)))
                .OrderBy(step => step.UpTo)]
            : [new BlastPushStep(0.2, ForceMagnitude.VeryHeavy), new BlastPushStep(1, ForceMagnitude.VerySmall)];
        return steps.Length > 0 && steps[0].UpTo > 0
            ? new BlastPush(radius, steps) { Level = true }
            : throw new InvalidDataException($"{Member} holds {steps.Length} strengths, or one without a distance");
    }
}
