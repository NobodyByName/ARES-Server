using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Tests;

/// <summary>The Leaper's body as the game data has it.</summary>
public sealed class LeaperBodyTests
{
    [RealDataFact]
    public void The_Leaper_stands_on_four_legs_of_two_parts()
    {
        if (!RealGameData.Data.ArcWalkers.ByClass.TryGetValue(LeaperArc.Class.Class.Class, out ArcWalker? leaper))
        {
            Assert.Skip("The game data was extracted before it had walkers");
        }

        ArcWalkerBody[] uppers = [.. leaper.Bodies.Where(body => body.Joint?.ParentPartId == LeaperArc.FramePartId)];
        ArcWalkerBody[] lowers = [.. leaper.Bodies.Where(body => body.Foot is not null)];

        Assert.Equal(9, leaper.Bodies.Count);
        Assert.Equal((4, 4), (uppers.Length, lowers.Length));
        Assert.All(uppers, upper => Assert.True(upper.Joint is { Swing1: > 0, Swing2: > 0, Twist: > 0 }));
        Assert.Equal(uppers.Select(upper => upper.PartId).Order(), lowers.Select(lower => lower.Joint!.ParentPartId).Order());
        Assert.All(lowers, lower => Assert.True(lower is { Joint: { Swing1: 0, Swing2: 0, Twist: > 0 }, Foot.X: >= 300 and <= 400 }));
    }
}
