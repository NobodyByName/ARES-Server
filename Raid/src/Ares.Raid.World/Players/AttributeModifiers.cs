using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// The changes lasting effects make to a character's attributes, combined per attribute as the game's attribute
/// aggregator does (<c>FAggregatorModChannel::EvaluateWithBase</c>).
/// </summary>
public sealed class AttributeModifiers
{
    private readonly Dictionary<string, Combined> _attributes = new(StringComparer.Ordinal);

    /// <summary>Combines modifiers.</summary>
    /// <param name="modifiers">The modifiers with their magnitudes. One that names no attribute changes nothing.</param>
    public AttributeModifiers(IEnumerable<(GameplayEffectModifier Modifier, double Magnitude)> modifiers)
    {
        ArgumentNullException.ThrowIfNull(modifiers);
        foreach ((GameplayEffectModifier modifier, double magnitude) in modifiers.Where(entry => entry.Modifier.Attribute.Length > 0))
        {
            Combined combined = _attributes.GetValueOrDefault(modifier.Attribute, Combined.None);
            _attributes[modifier.Attribute] = combined.With(modifier.Operation, magnitude);
        }
    }

    /// <summary>An attribute's current value.</summary>
    /// <param name="attribute">The attribute's name.</param>
    /// <param name="baseValue">Its base value.</param>
    /// <returns>The base value with the modifiers applied; the base value itself when none changes the attribute.</returns>
    public double Current(string attribute, double baseValue) => _attributes.TryGetValue(attribute, out Combined? combined) ? combined.Apply(baseValue) : baseValue;

    // The modifiers of one attribute. Factors of the same operation add up: two of 1.1 multiply by 1.2.
    private sealed record Combined(double? Replacement, double Added, double Multiplier, double Divisor, double Compound, double AddedLast)
    {
        public static readonly Combined None = new(null, 0, 1, 1, 1, 0);

        public Combined With(GameplayModifierOperation operation, double magnitude) => operation switch
        {
            GameplayModifierOperation.AddBase => this with { Added = Added + magnitude },
            GameplayModifierOperation.MultiplyAdditive => this with { Multiplier = Multiplier + magnitude - 1 },
            GameplayModifierOperation.DivideAdditive => this with { Divisor = Divisor + magnitude - 1 },
            GameplayModifierOperation.Override => this with { Replacement = Replacement ?? magnitude },
            GameplayModifierOperation.MultiplyCompound => this with { Compound = Compound * magnitude },
            GameplayModifierOperation.AddFinal => this with { AddedLast = AddedLast + magnitude },
            _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, null),
        };

        // A replacement is the result, whatever else there is. A divisor of zero divides by nothing, as in the game.
        public double Apply(double value) => Replacement ?? (((value + Added) * Multiplier / (Divisor == 0 ? 1 : Divisor) * Compound) + AddedLast);
    }
}
