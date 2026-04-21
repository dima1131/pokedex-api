using Pokedex.Core.Abstractions;
using Pokedex.Core.Domain;

namespace Pokedex.Core.Services;

public sealed class PokemonService(IPokemonSource source, ITranslator translator)
{
    public Task<Pokemon?> GetBasicAsync(string name, CancellationToken cancellationToken) =>
        source.GetAsync(name, cancellationToken);

    public async Task<Pokemon?> GetTranslatedAsync(string name, CancellationToken cancellationToken)
    {
        var pokemon = await source.GetAsync(name, cancellationToken);
        if (pokemon is null)
            return null;

        var kind = TranslationPolicy.Choose(pokemon);
        var translated = await translator.TranslateAsync(pokemon.Description, kind, cancellationToken);

        return translated is not null
            ? pokemon with { Description = translated }
            : pokemon;
    }
}
