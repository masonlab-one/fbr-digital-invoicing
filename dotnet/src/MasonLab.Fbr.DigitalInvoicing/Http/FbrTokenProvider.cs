namespace MasonLab.Fbr.DigitalInvoicing.Http;

/// <summary>
/// Supplies the PRAL-issued bearer token. Tokens are issued per seller NTN, so a
/// multi-tenant app returns a different token for each seller. Store tokens encrypted.
/// </summary>
public interface IFbrTokenProvider
{
    /// <summary>Returns the bearer token to use for this call.</summary>
    /// <param name="sellerNtnCnic">Seller the call is made for, or null for reference-data calls.</param>
    ValueTask<string> GetTokenAsync(string? sellerNtnCnic, CancellationToken cancellationToken);
}

/// <summary>One token for every call. Fine for a single-seller app.</summary>
public sealed class StaticFbrTokenProvider(string token) : IFbrTokenProvider
{
    /// <inheritdoc />
    public ValueTask<string> GetTokenAsync(string? sellerNtnCnic, CancellationToken cancellationToken) =>
        ValueTask.FromResult(token);
}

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
