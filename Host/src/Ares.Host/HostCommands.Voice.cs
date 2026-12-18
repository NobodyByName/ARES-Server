using Ares.Common.Terminal;

namespace Ares.Host;

internal sealed partial class HostCommands
{
    // The voice command: lists voice rooms and their participants.
    private ConsoleCommand Voice => new("voice",
    [
        "voice  List voice rooms and their participants (media state, packets in/out)",
    ], (_, _, reply) =>
    {
        if (Services?.Voice is not { } voice)
        {
            reply("Voice chat is off (voice-port = 0).");
            return;
        }

        IReadOnlyList<(string Room, IReadOnlyList<string> Participants)> rooms = voice.Rooms;
        reply(rooms.Count == 0 ? "No voice rooms." : $"{rooms.Count} voice room(s):");
        foreach ((string room, IReadOnlyList<string> participants) in rooms)
        {
            reply($"  {room}: {string.Join("; ", participants)}");
        }
    }, MaximumWords: 1);
}
