using Ares.GameDataExtract.Collision;

namespace Ares.GameDataExtract.Tests;

public sealed class CollisionSummaryTests
{
    /// <summary>What does not decode is missing when it blocks something, and when nobody knows whether it does.</summary>
    [Theory]
    [InlineData(true, true)]
    [InlineData(null, true)]
    [InlineData(false, false)]
    public void A_component_that_may_block_is_missed(bool? wouldBlock, bool missed)
    {
        CollisionSummary summary = new();
        const string Reason = "/Game/Hull does not decode";
        summary.AddFailure(Reason, wouldBlock);
        summary.AddFailure(Reason, wouldBlock);
        Assert.Equal(missed ? [Reason] : [], summary.Missing);
    }
}
