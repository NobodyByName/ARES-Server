using Ares.Common.Game.Enemies;
using Ares.Common.Testing;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>A Wasp's AI states with the shipped awareness profile.</summary>
internal static class ArcAiStates
{
    /// <summary>The shipped Wasp awareness profile.</summary>
    public static ArcAwarenessProfile Wasp => ShippedContent.Value.ArcProfiles[Arcs.Wasp].Awareness;

    /// <summary>An idle Wasp without a target, as it spawns.</summary>
    public static ArcAiState Idle => new(ArcAiState.Idle, Wasp.SightRange, Wasp.IdleSightHalfAngle, 0, 0);
}
