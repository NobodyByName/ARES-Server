using Ares.Common.Game.Content;
using Ares.Common.Game.Enemies;
using Ares.Common.Testing;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.Tests;

/// <summary><c>arc-shooting.json</c> in a content folder.</summary>
public sealed class ArcShootingContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-arc-shooting-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_wasp_shooting_loads()
    {
        Assert.Contains(AresContent.ArcShootingFile, AresContent.FileNames);
        Assert.Equal(Arcs.All, ShippedContent.Value.ArcShooting.Keys);
        ArcShootingProfile wasp = ShippedContent.Value.ArcShooting[Arcs.Wasp];
        Assert.Equal((1.5, 2.2, 1.87, true, 45.0), (wasp.FirstDelayMinSeconds, wasp.FirstDelayMaxSeconds, wasp.ReengageSeconds, wasp.SightRequired, wasp.MaxTiltDegrees));
        Assert.Equal((0.4, 0.37), (wasp.WindUpExtraSeconds, wasp.WindDownExtraSeconds));
        Assert.Equal((false, false, 0.5), (wasp.InterruptOnSightLossInWindUp, wasp.InterruptOnSightLossInBurst, wasp.SightLossGraceSeconds));
        Assert.Equal((100.0, 1.0, true, 32.0), (wasp.AimHeight, wasp.SpreadDegrees, wasp.TrackInBurst, wasp.AimStampPerSecond));
        Assert.Equal((35.0, 90.0, 13000.0, 5000.0), (wasp.TargetRadius, wasp.TargetHalfHeight, wasp.BulletEffectRange, wasp.ImpactEffectRange));
    }

    [Fact]
    public void A_shooting_profile_out_of_range_incomplete_or_for_an_unknown_arc_is_refused()
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.ArcShootingFile);
        string text = File.ReadAllText(path);
        File.WriteAllText(path, text.Replace("\"min\": 1.5", "\"min\": 3", StringComparison.Ordinal));
        Assert.Contains("firstDelaySeconds", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace("\"reengageSeconds\": 1.87", "\"reengageSeconds\": -1", StringComparison.Ordinal));
        Assert.Contains("zero or more", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace("\"bulletEffectRange\": 13000", "\"bulletEffectRange\": 1e999", StringComparison.Ordinal));
        Assert.Throws<AresContentException>(() => AresContent.Load(_directory));
        File.WriteAllText(path, text.Replace("\"spreadDegrees\": 1", "\"spreadDegrees\": 200", StringComparison.Ordinal));
        Assert.Contains("spreadDegrees", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace("\"wasp\"", "\"hornet\"", StringComparison.Ordinal));
        Assert.Contains("hornet", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace("\"aim\": {", "\"aim\": { \"extra\": 1,", StringComparison.Ordinal));
        Assert.Throws<AresContentException>(() => AresContent.Load(_directory));
        File.WriteAllText(path, "{}");
        Assert.Contains("wasp", Assert.Throws<AresContentException>(() => AresContent.Load(_directory)).Message, StringComparison.Ordinal);
    }
}
