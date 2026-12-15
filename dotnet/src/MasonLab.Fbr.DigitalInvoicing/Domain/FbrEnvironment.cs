namespace MasonLab.Fbr.DigitalInvoicing.Domain;

/// <summary>Which FBR DI environment to talk to.</summary>
public enum FbrEnvironment
{
    /// <summary>Uses the *_sb invoice endpoints and requires a scenario ID on every invoice.</summary>
    Sandbox,
    /// <summary>Live FBR. Invoices posted here are real tax records.</summary>
    Production,
}
