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
        services.AddHttpClient<PokeApiClient>(c =>
            c.BaseAddress = new Uri(configuration["ExternalApis:PokeApi"]!));

        services.AddHttpClient<FunTranslationsClient>(c =>
        {
            c.BaseAddress = new Uri(configuration["ExternalApis:FunTranslations"]!);
            c.Timeout = TimeSpan.FromSeconds(3);
        });

        services.AddScoped<IPokemonSource, PokeApiClient>();
        services.AddScoped<ITranslator, FunTranslationsClient>();

        return services;
    }
}
