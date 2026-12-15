namespace MasonLab.Fbr.DigitalInvoicing.SharedKernel;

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
