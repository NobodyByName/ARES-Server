using System.Text.Json.Serialization;
using Ares.Structs.Backend.Progression;

namespace Ares.Common.Game.Content;

/// <summary>
/// One week of the Nomadic Envoys' rotation (<see cref="AresContent.EnvoyOffersFile"/>). The offers carry no dates: the
/// server sets each offer's start and end to the week it is sold in.
/// </summary>
/// <param name="Name">The week's name, shown to the operator.</param>
/// <param name="Offers">The week's offers, in the backend's wire format.</param>
public sealed record EnvoyWeek(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("offers")] IReadOnlyList<OfferDescription> Offers);
