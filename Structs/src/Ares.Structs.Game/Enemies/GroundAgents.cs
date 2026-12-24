namespace Ares.Structs.Game.Enemies;

/// <summary>
/// The game's names for the body sizes that it builds ground navigation meshes for: a mesh keeps as far from walls and
/// ledges as a body of its size needs.
/// </summary>
public static class GroundAgents
{
    /// <summary>The smallest: small balls and crawlers.</summary>
    public const string ExtraSmall = "XS";

    /// <summary>Big balls.</summary>
    public const string Small = "S";

    /// <summary>As wide and high as a player.</summary>
    public const string Humanoid = "Humanoid";

    /// <summary>Six metres wide: the Leaper and the Bully.</summary>
    public const string Medium = "M";

    /// <summary>Eight metres wide: the Bastion and the Bombardier.</summary>
    public const string Large = "L";

    /// <summary>Thirty metres wide and eleven high: the Queen and the Matriarch.</summary>
    public const string Giant = "Harvester";
}
