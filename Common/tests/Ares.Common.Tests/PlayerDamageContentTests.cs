using Ares.Common.Game.Content;
using Ares.Common.Game.Players;
using Ares.Common.Testing;

namespace Ares.Common.Tests;

/// <summary><c>player-damage.json</c> in a content folder.</summary>
public sealed class PlayerDamageContentTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-player-damage-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void The_shipped_player_damage_loads()
    {
        Assert.Contains(AresContent.PlayerDamageFile, AresContent.FileNames);
        PlayerDamageRules rules = ShippedContent.Value.PlayerDamage;
        Assert.Equal(new PlayerDamageRules(true, 1, 1, 0.13, 0.4), rules);
        Assert.Equal(0, rules.EffectiveHealthFloor);
        Assert.Equal(1, (rules with { Lethal = false }).EffectiveHealthFloor);
        Assert.Equal(PlayerDownedSettings.Default, ShippedContent.Value.PlayerDowned);
    }

    [Theory]
    [InlineData("\"healthFloor\": 1", "\"healthFloor\": -1", "healthFloor")]
    [InlineData("\"damageMultiplier\": 1", "\"damageMultiplier\": 1e999", "")]
    [InlineData("\"headTop\": 0.13", "\"headTop\": 0.7", "headTop")]
    [InlineData("\"legsBottom\": 0.4", "\"legsBottom\": -0.1", "legsBottom")]
    [InlineData("\"lethal\": true,", "\"lethal\": true, \"extra\": 1,", "")]
    [InlineData("\"lethal\": true,", "", "")]
    [InlineData("\"immunitySeconds\": 0", "\"immunitySeconds\": -1", "immunitySeconds")]
    [InlineData("\"bodyLifetimeSeconds\": 0", "\"bodyLifetimeSeconds\": 1e999", "")]
    public void Player_damage_out_of_range_or_incomplete_is_refused(string find, string replacement, string message)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.PlayerDamageFile);
        string text = File.ReadAllText(path);
        Assert.Contains(find, text, StringComparison.Ordinal);
        File.WriteAllText(path, text.Replace(find, replacement, StringComparison.Ordinal));
        AresContentException error = Assert.Throws<AresContentException>(() => AresContent.Load(_directory));
        Assert.Contains(AresContent.PlayerDamageFile, error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }
}
