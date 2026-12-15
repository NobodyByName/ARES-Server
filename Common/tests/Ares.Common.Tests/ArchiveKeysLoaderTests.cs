using System.Net;
using System.Text;
using Ares.Common.Archives;
using Ares.Common.Ipfs;

namespace Ares.Common.Tests;

public sealed class ArchiveKeysLoaderTests : IDisposable
{
    private const string TocLine = "\ntoc-key = A0A1A2A3A4A5A6A7A8A9AAABACADAEAFB0B1B2B3B4B5B6B7B8B9BABBBCBDBEBF\n";
    private const string OtherBuild = """
        pak-key = 1F1E1D1C1B1A191817161514131211100F0E0D0C0B0A09080706050403020100
        container-key = 8, 7, 6, 5, 4, 3, 2, 1
        """;

    private readonly string _directory = Directory.CreateTempSubdirectory("ares-keys-").FullName;

    private string Cache => Path.Combine(_directory, "cache", "archive-keys.txt");

    public void Dispose()
    {
        Directory.Delete(_directory, recursive: true);
    }

    [Fact]
    public void The_first_usable_local_file_wins()
    {
        string other = Write("other.txt", OtherBuild);
        string keys = Write("keys.txt", ArchiveKeysTests.DummyFile);

        LoadedArchiveKeys loaded = Load([Path.Combine(_directory, "missing.txt"), other, keys]);

        Assert.Equal(keys, loaded.Source);
        Assert.Equal(ArchiveKeysTests.DummySha256, loaded.Keys.Fingerprint());
        Assert.False(File.Exists(Cache));
    }

    [Fact]
    public void Network_keys_are_cached_and_the_cache_is_used_next_time()
    {
        Gateway first = new(_ => (HttpStatusCode.OK, ArchiveKeysTests.DummyFile));
        LoadedArchiveKeys fetched = Load(["https://keys.example/arc.txt"], first);

        Assert.Equal("https://keys.example/arc.txt", fetched.Source);
        Assert.Equal(["https://keys.example/arc.txt"], first.Requests);
        Assert.True(File.Exists(Cache));

        Gateway down = new(_ => (HttpStatusCode.InternalServerError, ""));
        LoadedArchiveKeys cached = Load(["https://keys.example/arc.txt"], down);

        Assert.Equal(Cache, cached.Source);
        Assert.Empty(down.Requests);
    }

    [Fact]
    public void Ipfs_sources_are_found_through_routing_and_checked_against_the_cid()
    {
        string cid = CidOf(ArchiveKeysTests.DummyFile);
        const string Providers = """
            {"Providers": [
              {"ID": "peer-a", "Protocols": ["transport-bitswap"], "Addrs": ["/dnsaddr/bitswap.example"]},
              {"ID": "peer-b", "Protocols": ["transport-ipfs-gateway-http"], "Addrs": ["/dns4/liar.example/tcp/443/https"]},
              {"ID": "peer-c", "Protocols": ["transport-ipfs-gateway-http"], "Addrs": ["/dns4/good.example/tcp/8443/https", "/ip4/198.51.100.9/udp/4001/quic-v1"]}
            ]}
            """;
        Gateway gateway = new(url => url switch
        {
            _ when url.StartsWith(IpfsSource.Routers[0], StringComparison.Ordinal) => (HttpStatusCode.TooManyRequests, ""),
            _ when url.StartsWith(IpfsSource.Routers[1], StringComparison.Ordinal) => (HttpStatusCode.OK, Providers),
            _ when url.StartsWith("https://liar.example/", StringComparison.Ordinal) => (HttpStatusCode.OK, ArchiveKeysTests.DummyFile + "# changed\n"),
            _ => (HttpStatusCode.OK, ArchiveKeysTests.DummyFile),
        });

        LoadedArchiveKeys loaded = Load([$"ipfs://{cid}"], gateway);

        Assert.Equal($"https://good.example:8443/ipfs/{cid}?format=raw", loaded.Source);
        Assert.Equal(
            [
                $"{IpfsSource.Routers[0]}/routing/v1/providers/{cid}",
                $"{IpfsSource.Routers[1]}/routing/v1/providers/{cid}",
                $"https://liar.example/ipfs/{cid}?format=raw",
                $"https://good.example:8443/ipfs/{cid}?format=raw",
            ],
            gateway.Requests);
    }

