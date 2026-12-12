using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Models;

/// <summary>FBR's answer to post or validate.</summary>
public sealed record FbrInvoiceResponse
{
    /// <summary>FBR-issued invoice number. Print it, and its QR code, on the invoice.</summary>
    [JsonPropertyName("invoiceNumber")] public string? InvoiceNumber { get; init; }
    [JsonPropertyName("dated")] public string? Dated { get; init; }
    [JsonPropertyName("validationResponse")] public FbrValidationResponse? ValidationResponse { get; init; }

    /// <summary>True when FBR reported status code "00".</summary>
    [JsonIgnore] public bool IsValid => ValidationResponse?.StatusCode == "00";
}

public sealed record FbrValidationResponse
{
    /// <summary>"00" valid, "01" invalid.</summary>
    [JsonPropertyName("statusCode")] public string? StatusCode { get; init; }
    [JsonPropertyName("status")] public string? Status { get; init; }
    [JsonPropertyName("errorCode")] public string? ErrorCode { get; init; }
    [JsonPropertyName("error")] public string? Error { get; init; }
    [JsonPropertyName("invoiceStatuses")] public IReadOnlyList<FbrItemStatus>? InvoiceStatuses { get; init; }
}

public sealed record FbrItemStatus
{
    [JsonPropertyName("itemSNo")] public string? ItemSNo { get; init; }
    [JsonPropertyName("statusCode")] public string? StatusCode { get; init; }
    [JsonPropertyName("status")] public string? Status { get; init; }
    [JsonPropertyName("invoiceNo")] public string? InvoiceNo { get; init; }
    [JsonPropertyName("errorCode")] public string? ErrorCode { get; init; }
    [JsonPropertyName("error")] public string? Error { get; init; }
}
