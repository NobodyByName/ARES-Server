using System.Text.Json.Serialization;

namespace Ares.Common.Game.Content;

/// <summary>
/// One ARC's file in the content folder's <c>arcs</c> folder, named after the ARC: one way to move and at least one thing
/// it does to players, in the combinations <see cref="Problem"/> allows.
/// </summary>
/// <param name="Awareness">How it perceives players.</param>
/// <param name="Damage">How it takes damage beyond the rules every ARC shares.</param>
/// <param name="Movement">How it flies, for a flying ARC.</param>
/// <param name="Shooting">When and how it fires its weapon, for an ARC with a gun.</param>
/// <param name="Rolling">How it rolls, for a rolling ARC.</param>
/// <param name="SelfDestruct">When it blows itself up, for an ARC that does.</param>
/// <param name="Flame">When and how it uses its flamethrower, for an ARC that has one instead of a gun.</param>
/// <param name="Reinforcement">How it scans, alerts and calls others in, for a flying ARC without a weapon.</param>
internal sealed record ArcDocument(
    [property: JsonPropertyName("awareness")] ArcAwarenessDocument Awareness,
    [property: JsonPropertyName("damage")] ArcDamageProfileDocument Damage,
    [property: JsonPropertyName("movement")] ArcMovementDocument? Movement = null,
    [property: JsonPropertyName("shooting")] ArcShootingDocument? Shooting = null,
    [property: JsonPropertyName("rolling")] ArcRollingDocument? Rolling = null,
    [property: JsonPropertyName("selfDestruct")] ArcSelfDestructDocument? SelfDestruct = null,
    [property: JsonPropertyName("flame")] ArcFlameDocument? Flame = null,
    [property: JsonPropertyName("reinforcement")] ArcReinforcementDocument? Reinforcement = null)
{
    /// <summary>What is wrong with the sections it has, or null when they go together.</summary>
    [JsonIgnore]
    public string? Problem => this switch
    {
        { Movement: null, Rolling: null } or { Movement: not null, Rolling: not null } => "needs exactly one of movement and rolling",
        { Shooting: null, Flame: null, SelfDestruct: null, Reinforcement: null } => "needs shooting, flame, selfDestruct or reinforcement",
        { Shooting: not null, Flame: not null } => "has both shooting and flame, but an ARC uses one weapon",
        { Reinforcement: not null, Movement: null } => "has reinforcement, which needs movement",
        { Reinforcement: not null } and ({ Shooting: not null } or { Flame: not null } or { SelfDestruct: not null }) => "has reinforcement, which goes with no weapon",
        { SelfDestruct.Leap: not null, Rolling: null } => "has a selfDestruct with a leap, which needs rolling",
        _ => null,
    };
}
