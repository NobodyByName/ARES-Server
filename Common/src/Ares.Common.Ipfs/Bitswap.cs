using System.Security.Cryptography;
using Multiformats.Address;
using Nethermind.Libp2p.Core;
using Nethermind.Libp2p.Protocols;

namespace Ares.Common.Ipfs;

/// <summary>Downloads one block from an IPFS peer over Bitswap.</summary>
public interface IBitswapFetcher
{
    /// <summary>Connects to the peer at <paramref name="addresses"/> and returns the block named by <paramref name="cid"/>.</summary>
    /// <param name="addresses">The peer's multiaddrs, each ending in <c>/p2p/&lt;peer id&gt;</c>.</param>
    /// <param name="cid">The binary CID.</param>
    /// <param name="timeout">The longest the whole download may take.</param>
    /// <exception cref="IOException">The peer could not be reached or did not send the block.</exception>
    byte[] Fetch(IReadOnlyList<string> addresses, byte[] cid, TimeSpan timeout);
}

/// <summary>
/// A client-only Bitswap download: a fresh throwaway libp2p identity dials the peer over TCP (Noise, Yamux), asks for the
/// block and disconnects. It never listens and never announces anything, so it appears in no provider list.
/// </summary>
public sealed class BitswapFetcher : IBitswapFetcher
{
    /// <inheritdoc />
    public byte[] Fetch(IReadOnlyList<string> addresses, byte[] cid, TimeSpan timeout)
    {
        return FetchAsync(addresses, cid, timeout).GetAwaiter().GetResult();
    }

    /// <inheritdoc cref="Fetch"/>
    /// <param name="addresses">The peer's multiaddrs, each ending in <c>/p2p/&lt;peer id&gt;</c>.</param>
    /// <param name="cid">The binary CID.</param>
    /// <param name="timeout">The longest the whole download may take.</param>
    /// <param name="services">Services for libp2p (such as logging, for diagnostics); null for none.</param>
    public static async Task<byte[]> FetchAsync(IReadOnlyList<string> addresses, byte[] cid, TimeSpan timeout, IServiceProvider? services = null)
    {
        BitswapWant want = new(cid);
        await using BitswapPeerFactoryBuilder builder = new(services);
        builder.AddProtocol(want);
        await using ILocalPeer peer = builder.Build().Create();
        using CancellationTokenSource cancel = new(timeout);
        try
        {
            ISession session = await peer.DialAsync([.. addresses.Select(address => (Multiaddress)address)], cancel.Token);
            Task stream = session.DialAsync(want, cancel.Token);
            if (await Task.WhenAny(stream, want.Block.Task).WaitAsync(cancel.Token) != stream || want.Sent.Task.IsCompleted)
            {
                // A peer may close our stream once it has read the want; the block comes on a stream it opens.
                return await want.Block.Task.WaitAsync(cancel.Token);
            }

            // The want never went out (for example, the peer does not speak Bitswap): report why.
            await stream;
            throw new IOException("the peer closed the Bitswap stream");
        }
        catch (OperationCanceledException) when (cancel.IsCancellationRequested)
        {
            throw new IOException($"no block within {timeout.TotalSeconds:F0} s");
        }
        catch (Exception error) when (error is not IOException)
        {
            // libp2p reports refused dials, failed handshakes and resets with its own exception types.
            throw new IOException(error.Message, error);
        }
    }
}

/// <summary>
/// The libp2p stack Bitswap needs: TCP, Noise, Yamux and Identify (go-libp2p peers wait for Identify before they open
/// the stream that carries the block), plus the protocols added to the builder.
/// </summary>
public sealed class BitswapPeerFactoryBuilder(IServiceProvider? services = null)
    : PeerFactoryBuilderBase<BitswapPeerFactoryBuilder, PeerFactory>(services)
{
    /// <inheritdoc />
    protected override ProtocolRef[] BuildStack(IEnumerable<ProtocolRef> additionalProtocols)
    {
        ProtocolRef[] tcp = [Get<IpTcpProtocol>()];
        ProtocolRef[] encryption = [Get<NoiseProtocol>()];
        ProtocolRef[] muxers = [Get<YamuxProtocol>()];
        ProtocolRef[] selector = [Get<MultistreamProtocol>()];
        Connect(tcp, [Get<MultistreamProtocol>()], encryption, [Get<MultistreamProtocol>()], muxers, selector);
        // A typed array: as an inline collection, Connect's params overload would chain the protocols instead.
        ProtocolRef[] apps = [Get<IdentifyProtocol>(), .. additionalProtocols];
        Connect(selector, apps);
        return tcp;
    }
}

/// <summary>
/// Bitswap 1.2.0 for one wanted block. The dialing stream sends the want; the peer answers on a stream it opens back over
/// the same connection, which arrives as a listener stream.
/// </summary>
internal sealed class BitswapWant(byte[] cid) : SymmetricSessionProtocol, ISessionProtocol
{
    private const int MaxMessage = 4 * 1024 * 1024;
    private readonly byte[] _digest = cid[RawCid.DigestOffset..];

    public string Id => BitswapMessages.ProtocolId;

