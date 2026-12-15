using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Ares.Common.Ipfs;

/// <summary>
/// Downloads an <c>ipfs://&lt;cid&gt;</c> source. Content routing (the Delegated Routing V1 HTTP API) lists the nodes
/// that hold the CID; ARES tries the ones that serve HTTP first, then the ones that speak Bitswap. It never announces
/// anything, so fetching does not make it a provider. Every download is checked against the CID.
/// </summary>
public static class IpfsSource
{
    /// <summary>The source prefix.</summary>
    public const string Scheme = "ipfs://";

    /// <summary>Content routing services asked which nodes hold a CID, in order (the IPFS DHT and the IPNI index).</summary>
    public static IReadOnlyList<string> Routers { get; } = ["https://delegated-ipfs.dev", "https://cid.contact"];

    private const string GatewayProtocol = "transport-ipfs-gateway-http";
    private const string BitswapProtocol = "transport-bitswap";
    private const int MaxRoutingBytes = 1024 * 1024;
    private const int MaxPeers = 10;

    /// <summary>One node a routing service listed.</summary>
    private sealed record Provider(string Id, bool Http, bool Bitswap, IReadOnlyList<string> Addrs);

    /// <summary>The downloads to try for <paramref name="source"/>, each named for messages.</summary>
    internal static IEnumerable<(string Name, Func<string> Read)> Downloads(HttpClient http, IBitswapFetcher bitswap, string source,
        TimeSpan timeout, int maxBytes, List<string> failures)
    {
        // Not parsed with Uri: it would lower-case the host part.
        string cid = source[Scheme.Length..].Trim('/');
        if (RawCid.Decode(cid) is not { } binary)
        {
            failures.Add($"{source}: not a raw CIDv1 address (bafkrei…, the SHA-256 of a single file); "
                + "upload the keys file as one file with CID version 1");
            yield break;
        }

        byte[] digest = binary[RawCid.DigestOffset..];
        HashSet<string> triedUrls = new(StringComparer.Ordinal);
        Dictionary<string, Provider> bitswapPeers = new(StringComparer.Ordinal);
        foreach (string router in Routers)
        {
            List<Provider>? providers = Lookup(http, router, $"providers/{cid}", "Providers", source, failures);
            if (providers is null)
            {
                continue;
            }

            if (providers.Count == 0)
            {
                failures.Add($"{source} via {router}: no provider listed");
            }

            foreach (Provider provider in providers)
            {
                if (provider.Bitswap && bitswapPeers.Count < MaxPeers)
                {
                    bitswapPeers.TryAdd(provider.Id, provider);
                }

                if (!provider.Http)
                {
                    continue;
                }

                foreach (string gateway in provider.Addrs.Select(GatewayUrl).OfType<string>().Where(triedUrls.Add).Take(MaxPeers))
                {
                    string url = $"{gateway}/ipfs/{cid}?format=raw";
                    yield return (url, () => Verified(ArchiveKeysLoader.Fetch(http, url, "application/vnd.ipld.raw", maxBytes), digest));
                }
            }
        }

        foreach (Provider peer in bitswapPeers.Values)
        {
            string name = $"{source} from peer {peer.Id} over Bitswap";
            List<string> addresses = DialAddresses(peer.Id, peer.Addrs);
            if (addresses.Count == 0)
            {
                // Providers found in the DHT may be listed without addresses; look the peer itself up.
                addresses = Routers.Select(router => Lookup(http, router, $"peers/{peer.Id}", "Peers", source, []))
                    .OfType<List<Provider>>()
                    .SelectMany(found => found.Where(p => p.Id == peer.Id))
                    .Select(p => DialAddresses(p.Id, p.Addrs))
                    .FirstOrDefault(found => found.Count > 0) ?? [];
            }

            if (addresses.Count == 0)
            {
                failures.Add($"{name}: no public TCP address");
                continue;
            }

            yield return (name, () => Verified(bitswap.Fetch(addresses, binary, timeout), digest));
        }
    }

    /// <summary>The nodes a routing service lists, or null (with the failure recorded) when it cannot be asked.</summary>
    private static List<Provider>? Lookup(HttpClient http, string router, string path, string listName, string source, List<string> failures)
    {
        try
        {
            using JsonDocument reply = JsonDocument.Parse(ArchiveKeysLoader.Fetch(http, $"{router}/routing/v1/{path}", "application/json", MaxRoutingBytes));
            List<Provider> providers = [];
            if (!reply.RootElement.TryGetProperty(listName, out JsonElement list) || list.ValueKind != JsonValueKind.Array)
            {
                return providers;
            }

            foreach (JsonElement entry in list.EnumerateArray())
            {
                if (!entry.TryGetProperty("ID", out JsonElement id) || id.ValueKind != JsonValueKind.String)
                {
                    continue;
                }

                string[] protocols = Strings(entry, "Protocols");
                providers.Add(new Provider(id.GetString()!, protocols.Contains(GatewayProtocol), protocols.Contains(BitswapProtocol), Strings(entry, "Addrs")));
            }

            return providers;
        }
        catch (Exception error) when (error is IOException or FormatException or HttpRequestException or TaskCanceledException
            or JsonException or InvalidOperationException)
        {
            failures.Add($"{source} via {router}: {ArchiveKeysLoader.Describe(error)}");
            return null;
        }
    }

