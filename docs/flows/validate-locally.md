# Validate before sending

_Step 5 of 10 in the [reading order](../README.md#reading-order)._

`FbrInvoiceValidator.Validate(invoice, environment)` checks an invoice offline and returns every issue at once. The
client runs it before each post or validate call unless `ValidateBeforeSend` is off, and the fake server runs it in
strict mode. Errors stop the send; warnings do not.

## Example

Validating a draft as the user edits it, showing each issue next to its field with FBR's own wording for the code.

```csharp
using MasonLab.Fbr.DigitalInvoicing.Application.Validators;
using MasonLab.Fbr.DigitalInvoicing.Domain;

var draft = SampleInvoice() with
{
    BuyerNtnCnic = "12345",                                   // too short
    ScenarioId = null,                                        // required in the sandbox
    Items = [SampleInvoice().Items[0] with { SalesTaxApplicable = 150m }], // 18% of 1000 is 180
};

var issues = FbrInvoiceValidator.Validate(draft, FbrEnvironment.Sandbox);

foreach (var issue in issues)
{
    var fbrText = FbrErrorCodes.Describe(issue.FbrErrorCode);
    Console.WriteLine($"{issue.Severity,-7} {issue.Field}: {issue.Message}{(fbrText is null ? "" : $" (FBR {issue.FbrErrorCode}: {fbrText})")}");
}

Console.WriteLine(FbrInvoiceValidator.HasErrors(issues) ? "Send blocked" : "Ready to send");

static FbrInvoice SampleInvoice() => new()
{
    InvoiceType = InvoiceTypes.SaleInvoice,
    InvoiceDate = "2026-12-15",
    SellerNtnCnic = "8885801",
    SellerBusinessName = "Company 8",
    SellerProvince = "Sindh",
    SellerAddress = "Karachi",
    BuyerNtnCnic = "2046004",
    BuyerBusinessName = "Fertilizer Manufacturer",
    BuyerProvince = "Sindh",
    BuyerAddress = "Karachi",
    BuyerRegistrationType = BuyerRegistrationTypes.Registered,
    InvoiceRefNo = "",
    ScenarioId = "SN001", // sandbox only; remove in production
    Items =
    [
        new FbrInvoiceItem
        {
            HsCode = "0101.2100",
            ProductDescription = "Live horses",
            Rate = "18%",
            UoM = "Numbers, pieces, units",
            Quantity = 400,
            ValueSalesExcludingST = 1000m,
            SalesTaxApplicable = 180m,
            SaleType = FbrSaleTypes.StandardRate,
            SroScheduleNo = "",
            SroItemSerialNo = "",
        },
    ],
};
```

```text
Error   buyerNTNCNIC: A registered buyer needs a valid NTN (7 or 9 digits) or CNIC (13 digits). (FBR 0002: Buyer registration number or NTN format is invalid.)
Error   scenarioId: Sandbox invoices need a scenarioId from SN001 to SN028.
Warning items[0].salesTaxApplicable: salesTaxApplicable 150 does not match valueSalesExcludingST x 18% = 180. FBR reconciles totals. (FBR 0104: Percentage sales tax calculation does not match.)
Send blocked
```

## Flow

```mermaid
flowchart TD
    S([Validate]) --> H["Header rules<br/>type, date, seller and buyer, registration,<br/>debit note reference, scenario id"]
    H --> I{"items present?"}
    I -->|no| E0(["DI-ITM-000: stop"])
    I -->|yes| L["For each item:<br/>HS code, rate, unit, sale type, quantity,<br/>no negative amounts, SRO fields,<br/>retail price, tax arithmetic"]
    L --> R(["issues: rule id, severity, field,<br/>message, FBR error code"])
```

## Header rules

| Rule | Severity | Check | Prevents FBR code |
| --- | --- | --- | --- |
| DI-HDR-001 | error | `invoiceType` is `Sale Invoice` or `Debit Note` | 0003 |
| DI-HDR-002 | error | `invoiceDate` is `yyyy-MM-dd` | 0005 |
| DI-HDR-003 | error | Seller NTN/CNIC is 7, 9 or 13 digits | 0108 |
| DI-HDR-004 to 009 | error | Seller and buyer business name, province and address are present | |
| DI-HDR-010 | error | `buyerRegistrationType` is `Registered` or `Unregistered` | 0053 |
| DI-HDR-011 | error | A registered buyer has a valid NTN/CNIC | 0002 |
| DI-HDR-012 | error | A buyer NTN/CNIC, when given, is 7, 9 or 13 digits | 0002 |
| DI-HDR-016 | error | Buyer and seller registration numbers differ | 0058 |
| DI-HDR-013 | error | A debit note has `invoiceRefNo` | 0026 |
| DI-HDR-014 | error | Sandbox: `scenarioId` is `SN001` to `SN028` | |
| DI-HDR-015 | warning | Production: `scenarioId` should be absent | |

## Item rules

| Rule | Severity | Check | Prevents FBR code |
| --- | --- | --- | --- |
| DI-ITM-000 | error | At least one item | |
| DI-ITM-001 | error | `hsCode` looks like `0101.2100` | 0019 |
| DI-ITM-002 | error | `rate` is present (for example `18%`) | 0046 |
| DI-ITM-003 | error | `uoM` is present | |
| DI-ITM-004 | error | `saleType` is present | 0013 |
| DI-ITM-005 | error | `quantity` is not negative | |
| DI-ITM-011 | warning | `quantity` is zero (FBR's own samples do this for some scenarios) | 0098 |
| DI-ITM-006 | error | No negative amounts (value, taxes, discount, totals, retail price) | |
| DI-ITM-007, 008 | error | Reduced-rate, exempt, zero-rate and SRO 297 sales have `sroScheduleNo` and `sroItemSerialNo` | 0077, 0078 |
| DI-ITM-009 | error | 3rd Schedule goods have the printed retail price | 0090 |
| DI-ITM-010 | warning | `salesTaxApplicable` is within 1 rupee of value x rate (not for 3rd Schedule) | 0104 |

## Using it yourself

Call the validator when the user saves a draft, so problems show next to the fields long before posting:

```csharp
var issues = FbrInvoiceValidator.Validate(invoice, FbrEnvironment.Production);
foreach (var issue in issues)
{
    ShowNextTo(issue.Field, issue.Message, FbrErrorCodes.Describe(issue.FbrErrorCode));
}
```

`FbrInvoiceValidator.HasErrors(issues)` tells you whether a send would be blocked. The rules and their codes are also
in the conformance kit's `vectors/invalid.json`, so other SDKs apply the same checks.

---

<!-- nav -->
- Previous: [Read reference data](reference-data.md)
- [Documentation home](../README.md)
- Next: [Post an invoice](post-invoice.md)
