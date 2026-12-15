using MasonLab.Fbr.DigitalInvoicing.Domain;

namespace MasonLab.Fbr.DigitalInvoicing.Infrastructure;

/// <summary>Options for <see cref="FbrDiClient"/>.</summary>
public sealed class FbrDiOptions
{
    /// <summary>Sandbox (default) or production.</summary>
    public FbrEnvironment Environment { get; set; } = FbrEnvironment.Sandbox;

    /// <summary>FBR gateway. Override only for proxies or the fake server.</summary>
    public Uri BaseAddress { get; set; } = new("https://gw.fbr.gov.pk/");

    /// <summary>Per-call timeout. Default 30 seconds.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>Run the local validator before every post/validate call and refuse invalid invoices without a network call.</summary>
    public bool ValidateBeforeSend { get; set; } = true;
}