    private static string[] Strings(JsonElement entry, string name)
    {
        return entry.TryGetProperty(name, out JsonElement values) && values.ValueKind == JsonValueKind.Array
            ? [.. values.EnumerateArray().Where(value => value.ValueKind == JsonValueKind.String).Select(value => value.GetString()!)]
            : [];
    }

    /// <summary>
    /// Turns a multiaddr such as <c>/dns4/host/tcp/443/https</c> or <c>/ip4/1.2.3.4/tcp/8080/http</c> into a gateway base
    /// URL; null for addresses that are not plain HTTP(S).
    /// </summary>
    private static string? GatewayUrl(string multiaddr)
    {
        if (TcpEndpoint(multiaddr) is not ({ } host, var port, { } rest))
        {
            return null;
        }

        string? scheme = rest switch
        {
            "https" or "tls/http" => "https",
            "http" => "http",
            _ => null,
        };
        if (scheme is null)
        {
            return null;
        }

        bool defaultPort = (scheme == "https" && port == 443) || (scheme == "http" && port == 80);
        return defaultPort ? $"{scheme}://{host}" : string.Create(CultureInfo.InvariantCulture, $"{scheme}://{host}:{port}");
    }

    /// <summary>
    /// The peer's plain TCP addresses (the only transport ARES dials), with <c>/p2p/&lt;id&gt;</c> appended. Private,
    /// loopback and link-local IPs are skipped, so ARES never probes the operator's own network.
    /// </summary>
    private static List<string> DialAddresses(string peerId, IReadOnlyList<string> multiaddrs)
    {
        List<string> addresses = [];
        foreach (string multiaddr in multiaddrs)
        {
            if (TcpEndpoint(multiaddr) is not ({ } host, _, "") || IsLocal(host))
            {
                continue;
            }

            string address = $"{multiaddr.TrimEnd('/')}/p2p/{peerId}";
            if (!addresses.Contains(address))
            {
                addresses.Add(address);
            }
        }

        return addresses;
    }

    /// <summary>Splits <c>/ip4|ip6|dns|dns4|dns6/&lt;host&gt;/tcp/&lt;port&gt;[/rest]</c>; null for anything else.</summary>
    private static (string Host, ushort Port, string Protocols)? TcpEndpoint(string multiaddr)
    {
        string[] parts = multiaddr.Split('/');
        if (parts.Length < 5 || parts[0].Length != 0 || parts[3] != "tcp"
            || !ushort.TryParse(parts[4], NumberStyles.None, CultureInfo.InvariantCulture, out ushort port))
        {
            return null;
        }

        string host = parts[1] switch
        {
            "dns" or "dns4" or "dns6" or "ip4" => parts[2],
            "ip6" => $"[{parts[2]}]",
            _ => "",
        };
        return host.Length > 0 && host.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or ':' or '[' or ']')
            ? (host, port, string.Join('/', parts[5..]))
            : null;
    }

    private static bool IsLocal(string host)
    {
        if (!IPAddress.TryParse(host.Trim('[', ']'), out IPAddress? address))
        {
            return host.Equals("localhost", StringComparison.OrdinalIgnoreCase);
        }

        if (IPAddress.IsLoopback(address) || address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.IsIPv6UniqueLocal)
        {
            return true;
        }

        byte[] bytes = address.GetAddressBytes();
        return address.AddressFamily == AddressFamily.InterNetwork && (bytes[0] is 10 or 0
            || (bytes[0] == 172 && bytes[1] is >= 16 and <= 31)
            || (bytes[0] == 192 && bytes[1] == 168)
            || (bytes[0] == 169 && bytes[1] == 254)
            || (bytes[0] == 100 && bytes[1] is >= 64 and <= 127));
    }

    private static string Verified(byte[] content, byte[] digest)
    {
        return SHA256.HashData(content).AsSpan().SequenceEqual(digest)
            ? Encoding.UTF8.GetString(content)
            : throw new FormatException("the downloaded file does not match the CID");
    }
}
