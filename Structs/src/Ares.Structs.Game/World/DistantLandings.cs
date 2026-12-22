using System.Collections.Immutable;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// The actor a map places for the distant ARC activity of its raids (<c>ADistantArcActivityManager</c>): the big landings of
/// the last minutes, the lights that cross the sky and the smoke column on the horizon. The server only rolls the places and
/// says when the next landing starts; each client plays everything else about them.
/// </summary>
/// <param name="Cell">Package that places the actor: a World Partition cell's, or the map's for the persistent level.</param>
/// <param name="Actor">Actor name in its level.</param>
/// <param name="Location">World location of the actor, in centimetres.</param>
public sealed record DistantLandingsPlacement(string Cell, string Actor, Vector3D Location)
{
    /// <summary>The landings, in the order they come.</summary>
    public ImmutableArray<DistantLanding> Landings { get; init; } = [];

    /// <summary>Parts of the horizon the smoke column does not stand in, as shares of a turn.</summary>
    public ImmutableArray<HorizonRange> SmokeExclusions { get; init; } = [];
}

/// <summary>One landing of a map's distant ARC activity.</summary>
/// <param name="Offset">Centre of the places it can hit, from the actor's location, in centimetres.</param>
/// <param name="SecondsBeforeEnd">The raid time left at which it comes, in seconds.</param>
/// <param name="Radius">
/// Radius of the places around that centre, in centimetres; for a landing in front of the player, its distance.
/// </param>
/// <param name="InFrontOfPlayer">Each client shows it in front of its own player instead of at a place the server rolled.</param>
/// <param name="FallSeconds">Seconds its trail takes to reach the ground.</param>
public sealed record DistantLanding(Vector3D Offset, double SecondsBeforeEnd, double Radius, bool InFrontOfPlayer, double FallSeconds);

/// <summary>A part of the horizon, as shares of a turn from the world's X axis.</summary>
/// <param name="From">Where it starts.</param>
/// <param name="To">Where it ends.</param>
public readonly record struct HorizonRange(double From, double To);

/// <summary>The distant ARC activity actor and what the server needs to name and read it.</summary>
public static class DistantLandingClasses
{
    /// <summary>Blueprint class of the placed actor.</summary>
    public const string Blueprint = ClassPaths.BpDistantArcActivityManagerC;

    /// <summary>Name of the actor's root component.</summary>
    public const string RootComponent = "Root";

    /// <summary>Name (with its prefix) of the engine's random stream struct, which the actor stores before the smoke column's members.</summary>
    public const string RandomStreamName = "FRandomStream";

    /// <summary>That struct's chain.</summary>
    public static StructSchema RandomStream { get; } = new("RandomStream",
    [
        new PropertyField("InitialSeed", PropertyType.Int32),
        new PropertyField("Seed", PropertyType.Int32),
    ]);

    /// <summary>Script member holding the landings (<c>FDistantArcImpactEffectData</c>).</summary>
    public const string LandingsMember = "ImpactEffectData";

    /// <summary>Member of a landing: the centre of its places, from the actor.</summary>
    public const string OffsetMember = "ImpactLocation";

    /// <summary>Member of a landing: the raid time left at which it comes.</summary>
    public const string SecondsBeforeEndMember = "TimeBeforeEnd";

    /// <summary>Member of a landing: the radius of its places.</summary>
    public const string RadiusMember = "RadiusAroundPosition";

    /// <summary>Member of a landing: whether each client shows it in front of its own player.</summary>
    public const string InFrontOfPlayerMember = "bUseLocalPlayerPosition";

    /// <summary>Member of a landing: how long its trail falls.</summary>
    public const string FallSecondsMember = "TrailToGroundDuration";

    /// <summary>Script member holding the parts of the horizon without the smoke column.</summary>
    public const string SmokeExclusionsMember = "SmokePlumeExclusionRanges";

    /// <summary>Member of such a part: where it starts.</summary>
    public const string RangeFromMember = "Min";

    /// <summary>Member of such a part: where it ends.</summary>
    public const string RangeToMember = "Max";

    /// <summary>Distance of the smoke column from the actor, in centimetres (<c>SmokePlumeRadius</c>).</summary>
    public const double SmokeDistance = 1500000;

    /// <summary>Scale of the smoke column.</summary>
    public const double SmokeScale = 75;

    /// <summary>Lowest height of the lights above the actor, in centimetres (<c>DistantLightsMinHeight</c>).</summary>
    public const double LightsLowest = 100000;

    /// <summary>Greatest height of the lights above the actor, in centimetres (<c>DistantLightsMaxHeight</c>).</summary>
    public const double LightsHighest = 500000;

    /// <summary>Distance of the lights from the actor, in centimetres (<c>DistantLightsRadius</c>).</summary>
    public const double LightsDistance = 500000;

    /// <summary>Seconds a flight of the lights lasts (<c>DistantLightsLifetime</c>).</summary>
    public const double LightsSeconds = 60;

    /// <summary>Part of a turn around the actor they fly meanwhile (<c>NormalizedTravelAngleDuringLifetime</c>).</summary>
    public const double LightsTravel = 0.15;
}
