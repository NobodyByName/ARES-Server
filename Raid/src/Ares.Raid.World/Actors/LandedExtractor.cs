using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>A hatch of an extractor of the raid.</summary>
/// <param name="Extractor">Index of the extractor, in the order they come down.</param>
/// <param name="Hatch">Index of the hatch, that of its rocket.</param>
public readonly record struct ExtractorTarget(int Extractor, int Hatch);

/// <summary>A raider started to breach an extractor, which calls ARCs for them.</summary>
/// <param name="Extractor">Index of the extractor.</param>
/// <param name="Player">User id of the raider.</param>
/// <param name="Group">Groups it has called before.</param>
/// <param name="EnemyTable">Name of the enemy group table the ARCs come from, or null once it has called every group it can.</param>
public readonly record struct ExtractorCall(int Extractor, long Player, int Group, string? EnemyTable);

/// <summary>A hatch of an extractor as every client sees it.</summary>
/// <param name="State">State of its search interaction.</param>
/// <param name="HoldStartsAt">Server world time the hold of whoever searches it starts, or null while nobody does.</param>
/// <param name="KeptSeconds">Seconds of the breach done before.</param>
/// <param name="OpenedAt">Server world time it was breached, or null before.</param>
/// <param name="Sound">The sound its container makes.</param>
/// <param name="Volume">The volume of that sound.</param>
public readonly record struct ExtractorHatchView(
    CurrentInteractionState State,
    double? HoldStartsAt,
    double KeptSeconds,
    double? OpenedAt,
    ItemContainerSoundState Sound,
    double Volume);

/// <summary>An extractor of the raid at one moment; a change makes a new one.</summary>
/// <param name="Index">Its index, in the order they come down.</param>
/// <param name="Location">Where it stands once it is down.</param>
/// <param name="Yaw">Its heading there, in degrees.</param>
/// <param name="DescendsAt">Server world time it starts to come down.</param>
/// <param name="State">What it is doing.</param>
/// <param name="WorkingSince">
/// Server world time it would have started to work at had nobody interrupted it, or null before it is down: the time it stood
/// still is left out.
/// </param>
/// <param name="WorkingSeconds">Seconds it works for when nobody disturbs it.</param>
/// <param name="Launches">For each rocket: the server world time it launched, <see cref="Preparing"/> shortly before, or zero.</param>
/// <param name="Disabled">For each rocket, whether raiders disabled it.</param>
/// <param name="Exposed">For each rocket, whether its hatch is open to a breach or breached.</param>
/// <param name="Hatches">The rockets' hatches.</param>
public sealed record LandedExtractor(
    int Index,
    Vector3D Location,
    double Yaw,
    double DescendsAt,
    LandedExtractorState State,
    double? WorkingSince,
    double WorkingSeconds,
    IReadOnlyList<double> Launches,
    IReadOnlyList<bool> Disabled,
    IReadOnlyList<bool> Exposed,
    IReadOnlyList<ExtractorHatchView> Hatches)
{
    /// <summary>What a rocket that gets ready has for its launch time.</summary>
    public const double Preparing = -1;

    /// <summary>Its rotation once it is down.</summary>
    public Rotator Rotation => new(0, Yaw, 0);

    /// <summary>Whether it is still on its way down.</summary>
    public bool Descending => State is LandedExtractorState.Landing or LandedExtractorState.NearLanding;

    /// <summary>Where something of the extractor is.</summary>
    /// <param name="offset">Its place relative to the extractor.</param>
    /// <returns>Its place in the world once the extractor is down.</returns>
    public Vector3D Place(Vector3D offset)
    {
        Vector3D turned = Rotation.Rotate(offset);
        return new Vector3D(Location.X + turned.X, Location.Y + turned.Y, Location.Z + turned.Z);
    }
}
