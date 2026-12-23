using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game;

namespace Ares.GameDataExtract.Items;

/// <summary>What a shield multiplies its wearer's speeds by.</summary>
/// <param name="Run">The factor of the run speed.</param>
/// <param name="Sprint">The factor of the sprint speed.</param>
internal readonly record struct ShieldSpeeds(double Run, double Sprint)
{
    /// <summary>A shield that does not slow its wearer.</summary>
    public static ShieldSpeeds Unchanged { get; } = new(1, 1);
}

/// <summary>
/// Reads the speed effects of a shield class from its quality set (<c>UArmorQualitySet</c>): a list of effect classes, each
/// with the magnitudes of its set-by-caller tags by quality level. Shields come in one quality, whose magnitude is the first.
/// </summary>
internal static class ShieldSpeedReader
{
    private const string QualitySetMember = "ArmorQualitySet";
    private const string EffectsMember = "GameplayEffects";
    private const string EffectClassMember = "EffectClass";
    private const string ModifiersMember = "Modifiers";
    private const string LevelsMember = "Modifier";

    /// <summary>The speed effects of the shield class <paramref name="type"/>, whose class defaults are <paramref name="values"/>.</summary>
    /// <exception cref="InvalidDataException">The quality set cannot be resolved, or it has an effect of another kind.</exception>
    public static ShieldSpeeds Read(ItemSources sources, ItemClasses classes, ItemClass type, PropertyBag values)
    {
        if (values.Get(QualitySetMember, new ObjectReference(0)) is not { IsNull: false } stored)
        {
            return ShieldSpeeds.Unchanged;
        }

        ExportRef set = sources.Packages.Reference(type.DefaultObject.Package, stored.Value)
            ?? throw new InvalidDataException($"{type.Path}: its {QualitySetMember} cannot be resolved");
        ItemClass quality = classes.Get(set.Path);
        CookedPackage package = quality.DefaultObject.Package;
        return Speeds(quality.Path, classes.Defaults(quality).Get<object[]>(EffectsMember, []).Cast<PropertyBag>()
            .Select(effect => (EffectClass(sources.Packages, package, effect), Magnitude(quality.Path, effect))));
    }

    /// <summary>The speeds a quality set's effects make.</summary>
    /// <param name="qualitySet">The quality set's class path, for the error message.</param>
    /// <param name="effects">The class path and the magnitude of every effect.</param>
    /// <exception cref="InvalidDataException">An effect changes something else, or two change the same speed.</exception>
    internal static ShieldSpeeds Speeds(string qualitySet, IEnumerable<(string? EffectClass, double Magnitude)> effects)
    {
        Dictionary<string, double> found = new(StringComparer.Ordinal);
        foreach ((string? effectClass, double magnitude) in effects)
        {
            if (effectClass is not (GameNames.ShieldSpeedEffects.Run or GameNames.ShieldSpeedEffects.Sprint) || !found.TryAdd(effectClass, magnitude))
            {
                throw new InvalidDataException($"{qualitySet}: unexpected effect {effectClass ?? "of no script class"}");
            }
        }

        return new ShieldSpeeds(found.GetValueOrDefault(GameNames.ShieldSpeedEffects.Run, 1), found.GetValueOrDefault(GameNames.ShieldSpeedEffects.Sprint, 1));
    }

    /// <summary>The first level's magnitude of an effect with one set-by-caller tag.</summary>
    /// <exception cref="InvalidDataException">The effect does not hold one tag with a magnitude.</exception>
    internal static double Magnitude(string qualitySet, PropertyBag effect) =>
        effect.Get<object[]>(ModifiersMember, []) is [PropertyBag modifier] && modifier.Get<object[]>(LevelsMember, []) is [{ } first, ..]
            ? first switch
            {
                double value => value,
                float value => value,
                _ => throw new InvalidDataException($"{qualitySet}: a magnitude is a {first.GetType().Name}, not a number"),
            }
            : throw new InvalidDataException($"{qualitySet}: an effect does not have one magnitude");

    // The script class path of an effect.
    private static string? EffectClass(PackageCache packages, CookedPackage package, PropertyBag effect)
    {
        int value = effect.Get(EffectClassMember, new ObjectReference(0)).Value;
        return package.IsImportReference(value) && package.Header.Imports[-value - 1] is { Kind: PackageObjectKind.ScriptImport } import
            ? packages.ScriptPath(import)
            : null;
    }
}
