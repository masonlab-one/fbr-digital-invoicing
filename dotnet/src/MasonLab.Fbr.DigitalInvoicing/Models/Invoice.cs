using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Models;

/// <summary>Invoice document types accepted by FBR DI.</summary>
public static class InvoiceTypes
{
    public const string SaleInvoice = "Sale Invoice";
    public const string DebitNote = "Debit Note";
}

/// <summary>Buyer registration types accepted by FBR DI.</summary>
public static class BuyerRegistrationTypes
{
    public const string Registered = "Registered";
    public const string Unregistered = "Unregistered";
}

/// <summary>
/// An invoice in the exact shape FBR DI expects (spec v1.12). Property names are FBR's,
/// so the JSON on the wire matches the specification field-for-field.
/// </summary>
public sealed record FbrInvoice
{
    [JsonPropertyName("invoiceType")] public required string InvoiceType { get; init; }
    /// <summary>yyyy-MM-dd.</summary>
    [JsonPropertyName("invoiceDate")] public required string InvoiceDate { get; init; }
    [JsonPropertyName("sellerNTNCNIC")] public required string SellerNtnCnic { get; init; }
    [JsonPropertyName("sellerBusinessName")] public required string SellerBusinessName { get; init; }
    [JsonPropertyName("sellerProvince")] public required string SellerProvince { get; init; }
    [JsonPropertyName("sellerAddress")] public required string SellerAddress { get; init; }
    [JsonPropertyName("buyerNTNCNIC")] public string BuyerNtnCnic { get; init; } = "";
    [JsonPropertyName("buyerBusinessName")] public required string BuyerBusinessName { get; init; }
    [JsonPropertyName("buyerProvince")] public required string BuyerProvince { get; init; }
    [JsonPropertyName("buyerAddress")] public required string BuyerAddress { get; init; }
    [JsonPropertyName("buyerRegistrationType")] public required string BuyerRegistrationType { get; init; }
    /// <summary>Required for debit notes: the FBR invoice number of the original invoice.</summary>
    [JsonPropertyName("invoiceRefNo")] public string InvoiceRefNo { get; init; } = "";
    /// <summary>Sandbox only: the FBR scenario being exercised, e.g. "SN001".</summary>
    [JsonPropertyName("scenarioId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ScenarioId { get; init; }
    [JsonPropertyName("items")] public required IReadOnlyList<FbrInvoiceItem> Items { get; init; }
}

/// <summary>One invoice line in FBR DI shape.</summary>
public sealed record FbrInvoiceItem
{
    /// <summary>PCT/HS code, e.g. "0101.2100".</summary>
    [JsonPropertyName("hsCode")] public required string HsCode { get; init; }
    [JsonPropertyName("productDescription")] public string ProductDescription { get; init; } = "";
    /// <summary>
    /// Rate as FBR describes it. Usually a percentage such as "18%", but FBR also uses
    /// "Exempt", fixed amounts such as "Rs.3", and compound text. Take it from the
    /// SaleTypeToRate reference API rather than formatting it yourself.
    /// </summary>
    [JsonPropertyName("rate")] public required string Rate { get; init; }
    /// <summary>Unit of measure description exactly as returned by the UoM reference API.</summary>
    [JsonPropertyName("uoM")] public required string UoM { get; init; }
    [JsonPropertyName("quantity")] public decimal Quantity { get; init; }
    [JsonPropertyName("totalValues")] public decimal TotalValues { get; init; }
    [JsonPropertyName("valueSalesExcludingST")] public decimal ValueSalesExcludingST { get; init; }
    [JsonPropertyName("fixedNotifiedValueOrRetailPrice")] public decimal FixedNotifiedValueOrRetailPrice { get; init; }
    [JsonPropertyName("salesTaxApplicable")] public decimal SalesTaxApplicable { get; init; }
    [JsonPropertyName("salesTaxWithheldAtSource")] public decimal SalesTaxWithheldAtSource { get; init; }
    [JsonPropertyName("extraTax")] public decimal ExtraTax { get; init; }
    [JsonPropertyName("furtherTax")] public decimal FurtherTax { get; init; }
    [JsonPropertyName("sroScheduleNo")] public string SroScheduleNo { get; init; } = "";
    [JsonPropertyName("fedPayable")] public decimal FedPayable { get; init; }
    [JsonPropertyName("discount")] public decimal Discount { get; init; }
    /// <summary>Sale type description, e.g. "Goods at standard rate (default)".</summary>
    [JsonPropertyName("saleType")] public required string SaleType { get; init; }
    [JsonPropertyName("sroItemSerialNo")] public string SroItemSerialNo { get; init; } = "";
}
