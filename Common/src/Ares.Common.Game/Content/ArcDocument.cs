using System.Text.Json.Serialization;

namespace Ares.Common.Game.Content;

/// <summary>One ARC's file in the content folder's <c>arcs</c> folder, named after the ARC.</summary>
/// <param name="Awareness">How it perceives players.</param>
/// <param name="Damage">How it takes damage beyond the rules every ARC shares.</param>
/// <param name="Movement">How it flies.</param>
/// <param name="Shooting">When and how it fires its weapon.</param>
internal sealed record ArcDocument(
    [property: JsonPropertyName("awareness")] ArcAwarenessDocument Awareness,
    [property: JsonPropertyName("damage")] ArcDamageProfileDocument Damage,
    [property: JsonPropertyName("movement")] ArcMovementDocument Movement,
    [property: JsonPropertyName("shooting")] ArcShootingDocument Shooting);
