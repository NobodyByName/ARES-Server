using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// What the Bombardier is: a heavy body on six legs of two parts each, like the <see cref="BastionArc"/>'s, whose head turns
/// on it and carries a mortar.
/// </summary>
public static class BombardierArc
{
    /// <summary>The body, which holds the Bombardier's life.</summary>
    public const int FramePartId = 0;

    /// <summary>What the head turns on: it stays level while the body tilts. Clients are told nothing about it.</summary>
    public const int HeadPivotPartId = 1;

    /// <summary>The head, which is searched once the Bombardier is dead.</summary>
    public const int HeadPartId = 2;

    /// <summary>Slot of its legs and head (<see cref="ArcPartPoses"/>).</summary>
    public const int PartPosesSlot = 2;

    /// <summary>The Bombardier. It has no debris list (-1): its parts are in the slot of its legs.</summary>
    public static ArcClass Class { get; } = new(
        "bombardier",
        new ArchetypeClass(
            "/Game/Pioneer/Enemies/ChonkMortar/ChonkPlatform/C_ChonkPlatform_Mortar.C_ChonkPlatform_Mortar_C",
            "/Game/Pioneer/Enemies/ChonkMortar/ChonkPlatform/C_ChonkPlatform_Mortar.Default__C_ChonkPlatform_Mortar_C"),
        "DA_EnemyType_ChonkPlatform_Mortar",
        new ArcBlackboard(14, 20, BastionArc.TransformSlot, 4, BastionArc.CombatRecordSlot, 0, -1, 1, 0,
        [
            // The Bastion's, without its last variable.
            .. BastionArc.Class.Blackboard.InitialState.SkipLast(1),
        ]),
        ArcAttributeSets.TwoPartSets,
        30000,
        new Dictionary<string, TurretStates>(StringComparer.Ordinal))
    {
        GroundAgent = GroundAgents.Large,
        PartPosesSlot = PartPosesSlot,
        HeadPartId = HeadPartId,
        TurretAimKind = 2,
        SearchedPart = ("Scavengeable Part", HeadPartId),
        OtherSearchedParts = [17, 18, 23, 24, 29, 30, 35, 36, 41, 42, 47, 48],
    };
}
