using Ares.Common.Ipfs;
using Nethermind.Libp2p.Core;

namespace Ares.Common.Tests;

/// <summary>The Bitswap client against a real libp2p peer on loopback that answers like Kubo: on a stream it opens back.</summary>
public sealed class BitswapFetcherTests
{
    private static readonly byte[] s_block = [.. "pak-key = 0x00\n"u8];

    [Fact]
    public async Task A_block_is_fetched_from_a_peer_over_tcp_and_checked()
    {
        byte[] cid = RawCid.Of(s_block);
        await using BitswapPeerFactoryBuilder builder = new();
        builder.AddProtocol(new BitswapServer(cid, s_block));
        await using ILocalPeer provider = builder.Build().Create();
        await provider.StartListenAsync(["/ip4/127.0.0.1/tcp/0"], TestContext.Current.CancellationToken);

        byte[] fetched = await BitswapFetcher.FetchAsync([Address(provider)], cid, TimeSpan.FromSeconds(20));

        Assert.Equal(s_block, fetched);
    }

    [Fact]
    public async Task A_peer_that_never_sends_the_block_times_out_as_an_io_error()
    {
        await using BitswapPeerFactoryBuilder builder = new();
        builder.AddProtocol(new BitswapServer(RawCid.Of(s_block), s_block));
        await using ILocalPeer provider = builder.Build().Create();
        await provider.StartListenAsync(["/ip4/127.0.0.1/tcp/0"], TestContext.Current.CancellationToken);

        IOException error = await Assert.ThrowsAsync<IOException>(
            () => BitswapFetcher.FetchAsync([Address(provider)], RawCid.Of("other"u8), TimeSpan.FromSeconds(2)));

        Assert.Contains("no block within 2 s", error.Message, StringComparison.Ordinal);
    }

    private static string Address(ILocalPeer peer)
    {
        string address = peer.ListenAddresses.First().ToString();
        return address.Contains("/p2p/", StringComparison.Ordinal) ? address : $"{address}/p2p/{peer.Identity.PeerId}";
    }

    /// <summary>Serves one block: reads a want and, when it asks for the block, opens a stream back carrying it.</summary>
    private sealed class BitswapServer(byte[] cid, byte[] block) : SymmetricSessionProtocol, ISessionProtocol
    {
        public string Id => BitswapMessages.ProtocolId;

        protected override async Task ConnectAsync(IChannel channel, ISessionContext context, bool isListener)
        {
            if (!isListener)
            {
                await channel.WriteSizeAndDataAsync(BitswapMessages.Payload(block));
                return;
            }

            int length = await channel.ReadVarintAsync();
            using ReadResult read = await channel.ReadAsync(length);
            if (BitswapMessages.Wanted(read.Data.ToArray()).Any(wanted => wanted.AsSpan().SequenceEqual(cid)))
            {
                await context.DialAsync(this);
            }
        }
    }
}
