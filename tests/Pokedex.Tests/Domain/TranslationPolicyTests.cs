using Pokedex.Core.Domain;
using Pokedex.Core.Services;
using Shouldly;

namespace Pokedex.Tests.Domain;

public class TranslationPolicyTests
{
    [Fact]
    public void Choose_WhenLegendary_ReturnsYoda()
    {
        var pokemon = new Pokemon("mewtwo", "desc", "rare", IsLegendary: true);
        TranslationPolicy.Choose(pokemon).ShouldBe(TranslationKind.Yoda);
    }

    [Fact]
    public void Choose_WhenCaveHabitat_ReturnsYoda()
    {
        var pokemon = new Pokemon("zubat", "desc", "cave", IsLegendary: false);
        TranslationPolicy.Choose(pokemon).ShouldBe(TranslationKind.Yoda);
    }

    [Fact]
    public void Choose_WhenCaveHabitatUppercase_ReturnsYoda()
    {
        var pokemon = new Pokemon("zubat", "desc", "CAVE", IsLegendary: false);
        TranslationPolicy.Choose(pokemon).ShouldBe(TranslationKind.Yoda);
    }

    [Fact]
    public void Choose_WhenNullHabitatAndNotLegendary_ReturnsShakespeare()
    {
        var pokemon = new Pokemon("unknown", "desc", Habitat: null, IsLegendary: false);
        TranslationPolicy.Choose(pokemon).ShouldBe(TranslationKind.Shakespeare);
    }

    [Fact]
    public void Choose_WhenOrdinaryPokemon_ReturnsShakespeare()
    {
        var pokemon = new Pokemon("pikachu", "desc", "forest", IsLegendary: false);
        TranslationPolicy.Choose(pokemon).ShouldBe(TranslationKind.Shakespeare);
    }

    [Fact]
    public void Choose_WhenLegendaryAndCave_ReturnsYoda()
    {
        var pokemon = new Pokemon("regirock", "desc", "cave", IsLegendary: true);
        TranslationPolicy.Choose(pokemon).ShouldBe(TranslationKind.Yoda);
    }
}
