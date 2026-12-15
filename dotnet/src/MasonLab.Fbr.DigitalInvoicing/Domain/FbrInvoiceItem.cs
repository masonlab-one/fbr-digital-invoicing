using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Domain;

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
