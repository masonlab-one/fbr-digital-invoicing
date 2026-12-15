using MasonLab.Fbr.DigitalInvoicing.Domain;
using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

/// <summary>FBR's verdict on an invoice.</summary>
public sealed record FbrValidationResponse
{
    /// <summary>"00" valid, "01" invalid.</summary>
    [JsonPropertyName("statusCode")] public string? StatusCode { get; init; }
    /// <summary>"Valid" or "Invalid", as FBR words it.</summary>
    [JsonPropertyName("status")] public string? Status { get; init; }
    /// <summary>FBR error code such as "0052", when invalid. See <see cref="FbrErrorCodes"/>.</summary>
    [JsonPropertyName("errorCode")] public string? ErrorCode { get; init; }
    /// <summary>FBR's error message, when invalid.</summary>
    [JsonPropertyName("error")] public string? Error { get; init; }
    /// <summary>Per-line statuses, in item order.</summary>
    [JsonPropertyName("invoiceStatuses")] public IReadOnlyList<FbrItemStatus>? InvoiceStatuses { get; init; }
}
