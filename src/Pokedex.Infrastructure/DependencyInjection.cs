using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pokedex.Core.Abstractions;
using Pokedex.Infrastructure.FunTranslations;
using Pokedex.Infrastructure.PokeApi;

namespace Pokedex.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<IPokemonSource, PokeApiClient>(c =>
            c.BaseAddress = new Uri(configuration["ExternalApis:PokeApi"]
                ?? throw new InvalidOperationException("ExternalApis:PokeApi is required")));

        services.AddHttpClient<ITranslator, FunTranslationsClient>(c =>
        {
            c.BaseAddress = new Uri(configuration["ExternalApis:FunTranslations"]
                ?? throw new InvalidOperationException("ExternalApis:FunTranslations is required"));
            c.Timeout = TimeSpan.FromSeconds(3);
        });

        return services;
    }
}
