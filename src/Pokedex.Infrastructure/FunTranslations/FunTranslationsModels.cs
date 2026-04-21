using System.Text.Json.Serialization;

namespace Pokedex.Infrastructure.FunTranslations;

internal sealed record TranslationRequest(
    [property: JsonPropertyName("text")] string Text);

internal sealed record TranslationResponse(
    [property: JsonPropertyName("contents")] TranslationContents? Contents);

internal sealed record TranslationContents(
    [property: JsonPropertyName("translated")] string? Translated);