    public TaskCompletionSource<byte[]> Block { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public TaskCompletionSource Sent { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    protected override async Task ConnectAsync(IChannel channel, ISessionContext context, bool isListener)
    {
        if (!isListener)
        {
            await channel.WriteSizeAndDataAsync(BitswapMessages.Want(cid));
            Sent.TrySetResult();
            return;
        }

        while (!Block.Task.IsCompleted)
        {
            int length = await channel.ReadVarintAsync(channel.CancellationToken);
            if (length > MaxMessage)
            {
                Block.TrySetException(new IOException($"the peer sent a {length}-byte message"));
                return;
            }

            using ReadResult read = await channel.ReadAsync(length, token: channel.CancellationToken);
            if (read.Result != IOResult.Ok)
            {
                return;
            }

            IReadOnlyList<byte[]> blocks;
            bool dontHave;
            try
            {
                (blocks, dontHave) = BitswapMessages.Read(read.Data.ToArray());
            }
            catch (InvalidDataException error)
            {
                Block.TrySetException(new IOException(error.Message));
                return;
            }

            if (blocks.FirstOrDefault(block => SHA256.HashData(block).AsSpan().SequenceEqual(_digest)) is { } wanted)
            {
                Block.TrySetResult(wanted);
            }
            else if (dontHave)
            {
                Block.TrySetException(new IOException("the peer does not have the file"));
            }
        }
    }
}

/// <summary>Just enough of the Bitswap 1.2.0 protobuf message to want one block and read the answer.</summary>
public static class BitswapMessages
{
    /// <summary>The libp2p protocol id.</summary>
    public const string ProtocolId = "/ipfs/bitswap/1.2.0";

    /// <summary>Message { wantlist = 1 { entries = 1 { block = 1: cid, priority = 2: 1, sendDontHave = 5: true } } }.</summary>
    public static byte[] Want(byte[] cid)
    {
        byte[] entry = [.. Bytes(1, cid), .. Varint(2 << 3), .. Varint(1), .. Varint(5 << 3), .. Varint(1)];
        return Bytes(1, Bytes(1, entry));
    }

    /// <summary>The CIDs a want message asks for.</summary>
    public static IReadOnlyList<byte[]> Wanted(byte[] message)
    {
        return
        [
            .. Fields(message).Where(f => f.Field == 1)
                .SelectMany(wantlist => Fields(wantlist.Value.ToArray()).Where(f => f.Field == 1))
                .SelectMany(entry => Fields(entry.Value.ToArray()).Where(f => f.Field == 1))
                .Select(block => block.Value.ToArray()),
        ];
    }

    /// <summary>Message { payload = 3 { prefix = 1: cid prefix, data = 2: block } } for a raw sha2-256 block.</summary>
    public static byte[] Payload(byte[] block)
    {
        // CID prefix: version 1, codec raw, multihash sha2-256, digest length 32.
        byte[] prefix = [0x01, 0x55, 0x12, 0x20];
        return Bytes(3, [.. Bytes(1, prefix), .. Bytes(2, block)]);
    }

    /// <summary>The blocks of a message (both the 1.0.0 <c>blocks</c> and 1.1.0+ <c>payload</c> fields) and whether it says DONT_HAVE.</summary>
    /// <exception cref="InvalidDataException">The message is not valid protobuf.</exception>
    public static (IReadOnlyList<byte[]> Blocks, bool DontHave) Read(byte[] message)
    {
        List<byte[]> blocks = [];
        bool dontHave = false;
        foreach ((int field, ReadOnlyMemory<byte> value) in Fields(message))
        {
            switch (field)
            {
                case 2:
                    blocks.Add(value.ToArray());
                    break;
                case 3:
                    blocks.AddRange(Fields(value.ToArray()).Where(f => f.Field == 2).Select(f => f.Value.ToArray()));
                    break;
                case 4:
                    dontHave |= Fields(value.ToArray()).Any(f => f is { Field: 2, Value.Length: > 0 } && f.Value.Span[0] == 1);
                    break;
            }
        }

        return (blocks, dontHave);
    }

    private static List<(int Field, ReadOnlyMemory<byte> Value)> Fields(byte[] message)
    {
        List<(int, ReadOnlyMemory<byte>)> fields = [];
        int position = 0;
        while (position < message.Length)
        {
            ulong tag = ReadVarint(message, ref position);
            int field = (int)(tag >> 3);
            int start = position;
            switch (tag & 7)
            {
                case 0:
                    ReadVarint(message, ref position);
                    fields.Add((field, message.AsMemory(start, position - start)));
                    break;
                case 2:
                    ulong length = ReadVarint(message, ref position);
                    if (length > (ulong)(message.Length - position))
                    {
                        throw new InvalidDataException("truncated Bitswap message");
                    }

                    fields.Add((field, message.AsMemory(position, (int)length)));
                    position += (int)length;
                    break;
                case 1:
                    position += 8;
                    break;
                case 5:
                    position += 4;
                    break;
                default:
                    throw new InvalidDataException($"unsupported protobuf wire type {tag & 7}");
            }
        }

        return position == message.Length ? fields : throw new InvalidDataException("truncated Bitswap message");
    }

    private static byte[] Bytes(int field, byte[] value) => [.. Varint((ulong)((field << 3) | 2)), .. Varint((ulong)value.Length), .. value];

    private static byte[] Varint(ulong value)
    {
        List<byte> bytes = [];
        do
        {
            byte low = (byte)(value & 0x7F);
            value >>= 7;
            bytes.Add(value == 0 ? low : (byte)(low | 0x80));
        }
        while (value != 0);
        return [.. bytes];
    }

    private static ulong ReadVarint(byte[] data, ref int position)
    {
        ulong value = 0;
        for (int shift = 0; shift < 64; shift += 7)
        {
            if (position >= data.Length)
            {
                break;
            }

            byte b = data[position++];
            value |= (ulong)(b & 0x7F) << shift;
            if ((b & 0x80) == 0)
            {
                return value;
            }
        }

        throw new InvalidDataException("truncated Bitswap message");
    }
}
