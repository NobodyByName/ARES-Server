namespace Ares.Common.Game.Experience;

/// <summary>What earns experience in a raid, and the experience each player level needs (<c>experience.json</c>).</summary>
/// <param name="Levels">The level curve.</param>
/// <param name="SurvivalPerSecond">Experience per second between a player's spawn and the end of their raid.</param>
/// <param name="ExtractionBonus">Share of the raid's experience an extracted player earns on top (0.2 is 20%).</param>
/// <param name="Raiders">Experience for fighting raiders outside the squad.</param>
/// <param name="Arcs">Experience for fighting each ARC, by ARC name ignoring case; an ARC absent here gives none.</param>
/// <param name="Interactions">
/// Experience for each interaction, by the asset name of the interaction (<c>DA_InteractQuest_…</c>); one absent here gives
/// none. An object that counts as several interactions gives the experience of each.
/// </param>
public sealed record ExperienceRules(
    ExperienceLevels Levels,
    double SurvivalPerSecond,
    double ExtractionBonus,
    RaiderExperience Raiders,
    IReadOnlyDictionary<string, ArcExperience> Arcs,
    IReadOnlyDictionary<string, InteractionExperience> Interactions);

/// <summary>Experience for fighting raiders outside the squad.</summary>
/// <param name="DamagePerPoint">Experience per point of damage.</param>
/// <param name="Knockdown">Experience for downing a raider.</param>
/// <param name="KnockdownAssist">Experience for having damaged a raider a squadmate downs.</param>
/// <param name="RepeatKnockdownSeconds">Time during which downing the same raider again gives the same player nothing.</param>
public sealed record RaiderExperience(double DamagePerPoint, int Knockdown, int KnockdownAssist, double RepeatKnockdownSeconds);

/// <summary>Experience for fighting one kind of ARC.</summary>
/// <param name="DamagePerPoint">Experience per point of damage to its frame.</param>
/// <param name="Kill">Experience for destroying it.</param>
/// <param name="KillAssist">Experience for having damaged one a squadmate destroys.</param>
public sealed record ArcExperience(double DamagePerPoint, int Kill, int KillAssist);

/// <summary>Experience for one interaction.</summary>
/// <param name="Amount">The experience.</param>
/// <param name="Category">What it counts as.</param>
/// <param name="FirstOnly">Whether only the first player to interact with the object earns it.</param>
/// <param name="Repeats">Whether a player earns it again for the same object.</param>
public sealed record InteractionExperience(int Amount, ExperienceCategory Category, bool FirstOnly, bool Repeats);
