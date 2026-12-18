using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Channels;

namespace Ares.Host.Services.Voice;

/// <summary>The signalling WebSocket of one client: a queue of outgoing text frames written by a single writer.</summary>
internal sealed class VoiceConnection
{
    private readonly WebSocket _socket;
    private readonly Channel<string> _outbox = Channel.CreateUnbounded<string>(new UnboundedChannelOptions { SingleReader = true });

    /// <summary>Wraps an accepted WebSocket.</summary>
    internal VoiceConnection(WebSocket socket) => _socket = socket;

    /// <summary>Queues one message as JSON.</summary>
    internal void Send<T>(T message) => SendText(Json(message));

    /// <summary>Compact JSON of <paramref name="message"/> with the members of every object in ordinal order, as the official server writes them.</summary>
    internal static string Json<T>(T message) => Sorted(JsonSerializer.SerializeToNode(message))?.ToJsonString() ?? "null";

    private static JsonNode? Sorted(JsonNode? node) => node switch
    {
        JsonObject value => new JsonObject(value.OrderBy(member => member.Key, StringComparer.Ordinal)
            .Select(member => KeyValuePair.Create(member.Key, Sorted(member.Value?.DeepClone())))),
        JsonArray value => new JsonArray([.. value.Select(item => Sorted(item?.DeepClone()))]),
        _ => node?.DeepClone(),
    };

    /// <summary>Queues one text frame.</summary>
    internal void SendText(string text) => _outbox.Writer.TryWrite(text);

    /// <summary>Asks the writer to close the socket once everything queued before has been sent.</summary>
    internal void Close() => _outbox.Writer.TryComplete();

    /// <summary>Writes queued frames until <see cref="Close"/>, then closes with 1000 "Bye".</summary>
    internal async Task WriteAsync(CancellationToken cancellationToken)
    {
        try
        {
            await foreach (string text in _outbox.Reader.ReadAllAsync(cancellationToken).ConfigureAwait(false))
            {
                await _socket.SendAsync(Encoding.UTF8.GetBytes(text), WebSocketMessageType.Text, endOfMessage: true, cancellationToken).ConfigureAwait(false);
            }

            if (_socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
            {
                await _socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, Structs.Backend.Voice.RtcSignalling.CloseReason, cancellationToken)
                    .ConfigureAwait(false);
            }
        }
        catch (Exception error) when (error is WebSocketException or OperationCanceledException or ObjectDisposedException)
        {
            // The client went away; the reader ends the session.
        }
    }
}
