using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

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
