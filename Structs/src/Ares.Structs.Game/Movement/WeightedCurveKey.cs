namespace Ares.Structs.Game.Movement;

/// <summary>A cubic curve key with weighted arrive and leave tangents.</summary>
public readonly record struct WeightedCurveKey(float Time, float Value, float ArriveTangent, float ArriveWeight, float LeaveTangent, float LeaveWeight);
