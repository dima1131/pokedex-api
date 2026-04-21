using Pokedex.Core.Domain;

namespace Pokedex.Core.Services;

public static class TranslationPolicy
{
    private const string CaveHabitat = "cave";

    public static TranslationKind Choose(Pokemon pokemon) =>
        pokemon.IsLegendary || string.Equals(pokemon.Habitat, CaveHabitat, StringComparison.OrdinalIgnoreCase)
            ? TranslationKind.Yoda
            : TranslationKind.Shakespeare;
}
