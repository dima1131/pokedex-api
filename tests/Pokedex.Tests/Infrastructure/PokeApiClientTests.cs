using System.Net;
using Pokedex.Infrastructure.PokeApi;
using Pokedex.Tests.Fakes;
using Shouldly;

namespace Pokedex.Tests.Infrastructure;

public class PokeApiClientTests
{
    private static PokeApiClient BuildClient(HttpStatusCode status, string? body = null)
    {
        var handler = new FakeHttpMessageHandler(status, body);
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://pokeapi.co/api/v2/") };
        return new PokeApiClient(http);
    }

    [Fact]
    public async Task GetAsync_When404_ReturnsNull()
    {
        var client = BuildClient(HttpStatusCode.NotFound);
        var result = await client.GetAsync("unknown-pokemon", CancellationToken.None);
        result.ShouldBeNull();
    }

    [Fact]
    public async Task GetAsync_ExtractsFirstEnglishFlavorText()
    {
        var json = """
            {
              "name": "mewtwo",
              "is_legendary": true,
              "habitat": { "name": "rare" },
              "flavor_text_entries": [
                { "flavor_text": "Japanese text", "language": { "name": "ja" } },
                { "flavor_text": "It was created by a scientist.", "language": { "name": "en" } },
                { "flavor_text": "Another English entry.", "language": { "name": "en" } }
              ]
            }
            """;

        var client = BuildClient(HttpStatusCode.OK, json);
        var result = await client.GetAsync("mewtwo", CancellationToken.None);

        result.ShouldNotBeNull();
        result.Name.ShouldBe("mewtwo");
        result.Description.ShouldBe("It was created by a scientist.");
        result.Habitat.ShouldBe("rare");
        result.IsLegendary.ShouldBeTrue();
    }

    [Fact]
    public async Task GetAsync_NormalizesControlCharactersInFlavorText()
    {
        var json = """
            {
              "name": "bulbasaur",
              "is_legendary": false,
              "habitat": { "name": "grassland" },
              "flavor_text_entries": [
                { "flavor_text": "A strange\fseed was\nplanted on its back.", "language": { "name": "en" } }
              ]
            }
            """;

        var client = BuildClient(HttpStatusCode.OK, json);
        var result = await client.GetAsync("bulbasaur", CancellationToken.None);

        result!.Description.ShouldBe("A strange seed was planted on its back.");
    }

    [Fact]
    public async Task GetAsync_WhenHabitatIsNull_PropagatesNullHabitat()
    {
        var json = """
            {
              "name": "unknown",
              "is_legendary": false,
              "habitat": null,
              "flavor_text_entries": [
                { "flavor_text": "A mysterious Pokemon.", "language": { "name": "en" } }
              ]
            }
            """;

        var client = BuildClient(HttpStatusCode.OK, json);
        var result = await client.GetAsync("unknown", CancellationToken.None);

        result!.Habitat.ShouldBeNull();
    }
}
