using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Models;

/// <summary>Invoice document types accepted by FBR DI.</summary>
public static class InvoiceTypes
{
    /// <summary>A normal sale invoice.</summary>
    public const string SaleInvoice = "Sale Invoice";
    /// <summary>A debit note against an earlier invoice; needs <see cref="FbrInvoice.InvoiceRefNo"/>.</summary>
    public const string DebitNote = "Debit Note";
}

/// <summary>Buyer registration types accepted by FBR DI.</summary>
public static class BuyerRegistrationTypes
{
    /// <summary>The buyer is registered for sales tax.</summary>
    public const string Registered = "Registered";
    /// <summary>The buyer is not registered (an end consumer or unregistered business).</summary>
    public const string Unregistered = "Unregistered";
}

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

/// <summary>One invoice line in FBR DI shape.</summary>
public sealed record FbrInvoiceItem
{
    /// <summary>PCT/HS code, e.g. "0101.2100".</summary>
    [JsonPropertyName("hsCode")] public required string HsCode { get; init; }
    /// <summary>Free-text product description.</summary>
    [JsonPropertyName("productDescription")] public string ProductDescription { get; init; } = "";
    /// <summary>
    /// Rate as FBR describes it. Usually a percentage such as "18%", but FBR also uses
    /// "Exempt", fixed amounts such as "Rs.3", and compound text. Take it from the
    /// SaleTypeToRate reference API rather than formatting it yourself.
    /// </summary>
    [JsonPropertyName("rate")] public required string Rate { get; init; }
    /// <summary>Unit of measure description exactly as returned by the UoM reference API.</summary>
    [JsonPropertyName("uoM")] public required string UoM { get; init; }
    /// <summary>Quantity in <see cref="UoM"/> units. Must not be negative.</summary>
    [JsonPropertyName("quantity")] public decimal Quantity { get; init; }
    /// <summary>Total value of the line including all taxes.</summary>
    [JsonPropertyName("totalValues")] public decimal TotalValues { get; init; }
    /// <summary>Value of the sale excluding sales tax.</summary>
    [JsonPropertyName("valueSalesExcludingST")] public decimal ValueSalesExcludingST { get; init; }
    /// <summary>Fixed, notified or printed retail price. Required for 3rd Schedule goods.</summary>
    [JsonPropertyName("fixedNotifiedValueOrRetailPrice")] public decimal FixedNotifiedValueOrRetailPrice { get; init; }
    /// <summary>Sales tax charged on the line.</summary>
    [JsonPropertyName("salesTaxApplicable")] public decimal SalesTaxApplicable { get; init; }
    /// <summary>Sales tax withheld at source by the buyer, if any.</summary>
    [JsonPropertyName("salesTaxWithheldAtSource")] public decimal SalesTaxWithheldAtSource { get; init; }
    /// <summary>Extra tax, if any.</summary>
    [JsonPropertyName("extraTax")] public decimal ExtraTax { get; init; }
    /// <summary>Further tax charged to unregistered buyers, if any.</summary>
    [JsonPropertyName("furtherTax")] public decimal FurtherTax { get; init; }
    /// <summary>SRO or schedule number. Required for reduced, exempt and zero-rated sale types.</summary>
    [JsonPropertyName("sroScheduleNo")] public string SroScheduleNo { get; init; } = "";
    /// <summary>Federal excise duty payable, if any.</summary>
    [JsonPropertyName("fedPayable")] public decimal FedPayable { get; init; }
    /// <summary>Discount given on the line.</summary>
    [JsonPropertyName("discount")] public decimal Discount { get; init; }
    /// <summary>Sale type description, e.g. "Goods at standard rate (default)".</summary>
    [JsonPropertyName("saleType")] public required string SaleType { get; init; }
    /// <summary>Serial number of the item within the SRO. Required when an SRO applies.</summary>
    [JsonPropertyName("sroItemSerialNo")] public string SroItemSerialNo { get; init; } = "";
}
