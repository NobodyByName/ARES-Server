using System.Globalization;
using System.Text;
using Ares.Common.Archives;

namespace Ares.Common.Ipfs;

/// <summary>The keys an <see cref="ArchiveKeysLoader"/> found and where they came from.</summary>
/// <param name="Keys">The keys, matching the supported game build.</param>
/// <param name="Source">The source that held them, for messages (a path, a URL, an IPFS peer, or the cache file).</param>
public sealed record LoadedArchiveKeys(ArchiveKeys Keys, string Source);

/// <summary>None of the configured sources held usable keys; the message lists every source and why.</summary>
public sealed class ArchiveKeysException(string message) : Exception(message);

/// <summary>
/// Loads the archive keys from the first usable source of a list. A source is a local keys file, an
/// <c>http(s)://</c> URL, or <c>ipfs://&lt;cid&gt;</c>: ARES asks IPFS content routing which nodes hold the CID and
/// downloads it from one of them, over HTTP when the node offers it and over Bitswap otherwise, always as a client that
/// announces nothing. Downloads are checked against the CID. Keys from the network are cached per game build, so later
/// starts read the cache and need no network until the game build changes.
/// </summary>
public static class ArchiveKeysLoader
{
    private const int MaxBytes = 64 * 1024;
    private static readonly TimeSpan s_timeout = TimeSpan.FromSeconds(30);

    /// <summary>The cache file of a game build's keys, shared by ARES-Host and ARES-GameDataExtract.</summary>
    /// <param name="steamBuildId">The supported Steam build id.</param>
    public static string DefaultCacheFile(int steamBuildId)
    {
        string data = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify);
        return Path.Combine(data.Length > 0 ? data : Path.GetTempPath(), "ARES",
            string.Create(CultureInfo.InvariantCulture, $"archive-keys-{steamBuildId}.txt"));
    }

    /// <summary>Splits a comma-separated source list, dropping empty entries.</summary>
    public static IReadOnlyList<string> SplitSources(string value)
    {
        return value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    /// <summary>Whether a source is read from the network rather than a local file.</summary>
    public static bool IsRemote(string source)
    {
        return source.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || source.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || source.StartsWith(IpfsSource.Scheme, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Returns the keys of the first source, in order, that holds keys of the supported build. Before the first network
    /// source, a cached copy of this build's keys is used when there is one.
    /// </summary>
    /// <param name="sources">Local paths (already resolved), <c>http(s)://</c> URLs or <c>ipfs://&lt;cid&gt;</c> addresses.</param>
    /// <param name="expectedSha256">The supported build's <see cref="ArchiveKeys.Fingerprint"/>.</param>
    /// <param name="requireTocKey">Whether a source without a <c>toc-key</c> line is unusable.</param>
    /// <param name="cacheFile">Where keys from the network are cached.</param>
    /// <param name="handler">HTTP handler for tests; null uses the default one.</param>
    /// <param name="bitswap">Bitswap client for tests; null uses <see cref="BitswapFetcher"/>.</param>
    /// <exception cref="ArchiveKeysException">No source held usable keys.</exception>
    public static LoadedArchiveKeys Load(IReadOnlyList<string> sources, string expectedSha256, bool requireTocKey, string cacheFile,
        HttpMessageHandler? handler = null, IBitswapFetcher? bitswap = null)
    {
        if (sources.Count == 0)
        {
            throw new ArchiveKeysException("no archive keys source is configured");
        }

        List<string> failures = [];
        bool cacheChecked = false;
        HttpClient? http = null;
        try
        {
            foreach (string source in sources)
            {
                if (!IsRemote(source))
                {
                    if (TryUse(source, () => File.ReadAllText(source), expectedSha256, requireTocKey, failures, out _) is { } local)
                    {
                        return new LoadedArchiveKeys(local, source);
                    }

                    continue;
                }

                if (!cacheChecked)
                {
                    cacheChecked = true;
                    if (File.Exists(cacheFile)
                        && TryUse($"cached copy {cacheFile}", () => File.ReadAllText(cacheFile), expectedSha256, requireTocKey, failures, out _) is { } cached)
                    {
                        return new LoadedArchiveKeys(cached, cacheFile);
                    }
                }

                http ??= new HttpClient(handler ?? new SocketsHttpHandler(), disposeHandler: handler is null) { Timeout = s_timeout };
                foreach ((string name, Func<string> read) in Downloads(http, bitswap ?? new BitswapFetcher(), source, failures))
                {
                    if (TryUse(name, read, expectedSha256, requireTocKey, failures, out string? text) is not { } remote)
                    {
                        continue;
                    }

                    WriteCache(cacheFile, text!);
                    return new LoadedArchiveKeys(remote, name);
                }
            }
        }
        finally
        {
            http?.Dispose();
        }

        throw new ArchiveKeysException(
            $"no source holds the supported game build's archive keys:{Environment.NewLine}  {string.Join(Environment.NewLine + "  ", failures)}");
    }

    /// <summary>Describes a failed read in a few words.</summary>
    internal static string Describe(Exception error)
    {
        return error switch
        {
            FileNotFoundException or DirectoryNotFoundException => "not found",
            TaskCanceledException => $"no answer within {s_timeout.TotalSeconds:F0} s",
            _ => error.Message.Length > 200 ? error.Message[..200] + "…" : error.Message,
        };
    }

    /// <summary>GETs a URL, failing on an error status or a body larger than <paramref name="maxBytes"/>.</summary>
    internal static byte[] Fetch(HttpClient http, string url, string accept, int maxBytes)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("ARES");
        request.Headers.Accept.ParseAdd(accept);
        using HttpResponseMessage response = http.Send(request, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        using Stream body = response.Content.ReadAsStream();
        byte[] buffer = new byte[maxBytes + 1];
        int length = 0;
        int read;
        while (length < buffer.Length && (read = body.Read(buffer, length, buffer.Length - length)) > 0)
        {
            length += read;
        }

        return length > maxBytes ? throw new FormatException($"larger than {maxBytes / 1024} KiB") : buffer[..length];
    }

    /// <summary>The downloads to try for a network source, each named for messages.</summary>
    private static IEnumerable<(string Name, Func<string> Read)> Downloads(HttpClient http, IBitswapFetcher bitswap, string source,
        List<string> failures)
    {
        return source.StartsWith(IpfsSource.Scheme, StringComparison.OrdinalIgnoreCase)
            ? IpfsSource.Downloads(http, bitswap, source, s_timeout, MaxBytes, failures)
            : [(source, () => Encoding.UTF8.GetString(Fetch(http, source, "*/*", MaxBytes)))];
    }

    private static ArchiveKeys? TryUse(string source, Func<string> read, string expectedSha256, bool requireTocKey, List<string> failures,
        out string? text)
    {
        string problem;
        text = null;
        try
        {
            text = read();
            ArchiveKeys keys = ArchiveKeys.Parse(text);
            if (keys.Fingerprint() != expectedSha256)
            {
                problem = "these keys are not the supported game build's";
            }
            else if (requireTocKey && keys.TocKey is null)
            {
                problem = "no toc-key line";
            }
            else
            {
                return keys;
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException or HttpRequestException
            or TaskCanceledException or NotSupportedException or ArgumentException)
        {
            problem = Describe(error);
        }

        failures.Add($"{source}: {problem}");
        return null;
    }

    private static void WriteCache(string cacheFile, string text)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(cacheFile)!);
            string temporary = cacheFile + ".tmp";
            File.WriteAllText(temporary, text);
            File.Move(temporary, cacheFile, overwrite: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // The keys still work for this run; the next start fetches them again.
        }
    }
}
