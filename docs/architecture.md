# Architecture

_Step 10 of 11 in the [reading order](README.md#reading-order)._

```mermaid
flowchart TB
    subgraph App["Your app"]
        SVC["Invoice service"]
        PDF["Invoice PDF / print"]
    end

    subgraph Core["MasonLab.Fbr.DigitalInvoicing"]
        REG["AddFbrDigitalInvoicing<br/>(typed HttpClient)"]
        CL["FbrDiClient : IFbrDiClient"]
        VAL["FbrInvoiceValidator"]
        CODES["FbrErrorCodes, FbrSaleTypes"]
        AUTH["FbrAuthHandler<br/>(DelegatingHandler)"]
        TOK["IFbrTokenProvider<br/>StaticFbrTokenProvider"]
        EP["FbrEndpoints"]
        MOD["FbrInvoice, FbrInvoiceItem,<br/>responses, reference models"]
        RES["FbrResult&lt;T&gt;, FbrFailureKind"]
    end

    subgraph Qr["MasonLab.Fbr.DigitalInvoicing.Qr"]
        QR["FbrQrCode<br/>version 2, SVG, PNG"]
    end

    subgraph Testing["MasonLab.Fbr.DigitalInvoicing.Testing"]
        FAKE["FakeFbrServer<br/>(HttpMessageHandler)"]
        SAMPLE["SampleData"]
    end

    KIT[("kit/: scenarios SN001-SN028,<br/>rule vectors")]
    FBR[("FBR gateway<br/>gw.fbr.gov.pk")]

    SVC --> CL
    REG --> CL
    REG --> AUTH
    CL --> VAL
    VAL --> CODES
    CL --> EP
    CL --> RES
    AUTH --> TOK
    AUTH --> FBR
    PDF --> QR
    FAKE -.->|"replaces the primary handler<br/>in development and tests"| FBR
    FAKE --> VAL
    KIT -.->|"conformance tests"| VAL
    KIT -.-> FAKE
```

## Packages

| Package | Depends on | Role |
| --- | --- | --- |
| `MasonLab.Fbr.DigitalInvoicing` | `Microsoft.Extensions.Http`, `Microsoft.Extensions.Options` | Typed client, models, offline validator, error-code catalogue. |
| `MasonLab.Fbr.DigitalInvoicing.Qr` | nothing | Dependency-free QR encoder fixed at version 2. |
| `MasonLab.Fbr.DigitalInvoicing.Testing` | the core package | In-process fake FBR server and sample reference data. |

## Main types

| Type | Role |
| --- | --- |
| `IFbrDiClient`, `FbrDiClient` | Every DI endpoint as a method returning `FbrResult<T>`. Never throws for FBR or network failures. |
| `FbrDiOptions` | `Environment` (Sandbox, Production), `BaseAddress`, `Timeout` (30 s), `ValidateBeforeSend` (on). |
| `IFbrTokenProvider` | Returns the PRAL token for a seller NTN/CNIC. `StaticFbrTokenProvider` for a single seller. |
| `FbrAuthHandler` | Internal handler that asks the provider for each request's token and sets the bearer header. |
| `FbrInvoiceValidator` | Offline rules, each mapped to the FBR error code it prevents. |
| `FbrResult<T>` | Value or failure kind, HTTP status, issues, raw body, message. |
| `FbrErrorCodes` | FBR sales error codes with readable descriptions (`Describe(code)`). |
| `FbrQrCode` | QR encoding and rendering. |
| `FakeFbrServer` | Answers DI endpoints in-process, with the same validator in strict mode. |

## Design rules

- **Results, not exceptions.** Network errors, timeouts, 401s and rejections come back as `FbrResult` failures, so
  calling code handles every case explicitly. Only programming errors (a null invoice) throw.
- **Never retry an invoice post.** The DI API has no idempotency key. A retried post after a timeout can create a
  duplicate invoice, so the client reports `OutcomeUnknown` instead ([Handle the result](flows/handle-result.md)).
- **Catch rejections before the network.** The validator encodes FBR's most common rejections, with their codes.
- **One kit, many SDKs.** `kit/` is language-neutral JSON that every SDK in this repository runs in CI.

---

<!-- nav -->
- Previous: [Run the conformance kit](flows/conformance-kit.md)
- [Documentation home](README.md)
- Next: [Release a version](flows/release.md)
