namespace Pokedex.Core.Domain;

public sealed record Pokemon(
    string Name,
    string Description,
    string? Habitat,
    bool IsLegendary);
