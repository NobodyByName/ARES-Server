using System.Text.Json.Serialization;

namespace Ares.Common.Game.Content;

/// <summary>One ARC's file in the content folder's <c>arcs</c> folder, named after the ARC.</summary>
/// <param name="Awareness">How it perceives players.</param>
/// <param name="Damage">How it takes damage beyond the rules every ARC shares.</param>
/// <param name="Movement">How it flies, for a flying ARC.</param>
/// <param name="Shooting">When and how it fires its weapon, for a flying ARC.</param>
/// <param name="Rolling">How it rolls, for a rolling ARC.</param>
/// <param name="SelfDestruct">When it blows itself up, for a rolling ARC.</param>
/// <param name="Flame">When and how it uses its flamethrower, for a flying ARC that has one instead of a gun.</param>
/// <param name="Reinforcement">How it scans, alerts and calls others in, for a flying ARC without a weapon.</param>
internal sealed record ArcDocument(
    [property: JsonPropertyName("awareness")] ArcAwarenessDocument Awareness,
    [property: JsonPropertyName("damage")] ArcDamageProfileDocument Damage,
    [property: JsonPropertyName("movement")] ArcMovementDocument? Movement = null,
    [property: JsonPropertyName("shooting")] ArcShootingDocument? Shooting = null,
    [property: JsonPropertyName("rolling")] ArcRollingDocument? Rolling = null,
    [property: JsonPropertyName("selfDestruct")] ArcSelfDestructDocument? SelfDestruct = null,
    [property: JsonPropertyName("flame")] ArcFlameDocument? Flame = null,
    [property: JsonPropertyName("reinforcement")] ArcReinforcementDocument? Reinforcement = null);
