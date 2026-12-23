using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Darvas.HttpClients.Registrars;
using Soenneker.Darvas.OpenApiClientUtil.Abstract;

namespace Soenneker.Darvas.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class DarvasOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="DarvasOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddDarvasOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddDarvasOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IDarvasOpenApiClientUtil, DarvasOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="DarvasOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddDarvasOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddDarvasOpenApiHttpClientAsSingleton()
                .TryAddScoped<IDarvasOpenApiClientUtil, DarvasOpenApiClientUtil>();

        return services;
    }
}
