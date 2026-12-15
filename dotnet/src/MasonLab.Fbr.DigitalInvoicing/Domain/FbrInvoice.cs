using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Domain;

/// <summary>
/// An invoice in the exact shape FBR DI expects (spec v1.12). Property names are FBR's,
/// so the JSON on the wire matches the specification field-for-field.
/// </summary>
public sealed record FbrInvoice
{
    /// <summary>"Sale Invoice" or "Debit Note"; see <see cref="InvoiceTypes"/>.</summary>
    [JsonPropertyName("invoiceType")] public required string InvoiceType { get; init; }
    /// <summary>yyyy-MM-dd.</summary>
    [JsonPropertyName("invoiceDate")] public required string InvoiceDate { get; init; }
    /// <summary>Seller NTN (7 digits) or CNIC (13 digits). Must match the token's registration.</summary>
    [JsonPropertyName("sellerNTNCNIC")] public required string SellerNtnCnic { get; init; }
    /// <summary>Seller business name as registered with FBR.</summary>
    [JsonPropertyName("sellerBusinessName")] public required string SellerBusinessName { get; init; }
    /// <summary>Seller province name as returned by the provinces reference API, e.g. "Punjab".</summary>
    [JsonPropertyName("sellerProvince")] public required string SellerProvince { get; init; }
    /// <summary>Seller business address.</summary>
    [JsonPropertyName("sellerAddress")] public required string SellerAddress { get; init; }
    /// <summary>Buyer NTN or CNIC. May be empty for unregistered buyers.</summary>
    [JsonPropertyName("buyerNTNCNIC")] public string BuyerNtnCnic { get; init; } = "";
    /// <summary>Buyer business or person name.</summary>
    [JsonPropertyName("buyerBusinessName")] public required string BuyerBusinessName { get; init; }
    /// <summary>Buyer province name as returned by the provinces reference API.</summary>
    [JsonPropertyName("buyerProvince")] public required string BuyerProvince { get; init; }
    /// <summary>Buyer address.</summary>
    [JsonPropertyName("buyerAddress")] public required string BuyerAddress { get; init; }
    /// <summary>"Registered" or "Unregistered"; see <see cref="BuyerRegistrationTypes"/>.</summary>
    [JsonPropertyName("buyerRegistrationType")] public required string BuyerRegistrationType { get; init; }
    /// <summary>Required for debit notes: the FBR invoice number of the original invoice.</summary>
    [JsonPropertyName("invoiceRefNo")] public string InvoiceRefNo { get; init; } = "";
    /// <summary>Sandbox only: the FBR scenario being exercised, e.g. "SN001".</summary>
    [JsonPropertyName("scenarioId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ScenarioId { get; init; }
    /// <summary>Invoice lines. FBR requires at least one.</summary>
    [JsonPropertyName("items")] public required IReadOnlyList<FbrInvoiceItem> Items { get; init; }
}
