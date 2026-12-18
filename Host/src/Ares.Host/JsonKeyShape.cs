using System.Text.Json;
using System.Text.Json.Nodes;

namespace Ares.Host;

/// <summary>
/// The member names of a JSON value at every depth, without its values: an object becomes an object of its members'
/// shapes, an array a one-element array with the merged shape of its items (empty when it has none), and anything
/// else its type name.
/// </summary>
internal static class JsonKeyShape
{
    /// <summary>The shape of <paramref name="value"/>.</summary>
    public static JsonNode Of(JsonElement value)
    {
        return value.ValueKind switch
        {
            JsonValueKind.Object => Merge(null, value),
            JsonValueKind.Array => ArrayShape(value),
            JsonValueKind.String => "string",
            JsonValueKind.Number => "number",
            JsonValueKind.True or JsonValueKind.False => "boolean",
            _ => "null",
        };
    }

    private static JsonArray ArrayShape(JsonElement array)
    {
        JsonNode? merged = array.EnumerateArray().Aggregate<JsonElement, JsonNode?>(null,
            (current, item) => item.ValueKind == JsonValueKind.Object && current is JsonObject shape ? Merge(shape, item) : current ?? Of(item));
        return merged is null ? [] : [merged];
    }

    // Adds the members of the object value to an existing shape.
    private static JsonObject Merge(JsonObject? shape, JsonElement value)
    {
        shape ??= [];
        foreach (JsonProperty property in value.EnumerateObject().OrderBy(property => property.Name, StringComparer.Ordinal))
        {
            if (!shape.ContainsKey(property.Name))
            {
                shape[property.Name] = Of(property.Value);
            }
        }

        return shape;
    }
}
