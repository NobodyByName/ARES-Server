using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// A flock of birds a map places (<c>BP_AmbientBirds_…</c>). Clients draw the birds and let them fly away and come back; the
/// server only says whether someone is near.
/// </summary>
/// <param name="Cell">Level that places it.</param>
/// <param name="DataLayer">Name of the data layer it is in, or null when every raid on the map has it.</param>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Location">Its middle, in centimetres.</param>
/// <param name="TriggerRadius">How near a raider scares it, in centimetres.</param>
public sealed record BirdFlock(string Cell, string? DataLayer, string Actor, Vector3D Location, double TriggerRadius);

/// <summary>The Blueprints of the flocks and the members the tables read.</summary>
public static class BirdFlockClasses
{
    private const string Folder = "/Game/Pioneer/Effects/Blueprints/Animals/";

    /// <summary>Packages of the flocks' Blueprints.</summary>
    public static IReadOnlyList<string> Flocks { get; } =
    [
        $"{Folder}BP_AmbientBirds_Chaffinch",
        $"{Folder}BP_AmbientBirds_Chaffinch_Line",
        $"{Folder}BP_AmbientBirds_Crow_01",
        $"{Folder}BP_AmbientBirds_Seagull",
    ];

    /// <summary>
    /// Class whose replication layout every flock uses: each Blueprint has the same replicated member at the same place, or
    /// derives from this one.
    /// </summary>
    public const string LayoutClass = ClassPaths.BpAmbientBirdsChaffinchC;

    /// <summary>The component that is a flock's middle.</summary>
    public const string Root = "DefaultSceneRoot";

    /// <summary>The Blueprints' <c>TriggerRadius</c>, in centimetres.</summary>
    public const string TriggerRadius = "TriggerRadius";
}
