namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Where an item can be put down: its reach (<c>UDeployableItem</c>) and the members of its placement strategy
/// (<c>UDeployableItemDefaultPlacementStrategy</c>).
/// </summary>
/// <param name="Range">Farthest the place may be from the eyes, level and up or down, in centimetres (<c>DeployRange</c>).</param>
/// <param name="AlignToSurface">Whether the object stands square on the surface rather than upright (<c>bAlignToSurface</c>).</param>
/// <param name="AlignWithAim">Whether the object faces where the raider aims (<c>bAlignForwardWithCamera</c>).</param>
/// <param name="LevelOnly">Whether steep surfaces are refused (<c>bLevelSurfacesOnly</c>).</param>
/// <param name="MostSlope">Steepest surface that counts as level, in degrees (<c>LevelSurfaceMaxAngleDegrees</c>).</param>
/// <param name="GroundTrace">How far below the end of the reach a floor is looked for, in centimetres; 0 for not at all (<c>GroundTraceDistance</c>).</param>
/// <param name="SurfaceOffset">Distance of the object from the surface, in centimetres (<c>SurfaceOffset</c>).</param>
public sealed record DeployPlacementRules(
    double Range,
    bool AlignToSurface = false,
    bool AlignWithAim = false,
    bool LevelOnly = true,
    double MostSlope = 45,
    double GroundTrace = 0,
    double SurfaceOffset = 0)
{
    /// <summary>How much farther away the place may be at the end of a hold than at its start, in centimetres (<c>WhileDeployingLeewayRange</c>).</summary>
    public const double WhileDeployingLeeway = 100;

    /// <summary>How near a place may be to a character's body, in centimetres.</summary>
    public const double CharacterClearance = 30;
}
