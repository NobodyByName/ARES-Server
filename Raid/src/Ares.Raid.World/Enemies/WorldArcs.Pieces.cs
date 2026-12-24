using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies;

/// <summary>
/// The parts that come off the raid's ARCs (<see cref="ArcPieces"/>): a broken part of a living one, the rest of them with
/// its wreck. Their places go into its debris list in the same frame as the damage that broke them.
/// </summary>
public sealed partial class WorldArcs
{
    // Moves the pieces of an ARC on.
    private static void AdvancePieces(ArcMotion motion, double now)
    {
        if (motion.Pieces is { } pieces && pieces.Advance(now))
        {
            ShowPieces(motion);
        }
    }

    // A part of a living ARC broke: it drops off.
    private void BreakOff(WorldArc arc, ArcMotion motion, int partId, double now)
    {
        if (motion.Pieces is not { } pieces)
        {
            return;
        }

        pieces.Break(partId, motion.Ground?.GunPose ?? Pose(arc), now);
        ShowPieces(motion);
    }

    // An ARC died: its wreck comes apart.
    private void FallApart(WorldArc arc, ArcMotion motion, double now)
    {
        if (motion.Pieces is not { } pieces)
        {
            return;
        }

        pieces.FallApart(motion.Ground?.GunPose ?? Pose(arc), now);
        ShowPieces(motion);
    }

    private static void ShowPieces(ArcMotion motion)
    {
        if (motion is { Health: { } health, Pieces: { } pieces })
        {
            (health.BrokenOff, health.FromWreck) = (pieces.BrokenOff, pieces.FromWreck);
        }
    }

    // Whether a part is still on its ARC: neither it nor anything it sits on, up to the frame, is broken.
    private static bool Attached(ArcHealth health, int partId)
    {
        while (partId >= 0 && partId != health.Model.FramePartId)
        {
            if (health.IsBroken(partId))
            {
                return false;
            }

            partId = health.Model.Parts[partId].ParentPartId;
        }

        return true;
    }

    // The part a hit on a part lands on: the part itself, or once that is broken off what it sat on, up to the frame. A
    // client may still name a part for a moment after it broke.
    private static int StandingPart(ArcHealth health, int partId)
    {
        ArcDamageModel model = health.Model;
        while (health.IsBroken(partId) && partId != model.FramePartId)
        {
            int parent = model.Parts[partId].ParentPartId;
            partId = parent >= 0 ? parent : model.FramePartId;
        }

        return partId;
    }
}
