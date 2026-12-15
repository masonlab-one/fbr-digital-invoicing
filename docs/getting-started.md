# Getting started

_Step 1 of 10 in the [reading order](README.md#reading-order)._

Start here. This page takes an app from install to a posted invoice with its QR code printed, first against the
in-process fake and then against FBR, and links each step to the page that explains it in depth. Read it top to bottom
once; then use the flow pages as reference.

## Requirements

- .NET 10 or .NET 11.
- A PRAL token for each seller NTN, separately for sandbox and production. Until you have one, the fake server
  in `MasonLab.Fbr.DigitalInvoicing.Testing` stands in for FBR.

## The journey

```mermaid
flowchart LR
    S1["1. Install"] --> S2["2. Register against the fake"]
    S2 --> S3["3. Fill reference data"]
    S3 --> S4["4. Validate while editing"]
    S4 --> S5["5. Post"]
    S5 --> S6["6. Handle the result"]
    S6 --> S7["7. Print the QR"]
    S7 --> S8["8. Switch to sandbox, then production"]
```

## 1. Install

```bash
dotnet add package MasonLab.Fbr.DigitalInvoicing --prerelease
dotnet add package MasonLab.Fbr.DigitalInvoicing.Qr --prerelease
dotnet add package MasonLab.Fbr.DigitalInvoicing.Testing --prerelease   # development and tests only
```

## 2. Register the client against the fake server

```csharp
var fake = new FakeFbrServer();
services.AddFbrDigitalInvoicing(o => o.BaseAddress = new("https://fbr.fake/"), "any")
        .ConfigurePrimaryHttpMessageHandler(() => fake);
```

No PRAL token needed. Details: [Develop without a token](flows/fake-server.md) and
[Register the client](flows/register-client.md).

## 3. Fill the invoice form from reference data

```csharp
var provinces = await fbr.GetProvincesAsync();
var rates = await fbr.GetSaleTypeRatesAsync(date, transactionTypeId, sellerProvince);
```

Which endpoint feeds which field: [Read reference data](flows/reference-data.md).

## 4. Validate while the user edits

```csharp
var issues = FbrInvoiceValidator.Validate(invoice, FbrEnvironment.Sandbox);
```

Every rule and the FBR error it prevents: [Validate before sending](flows/validate-locally.md).

## 5. Post the invoice

```csharp
var result = await fbr.PostInvoiceAsync(invoice);
```

What happens on the wire: [Post an invoice](flows/post-invoice.md).

## 6. Handle every outcome

```csharp
if (result.Succeeded) { Save(result.Value!.InvoiceNumber!); }
else if (result.OutcomeUnknown) { MarkForReconciliation(invoice); }   // never post again blindly
else { ShowErrors(result); }
```

Each failure kind and the safe next step: [Handle the result](flows/handle-result.md).

## 7. Print the QR code

```csharp
var svg = FbrQrCode.Encode(result.Value!.InvoiceNumber!).ToSvg();
```

Details: [Print the QR code](flows/print-qr.md).

## 8. Switch to the FBR sandbox, then production

```csharp
services.AddFbrDigitalInvoicing(o => o.Environment = FbrEnvironment.Sandbox, staticToken: pralSandboxToken);
```

Sandbox invoices need a `scenarioId` (`SN001` to `SN028`). A sample invoice for every scenario is in the repository's
[kit/scenarios](https://github.com/masonlab-one/fbr-invoicing/tree/main/kit/scenarios) folder. For production, set
`Environment = Production`, remove `scenarioId`,
and register an `IFbrTokenProvider` if you have more than one seller.

## Where to go next

- Every public type in one place: [API reference](reference.md).

---

<!-- nav -->
- [Documentation home](README.md)
- Next: [Register the client](flows/register-client.md)
