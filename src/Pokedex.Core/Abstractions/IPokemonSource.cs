using Pokedex.Core.Domain;

namespace Pokedex.Core.Abstractions;

public interface IPokemonSource
{
    Task<Pokemon?> GetAsync(string name, CancellationToken cancellationToken);
}
