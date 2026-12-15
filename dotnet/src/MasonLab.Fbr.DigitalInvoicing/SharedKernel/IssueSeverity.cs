namespace MasonLab.Fbr.DigitalInvoicing.SharedKernel;

/// <summary>How serious a local validation issue is.</summary>
public enum IssueSeverity
{
    /// <summary>Likely to cause trouble but FBR may still accept the invoice. Does not block sending.</summary>
    Warning,
    /// <summary>FBR will reject the invoice. Blocks sending when <see cref="Infrastructure.FbrDiOptions.ValidateBeforeSend"/> is on.</summary>
    Error,
}
