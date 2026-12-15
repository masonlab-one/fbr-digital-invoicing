# Conformance kit

Language-neutral fixtures that every SDK in this repo must pass.

- `scenarios/SN001.json` ... `SN028.json`: one invoice per FBR sandbox scenario. `expect.local` is the offline validator's verdict; `expect.fake` is the fake server's. `verifiedLive` flips to `true` once the invoice is accepted by the real FBR sandbox.
- `vectors/invalid.json`: invoices that must fail a specific local rule (`cases`) or raise a warning (`warnings`), and the FBR error code each rule prevents.

## Open questions for the first live sandbox run

1. `extraTax`: FBR error 0091 says it "must be empty" for some sales, which suggests FBR expects `""` rather than `0` there.
2. Sandbox routing: the spec says the token decides the environment but also documents `_sb` endpoints. The SDK uses `_sb` in sandbox.
3. STATL and Get_Reg_Type: documented as GET with a JSON body. The SDK sends POST, as existing integrations do.
4. QR payload: the SDK encodes only the FBR invoice number, which is all that fits version 2 at a useful error-correction level.
5. Zero quantity: FBR's own samples for SN009 and SN028 use quantity 0, so the validator only warns.

## How the tests use it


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

### Flow in CI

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

## Adding a rule


1. Add the check to the validator with a new rule id and the FBR code it prevents.
2. Add a failing case (or warning case) to `vectors/invalid.json`.
3. Make sure every scenario still has the expected verdict.
4. Note it in `CHANGELOG.md`.
