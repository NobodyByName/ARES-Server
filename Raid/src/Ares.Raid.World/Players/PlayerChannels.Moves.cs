using System.Globalization;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Players;

/// <summary>
/// What the client reports of its character's place that no motion explains (<see cref="ReportedMoves"/>), for operators. Nothing
/// is refused or corrected by it.
/// </summary>
public sealed partial class PlayerChannels
{
    // Whether this connection's reports are followed yet; the player's earlier ones counted their frames differently.
    private bool _movesFollowed;

    /// <summary>
    /// Seconds in which the player's character got farther than its motion allows, and the farthest one, over the player's whole
    /// raid; null without any.
    /// </summary>
    public string? MovesOverLimit => _member.ReportedMoves.OverLimit;

    /// <summary>Single steps of the character between two input frames that are too long for its motion, over the player's whole raid.</summary>
    public int PositionJumps => _member.ReportedMoves.Jumps;

    /// <summary>
    /// The first few of them that were not taken yet: whose, how far, from where, what the character did before and after, and what
    /// was going on around it.
    /// </summary>
    /// <returns>A line for each.</returns>
    public IReadOnlyList<string> TakeDescribedPositionJumps() => _member.ReportedMoves.TakeDescribed();

    // Follows the reports up to the newest frame. Without collision data the simulation is where the client says; a dead character
    // goes where its body falls, and one in a pod where its capsule flies.
    private void FollowReportedMoves(double now)
    {
        if (_raid.Collision is null || _frames.Movement is not { } movement)
        {
            return;
        }

        ReportedMoves moves = _member.ReportedMoves;
        if (!_movesFollowed || _teleport is not null || _member.Vitals.IsDead || _families.Of<PlayerMultiProbes>().Riding)
        {
            _movesFollowed = true;
            moves.StartAgain(movement.Frame + 1);
            return;
        }

        while (moves.Follow(_input, movement) is { } jump)
        {
            if (moves.DescribesMore)
            {
                moves.Describe(Described(jump, now));
            }
        }
    }

    private string Described(ReportedJump jump, double now)
    {
        (Vector3D from, Vector3D to) = (jump.From, jump.To);
        double along = Math.Sqrt(((to.X - from.X) * (to.X - from.X)) + ((to.Y - from.Y) * (to.Y - from.Y)));
        string fight = (_member.Weapons.Mood(jump.Frame - 1).Combat, !_member.HurtLately.IsReady(_raid.WorldSeconds(now))) switch
        {
            (true, true) => "in combat, hurt",
            (true, false) => "in combat",
            (false, true) => "hurt",
            _ => "no fight",
        };

        return string.Create(CultureInfo.InvariantCulture,
            $"player {_member.Id}, frame {jump.Frame}: {along:F0} cm along, {to.Z - from.Z:F0} up from {from.X:F0},{from.Y:F0},{from.Z:F0}; {Described(jump.Before)} -> {Described(jump.After)}; {fight}; {NearestWayOut(to)}");
    }

    private static string Described(CharacterState? character) => character switch
    {
        null => "unknown",
        { Downed: not null } => "downed",
        { Pushed: true } => "knockback",
        { Zipline: not null } => "zipline",
        { SnapHook.Busy: true } => "Snap Hook",
        { OnLadder: true } => "ladder",
        { Vaulting: true } => "vault",
        { WallRun: not null } => "wall run",
        { Landing: not null } => "heavy landing",
        { Rolling: true } => "dodge roll",
        { Stance: var stance, Locomotion: var locomotion } => $"{stance} {locomotion}",
    };

    // The ways out move players too: an elevator, a train at its station, a MultiProbe capsule that flies off.
    private string NearestWayOut(Vector3D place)
    {
        (string Name, double Metres)[] ways =
        [
            .. _raid.Extraction.Points.Select(point =>
                ($"{point.Model.Kind}{(point.Contains(place) ? ", player inside," : string.Empty)}", Metres(point.Placement.Location, place))),
            .. _raid.MultiProbes.Consoles.Select(console => ("MultiProbe", Metres(console.Placement.Location, place))),
        ];
        if (ways.Length == 0)
        {
            return "no way out";
        }

        (string name, double metres) = ways.MinBy(way => way.Metres);
        return string.Create(CultureInfo.InvariantCulture, $"{name} {metres:F0} m away");
    }

    private static double Metres(Vector3D from, Vector3D to) => (Double3.From(from) - Double3.From(to)).Length() / 100;
}
