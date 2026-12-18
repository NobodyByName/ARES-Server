using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Profiles;

/// <summary>
/// Request of <c>POST /v1/shared/profile/by-displayname</c>. The name is either one <c>name#digits</c> text, in any of
/// the text members, or a name and a separate discriminator; <see cref="DisplayName"/> may also be a
/// <see cref="Profiles.DisplayName"/> object.
/// </summary>
public sealed record ProfileByDisplayNameRequest(
    [property: JsonPropertyName("displayName")] JsonElement? DisplayName,
    [property: JsonPropertyName("display_name")] JsonElement? DisplayNameSnake,
    [property: JsonPropertyName("name")] JsonElement? Name,
    [property: JsonPropertyName("displayNameDiscriminator")] JsonElement? DisplayNameDiscriminator,
    [property: JsonPropertyName("discriminator")] JsonElement? Discriminator);

/// <summary>
/// Response of <c>POST /v1/shared/profile/by-displayname</c>: the found profile's members, followed by the same profile
/// under <c>profile</c>.
/// </summary>
[JsonConverter(typeof(ProfileByDisplayNameResponseConverter))]
public sealed record ProfileByDisplayNameResponse(EmbarkProfile Profile);

/// <summary>Writes <see cref="ProfileByDisplayNameResponse"/>.</summary>
public sealed class ProfileByDisplayNameResponseConverter : JsonConverter<ProfileByDisplayNameResponse>
{
    /// <inheritdoc/>
    public override ProfileByDisplayNameResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        throw new NotSupportedException("Profiles are only written by the server");
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, ProfileByDisplayNameResponse value, JsonSerializerOptions options)
    {
        JsonElement profile = JsonSerializer.SerializeToElement(value.Profile, options);
        writer.WriteStartObject();
        foreach (JsonProperty member in profile.EnumerateObject())
        {
            member.WriteTo(writer);
        }

        writer.WritePropertyName("profile");
        profile.WriteTo(writer);
        writer.WriteEndObject();
    }
}
