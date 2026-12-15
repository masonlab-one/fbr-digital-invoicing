# Post an invoice

_Step 6 of 11 in the [reading order](../README.md#reading-order)._

`PostInvoiceAsync(invoice)` reports a sale to FBR and returns the FBR invoice number to print. `ValidateInvoiceAsync`
follows the same flow against FBR's validation endpoint, which checks without recording.

## Flow

```mermaid
sequenceDiagram
    autonumber
    participant App
    participant C as FbrDiClient
    participant V as FbrInvoiceValidator
    participant H as FbrAuthHandler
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
