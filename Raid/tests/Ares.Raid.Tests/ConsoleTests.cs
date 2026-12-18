using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;

namespace Ares.Raid.Tests;

public sealed class ConsoleTests
{
    [Fact]
    public void Readable_logs_keep_event_fields_and_escape_terminal_controls()
    {
        using StringWriter output = new();
        using RaidConsole console = new("plain", output);
        console.Log.Write(new JsonObject { ["player_phase"] = "Ready", ["detail"] = "bad\e[2J\nline" });

        string text = output.ToString();
        Assert.Contains("INFO", text, StringComparison.Ordinal);
        Assert.Contains("player phase: Ready", text, StringComparison.Ordinal);
        Assert.Contains(@"detail: bad\u001b[2J\u000aline", text, StringComparison.Ordinal);
        Assert.DoesNotContain('\e', text);
    }

    [Fact]
    public void Json_mode_preserves_machine_readable_events()
    {
        using StringWriter output = new();
        using RaidConsole console = new("json", output);
        console.Log.Write(new JsonObject { ["player_phase"] = "Ready", ["count"] = 2 });

        JsonObject value = JsonNode.Parse(output.ToString())!.AsObject();
        Assert.Equal("Ready", value["player_phase"]!.GetValue<string>());
        Assert.Equal(2, value["count"]!.GetValue<int>());
    }

    [Theory]
    [InlineData("plain")]
    [InlineData("json")]
    public void File_logs_append_and_flush_json_independently_of_console_output(string mode)
    {
        string directory = Path.Combine(Path.GetTempPath(), $"ares-console-{Guid.NewGuid():N}");
        string path = Path.Combine(directory, "nested", "server.log");
        try
        {
            using (RaidConsole first = new(mode, TextWriter.Null, path))
            {
                first.Log.Write("run", 1);
            }

            using StringWriter output = new();
            using RaidConsole console = new(mode, output, path);
            console.Log.Write("run", 2);
            console.CreateLogger("Test").LogWarning("persisted warning");

            using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using StreamReader reader = new(file);
            string[] lines = reader.ReadToEnd().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            Assert.Equal(3, lines.Length);
            Assert.Equal(1, JsonNode.Parse(lines[0])!["run"]!.GetValue<int>());
            Assert.Equal(2, JsonNode.Parse(lines[1])!["run"]!.GetValue<int>());
            Assert.Equal("persisted warning", JsonNode.Parse(lines[2])!["message"]!.GetValue<string>());
            Assert.DoesNotContain('\e', string.Join("", lines));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Framework_warnings_use_the_same_log_and_low_levels_are_ignored()
    {
        using StringWriter output = new();
        using RaidConsole console = new("plain", output);
        ILogger logger = console.CreateLogger("Test");
        logger.LogInformation("not displayed");
        logger.LogWarning("visible warning");

        Assert.Contains("WARNING", output.ToString(), StringComparison.Ordinal);
        Assert.Contains("visible warning", output.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("not displayed", output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Concurrent_events_remain_complete()
    {
        await using StringWriter output = new();
        using RaidConsole console = new("plain", output);
        Task[] workers = new Task[4];
        for (int worker = 0; worker < workers.Length; worker++)
        {
            workers[worker] = WriteEvents(console, worker);
        }

        await Task.WhenAll(workers);
        Assert.Equal(400, output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    private static Task WriteEvents(RaidConsole console, int worker)
    {
        return Task.Run(() =>
        {
            for (int index = 0; index < 100; index++)
            {
                console.Log.Write(new JsonObject { ["worker"] = worker, ["index"] = index });
            }
        });
    }
}
