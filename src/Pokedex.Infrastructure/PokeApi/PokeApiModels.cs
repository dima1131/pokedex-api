using System.Text.Json.Serialization;

namespace Pokedex.Infrastructure.PokeApi;

internal sealed record PokemonSpeciesResponse(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("is_legendary")] bool IsLegendary,
    [property: JsonPropertyName("habitat")] NamedResource? Habitat,
    [property: JsonPropertyName("flavor_text_entries")] List<FlavorTextEntry> FlavorTextEntries);

internal sealed record NamedResource(
    [property: JsonPropertyName("name")] string Name);

internal sealed record FlavorTextEntry(
    [property: JsonPropertyName("flavor_text")] string FlavorText,
    [property: JsonPropertyName("language")] NamedResource Language);
