using System.Text.Json.Serialization;
using Ares.Common.Game.Players;

namespace Ares.Common.Game.Content;

/// <summary><c>augment-skills.json</c> (see <see cref="AugmentSkillRules"/>).</summary>
internal sealed record AugmentSkillDocument(
    [property: JsonPropertyName("antiTickDetachDelaySeconds")] double? AntiTickDetachDelaySeconds,
    [property: JsonPropertyName("emergencyAdrenalineStamina")] double? EmergencyAdrenalineStamina,
    [property: JsonPropertyName("emergencySmoke")] EmergencySmokeDocument? EmergencySmoke,
    [property: JsonPropertyName("revivalTopUp")] RevivalTopUpDocument? RevivalTopUp);

internal sealed record EmergencySmokeDocument(
    [property: JsonPropertyName("cooldownSeconds")] double? CooldownSeconds,
    [property: JsonPropertyName("durationSeconds")] double? DurationSeconds,
    [property: JsonPropertyName("radius")] double? Radius);

internal sealed record RevivalTopUpDocument(
    [property: JsonPropertyName("health")] double? Health,
    [property: JsonPropertyName("durationSeconds")] double? DurationSeconds,
    [property: JsonPropertyName("radius")] double? Radius);

/// <summary>Turns <c>augment-skills.json</c> into <see cref="AugmentSkillRules"/>.</summary>
internal static class AugmentSkillContent
{
    public static AugmentSkillRules Rules(AugmentSkillDocument document, Func<string, AresContentException> invalid)
    {
        double detachDelay = Positive("antiTickDetachDelaySeconds", document.AntiTickDetachDelaySeconds, invalid);
        double adrenalineStamina = Positive("emergencyAdrenalineStamina", document.EmergencyAdrenalineStamina, invalid);
        EmergencySmokeDocument smoke = document.EmergencySmoke ?? throw invalid("emergencySmoke: missing");
        RevivalTopUpDocument topUp = document.RevivalTopUp ?? throw invalid("revivalTopUp: missing");
        return new AugmentSkillRules(
            detachDelay,
            adrenalineStamina,
            new EmergencySmokeRules(
                Positive("emergencySmoke.cooldownSeconds", smoke.CooldownSeconds, invalid),
                Positive("emergencySmoke.durationSeconds", smoke.DurationSeconds, invalid),
                Positive("emergencySmoke.radius", smoke.Radius, invalid)),
            new RevivalTopUpRules(
                Positive("revivalTopUp.health", topUp.Health, invalid),
                Positive("revivalTopUp.durationSeconds", topUp.DurationSeconds, invalid),
                Positive("revivalTopUp.radius", topUp.Radius, invalid)));
    }

    private static double Positive(string name, double? value, Func<string, AresContentException> invalid) =>
        value is { } number && double.IsFinite(number) && number > 0
            ? number
            : throw invalid($"{name}: must be a positive number");
}
