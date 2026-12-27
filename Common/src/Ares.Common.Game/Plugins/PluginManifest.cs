using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Ares.Common.Game.Plugins;

/// <summary>The installed plugins cannot be used; the message names the plugin and tells the operator why.</summary>
public sealed class PluginException : Exception
{
    /// <summary>Creates the exception.</summary>
    public PluginException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with the failure that caused it.</summary>
    public PluginException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary><c>plugin.json</c>: what a plugin is, and which other plugins it needs or does not work with.</summary>
/// <param name="Id">Its id, which is the name of its folder too.</param>
/// <param name="Name">What operators read.</param>
/// <param name="Version">Its version, in whatever form its author likes.</param>
/// <param name="Requires">Ids of the plugins it does not work without. They load before it.</param>
/// <param name="After">Ids of plugins that load before it when they are installed.</param>
/// <param name="Incompatible">Ids of plugins it does not work with.</param>
public sealed partial record PluginManifest(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("version")] string Version,
    [property: JsonPropertyName("requires")] IReadOnlyList<string>? Requires = null,
    [property: JsonPropertyName("after")] IReadOnlyList<string>? After = null,
    [property: JsonPropertyName("incompatible")] IReadOnlyList<string>? Incompatible = null)
{
    /// <summary>The name of the file in a plugin's folder.</summary>
    public const string FileName = "plugin.json";

    private static readonly JsonSerializerOptions s_options = new()
    {
        AllowDuplicateProperties = false,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    /// <summary>Reads the manifest of the plugin in <paramref name="directory"/>.</summary>
    /// <exception cref="PluginException">There is none, or it is malformed.</exception>
    internal static PluginManifest Read(string directory)
    {
        string folder = Path.GetFileName(directory);
        string path = Path.Combine(directory, FileName);
        if (!File.Exists(path))
        {
            throw new PluginException($"plugin {folder}: {directory} has no {FileName}. Every folder in the plugins folder is a plugin.");
        }

        PluginManifest manifest;
        try
        {
            using Stream stream = File.OpenRead(path);
            manifest = JsonSerializer.Deserialize<PluginManifest>(stream, s_options) ?? throw new PluginException($"plugin {folder}: {path} is empty (null).");
        }
        catch (JsonException error)
        {
            throw new PluginException($"plugin {folder}: {path} is not a manifest this ARES understands: {error.Message}", error);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new PluginException($"plugin {folder}: cannot read {path}: {error.Message}", error);
        }

        if (!IdPattern().IsMatch(manifest.Id) || manifest.Id != folder)
        {
            throw new PluginException($"plugin {folder}: the id in {path} is \"{manifest.Id}\". It must be the name of the folder, "
                + "in lowercase letters, digits and hyphens.");
        }

        IEnumerable<string?> others = [.. manifest.Requires ?? [], .. manifest.After ?? [], .. manifest.Incompatible ?? []];
        return string.IsNullOrWhiteSpace(manifest.Name) || string.IsNullOrWhiteSpace(manifest.Version) || others.Contains(null)
            ? throw new PluginException($"plugin {folder}: {path} needs a name and a version, and only ids in its lists.")
            : manifest;
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex IdPattern();
}
