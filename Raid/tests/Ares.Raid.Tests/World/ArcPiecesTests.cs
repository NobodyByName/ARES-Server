using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>The parts that come off an ARC and are the server's to move only while something still sits on them.</summary>
public sealed class ArcPiecesTests
{
    private const double Step = 1.0 / 30;
    private const double Longest = 3.3;

    private static readonly ArcPose s_pose = new(new Vector3D(1000, 2000, 5000), default, 0, 0, false);

    [Fact]
    public void A_held_part_falls_until_it_is_let_go_and_keeps_its_last_place()
    {
        ArcPieces pieces = Pieces(new ArcPieceHold(1, 1, 1, 1));
        pieces.FallApart(s_pose, 0);
        Assert.Equal((ArcDebrisEntry.WreckState, s_pose.Location.Z), (Entry(pieces).UnknownState, Math.Round(Entry(pieces).Location.Z)));
        Assert.True(pieces.Moving);

        Run(pieces, 0, 1);
        ArcDebrisEntry last = Entry(pieces);
        Assert.Equal(ArcDebrisEntry.WreckState, last.UnknownState);
        Assert.InRange(s_pose.Location.Z - last.Location.Z, 300, 600);

        Assert.True(pieces.Advance(1 + Step));
        Assert.Equal(last with { UnknownState = ArcDebrisEntry.ClientState }, Entry(pieces));
        Assert.False(pieces.Moving);
        Assert.False(pieces.Advance(2));
        Assert.Equal(last.Location, Entry(pieces).Location);
    }

    [Fact]
    public void A_part_nothing_holds_is_named_without_a_place()
    {
        ArcPieces pieces = Pieces(new ArcPieceHold(1, 0, 1, 1));
        pieces.Break(4, s_pose, 0);

        ArcDebrisEntry entry = Assert.Single(pieces.BrokenOff);
        Assert.Equal((4, ArcDebrisEntry.ClientState, default(Vector3D)), (entry.PartId, entry.UnknownState, entry.Location));
        Assert.False(pieces.Moving);
    }

    [Theory]
    [InlineData("fireball")]
    [InlineData("shredder")]
    public void Its_wreck_s_loose_parts_are_all_the_client_s_after_a_while_some_with_a_place_and_some_without(string name)
    {
        ArcClass arc = Arcs.All.Single(arc => arc.Name == name);
        List<ArcDebrisEntry> entries = [];
        for (int seed = 0; seed < 20; seed++)
        {
            ArcPieces pieces = new(arc.Pieces, null, seed);
            pieces.FallApart(s_pose, 0);
            Run(pieces, 0, Longest + 0.1);
            Assert.False(pieces.Moving);
            entries.AddRange(pieces.FromWreck);
        }

        Assert.All(entries, entry => Assert.Equal(ArcDebrisEntry.ClientState, entry.UnknownState));
        Assert.Contains(entries, entry => entry.Location == default);
        Assert.Contains(entries, entry => entry.Location != default && entry.Location.Z < s_pose.Location.Z);
    }

    private static ArcPieces Pieces(ArcPieceHold hold) =>
        new([new ArcPiece(4, new ArcPieceBody(default, Quaternion.Identity, default, 10)) { Held = hold }], null, 1);

    private static ArcDebrisEntry Entry(ArcPieces pieces) => Assert.Single(pieces.FromWreck);

    private static void Run(ArcPieces pieces, double from, double to)
    {
        for (int step = 1; step <= Math.Round((to - from) / Step); step++)
        {
            pieces.Advance(from + (step * Step));
        }
    }
}
