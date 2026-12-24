namespace Ares.Structs.Game.Movement;

/// <summary>An animation that moves the character over the ground, such as a knockback's or a ram's.</summary>
/// <param name="Name">Animation name.</param>
/// <param name="SampleRate">Root frames per animation second.</param>
/// <param name="Length">Play length in seconds.</param>
/// <param name="Root">Horizontal root position at each frame; empty when the animation does not move the character.</param>
public sealed record RootMotionClip(string Name, double SampleRate, double Length, IReadOnlyList<HeavyLandingRootPoint> Root);
