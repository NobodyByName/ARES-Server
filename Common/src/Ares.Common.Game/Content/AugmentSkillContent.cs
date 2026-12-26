using System.Text.Json.Serialization;
using Ares.Common.Game.Players;

namespace Ares.Common.Game.Content;

/// <summary><c>augment-skills.json</c> (see <see cref="AugmentSkillRules"/>).</summary>
internal sealed record AugmentSkillDocument(
    [property: JsonPropertyName("antiTickDetachDelaySeconds")] double? AntiTickDetachDelaySeconds,
    [property: JsonPropertyName("emergencyAdrenalineStamina")] double? EmergencyAdrenalineStamina);

/// <summary>Turns <c>augment-skills.json</c> into <see cref="AugmentSkillRules"/>.</summary>
internal static class AugmentSkillContent
{
    public static AugmentSkillRules Rules(AugmentSkillDocument document, Func<string, AresContentException> invalid)
    {
        double detachDelay = Positive("antiTickDetachDelaySeconds", document.AntiTickDetachDelaySeconds, invalid);
        double adrenalineStamina = Positive("emergencyAdrenalineStamina", document.EmergencyAdrenalineStamina, invalid);
        return new AugmentSkillRules(detachDelay, adrenalineStamina);
    }

    private static double Positive(string name, double? value, Func<string, AresContentException> invalid) =>
        value is { } number && double.IsFinite(number) && number > 0
            ? number
            : throw invalid($"{name}: must be a positive number");
}
