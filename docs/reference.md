# API reference

_Step 9 of 10 in the [reading order](README.md#reading-order)._

The three packages, every public type you use, the options, and the behaviour you can rely on. For how each piece
works step by step, follow the links to the flow pages.

## Packages

| Package | Install when | Depends on |
| --- | --- | --- |
| `MasonLab.Fbr.DigitalInvoicing` | Always: client, models, offline validator, error codes. | `Microsoft.Extensions.Http`, `Microsoft.Extensions.Options` |
| `MasonLab.Fbr.DigitalInvoicing.Qr` | You print or show the invoice QR code. | nothing |
| `MasonLab.Fbr.DigitalInvoicing.Testing` | Development and tests, to run without a PRAL token. | the core package |

## Registration and options

`services.AddFbrDigitalInvoicing(configure, [staticToken])` registers the typed client and returns its
`IHttpClientBuilder`, so you can add your own handlers. See [Register the client](flows/register-client.md).

| `FbrDiOptions` | Default | Meaning |
| --- | --- | --- |
| `Environment` | `Sandbox` | `Sandbox` or `Production`. |
| `BaseAddress` | `https://gw.fbr.gov.pk/` | The gateway. |
| `Timeout` | 30 seconds | Per call. |
| `ValidateBeforeSend` | `true` | Run the [offline validator](flows/validate-locally.md) before posting or validating. |

## Types you use

| Type | Namespace | What it is |
| --- | --- | --- |
| `IFbrDiClient` | `...Application` | Every DI endpoint as a method: `PostInvoiceAsync`, `ValidateInvoiceAsync`, and the reference-data calls. See [Post an invoice](flows/post-invoice.md) and [Read reference data](flows/reference-data.md). |
| `IFbrTokenProvider` | `...Application` | Gives the PRAL token for a seller NTN or CNIC. Implement it for more than one seller. |
| `StaticFbrTokenProvider` | `...Infrastructure` | One token for every call; registered for you by `staticToken`. |
| `FbrInvoice`, `FbrInvoiceItem` | `...Domain` | The invoice you send. |
| `InvoiceTypes`, `FbrSaleTypes`, `BuyerRegistrationTypes`, `FbrEnvironment` | `...Domain` | The values FBR accepts, as constants. |
| `FbrErrorCodes` | `...Domain` | FBR's error codes with readable text: `Describe(code)`. |
| `FbrInvoiceValidator` | `...Application.Validators` | The offline rules, each with the FBR code it prevents. |
| `FbrResult<T>`, `FbrFailureKind` | `...SharedKernel` | What every call returns: the value, or the failure kind, HTTP status, issues and raw body. See [Handle the result](flows/handle-result.md). |
| `ValidationIssue`, `IssueSeverity` | `...SharedKernel` | One problem found offline or by FBR, as an error or a warning. |
| `FbrInvoiceResponse`, `FbrValidationResponse` and the reference-data records | `...Application.Dtos` | What FBR answers. |
| `FbrQrCode`, `QrErrorCorrection` | `MasonLab.Fbr.DigitalInvoicing.Qr` | The invoice QR code as SVG or PNG. See [Print the QR code](flows/print-qr.md). |
| `FakeFbrServer`, `SampleData` | `MasonLab.Fbr.DigitalInvoicing.Testing` | An in-process stand-in for FBR. See [Develop without a token](flows/fake-server.md). |

`...` is `MasonLab.Fbr.DigitalInvoicing`.

## Behaviour you can rely on

- **Results, not exceptions.** Network errors, timeouts, 401s and rejections come back as `FbrResult` failures, so
  calling code handles every case explicitly. Only programming errors (a null invoice) throw.
- **An invoice post is never retried.** The DI API has no idempotency key, so a retried post after a timeout could
  create a duplicate invoice. The client reports the outcome as unknown instead; see
  [Handle the result](flows/handle-result.md).
- **Rejections are caught before the network.** The validator checks FBR's most common rejections offline and reports
  them with FBR's own codes.
- **Unofficial.** Behaviour follows the DI API specification v1.12 and has not yet been verified against the live FBR
  sandbox.

---

<!-- nav -->
- Previous: [Print the QR code](flows/print-qr.md)
- [Documentation home](README.md)
- Next: [Troubleshooting and FAQ](troubleshooting.md)
