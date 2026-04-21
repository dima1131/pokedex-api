using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Pokedex.Core.Abstractions;
using Pokedex.Core.Domain;

namespace Pokedex.Infrastructure.FunTranslations;

public sealed class FunTranslationsClient(
    HttpClient httpClient,
    ILogger<FunTranslationsClient> logger) : ITranslator
{
    public async Task<string?> TranslateAsync(
        string text, TranslationKind kind, CancellationToken cancellationToken)
    {
        var path = kind switch
        {
            TranslationKind.Yoda => "translate/yoda.json",
            TranslationKind.Shakespeare => "translate/shakespeare.json",
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        try
        {
            var response = await httpClient.PostAsJsonAsync(
                path, new TranslationRequest(text), cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("FunTranslations returned {StatusCode} for {Kind} — using original description",
                    (int)response.StatusCode, kind);
                return null;
            }

            var body = await response.Content.ReadFromJsonAsync<TranslationResponse>(cancellationToken);
            return body?.Contents?.Translated;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException)
        {
            logger.LogWarning(ex, "FunTranslations request failed for {Kind} — using original description", kind);
            return null;
        }
    }
}
