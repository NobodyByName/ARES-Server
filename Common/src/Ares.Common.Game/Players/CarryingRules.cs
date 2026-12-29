using System.Collections.Frozen;

namespace Ares.Common.Game.Players;

/// <summary>
/// The rules of the objects raiders carry in their hands that the game files do not hold, loaded from <c>carrying.json</c>.
/// </summary>
/// <param name="LettingGoSeconds">How long an object stays in the hands of a raider who puts it down, in seconds.</param>
/// <param name="CullDistance">Distance within which players see an object, in centimetres.</param>
/// <param name="LeftOut">Names of the Blueprints that no raid spawns, whatever the case of their letters.</param>
/// <param name="DepotsRefill">Whether a supply depot takes another field crate, and gives loot for it, after its first.</param>
public sealed record CarryingRules(double LettingGoSeconds, double CullDistance, FrozenSet<string> LeftOut, bool DepotsRefill = true)
{
    /// <summary>Whether raids spawn the objects of a class.</summary>
    /// <param name="classPath">Path of the class (<c>/Game/Folder/Name.Name_C</c>).</param>
    /// <returns>False when the operator left its Blueprint out.</returns>
    public bool Spawns(string classPath) => !LeftOut.Contains(NameOf(classPath));

    /// <summary>The name operators know a class by: its Blueprint's.</summary>
    /// <param name="classPath">Path of the class.</param>
    /// <returns>The name.</returns>
    public static string NameOf(string classPath)
    {
        ArgumentNullException.ThrowIfNull(classPath);
        string name = classPath[(classPath.LastIndexOf('.') + 1)..];
        return name.EndsWith("_C", StringComparison.Ordinal) ? name[..^2] : name;
    }
}
