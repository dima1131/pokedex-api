using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Pokedex.Api.Contracts;
using Pokedex.Core.Abstractions;
using Pokedex.Core.Domain;
using Shouldly;

namespace Pokedex.Tests.Api;

public class PokemonEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly Pokemon MewtwoFixture =
        new("mewtwo", "It was created by a scientist.", "rare", IsLegendary: true);

    private static readonly Pokemon PikachuFixture =
        new("pikachu", "When several gather, their electricity could build and cause lightning storms.", "forest", IsLegendary: false);

    private HttpClient BuildClient(
        WebApplicationFactory<Program> factory,
        Pokemon? sourcePokemon,
        string? translatorResult = null)
    {
        return factory.WithWebHostBuilder(b =>
        {
            b.ConfigureServices(services =>
            {
                services.AddScoped<IPokemonSource>(_ => new FakeSource(sourcePokemon));
                services.AddScoped<ITranslator>(_ => new FakeTranslator(translatorResult));
            });
        }).CreateClient();
    }

    private readonly WebApplicationFactory<Program> _factory;
    public PokemonEndpointsTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task GET_pokemon_name_Returns200_WithCorrectShape()
    {
        var client = BuildClient(_factory, MewtwoFixture);

        var response = await client.GetAsync("/pokemon/mewtwo");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<PokemonResponse>();
        body.ShouldNotBeNull();
        body.Name.ShouldBe("mewtwo");
        body.Description.ShouldBe(MewtwoFixture.Description);
        body.Habitat.ShouldBe("rare");
        body.IsLegendary.ShouldBeTrue();
    }

    [Fact]
    public async Task GET_pokemon_unknown_Returns404()
    {
        var client = BuildClient(_factory, sourcePokemon: null);

        var response = await client.GetAsync("/pokemon/doesnotexist");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GET_translated_WhenTranslatorSucceeds_ReturnsTranslatedDescription()
    {
        var client = BuildClient(_factory, MewtwoFixture, translatorResult: "Created by a scientist, it was.");

        var response = await client.GetAsync("/pokemon/translated/mewtwo");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<PokemonResponse>();
        body!.Description.ShouldBe("Created by a scientist, it was.");
    }

    [Fact]
    public async Task GET_translated_WhenTranslatorDown_Returns200_WithOriginalDescription()
    {
        // Translator returns null (simulates rate-limit / timeout / 5xx)
        var client = BuildClient(_factory, MewtwoFixture, translatorResult: null);

        var response = await client.GetAsync("/pokemon/translated/mewtwo");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<PokemonResponse>();
        body!.Description.ShouldBe(MewtwoFixture.Description);
    }

    [Fact]
    public async Task GET_translated_Returns404_WhenPokemonNotFound()
    {
        var client = BuildClient(_factory, sourcePokemon: null);

        var response = await client.GetAsync("/pokemon/translated/doesnotexist");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private sealed class FakeSource(Pokemon? pokemon) : IPokemonSource
    {
        public Task<Pokemon?> GetAsync(string name, CancellationToken ct) =>
            Task.FromResult(pokemon);
    }

    private sealed class FakeTranslator(string? result) : ITranslator
    {
        public Task<string?> TranslateAsync(string text, TranslationKind kind, CancellationToken ct) =>
            Task.FromResult(result);
    }
}
