namespace MasonLab.Fbr.DigitalInvoicing.SharedKernel;

/// <summary>One problem found by <see cref="Application.Validators.FbrInvoiceValidator"/>.</summary>
/// <param name="Rule">Stable local rule ID, e.g. "DI-HDR-001". Shared with the conformance kit.</param>
/// <param name="Severity">Whether the issue blocks sending.</param>
/// <param name="Field">FBR field path, e.g. "items[0].hsCode".</param>
/// <param name="Message">Human-readable explanation.</param>
/// <param name="FbrErrorCode">The FBR error code this rule prevents, when known.</param>
public sealed record ValidationIssue(
    string Rule,
    IssueSeverity Severity,
    string Field,
    string Message,
    string? FbrErrorCode = null);