    [Fact]
    public void Ipfs_failures_name_the_routers_and_the_mismatching_nodes()
    {
        string cid = CidOf(ArchiveKeysTests.DummyFile);
        Gateway gateway = new(url => url.StartsWith(IpfsSource.Routers[0], StringComparison.Ordinal)
            ? (HttpStatusCode.OK, """{"Providers": [{"ID": "peer-b", "Protocols": ["transport-ipfs-gateway-http"], "Addrs": ["/dns4/liar.example/tcp/443/https"]}]}""")
            : url.StartsWith(IpfsSource.Routers[1], StringComparison.Ordinal)
                ? (HttpStatusCode.OK, """{"Providers": null}""")
                : (HttpStatusCode.OK, OtherBuild));

        ArchiveKeysException error = Assert.Throws<ArchiveKeysException>(() => Load(
            [$"ipfs://{cid}", "ipfs://QmYwAPJzv5CZsnA625s3Xf2nemtYgPpHdWEz79ojWnPbdG"], gateway));

        Assert.Contains($"https://liar.example/ipfs/{cid}?format=raw: the downloaded file does not match the CID", error.Message, StringComparison.Ordinal);
        Assert.Contains($"ipfs://{cid} via {IpfsSource.Routers[1]}: no provider listed", error.Message, StringComparison.Ordinal);
        Assert.Contains("ipfs://QmYwAPJzv5CZsnA625s3Xf2nemtYgPpHdWEz79ojWnPbdG: not a raw CIDv1 address", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Bitswap_peers_are_tried_after_http_gateways_on_public_tcp_addresses_only()
    {
        string cid = CidOf(ArchiveKeysTests.DummyFile);
        const string Providers = """
            {"Providers": [
              {"ID": "gw", "Protocols": ["transport-ipfs-gateway-http"], "Addrs": ["/dns4/gone.example/tcp/443/https"]},
              {"ID": "12D3KooWHome", "Protocols": ["transport-bitswap"], "Addrs": [
                "/ip4/169.254.10.20/tcp/4001", "/ip4/203.0.113.7/tcp/4001", "/ip4/203.0.113.7/udp/4001/quic-v1", "/dns4/home.example/tcp/4001/ws"]}
            ]}
            """;
        Gateway gateway = new(url => url.StartsWith(IpfsSource.Routers[0], StringComparison.Ordinal)
            ? (HttpStatusCode.OK, Providers)
            : (HttpStatusCode.NotFound, ""));
        FakeBitswap bitswap = new(_ => Encoding.UTF8.GetBytes(ArchiveKeysTests.DummyFile));

        LoadedArchiveKeys loaded = Load([$"ipfs://{cid}"], gateway, bitswap: bitswap);

        Assert.Equal($"ipfs://{cid} from peer 12D3KooWHome over Bitswap", loaded.Source);
        Assert.Contains($"https://gone.example/ipfs/{cid}?format=raw", gateway.Requests);
        Assert.Equal(["/ip4/203.0.113.7/tcp/4001/p2p/12D3KooWHome"], Assert.Single(bitswap.Calls));
    }

    [Fact]
    public void A_bitswap_peer_listed_without_addresses_is_looked_up_and_its_block_checked()
    {
        string cid = CidOf(ArchiveKeysTests.DummyFile);
        Gateway gateway = new(url => url switch
        {
            _ when url.EndsWith($"/routing/v1/providers/{cid}", StringComparison.Ordinal)
                => (HttpStatusCode.OK, """{"Providers": [{"ID": "12D3KooWBare", "Protocols": ["transport-bitswap"], "Addrs": []}]}"""),
            _ when url.EndsWith("/routing/v1/peers/12D3KooWBare", StringComparison.Ordinal)
                => (HttpStatusCode.OK, """{"Peers": [{"ID": "12D3KooWBare", "Protocols": ["transport-bitswap"], "Addrs": ["/ip4/198.51.100.4/tcp/4001"]}]}"""),
            _ => (HttpStatusCode.NotFound, ""),
        });
        FakeBitswap bitswap = new(_ => Encoding.UTF8.GetBytes(OtherBuild));

        ArchiveKeysException error = Assert.Throws<ArchiveKeysException>(() => Load([$"ipfs://{cid}"], gateway, bitswap: bitswap));

        Assert.Equal(["/ip4/198.51.100.4/tcp/4001/p2p/12D3KooWBare"], Assert.Single(bitswap.Calls));
        Assert.Contains($"ipfs://{cid} from peer 12D3KooWBare over Bitswap: the downloaded file does not match the CID", error.Message,
            StringComparison.Ordinal);
    }

    [Fact]
    public void A_stale_cache_is_skipped_and_refreshed()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Cache)!);
        File.WriteAllText(Cache, OtherBuild);
        Gateway gateway = new(_ => (HttpStatusCode.OK, ArchiveKeysTests.DummyFile));

