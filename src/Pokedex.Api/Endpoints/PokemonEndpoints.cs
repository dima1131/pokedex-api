using Pokedex.Api.Contracts;
using Pokedex.Core.Services;

namespace Pokedex.Api.Endpoints;

public static class PokemonEndpoints
{
    public static IEndpointRouteBuilder MapPokemonEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/pokemon/{name}", async (string name, PokemonService svc, CancellationToken ct) =>
            await svc.GetBasicAsync(name, ct) is { } pokemon
                ? Results.Ok(PokemonResponse.From(pokemon))
                : Results.NotFound())
            .WithName("GetPokemon");

        app.MapGet("/pokemon/translated/{name}", async (string name, PokemonService svc, CancellationToken ct) =>
            await svc.GetTranslatedAsync(name, ct) is { } pokemon
                ? Results.Ok(PokemonResponse.From(pokemon))
                : Results.NotFound())
            .WithName("GetTranslatedPokemon");

        return app;
    }
}
