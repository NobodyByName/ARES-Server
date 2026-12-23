namespace Ares.Structs.Game.Enemies;

/// <summary>What an ARC that crawls does.</summary>
/// <param name="Jump">It jumps at its target.</param>
/// <param name="Grab">It holds on to whom it reached.</param>
/// <param name="Drop">It drops off a ceiling to go after its target on the ground.</param>
/// <param name="Climb">It climbs up to where it waits.</param>
public sealed record ArcCrawler(ArcAbility Jump, ArcAbility Grab, ArcAbility Drop, ArcAbility Climb);
