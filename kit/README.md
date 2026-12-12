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
