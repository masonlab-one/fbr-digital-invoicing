using MasonLab.Fbr.DigitalInvoicing.Application;

namespace MasonLab.Fbr.DigitalInvoicing.Infrastructure;

/// <summary>One token for every call. Fine for a single-seller app.</summary>
public sealed class StaticFbrTokenProvider(string token) : IFbrTokenProvider
{
    /// <inheritdoc />
    public ValueTask<string> GetTokenAsync(string? sellerNtnCnic, CancellationToken cancellationToken) =>
        ValueTask.FromResult(token);
}
