using MasonLab.Fbr.DigitalInvoicing.SharedKernel;
using MasonLab.Fbr.DigitalInvoicing.Domain;
using System.Globalization;
using System.Text.RegularExpressions;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Validators;

/// <summary>
/// Offline checks for the mistakes FBR rejects most often. Passing these does not
/// guarantee FBR acceptance (FBR also checks registrations and reference data server-side),
/// but failing them guarantees rejection.
/// </summary>
public static partial class FbrInvoiceValidator
{
    /// <summary>Tolerance, in rupees, when checking sales tax against value x rate.</summary>
    public const decimal TaxTolerance = 1m;

    /// <summary>Checks an invoice against FBR's documented rules without calling FBR.</summary>
    /// <param name="invoice">The invoice to check.</param>
    /// <param name="environment">Sandbox requires a scenario ID; production warns if one is set.</param>
    /// <returns>Every issue found; empty when the invoice passes.</returns>
    public static IReadOnlyList<ValidationIssue> Validate(FbrInvoice invoice, FbrEnvironment environment)
    {
        var issues = new List<ValidationIssue>();
        void Err(string rule, string field, string msg, string? fbr = null) => issues.Add(new(rule, IssueSeverity.Error, field, msg, fbr));
        void Warn(string rule, string field, string msg, string? fbr = null) => issues.Add(new(rule, IssueSeverity.Warning, field, msg, fbr));

        if (invoice.InvoiceType is not (InvoiceTypes.SaleInvoice or InvoiceTypes.DebitNote))
            Err("DI-HDR-001", "invoiceType", $"invoiceType must be \"{InvoiceTypes.SaleInvoice}\" or \"{InvoiceTypes.DebitNote}\".", "0003");

        if (!DateOnly.TryParseExact(invoice.InvoiceDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            Err("DI-HDR-002", "invoiceDate", "invoiceDate must be in yyyy-MM-dd format.", "0005");

        if (!IsNtnOrCnic(invoice.SellerNtnCnic))
            Err("DI-HDR-003", "sellerNTNCNIC", "Seller NTN/CNIC must be 7 or 9 digits (NTN) or 13 digits (CNIC), digits only.", "0108");

        Required(invoice.SellerBusinessName, "sellerBusinessName", "DI-HDR-004");
        Required(invoice.SellerProvince, "sellerProvince", "DI-HDR-005");
        Required(invoice.SellerAddress, "sellerAddress", "DI-HDR-006");
        Required(invoice.BuyerBusinessName, "buyerBusinessName", "DI-HDR-007");
        Required(invoice.BuyerProvince, "buyerProvince", "DI-HDR-008");
        Required(invoice.BuyerAddress, "buyerAddress", "DI-HDR-009");

        if (invoice.BuyerRegistrationType is not (BuyerRegistrationTypes.Registered or BuyerRegistrationTypes.Unregistered))
            Err("DI-HDR-010", "buyerRegistrationType", "buyerRegistrationType must be \"Registered\" or \"Unregistered\".", "0053");

        if (invoice.BuyerRegistrationType == BuyerRegistrationTypes.Registered && !IsNtnOrCnic(invoice.BuyerNtnCnic))
            Err("DI-HDR-011", "buyerNTNCNIC", "A registered buyer needs a valid NTN (7 or 9 digits) or CNIC (13 digits).", "0002");
        else if (invoice.BuyerNtnCnic.Length > 0 && !IsNtnOrCnic(invoice.BuyerNtnCnic))
            Err("DI-HDR-012", "buyerNTNCNIC", "Buyer NTN/CNIC, when given, must be 7, 9 or 13 digits.", "0002");

        if (invoice.BuyerNtnCnic.Length > 0 && invoice.BuyerNtnCnic == invoice.SellerNtnCnic)
            Err("DI-HDR-016", "buyerNTNCNIC", "Buyer and seller registration numbers cannot be the same.", "0058");

        if (invoice.InvoiceType == InvoiceTypes.DebitNote && string.IsNullOrWhiteSpace(invoice.InvoiceRefNo))
            Err("DI-HDR-013", "invoiceRefNo", "A debit note must reference the original FBR invoice number in invoiceRefNo.", "0026");

        if (environment == FbrEnvironment.Sandbox && !IsScenarioId(invoice.ScenarioId))
            Err("DI-HDR-014", "scenarioId", "Sandbox invoices need a scenarioId from SN001 to SN028.");
        if (environment == FbrEnvironment.Production && invoice.ScenarioId is not null)
            Warn("DI-HDR-015", "scenarioId", "scenarioId is a sandbox-only field; remove it in production.");

        if (invoice.Items is null || invoice.Items.Count == 0)
        {
            Err("DI-ITM-000", "items", "An invoice needs at least one item.");
            return issues;
        }

        for (var i = 0; i < invoice.Items.Count; i++)
        {
            var it = invoice.Items[i];
            var p = $"items[{i}]";

            if (!HsCodePattern().IsMatch(it.HsCode ?? ""))
                Err("DI-ITM-001", $"{p}.hsCode", "hsCode must look like 0101.2100 (4 digits, a dot, 4 digits).", "0019");
            if (string.IsNullOrWhiteSpace(it.Rate))
                Err("DI-ITM-002", $"{p}.rate", "rate is required. Use the description from the SaleTypeToRate reference API, e.g. \"18%\".", "0046");
            Required(it.UoM, $"{p}.uoM", "DI-ITM-003");
            if (string.IsNullOrWhiteSpace(it.SaleType))
                Err("DI-ITM-004", $"{p}.saleType", "saleType is required.", "0013");
            if (it.Quantity < 0)
                Err("DI-ITM-005", $"{p}.quantity", "quantity cannot be negative.");
            else if (it.Quantity == 0)
                Warn("DI-ITM-011", $"{p}.quantity", "quantity is zero. FBR's own samples allow this for some sale types, but most need a real quantity.", "0098");

            foreach (var (name, value) in new[]
            {
                ("valueSalesExcludingST", it.ValueSalesExcludingST), ("salesTaxApplicable", it.SalesTaxApplicable),
                ("salesTaxWithheldAtSource", it.SalesTaxWithheldAtSource), ("extraTax", it.ExtraTax),
                ("furtherTax", it.FurtherTax), ("fedPayable", it.FedPayable), ("discount", it.Discount),
                ("totalValues", it.TotalValues), ("fixedNotifiedValueOrRetailPrice", it.FixedNotifiedValueOrRetailPrice),
            })
            {
                if (value < 0) Err("DI-ITM-006", $"{p}.{name}", $"{name} cannot be negative.");
            }

            if (FbrSaleTypes.RequireSro.Contains(it.SaleType ?? ""))
            {
                if (string.IsNullOrWhiteSpace(it.SroScheduleNo))
                    Err("DI-ITM-007", $"{p}.sroScheduleNo", $"Sale type \"{it.SaleType}\" needs sroScheduleNo.", "0077");
                if (string.IsNullOrWhiteSpace(it.SroItemSerialNo))
                    Err("DI-ITM-008", $"{p}.sroItemSerialNo", $"Sale type \"{it.SaleType}\" needs sroItemSerialNo.", "0078");
            }

            if (FbrSaleTypes.RequireRetailPrice.Contains(it.SaleType ?? "") && it.FixedNotifiedValueOrRetailPrice <= 0)
                Err("DI-ITM-009", $"{p}.fixedNotifiedValueOrRetailPrice", "3rd Schedule goods need the printed retail price in fixedNotifiedValueOrRetailPrice.", "0090");

            if (TryParsePercent(it.Rate, out var pct) && !FbrSaleTypes.RequireRetailPrice.Contains(it.SaleType ?? ""))
            {
                var expected = Math.Round(it.ValueSalesExcludingST * pct / 100m, 2, MidpointRounding.AwayFromZero);
                if (Math.Abs(expected - it.SalesTaxApplicable) > TaxTolerance)
                    Warn("DI-ITM-010", $"{p}.salesTaxApplicable",
                        $"salesTaxApplicable {it.SalesTaxApplicable} does not match valueSalesExcludingST x {it.Rate} = {expected}. FBR reconciles totals.", "0104");
            }
        }

        return issues;

        void Required(string? value, string field, string rule)
        {
            if (string.IsNullOrWhiteSpace(value)) Err(rule, field, $"{field} is required.");
        }
    }

    /// <summary>True when any issue is an <see cref="IssueSeverity.Error"/>.</summary>
    public static bool HasErrors(IEnumerable<ValidationIssue> issues) => issues.Any(i => i.Severity == IssueSeverity.Error);

    internal static bool IsNtnOrCnic(string? v) => v is { Length: 7 or 9 or 13 } && v.All(char.IsAsciiDigit);

    private static bool IsScenarioId(string? v) =>
        v is { Length: 5 } && v.StartsWith("SN", StringComparison.Ordinal)
        && int.TryParse(v.AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n is >= 1 and <= 28;

    /// <summary>Parses "18%" or "1.43%". Returns false for "Exempt", "Rs.3" and compound rates.</summary>
    public static bool TryParsePercent(string? rate, out decimal percent)
    {
        percent = 0;
        var m = PercentPattern().Match(rate ?? "");
        return m.Success && decimal.TryParse(m.Groups[1].Value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out percent);
    }

    [GeneratedRegex(@"^\d{4}\.\d{4}$")]
    private static partial Regex HsCodePattern();

    [GeneratedRegex(@"^\s*(\d+(?:\.\d+)?)\s*%\s*$")]
    private static partial Regex PercentPattern();
}
