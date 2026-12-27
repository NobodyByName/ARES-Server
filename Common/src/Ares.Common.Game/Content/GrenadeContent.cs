using System.Text.Json.Serialization;
using Ares.Common.Game.Players;

namespace Ares.Common.Game.Content;

/// <summary><c>grenades.json</c> (see <see cref="GrenadeRules"/>).</summary>
internal sealed record GrenadeDocument(
    [property: JsonPropertyName("cullDistance")] double CullDistance,
    [property: JsonPropertyName("radius")] double Radius,
    [property: JsonPropertyName("bounciness")] double Bounciness,
    [property: JsonPropertyName("friction")] double Friction,
    [property: JsonPropertyName("movementInterval")] double MovementInterval,
    [property: JsonPropertyName("upwardBoost")] double UpwardBoost,
    [property: JsonPropertyName("chargeSeconds")] double ChargeSeconds,
    [property: JsonPropertyName("shoulderRight")] double ShoulderRight,
    [property: JsonPropertyName("shoulderUp")] double ShoulderUp,
    [property: JsonPropertyName("shoulderForward")] double ShoulderForward);

/// <summary>Turns <c>grenades.json</c> into <see cref="GrenadeRules"/>, refusing values out of range.</summary>
internal static class GrenadeContent
{
    /// <summary>Validates and returns the grenade rules.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static GrenadeRules Rules(GrenadeDocument document, Func<string, AresContentException> invalid)
    {
        if (document.CullDistance is not > 0 || !double.IsFinite(document.CullDistance))
        {
            throw invalid("cullDistance must be a finite positive distance");
        }

        if (document.Radius is not > 0 || !double.IsFinite(document.Radius))
        {
            throw invalid("radius must be a finite positive number");
        }

        if (document.Bounciness is not (>= 0 and <= 1) || !double.IsFinite(document.Bounciness))
        {
            throw invalid("bounciness must be between 0 and 1");
        }

        if (document.Friction is not >= 0 || !double.IsFinite(document.Friction))
        {
            throw invalid("friction must be a finite number from 0 up");
        }

        if (document.MovementInterval is not > 0 || !double.IsFinite(document.MovementInterval))
        {
            throw invalid("movementInterval must be a finite positive number");
        }

        if (!double.IsFinite(document.UpwardBoost))
        {
            throw invalid("upwardBoost must be a finite number");
        }

        if (document.ChargeSeconds is not > 0 || !double.IsFinite(document.ChargeSeconds))
        {
            throw invalid("chargeSeconds must be a finite positive number");
        }

        if (!double.IsFinite(document.ShoulderRight) || !double.IsFinite(document.ShoulderUp) || !double.IsFinite(document.ShoulderForward))
        {
            throw invalid("shoulder offsets must be finite numbers");
        }

        return new GrenadeRules(
            document.CullDistance,
            document.Radius,
            document.Bounciness,
            document.Friction,
            document.MovementInterval,
            document.UpwardBoost,
            document.ChargeSeconds,
            document.ShoulderRight,
            document.ShoulderUp,
            document.ShoulderForward);
    }
}
