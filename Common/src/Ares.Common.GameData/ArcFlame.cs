using Ares.Structs.Game.Enemies;

namespace Ares.Common.GameData;

/// <summary>The flamethrowers of an ARC class.</summary>
/// <param name="ArcClass">The ARC's Blueprint class path.</param>
/// <param name="Flames">Its flamethrower capabilities, by capability id.</param>
public sealed record ArcFlameSet(string ArcClass, IReadOnlyList<ArcFlame> Flames);

/// <summary>
/// A capability of an ARC that throws flames: its parts, the turret state machine that times its patterns and what one
/// flame does. Times are in seconds and lengths in centimetres.
/// </summary>
/// <param name="CapabilityId">The capability id (see <see cref="ArcWeapon"/>).</param>
/// <param name="Name">The capability's name (<c>OptionalName</c>).</param>
/// <param name="PartIds">The parts the capability belongs to, by part id (see <see cref="ArcDamageModel"/>).</param>
/// <param name="RequiredIntactness">Share of <paramref name="PartIds"/> that must be intact for the capability to work (see <see cref="ArcWeapon"/>).</param>
/// <param name="RequireTargetToStart">Whether the capability starts only with a target (<c>bRequireTargetToStart</c>).</param>
/// <param name="StateMachineClass">Class path of the capability's state machine.</param>
/// <param name="WindUpSeconds">Time from the state machine's wind-up to its pattern (<c>WindUpTime</c>).</param>
/// <param name="WindDownSeconds">Time from the pattern's end to its stop (<c>WindDownTime</c>).</param>
/// <param name="Patterns">The activation patterns it chooses from, the shortest first; none when it throws a single flame.</param>
/// <param name="AbilityClass">Class path of the ability an activation runs.</param>
/// <param name="DamageEffect">Class path of the gameplay effect the flame applies to who it touches (<c>SteamEffect</c>).</param>
/// <param name="DurationSeconds">How long the last flame of a pattern lasts (<c>Duration</c>).</param>
/// <param name="MinGapSeconds">Shortest time a flame ends before the next one (<c>TimeBetweenActivations</c>).</param>
/// <param name="MaxGapSeconds">Longest time a flame ends before the next one.</param>
/// <param name="EndsOutOfRange">Whether a flame ends once its target is farther than its range (<c>bCancelWhenTargetIsOutOfRange</c>).</param>
/// <param name="Range">How far a flame reaches (<c>SteamRange</c>).</param>
/// <param name="Radius">A flame's radius once it has grown (<c>SteamRadius</c>).</param>
/// <param name="StartRadius">A flame's radius at the barrel (<c>SteamStartRadius</c>).</param>
/// <param name="FullRadiusSeconds">Time a flame takes to its full radius (<c>TimeToReachFullRadius</c>).</param>
/// <param name="GravityScale">Share of gravity that pulls a flame down (<c>GravityScale</c>, 0 when gravity does not affect it).</param>
/// <param name="TravelSpeed">How fast a flame travels, per second (<c>EffectAverageTravelSpeed</c>).</param>
/// <param name="MaxTraces">Most traces that follow a flame at once (<c>MaxNumTracesPerActivation</c>).</param>
/// <param name="TraceStartOffset">Where the line that must be clear to who it touches starts, along the flame from the barrel (<c>LineTraceStartOffset</c>).</param>
/// <param name="Muzzles">Where the flame leaves each part, by part id.</param>
public sealed record ArcFlame(
    int CapabilityId,
    string Name,
    IReadOnlyList<int> PartIds,
    double RequiredIntactness,
    bool RequireTargetToStart,
    string StateMachineClass,
    double WindUpSeconds,
    double WindDownSeconds,
    IReadOnlyList<ArcActivationPattern> Patterns,
    string AbilityClass,
    string DamageEffect,
    double DurationSeconds,
    double MinGapSeconds,
    double MaxGapSeconds,
    bool EndsOutOfRange,
    double Range,
    double Radius,
    double StartRadius,
    double FullRadiusSeconds,
    double GravityScale,
    double TravelSpeed,
    int MaxTraces,
    double TraceStartOffset,
    IReadOnlyList<ArcMuzzle> Muzzles);
