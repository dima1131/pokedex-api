using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Pokedex.Core.Abstractions;
using Pokedex.Core.Domain;

namespace Pokedex.Infrastructure.PokeApi;

public sealed class PokeApiClient(HttpClient httpClient) : IPokemonSource
{
    public async Task<Pokemon?> GetAsync(string name, CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync(
            $"pokemon-species/{name.ToLowerInvariant()}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        var species = await response.Content.ReadFromJsonAsync<PokemonSpeciesResponse>(cancellationToken);
        if (species is null)
            return null;

        var description = ExtractEnglishDescription(species);

        return new Pokemon(
            species.Name,
            description,
            species.Habitat?.Name,
            species.IsLegendary);
    }

    private static string ExtractEnglishDescription(PokemonSpeciesResponse species)
    {
        var raw = species.FlavorTextEntries
            .FirstOrDefault(e => e.Language.Name == "en")
            ?.FlavorText ?? string.Empty;

        return CleanFlavorText(raw);
    }

    // PokéAPI flavor texts contain form-feed (\f) and newline (\n) control chars
    private static string CleanFlavorText(string text) =>
        Regex.Replace(text.Replace('\f', ' ').Replace('\n', ' ').Replace('\r', ' '), @"\s+", " ").Trim();
}
