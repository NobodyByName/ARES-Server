using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>What the Matriarch is: a giant with the Queen's body, legs and blackboard and a heavier armoured head.</summary>
public static class MatriarchArc
{
    /// <summary>The body, which holds the Matriarch's life.</summary>
    public const int FramePartId = 0;

    /// <summary>The head, which sits on the body.</summary>
    public const int HeadPartId = 1;

    /// <summary>The core, which is searched once the Matriarch is dead.</summary>
    public const int CorePartId = 2;

    /// <summary>The capability id of its stomp.</summary>
    public const byte StompCapabilityId = 0;

    /// <summary>The Matriarch.</summary>
    public static ArcClass Class { get; } = new(
        "matriarch",
        new ArchetypeClass("/Game/Pioneer/Enemies/MintType/Spearmint/C_Spearmint.C_Spearmint_C", "/Game/Pioneer/Enemies/MintType/Spearmint/C_Spearmint.Default__C_Spearmint_C"),
        "DA_EnemyType_Spearmint",
        QueenArc.Blackboard,
        ArcAttributeSets.ThreePartSets,
        30000,
        new Dictionary<string, TurretStates>(StringComparer.Ordinal))
    {
        GroundAgent = GroundAgents.Giant,
        PartPosesSlot = QueenArc.PartPosesSlot,
        Feet = new ArcFeetSlots(QueenArc.FeetSlot, QueenArc.StepCycleSlot, [66, 33, 44, 77, 88, 55]),
        HeadPartId = HeadPartId,
        SearchedPart = ("Core", CorePartId),
        Stomp = new ArcAbility(StompCapabilityId, LeaperArc.ShockwaveStates),
        // Of each leg the upper and the lower half and the armor on both.
        OtherSearchedParts = [30, 33, 38, 40, 41, 44, 49, 51, 52, 55, 60, 62, 63, 66, 71, 73, 74, 77, 82, 84, 85, 88, 93, 95],
    };
}
