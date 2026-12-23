namespace Ares.Structs.Game.Movement;

/// <summary>Eight-way direction of the movement axes.</summary>
public enum InputDirection : byte
{
    None = 0,
    Forward = 1,
    Backward = 2,
    Left = 3,
    Right = 4,
    ForwardLeft = 5,
    ForwardRight = 6,
    BackwardLeft = 7,
    BackwardRight = 8,
}
