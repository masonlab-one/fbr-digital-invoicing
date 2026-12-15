# Post an invoice

_Step 6 of 10 in the [reading order](../README.md#reading-order)._

`PostInvoiceAsync(invoice)` reports a sale to FBR and returns the FBR invoice number to print. `ValidateInvoiceAsync`
follows the same flow against FBR's validation endpoint, which checks without recording.

## Example

A complete program that validates an invoice with FBR (no record is made), posts it, and stores what FBR returns. It
runs against the fake server; swap the registration for the sandbox when you have a token.

```csharp
using MasonLab.Fbr.DigitalInvoicing.Application;
using MasonLab.Fbr.DigitalInvoicing.Domain;
using MasonLab.Fbr.DigitalInvoicing.Testing;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddFbrDigitalInvoicing(o => o.BaseAddress = new Uri("https://fbr.fake/"), staticToken: "any")
    .ConfigurePrimaryHttpMessageHandler(() => new FakeFbrServer());
await using var provider = services.BuildServiceProvider();
var fbr = provider.GetRequiredService<IFbrDiClient>();

var invoice = SampleInvoice();

// 1. Optional: ask FBR to check it without recording it.
var check = await fbr.ValidateInvoiceAsync(invoice);
Console.WriteLine($"Validate: {(check.Succeeded ? "valid" : check.Message)}");

// 2. Report the sale. The client validates offline first (ValidateBeforeSend) and never retries a post.
var result = await fbr.PostInvoiceAsync(invoice);
if (result.Succeeded)
{
    var response = result.Value!;
    // Store these with your invoice: the number goes on the printout and in the QR code.
    Console.WriteLine($"FBR invoice number: {response.InvoiceNumber}");
    Console.WriteLine($"Dated: {response.Dated}");
}
else
{
    Console.WriteLine($"{result.Failure}: {result.Message}");
}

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
Validate: valid
FBR invoice number: 8885801DI1700000000002
Dated: 2026-12-16 04:17:42
```

## Flow

```mermaid
sequenceDiagram
    autonumber
    participant App
    participant C as FbrDiClient
    participant V as FbrInvoiceValidator
    participant H as Token handler
    participant FBR as FBR gateway

    App->>C: PostInvoiceAsync(invoice, ct)
    opt ValidateBeforeSend (default)
        C->>V: Validate(invoice, environment)
        alt any error
            C-->>App: Failure = LocalValidation, Issues (nothing sent)
        end
    end
    C->>C: POST di_data/v1/di/postinvoicedata[_sb], JSON body
    C->>H: send with seller NTN
    H->>FBR: Authorization: Bearer <seller token>
    alt network error or timeout (not your cancellation)
        C-->>App: Failure = Transient (outcome unknown)
    else 401
        C-->>App: Failure = Unauthorized
    else 5xx or 408
        C-->>App: Failure = Transient (outcome unknown)
    else body is not readable JSON
        C-->>App: Failure = Unexpected, RawBody
    else 200 with statusCode "01"
        C-->>App: Failure = Rejected, Message = FBR error, Value with errorCode
    else 200 with statusCode "00"
        C-->>App: Value.InvoiceNumber, per-item invoice numbers
    end
```

## Details

- **Endpoint.** Sandbox uses `postinvoicedata_sb` and `validateinvoicedata_sb`; production uses the names without
  `_sb`. The spec says the token decides the environment but also documents `_sb` endpoints; the SDK uses both
  signals (an open question in the kit README).
- **Serialisation.** Web defaults (camelCase), with every property written even when empty, because FBR expects the
  full shape. Numbers may be read from strings.
- **Timeout.** `FbrDiOptions.Timeout` cancels the HTTP call. A cancellation you requested through `ct` is not turned
  into a result; it throws `OperationCanceledException` as usual.
- **HTTP 200 does not mean accepted.** FBR answers 200 for both valid and invalid invoices; the client reads
  `validationResponse.statusCode` and reports `"01"` as `Rejected`. A non-success status with an invoice body is still
  read, so FBR's error code is not lost.
- **No retry.** See [Handle the result](handle-result.md) for why and what to do instead.

## What to store

| From the response | Why |
| --- | --- |
| `Value.InvoiceNumber` | Print it on the invoice with the [QR code](print-qr.md). Needed for debit notes (`invoiceRefNo`). |
| `Value.Dated` | FBR's timestamp, in Pakistan time. |
| `Value.ValidationResponse.InvoiceStatuses` | Per-item status and item invoice numbers. |
| `RawBody` | Keep it for audit and support; it is FBR's exact answer. |

---

<!-- nav -->
- Previous: [Validate before sending](validate-locally.md)
- [Documentation home](../README.md)
- Next: [Handle the result](handle-result.md)
