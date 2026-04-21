using Pokedex.Core.Abstractions;
using Pokedex.Core.Domain;
using Pokedex.Core.Services;
using Shouldly;

namespace Pokedex.Tests.Services;

public class PokemonServiceTests
{
    private static readonly Pokemon MewtwoFixture =
        new("mewtwo", "Original description.", "rare", IsLegendary: true);

    [Fact]
    public async Task GetBasicAsync_WhenSourceReturnsNull_ReturnsNull()
    {
        var svc = new PokemonService(new FakeSource(null), new FakeTranslator(null));
        var result = await svc.GetBasicAsync("unknown", CancellationToken.None);
        result.ShouldBeNull();
    }

    [Fact]
    public async Task GetBasicAsync_ReturnsPokemonFromSource()
    {
        var svc = new PokemonService(new FakeSource(MewtwoFixture), new FakeTranslator(null));
        var result = await svc.GetBasicAsync("mewtwo", CancellationToken.None);
        result.ShouldBe(MewtwoFixture);
    }

    [Fact]
    public async Task GetTranslatedAsync_WhenSourceReturnsNull_ReturnsNull()
    {
        var svc = new PokemonService(new FakeSource(null), new FakeTranslator("translated"));
        var result = await svc.GetTranslatedAsync("unknown", CancellationToken.None);
        result.ShouldBeNull();
    }

    [Fact]
    public async Task GetTranslatedAsync_WhenTranslatorSucceeds_UsesTranslatedDescription()
    {
        var svc = new PokemonService(new FakeSource(MewtwoFixture), new FakeTranslator("Translated text."));
        var result = await svc.GetTranslatedAsync("mewtwo", CancellationToken.None);

        result.ShouldNotBeNull();
        result.Description.ShouldBe("Translated text.");
        result.Name.ShouldBe(MewtwoFixture.Name);
        result.IsLegendary.ShouldBe(MewtwoFixture.IsLegendary);
    }

    [Fact]
    public async Task GetTranslatedAsync_WhenTranslatorReturnsNull_UsesOriginalDescription()
    {
        var svc = new PokemonService(new FakeSource(MewtwoFixture), new FakeTranslator(null));
        var result = await svc.GetTranslatedAsync("mewtwo", CancellationToken.None);

        result.ShouldNotBeNull();
        result.Description.ShouldBe(MewtwoFixture.Description);
    }

    private sealed class FakeSource(Pokemon? pokemon) : IPokemonSource
    {
        public Task<Pokemon?> GetAsync(string name, CancellationToken ct) =>
            Task.FromResult(pokemon);
    }

    private sealed class FakeTranslator(string? translation) : ITranslator
    {
        public Task<string?> TranslateAsync(string text, TranslationKind kind, CancellationToken ct) =>
            Task.FromResult(translation);
    }
}
