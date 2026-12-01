namespace Ares.Common.Game.Enemies;

/// <summary>A loud thing the world does that ARCs hear (see <see cref="ArcWorldNoiseRanges"/>).</summary>
public enum ArcWorldNoise
{
    /// <summary>An extraction elevator was called and is on its way, from the call to its doors opening.</summary>
    ElevatorCall,

    /// <summary>An extraction elevator leaves: its doors close.</summary>
    ElevatorDeparture,

    /// <summary>A player breaches a barricaded door.</summary>
    DoorBreach,
}

/// <summary>How far each loud thing the world does carries to an ARC, in centimetres; 0 for never heard.</summary>
/// <param name="ElevatorCall">How far a called elevator on its way carries.</param>
/// <param name="ElevatorDeparture">How far a leaving elevator carries.</param>
/// <param name="DoorBreach">How far a door breach carries.</param>
public sealed record ArcWorldNoiseRanges(double ElevatorCall, double ElevatorDeparture, double DoorBreach)
{
    /// <summary>How far a noise carries.</summary>
    /// <param name="noise">The noise.</param>
    /// <returns>Its range, in centimetres.</returns>
    public double Of(ArcWorldNoise noise) => noise switch
    {
        ArcWorldNoise.ElevatorCall => ElevatorCall,
        ArcWorldNoise.ElevatorDeparture => ElevatorDeparture,
        ArcWorldNoise.DoorBreach => DoorBreach,
        _ => 0,
    };
}
