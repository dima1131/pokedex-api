using Pokedex.Core.Domain;

namespace Pokedex.Api.Contracts;

public sealed record PokemonResponse(
    string Name,
    string Description,
    string? Habitat,
    bool IsLegendary)
{
    public static PokemonResponse From(Pokemon p) =>
        new(p.Name, p.Description, p.Habitat, p.IsLegendary);
}
