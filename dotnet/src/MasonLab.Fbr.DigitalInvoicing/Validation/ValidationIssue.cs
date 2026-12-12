namespace MasonLab.Fbr.DigitalInvoicing.Validation;

public enum IssueSeverity { Warning, Error }

/// <param name="Rule">Stable local rule ID, e.g. "DI-HDR-001". Shared with the conformance kit.</param>
/// <param name="Field">FBR field path, e.g. "items[0].hsCode".</param>
/// <param name="FbrErrorCode">The FBR error code this rule prevents, when known.</param>
public sealed record ValidationIssue(
    string Rule,
    IssueSeverity Severity,
    string Field,
    string Message,
    string? FbrErrorCode = null);
