# Run the conformance kit

_Step 9 of 11 in the [reading order](../README.md#reading-order)._

`kit/` holds language-neutral JSON that defines what every SDK in this repository must do. The .NET tests load it; an
SDK in another language runs the same files.

## Contents

```mermaid
flowchart LR
    subgraph Kit["kit/"]
        SC["scenarios/SN001.json ... SN028.json<br/>one invoice per FBR sandbox scenario<br/>expect.local, expect.fake, verifiedLive"]
        VE["vectors/invalid.json<br/>cases: must fail a rule<br/>warnings: must warn"]
    end
    SC --> T1["validator accepts or rejects<br/>as expect.local says"]
    SC --> T2["fake server answers<br/>as expect.fake says"]
    VE --> T3["each case fails exactly its rule<br/>with its FBR code"]
    VE --> T4["each warning case warns"]
```

## Flow in CI

```mermaid
sequenceDiagram
    participant CI as ci workflow
    participant T as Conformance tests
    participant K as kit/
    participant V as FbrInvoiceValidator
    participant F as FakeFbrServer

    CI->>T: dotnet test
    loop each scenario SN001-SN028
        T->>K: load scenario
        T->>V: Validate(invoice, Sandbox)
        V-->>T: compare with expect.local
        T->>F: post through the client
        F-->>T: compare with expect.fake
    end
    loop each vector
        T->>V: Validate(invoice)
        V-->>T: expected rule id and FBR code present
    end
```

## Verifying live

Each scenario has `verifiedLive: false` until it is accepted by the real FBR sandbox, which needs a PRAL sandbox
token. The kit README lists the open questions the first live run will settle (empty versus zero `extraTax`, sandbox
routing, GET versus POST for STATL, the QR payload, zero quantities).

## Adding a rule

1. Add the check to the validator with a new rule id and the FBR code it prevents.
2. Add a failing case (or warning case) to `vectors/invalid.json`.
3. Make sure every scenario still has the expected verdict.
4. Note it in `CHANGELOG.md`.

---

<!-- nav -->
- Previous: [Print the QR code](print-qr.md)
- [Documentation home](../README.md)
- Next: [Architecture](../architecture.md)
