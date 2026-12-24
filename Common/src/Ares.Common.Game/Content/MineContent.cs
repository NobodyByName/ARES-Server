using System.Text.Json.Serialization;
using Ares.Common.Game.Players;

namespace Ares.Common.Game.Content;

/// <summary><c>mines.json</c> (see <see cref="MineRules"/>).</summary>
internal sealed record MineDocument(
    [property: JsonPropertyName("most")] int Most,
    [property: JsonPropertyName("cullDistance")] double CullDistance,
    [property: JsonPropertyName("jumpSlowing")] double JumpSlowing,
    [property: JsonPropertyName("pushesThroughWalls")] bool PushesThroughWalls);

/// <summary>Turns <c>mines.json</c> into the rules of the mines raiders put down, refusing values out of range.</summary>
internal static class MineContent
{
    /// <summary>Checks the file: at least one mine, a positive distance and a slowing that is not negative.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static MineRules Rules(MineDocument document, Func<string, AresContentException> invalid)
    {
        if (document.Most < 1)
        {
            throw invalid("most must be at least 1");
        }

        if (!(document.CullDistance > 0) || !double.IsFinite(document.CullDistance))
        {
            throw invalid("cullDistance must be a finite positive distance");
        }

        return document.JumpSlowing >= 0 && double.IsFinite(document.JumpSlowing)
            ? new MineRules(document.Most, document.CullDistance, document.JumpSlowing, document.PushesThroughWalls)
            : throw invalid("jumpSlowing must be a finite number from 0 up");
    }
}
