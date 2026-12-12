using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Models;

/// <summary>FBR's answer to post or validate.</summary>
public sealed record FbrInvoiceResponse
{
    /// <summary>FBR-issued invoice number. Print it, and its QR code, on the invoice.</summary>
    [JsonPropertyName("invoiceNumber")] public string? InvoiceNumber { get; init; }
    /// <summary>Date and time FBR recorded the invoice, as FBR formats it.</summary>
    [JsonPropertyName("dated")] public string? Dated { get; init; }
    /// <summary>FBR's validation verdict for the invoice and each line.</summary>
    [JsonPropertyName("validationResponse")] public FbrValidationResponse? ValidationResponse { get; init; }

    /// <summary>True when FBR reported status code "00".</summary>
    [JsonIgnore] public bool IsValid => ValidationResponse?.StatusCode == "00";
}

/// <summary>FBR's verdict on an invoice.</summary>
public sealed record FbrValidationResponse
{
    /// <summary>"00" valid, "01" invalid.</summary>
    [JsonPropertyName("statusCode")] public string? StatusCode { get; init; }
    /// <summary>"Valid" or "Invalid", as FBR words it.</summary>
    [JsonPropertyName("status")] public string? Status { get; init; }
    /// <summary>FBR error code such as "0052", when invalid. See <see cref="Validation.FbrErrorCodes"/>.</summary>
    [JsonPropertyName("errorCode")] public string? ErrorCode { get; init; }
    /// <summary>FBR's error message, when invalid.</summary>
    [JsonPropertyName("error")] public string? Error { get; init; }
    /// <summary>Per-line statuses, in item order.</summary>
    [JsonPropertyName("invoiceStatuses")] public IReadOnlyList<FbrItemStatus>? InvoiceStatuses { get; init; }
}

/// <summary>FBR's verdict on one invoice line.</summary>
public sealed record FbrItemStatus
{
    /// <summary>Line serial number, starting at 1.</summary>
    [JsonPropertyName("itemSNo")] public string? ItemSNo { get; init; }
    /// <summary>"00" valid, "01" invalid.</summary>
    [JsonPropertyName("statusCode")] public string? StatusCode { get; init; }
    /// <summary>"Valid" or "Invalid", as FBR words it.</summary>
    [JsonPropertyName("status")] public string? Status { get; init; }
    /// <summary>FBR invoice number assigned to this line.</summary>
    [JsonPropertyName("invoiceNo")] public string? InvoiceNo { get; init; }
    /// <summary>FBR error code such as "0052", when invalid. See <see cref="Validation.FbrErrorCodes"/>.</summary>
    [JsonPropertyName("errorCode")] public string? ErrorCode { get; init; }
    /// <summary>FBR's error message, when invalid.</summary>
    [JsonPropertyName("error")] public string? Error { get; init; }
}
