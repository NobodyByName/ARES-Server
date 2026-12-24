namespace Ares.Common.Game.Enemies;

/// <summary>
/// When an ARC that fights calls others to its side, with one or several calls. It calls again only while those it called
/// before that are left are not too dangerous together (<see cref="Ares.Structs.Game.Enemies.ArcThreat"/>).
/// </summary>
/// <param name="WindUpSeconds">Seconds a call takes to go out; whoever breaks the part it calls with before then stops it.</param>
/// <param name="WindDownSeconds">Seconds it winds down after.</param>
/// <param name="RoamRadius">How far those it calls wander around where they appeared while idle, in centimetres.</param>
/// <param name="MostThreat">How dangerous all those it called that are left may be together for it to call again.</param>
/// <param name="FarDistance">From which distance to its target on it calls the far groups (<see cref="ArcBackupCall.FarGroups"/>), in centimetres.</param>
/// <param name="Arrival">How the ARCs it calls arrive; which ones, each call says.</param>
/// <param name="Calls">Its calls.</param>
public sealed record ArcBackupProfile(double WindUpSeconds, double WindDownSeconds, double RoamRadius, int MostThreat, double FarDistance, ArcArrivalProfile Arrival,
    IReadOnlyList<ArcBackupCall> Calls);

/// <summary>One call of an ARC that calls others to its side.</summary>
/// <param name="Name">Its name.</param>
/// <param name="FirstSeconds">Seconds the ARC fights before it may use it.</param>
/// <param name="PauseSeconds">Seconds after it before the ARC calls again at all.</param>
/// <param name="AgainSeconds">Seconds the ARC waits with it once few enough of those it called before are left.</param>
/// <param name="SameAgainSeconds">Seconds it waits on top of that when it used this one before.</param>
/// <param name="MostOwnThreat">How dangerous those left of the ones this call brought may be together for the ARC to use it again.</param>
/// <param name="Groups">The groups it can bring, one drawn by weight.</param>
/// <param name="FarGroups">The groups it can bring instead when the target is far away; empty for the same ones.</param>
public sealed record ArcBackupCall(string Name, double FirstSeconds, double PauseSeconds, double AgainSeconds, double SameAgainSeconds, int MostOwnThreat,
    IReadOnlyList<ArcCalledGroup> Groups, IReadOnlyList<ArcCalledGroup> FarGroups);
