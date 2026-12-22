using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Skills;

namespace Ares.Raid.World.Movement;

/// <summary>
/// A character's skills in its frames. The client reads most of them from the skill node, and a skill that is on or off
/// also from its tag in the graph state (<c>UPendulumSkillLayer::EnableSkill</c> sets both).
/// </summary>
/// <param name="Node">The skill node's fields that are set (<see cref="CharacterSkillState"/>).</param>
/// <param name="GraphTags">
/// The tags of the skills that are on or off, as bits of each tag word (<see cref="GraphTagBit.Word"/>). The graph's tag mask
/// lists a skill's tag only while the character has it.
/// </param>
public sealed record PawnSkills(IReadOnlyList<PendulumValue> Node, IReadOnlyList<(int Word, ulong Tags)> GraphTags);
