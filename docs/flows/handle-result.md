# Handle the result

_Step 7 of 10 in the [reading order](../README.md#reading-order)._

Every client method returns `FbrResult<T>`. Check `Succeeded`; otherwise `Failure` says what happened and what is safe
to do next.

## Example

Every outcome of a post handled in one method. The fake server's `FailNextCalls` makes the unknown-outcome branch
easy to try.

```csharp
using MasonLab.Fbr.DigitalInvoicing.Application;
using MasonLab.Fbr.DigitalInvoicing.Application.Dtos;
using MasonLab.Fbr.DigitalInvoicing.Domain;
using MasonLab.Fbr.DigitalInvoicing.SharedKernel;
using MasonLab.Fbr.DigitalInvoicing.Testing;
using Microsoft.Extensions.DependencyInjection;

var fake = new FakeFbrServer();
var services = new ServiceCollection();
services.AddFbrDigitalInvoicing(o => o.BaseAddress = new Uri("https://fbr.fake/"), staticToken: "any")
    .ConfigurePrimaryHttpMessageHandler(() => fake);
await using var provider = services.BuildServiceProvider();
var fbr = provider.GetRequiredService<IFbrDiClient>();

Console.WriteLine(Describe(await fbr.PostInvoiceAsync(SampleInvoice())));

fake.FailNextCalls = 1;                                      // the next call gets a 503
Console.WriteLine(Describe(await fbr.PostInvoiceAsync(SampleInvoice())));

var broken = SampleInvoice() with { BuyerRegistrationType = "Maybe" };
Console.WriteLine(Describe(await fbr.PostInvoiceAsync(broken)));

static string Describe(FbrResult<FbrInvoiceResponse> result)
{
    if (result.Succeeded)
    {
        return $"Saved: {result.Value!.InvoiceNumber}";       // store it and print the QR code
    }

    if (result.OutcomeUnknown)
    {
        // Timeout or 5xx on a post: FBR may have recorded it. Keep RawBody, mark the invoice, never post again blindly.
        return $"Outcome unknown ({result.Failure}, HTTP {(int?)result.HttpStatus}): reconcile before posting again";
    }

    return result.Failure switch
    {
        FbrFailureKind.LocalValidation or FbrFailureKind.Rejected =>   // fix the data, then post again
            "Fix and resend: " + string.Join("; ", result.Issues.Select(i =>
                $"{i.Field}: {i.Message}{(i.FbrErrorCode is null ? "" : $" [{i.FbrErrorCode}]")}")),
        FbrFailureKind.Unauthorized => "Check the PRAL token for this seller and environment",
        _ => $"Unexpected: {result.Message}",
    };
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
Saved: 8885801DI1700000000001
Outcome unknown (Transient, HTTP 503): reconcile before posting again
Fix and resend: buyerRegistrationType: buyerRegistrationType must be "Registered" or "Unregistered". [0053]
```

## Decision

```mermaid
flowchart TD
    R([FbrResult]) --> S{"Succeeded?"}
    S -->|yes| OK(["use Value<br/>(store InvoiceNumber, print QR)"])
    S -->|no| K{"Failure"}
    K -->|LocalValidation| LV(["Nothing was sent.<br/>Fix the fields in Issues, then post."])
    K -->|Rejected| RJ(["FBR received and refused it.<br/>Show Message and FbrErrorCodes.Describe(code).<br/>Fix and post again."])
    K -->|Unauthorized| UA(["Token wrong, expired, or for the other<br/>environment. Fix the token; nothing recorded."])
    K -->|"Transient (OutcomeUnknown)"| TR["FBR may or may not have recorded it"]
    K -->|Unexpected| UX(["Unreadable or unexpected answer.<br/>Keep RawBody, alert, investigate."])
    TR --> RC["Reconcile before resending"]
```

## Reconciling an unknown outcome

FBR's API has no idempotency key, so the SDK never retries a post. After a `Transient` failure on a post:

```mermaid
sequenceDiagram
    participant App
    participant Store as Your database
    participant Ops as Operator or job
    participant FBR

    App->>Store: mark invoice "FBR outcome unknown", keep request and RawBody
    App-->>App: do not post again automatically
    Ops->>FBR: check whether FBR recorded it (FBR's records or PRAL support)
    alt recorded
        Ops->>Store: store the FBR invoice number
    else not recorded
        Ops->>App: post again
    end
```

How to check depends on what FBR and PRAL offer you; the SDK cannot do it, because the API has no lookup by your
own invoice reference.

Reference-data GETs, STATL and registration-type lookups have no side effects, so a `Transient` failure there can be
retried safely.

## Fields

| Field | Set when |
| --- | --- |
| `Value` | Success, and also on `Rejected` (holds FBR's error code and per-item statuses). |
| `Failure` | Always; `None` on success. |
| `HttpStatus` | Whenever FBR answered. Null on network errors and local validation. |
| `Issues` | `LocalValidation` (errors and warnings). |
| `RawBody` | Whenever FBR answered. |
| `Message` | Every failure: a readable summary. |
| `OutcomeUnknown` | Shortcut for `Failure == Transient`. |

---

<!-- nav -->
- Previous: [Post an invoice](post-invoice.md)
- [Documentation home](../README.md)
- Next: [Print the QR code](print-qr.md)
