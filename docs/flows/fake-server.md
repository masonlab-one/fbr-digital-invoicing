# Develop without a token

_Step 3 of 10 in the [reading order](../README.md#reading-order)._

`FakeFbrServer` is an `HttpMessageHandler` that answers every DI endpoint in-process. Plug it in as the client's
primary handler and the rest of your code runs unchanged, with no PRAL token and no network.

## Example

An xUnit test project that posts through the real client against the fake, then checks what was sent and recorded.
Packages: `MasonLab.Fbr.DigitalInvoicing`, `MasonLab.Fbr.DigitalInvoicing.Testing`, `xunit.v3`.

```csharp
using MasonLab.Fbr.DigitalInvoicing.Application;
using MasonLab.Fbr.DigitalInvoicing.Domain;
using MasonLab.Fbr.DigitalInvoicing.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public sealed class InvoicePostingTests
{
    [Fact]
    public async Task Posting_records_the_invoice_once()
    {
        var fake = new FakeFbrServer { AcceptedToken = "test-token" }; // also proves the token wiring
        var fbr = CreateClient(fake, "test-token");

        var result = await fbr.PostInvoiceAsync(SampleInvoice());

        Assert.True(result.Succeeded);
        Assert.Single(fake.Posted);
        Assert.True(fake.Posted.ContainsKey(result.Value!.InvoiceNumber!));
        Assert.Contains("\"scenarioId\":\"SN001\"", fake.RequestBodies.Single());
    }

    [Fact]
    public async Task A_503_on_post_is_an_unknown_outcome_and_is_not_retried()
    {
        var fake = new FakeFbrServer { FailNextCalls = 1 };
        var fbr = CreateClient(fake, "any");

        var result = await fbr.PostInvoiceAsync(SampleInvoice());

        Assert.True(result.OutcomeUnknown);
        Assert.Single(fake.Requests);   // no automatic retry
        Assert.Empty(fake.Posted);
    }

    [Fact]
    public async Task A_wrong_token_is_unauthorized()
    {
        var fbr = CreateClient(new FakeFbrServer { AcceptedToken = "right" }, "wrong");

        var result = await fbr.PostInvoiceAsync(SampleInvoice());

        Assert.Equal(MasonLab.Fbr.DigitalInvoicing.SharedKernel.FbrFailureKind.Unauthorized, result.Failure);
    }

    private static IFbrDiClient CreateClient(FakeFbrServer fake, string token)
    {
        var services = new ServiceCollection();
        services.AddFbrDigitalInvoicing(o => o.BaseAddress = new Uri("https://fbr.fake/"), token)
            .ConfigurePrimaryHttpMessageHandler(() => fake);
        return services.BuildServiceProvider().GetRequiredService<IFbrDiClient>();
    }

    private static FbrInvoice SampleInvoice() => new()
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
}
```

Set `Strict = false` to accept invoices the validator would refuse, and pass a `TimeProvider` to fix the `dated`
value in responses.

## Setup

```csharp
var fake = new FakeFbrServer();
services.AddFbrDigitalInvoicing(o => o.BaseAddress = new("https://fbr.fake/"), "any")
        .ConfigurePrimaryHttpMessageHandler(() => fake);
```

## How a request is answered

```mermaid
flowchart TD
    R([request]) --> LOG["record request and body"]
    LOG --> F{"FailNextCalls > 0?"}
    F -->|yes| U(["503, decrement"])
    F -->|no| A{"Bearer token present<br/>(and equals AcceptedToken if set)?"}
    A -->|no| UA(["401"])
    A -->|yes| P{"path"}
    P -->|"post/validate invoice"| ENV{"_sb path matches<br/>the fake's Environment?"}
    ENV -->|no| UA2(["401 (wrong environment)"])
    ENV -->|yes| BODY{"body readable?"}
    BODY -->|no| BR(["400, error 0300"])
    BODY -->|yes| ST{"Strict?"}
    ST -->|yes| V{"validator errors?"}
    V -->|yes| RJ(["200, statusCode 01,<br/>first error's FBR code"])
    V -->|no| DN{"debit note referencing<br/>an unknown invoice?"}
    DN -->|yes| RJ2(["200, statusCode 01, code 0057"])
    DN -->|no| OK
    ST -->|no| OK(["200, statusCode 00,<br/>invoice number SELLER + DI + sequence,<br/>per-item numbers; stored if posted"])
    P -->|"reference data"| SD(["SampleData lists"])
    P -->|"statl / Get_Reg_Type"| TP(["Active / Registered if in<br/>RegisteredTaxpayers"])
    P -->|other| NF(["404"])
```

## Knobs for tests

| Member | Use |
| --- | --- |
| `Strict` (default `true`) | Apply the same validator FBR-style. Turn off to accept anything. |
| `Environment` | `Sandbox` (default) or `Production`; requests to the other environment's paths get 401. |
| `AcceptedToken` | Require one exact token, to test token wiring. |
| `FailNextCalls` | Return 503 for the next N calls, to test unknown-outcome handling. |
| `RegisteredTaxpayers` | NTNs that STATL reports active and Get_Reg_Type reports registered. |
| `Posted` | Invoices accepted by post, by invoice number. |
| `Requests`, `RequestBodies` | Everything the client sent, for assertions. |
| `TimeProvider` (constructor) | Fixes `dated` in responses; FBR stamps Pakistan time (UTC+5). |

The fake follows the spec and the validator. It is not FBR: verify against the real sandbox before going live.

---

<!-- nav -->
- Previous: [Register the client](register-client.md)
- [Documentation home](../README.md)
- Next: [Read reference data](reference-data.md)
