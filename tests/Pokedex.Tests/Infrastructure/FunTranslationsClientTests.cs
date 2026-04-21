using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Pokedex.Core.Domain;
using Pokedex.Infrastructure.FunTranslations;
using Pokedex.Tests.Fakes;
using Shouldly;

namespace Pokedex.Tests.Infrastructure;

public class FunTranslationsClientTests
{
    private static FunTranslationsClient BuildClient(HttpStatusCode status, string? body = null)
    {
        var handler = new FakeHttpMessageHandler(status, body);
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://funtranslations.example.com/") };
        return new FunTranslationsClient(http, NullLogger<FunTranslationsClient>.Instance);
    }

    [Fact]
    public async Task TranslateAsync_OnSuccess_ReturnsTranslatedText()
    {
        var json = """{"contents": {"translated": "Created by a scientist, it was."}}""";
        var client = BuildClient(HttpStatusCode.OK, json);

        var result = await client.TranslateAsync("original text", TranslationKind.Yoda, CancellationToken.None);

        result.ShouldBe("Created by a scientist, it was.");
    }

    [Fact]
    public async Task TranslateAsync_WhenRateLimited_ReturnsNull()
    {
        var client = BuildClient(HttpStatusCode.TooManyRequests);
        var result = await client.TranslateAsync("text", TranslationKind.Shakespeare, CancellationToken.None);
        result.ShouldBeNull();
    }

    [Fact]
    public async Task TranslateAsync_WhenServerError_ReturnsNull()
    {
        var client = BuildClient(HttpStatusCode.InternalServerError);
        var result = await client.TranslateAsync("text", TranslationKind.Yoda, CancellationToken.None);
        result.ShouldBeNull();
    }

    [Fact]
    public async Task TranslateAsync_WhenTimeout_ReturnsNull()
    {
        var handler = new TimeoutHttpMessageHandler();
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://funtranslations.example.com/") };
        var client = new FunTranslationsClient(http, NullLogger<FunTranslationsClient>.Instance);

        var result = await client.TranslateAsync("text", TranslationKind.Yoda, CancellationToken.None);

        result.ShouldBeNull();
    }

    private sealed class TimeoutHttpMessageHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new TaskCanceledException("Simulated timeout");
    }
}
