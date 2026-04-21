using Pokedex.Core.Domain;

namespace Pokedex.Core.Abstractions;

public interface ITranslator
{
    Task<string?> TranslateAsync(string text, TranslationKind kind, CancellationToken cancellationToken);
}
