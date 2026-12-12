using System.Net;
using MasonLab.Fbr.DigitalInvoicing.Validation;

namespace MasonLab.Fbr.DigitalInvoicing;

/// <summary>Why a call did not produce a usable value.</summary>
public enum FbrFailureKind
{
    None,
    /// <summary>The local validator rejected the invoice; nothing was sent.</summary>
    LocalValidation,
    /// <summary>FBR answered and said the invoice is invalid (status "01").</summary>
    Rejected,
    /// <summary>401: token missing, expired, or not valid for this seller.</summary>
    Unauthorized,
    /// <summary>5xx, timeout or network error. For posts the outcome is unknown: reconcile before resending.</summary>
    Transient,
    /// <summary>Any other unexpected HTTP status or unreadable body.</summary>
    Unexpected,
}

/// <summary>Result of an FBR call. Never throws for FBR-side failures.</summary>
public sealed record FbrResult<T>
{
    public T? Value { get; init; }
    public FbrFailureKind Failure { get; init; }
    public HttpStatusCode? HttpStatus { get; init; }
    public IReadOnlyList<ValidationIssue> Issues { get; init; } = [];
    public string? RawBody { get; init; }
    public string? Message { get; init; }

    public bool Succeeded => Failure == FbrFailureKind.None;

    /// <summary>
    /// True when a post may or may not have reached FBR. Do not blindly resend: FBR has no
    /// idempotency key, so a resend can create a duplicate invoice.
    /// </summary>
    public bool OutcomeUnknown => Failure == FbrFailureKind.Transient;
}