        LoadedArchiveKeys loaded = Load(["https://keys.example/arc.txt"], gateway);

        Assert.Equal("https://keys.example/arc.txt", loaded.Source);
        Assert.Equal(ArchiveKeysTests.DummySha256, ArchiveKeys.Parse(File.ReadAllText(Cache)).Fingerprint());
    }

    [Fact]
    public void Every_failure_is_reported_when_no_source_works()
    {
        string other = Write("other.txt", OtherBuild);
        string noToc = Write("keys.txt", ArchiveKeysTests.DummyFile);
        Gateway gateway = new(url => url.EndsWith("big", StringComparison.Ordinal)
            ? (HttpStatusCode.OK, new string('#', 70 * 1024))
            : (HttpStatusCode.NotFound, ""));

        ArchiveKeysException error = Assert.Throws<ArchiveKeysException>(() => Load(
            [other, noToc, "https://keys.example/big", "https://keys.example/gone", "ipfs://not a cid"], gateway, requireTocKey: true));

        Assert.Contains($"{other}: these keys are not the supported game build's", error.Message, StringComparison.Ordinal);
        Assert.Contains($"{noToc}: no toc-key line", error.Message, StringComparison.Ordinal);
        Assert.Contains("https://keys.example/big: larger than 64 KiB", error.Message, StringComparison.Ordinal);
        Assert.Contains("https://keys.example/gone: ", error.Message, StringComparison.Ordinal);
        Assert.Contains("ipfs://not a cid: not a raw CIDv1 address", error.Message, StringComparison.Ordinal);
        Assert.False(File.Exists(Cache));
    }

    [Fact]
    public void A_toc_key_is_found_when_required()
    {
        string keys = Write("keys.txt", ArchiveKeysTests.DummyFile + TocLine);

        Assert.NotNull(Load([keys], requireTocKey: true).Keys.TocKey);
    }

    [Fact]
    public void Sources_split_on_commas_and_only_urls_are_remote()
    {
        Assert.Equal(["a.txt", "ipfs://bafy", "https://x/y"], ArchiveKeysLoader.SplitSources(" a.txt, ,ipfs://bafy ,https://x/y "));
        Assert.True(ArchiveKeysLoader.IsRemote("IPFS://bafy"));
        Assert.True(ArchiveKeysLoader.IsRemote("http://127.0.0.1:8080/ipfs/bafy"));
        Assert.False(ArchiveKeysLoader.IsRemote("/srv/ares/archive-keys.txt"));
    }

    private LoadedArchiveKeys Load(IReadOnlyList<string> sources, Gateway? gateway = null, bool requireTocKey = false, FakeBitswap? bitswap = null)
    {
        return ArchiveKeysLoader.Load(sources, ArchiveKeysTests.DummySha256, requireTocKey, Cache,
            gateway ?? new Gateway(_ => throw new InvalidOperationException("no network in this test")),
            bitswap ?? new FakeBitswap(_ => throw new InvalidOperationException("no Bitswap in this test")));
    }

    /// <summary>The raw CIDv1 of <paramref name="text"/>'s UTF-8 bytes, as an IPFS upload of the file would name it.</summary>
    private static string CidOf(string text) => RawCid.Encode(RawCid.Of(Encoding.UTF8.GetBytes(text)));

    private string Write(string name, string text)
    {
        string path = Path.Combine(_directory, name);
        File.WriteAllText(path, text);
        return path;
    }

    /// <summary>Answers Bitswap downloads and records the addresses each was asked to dial.</summary>
    private sealed class FakeBitswap(Func<IReadOnlyList<string>, byte[]> answer) : IBitswapFetcher
    {
        public List<IReadOnlyList<string>> Calls { get; } = [];

        public byte[] Fetch(IReadOnlyList<string> addresses, byte[] cid, TimeSpan timeout)
        {
            Calls.Add(addresses);
            return answer(addresses);
        }
    }

    /// <summary>Answers requests synchronously, as the loader sends them, and records their URLs.</summary>
    private sealed class Gateway(Func<string, (HttpStatusCode Status, string Body)> answer) : HttpMessageHandler
    {
        public List<string> Requests { get; } = [];

        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string url = request.RequestUri!.OriginalString;
            Requests.Add(url);
            (HttpStatusCode status, string body) = answer(url);
            return new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8) };
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Send(request, cancellationToken));
        }
    }
}
