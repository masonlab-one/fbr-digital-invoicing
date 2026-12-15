# Handle the result

_Step 7 of 10 in the [reading order](../README.md#reading-order)._

Every client method returns `FbrResult<T>`. Check `Succeeded`; otherwise `Failure` says what happened and what is safe
to do next.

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
