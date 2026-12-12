namespace MasonLab.Fbr.DigitalInvoicing;

/// <summary>Which FBR DI environment to talk to.</summary>
public enum FbrEnvironment
{
    /// <summary>Uses the *_sb invoice endpoints and requires a scenario ID on every invoice.</summary>
    Sandbox,
    Production,
}

/// <summary>Options for <see cref="FbrDiClient"/>.</summary>
public sealed class FbrDiOptions
{
    public FbrEnvironment Environment { get; set; } = FbrEnvironment.Sandbox;

    /// <summary>FBR gateway. Override only for proxies or the fake server.</summary>
    public Uri BaseAddress { get; set; } = new("https://gw.fbr.gov.pk/");

    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>Run the local validator before every post/validate call and refuse invalid invoices without a network call.</summary>
    public bool ValidateBeforeSend { get; set; } = true;
}
