using MasonLab.Fbr.DigitalInvoicing.Application;

namespace MasonLab.Fbr.DigitalInvoicing.Infrastructure;

/// <summary>Adds "Authorization: Bearer ..." using <see cref="IFbrTokenProvider"/>.</summary>
internal sealed class FbrAuthHandler(IFbrTokenProvider tokens) : DelegatingHandler
{
    internal static readonly HttpRequestOptionsKey<string?> SellerKey = new("fbr.seller");

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Options.TryGetValue(SellerKey, out var seller);
        var token = await tokens.GetTokenAsync(seller, cancellationToken).ConfigureAwait(false);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
