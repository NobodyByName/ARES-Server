namespace Ares.Common.Game.Enemies;

/// <summary>
/// When an ARC that fights calls others to its side. They are there for it: they leave once it is gone. When enough of them
/// were destroyed, it calls again after a while.
/// </summary>
/// <param name="FirstSeconds">Seconds it fights before its first call.</param>
/// <param name="EnoughDestroyed">How many of those it called must be gone before it calls again.</param>
/// <param name="AgainSeconds">Seconds from then to its next call.</param>
/// <param name="WindUpSeconds">Seconds the call takes to go out; whoever breaks the part it calls with before then stops it.</param>
/// <param name="WindDownSeconds">Seconds it winds down after.</param>
/// <param name="RoamRadius">How far those it calls wander around where they appeared while idle, in centimetres.</param>
/// <param name="Arrival">Which ARCs it calls and how they arrive.</param>
public sealed record ArcBackupProfile(double FirstSeconds, int EnoughDestroyed, double AgainSeconds, double WindUpSeconds, double WindDownSeconds, double RoamRadius,
    ArcArrivalProfile Arrival);
