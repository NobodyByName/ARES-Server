namespace Ares.Common.Game.Loot;

/// <summary>
/// The loot container classes ARES does not serve yet. The game data lists every container class that decodes; a server
/// spawns and serves only the others.
/// </summary>
public static class LootContainerSupport
{
    /// <summary>Container classes ARES cannot serve yet, by class path, with what they need.</summary>
    public static IReadOnlyDictionary<string, string> Unsupported { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["/Game/Pioneer/Environment/Props/Commercial/Planters/BP_SalvageContainer_Shrub_03_H.BP_SalvageContainer_Shrub_03_H_C"] = "Blueprint graph (BeginPlay, construction script, event graph); root mesh with its own transform; acquisition method AutoFill; prompt on a proxy component; instant loot",
        ["/Game/Pioneer/Environment/South/VolcanicRed/Meshes/Cliff_XL_01/BP_SalvageContainer_VolcanicRock_Temp.BP_SalvageContainer_VolcanicRock_Temp_C"] = "acquisition method AutoFill; instant loot",
    };

    /// <summary>Whether ARES serves the container class at <paramref name="classPath"/>.</summary>
    public static bool IsSupported(string classPath) => !Unsupported.ContainsKey(classPath);
}
