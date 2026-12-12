using System.Net;
using MasonLab.Fbr.DigitalInvoicing.Validation;

namespace MasonLab.Fbr.DigitalInvoicing;

/// <summary>Why a call did not produce a usable value.</summary>
public enum FbrFailureKind
{
    /// <summary>The call succeeded.</summary>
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
    /// <summary>The parsed answer, when the call succeeded. Also set for <see cref="FbrFailureKind.Rejected"/> invoices.</summary>
    public T? Value { get; init; }
    /// <summary>Why the call failed, or <see cref="FbrFailureKind.None"/>.</summary>
    public FbrFailureKind Failure { get; init; }
    /// <summary>HTTP status FBR returned, when a response arrived.</summary>
    public HttpStatusCode? HttpStatus { get; init; }
    /// <summary>Local validation issues, for <see cref="FbrFailureKind.LocalValidation"/>.</summary>
    public IReadOnlyList<ValidationIssue> Issues { get; init; } = [];
    /// <summary>FBR's raw response body, kept for audit and support.</summary>
    public string? RawBody { get; init; }
    /// <summary>Human-readable explanation of a failure.</summary>
    public string? Message { get; init; }

    /// <summary>True when <see cref="Failure"/> is <see cref="FbrFailureKind.None"/>.</summary>
    public bool Succeeded => Failure == FbrFailureKind.None;

    /// <summary>
    /// True when a post may or may not have reached FBR. Do not blindly resend: FBR has no
    /// idempotency key, so a resend can create a duplicate invoice.
    /// </summary>
    public bool OutcomeUnknown => Failure == FbrFailureKind.Transient;
}
