namespace Ares.Structs.Game.Enemies;

/// <summary>What an unarmed ARC that scans the ground has for it, and for telling other ARCs what it found.</summary>
/// <param name="ScannerPartId">The part its scanner turns on, the only one in its turret aim (<see cref="ArcTurretAim"/>).</param>
/// <param name="ScannerCapabilityId">Capability id of its scanner, which goes through the states of <see cref="SnitchScanner"/>.</param>
/// <param name="Alert">Its alert to the ARCs around it.</param>
/// <param name="Call">Its call that brings other ARCs in, or null for an ARC that calls none.</param>
public sealed record ArcSignals(int ScannerPartId, byte ScannerCapabilityId, ArcSignalAbility Alert, ArcSignalAbility? Call);

/// <summary>A signal an ARC sends, as its capability's state machine runs it.</summary>
/// <param name="CapabilityId">Its capability id.</param>
/// <param name="PartId">The part it needs unbroken.</param>
/// <param name="WindUp">The state it winds up in.</param>
/// <param name="AfterWindUp">The states it goes through once wound up, one after the other; it winds down in the last.</param>
/// <param name="Idle">The state it rests in between two runs.</param>
public sealed record ArcSignalAbility(byte CapabilityId, int PartId, CapabilityStatePath WindUp, IReadOnlyList<CapabilityStatePath> AfterWindUp, CapabilityStatePath Idle);
