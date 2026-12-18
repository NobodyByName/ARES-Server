using System.Globalization;
using System.Text.Json.Nodes;
using Ares.Common.Logging;
using Ares.Common.Terminal;
using Ares.Structs.Core;

namespace Ares.Raid;

/// <summary>
/// Raid's log output: readable lines (<c>plain</c>) or JSON events (<c>json</c>), and an optional JSON log file. It never
/// opens the terminal interface and takes no commands: operators control a raid through ARES-Host's raid commands, which
/// reach it over its admin API.
/// </summary>
/// <param name="mode">plain or json.</param>
/// <param name="output">Output writer; null for the process console.</param>
/// <param name="logFile">JSON event log file to append to; null for none.</param>
internal sealed class RaidConsole(string mode, TextWriter? output = null, string? logFile = null)
    : OperatorConsole("ARES-Raid", GameBuild.SteamBuildId.ToString(CultureInfo.InvariantCulture), mode == "json" ? "json" : "plain", output, logFile), ILoggerProvider
{
    // Shown only by the terminal interface, which Raid never opens.
    protected override string ActivityLine => "";

    public ILogger CreateLogger(string categoryName) => new ServiceLogger(Log, categoryName);

    // Forwards framework warnings and errors to the console's event log.
    private sealed class ServiceLogger(JsonEventLog log, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
            {
                log.Write(new JsonObject
                {
                    ["level"] = logLevel.ToString().ToUpperInvariant(),
                    ["source"] = category,
                    ["message"] = formatter(state, exception),
                    ["exception"] = exception?.ToString(),
                });
            }
        }
    }
}
