using MasonLab.Fbr.DigitalInvoicing.Application;
using MasonLab.Fbr.DigitalInvoicing.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Dependency injection registration for the FBR Digital Invoicing client.</summary>
public static class FbrServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IFbrDiClient"/> as a typed HttpClient. Register an <see cref="IFbrTokenProvider"/>
    /// yourself (per-seller tokens), or pass <paramref name="staticToken"/> for a single seller.
    /// The returned builder lets you add your own handlers, e.g. resilience for GET calls.
    /// Do not add automatic retries for invoice posts: FBR has no idempotency key.
    /// </summary>
    public static IHttpClientBuilder AddFbrDigitalInvoicing(this IServiceCollection services, Action<FbrDiOptions>? configure = null, string? staticToken = null)
    {
        if (configure is not null) services.Configure(configure); else services.AddOptions<FbrDiOptions>();
        if (staticToken is not null) services.TryAddSingleton<IFbrTokenProvider>(new StaticFbrTokenProvider(staticToken));
        services.TryAddTransient<FbrAuthHandler>();

        return services
            .AddHttpClient<IFbrDiClient, FbrDiClient>((sp, http) =>
            {
                var o = sp.GetRequiredService<IOptions<FbrDiOptions>>().Value;
                http.BaseAddress = o.BaseAddress;
                http.Timeout = Timeout.InfiniteTimeSpan; // per-call timeout is applied by the client
            })
            .AddHttpMessageHandler<FbrAuthHandler>();
    }
}
