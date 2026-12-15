# Read reference data

_Step 4 of 10 in the [reading order](../README.md#reading-order)._

FBR publishes the codes an invoice must use: provinces, HS codes, units, transaction types, rates and SROs. The client
exposes each endpoint as a method. All are read-only and safe to cache and retry.

## Example

Filling an invoice form from FBR's reference data, and checking the buyer before choosing the registration type.

```csharp
using MasonLab.Fbr.DigitalInvoicing.Application;
using MasonLab.Fbr.DigitalInvoicing.Domain;
using MasonLab.Fbr.DigitalInvoicing.Testing;
using Microsoft.Extensions.DependencyInjection;

var fake = new FakeFbrServer();
fake.RegisteredTaxpayers.Add("2046004");                     // the fake's STATL and Get_Reg_Type answer from this set

var services = new ServiceCollection();
services.AddFbrDigitalInvoicing(o => o.BaseAddress = new Uri("https://fbr.fake/"), staticToken: "any")
    .ConfigurePrimaryHttpMessageHandler(() => fake);
await using var provider = services.BuildServiceProvider();
var fbr = provider.GetRequiredService<IFbrDiClient>();

var date = new DateOnly(2026, 12, 15);

// Dropdowns. All of these are read-only: cache them (for example for a day) and retry freely.
var provinces = (await fbr.GetProvincesAsync()).Value!;
var transactionTypes = (await fbr.GetTransactionTypesAsync()).Value!;
var hsCodes = (await fbr.GetHsCodesAsync()).Value!;

var sindh = provinces.First(p => p.StateProvinceDesc.Equals("Sindh", StringComparison.OrdinalIgnoreCase));
var goods = transactionTypes.First();
Console.WriteLine($"{provinces.Count} provinces, {transactionTypes.Count} transaction types, {hsCodes.Count} HS codes");

// Rates depend on the date, the transaction type and the seller's province.
var rates = (await fbr.GetSaleTypeRatesAsync(date, goods.TransactionTypeId, sindh.StateProvinceCode)).Value!;
Console.WriteLine("Rates: " + string.Join(", ", rates.Select(r => r.RateDesc)));

// Units allowed for an HS code.
var uoms = (await fbr.GetHsUomsAsync(hsCodes[0].HsCode, annexureId: 3)).Value!;
Console.WriteLine($"{hsCodes[0].HsCode}: " + string.Join(", ", uoms.Select(u => u.Description)));

// The buyer: registered and active?
foreach (var ntn in new[] { "2046004", "9999999" })
{
    var registration = await fbr.GetRegistrationTypeAsync(ntn);
    var status = await fbr.GetTaxpayerStatusAsync(ntn, date);
    var type = registration.Succeeded && registration.Value!.RegistrationType == BuyerRegistrationTypes.Registered
        ? BuyerRegistrationTypes.Registered
        : BuyerRegistrationTypes.Unregistered;
    Console.WriteLine($"{ntn}: {type}, active: {status.Value?.IsActive}");
}
```

The fake server serves a small sample of each list; the real endpoints return the full lists.

```text
7 provinces, 1 transaction types, 2 HS codes
Rates: 18%
0101.2100: Numbers, pieces, units
2046004: Registered, active: True
9999999: Unregistered, active: False
```

## Building an invoice line from reference data

```mermaid
sequenceDiagram
    autonumber
    participant UI as Invoice form
    participant C as IFbrDiClient
    participant FBR

    UI->>C: GetProvincesAsync()
    C->>FBR: GET pdi/v1/provinces
    UI->>C: GetHsCodesAsync()
    C->>FBR: GET pdi/v1/itemdesccode
    UI->>C: GetHsUomsAsync(hsCode, annexureId)
    C->>FBR: GET pdi/v2/HS_UOM?hs_code=...&annexure_id=...
    UI->>C: GetTransactionTypesAsync()
    C->>FBR: GET pdi/v1/transtypecode
    UI->>C: GetSaleTypeRatesAsync(date, transTypeId, sellerProvince)
    C->>FBR: GET pdi/v2/SaleTypeToRate?date=24-Feb-2024&...
    opt sale type needs an SRO
        UI->>C: GetSroScheduleAsync(rateId, date, sellerProvince)
        C->>FBR: GET pdi/v1/SroSchedule?...
        UI->>C: GetSroItemsAsync(date, sroId)
        C->>FBR: GET pdi/v2/SROItem?date=2024-02-24&sro_id=...
    end
```

## Endpoints

| Method | FBR endpoint | Notes |
| --- | --- | --- |
| `GetProvincesAsync` | `GET pdi/v1/provinces` | |
| `GetDocTypesAsync` | `GET pdi/v1/doctypecode` | |
| `GetHsCodesAsync` | `GET pdi/v1/itemdesccode` | Large list; cache it. |
| `GetSroItemCodesAsync` | `GET pdi/v1/sroitemcode` | |
| `GetTransactionTypesAsync` | `GET pdi/v1/transtypecode` | |
| `GetUomsAsync` | `GET pdi/v1/uom` | |
| `GetSroScheduleAsync` | `GET pdi/v1/SroSchedule` | Date as `dd-MMM-yyyy`. |
| `GetSaleTypeRatesAsync` | `GET pdi/v2/SaleTypeToRate` | Date as `dd-MMM-yyyy`. Use the rate's description as the item `rate`. |
| `GetHsUomsAsync` | `GET pdi/v2/HS_UOM` | HS code is URL-escaped. |
| `GetSroItemsAsync` | `GET pdi/v2/SROItem` | Date as `yyyy-MM-dd`. |
| `GetTaxpayerStatusAsync` | `POST dist/v1/statl` | Active or inactive on a date. |
| `GetRegistrationTypeAsync` | `POST dist/v1/Get_Reg_Type` | Registered or unregistered. |

The date formats differ between endpoints because the spec's examples do; the client formats them for you.

## Checking a buyer

```mermaid
flowchart TD
    B["buyer NTN/CNIC entered"] --> RT["GetRegistrationTypeAsync"]
    RT --> REG{"Registered?"}
    REG -->|yes| ST["GetTaxpayerStatusAsync(regNo, invoice date)"]
    REG -->|no| UN(["buyerRegistrationType = Unregistered"])
    ST --> ACT{"Active?"}
    ACT -->|yes| R(["buyerRegistrationType = Registered"])
    ACT -->|no| W(["warn: inactive taxpayer;<br/>further tax may apply"])
```

STATL and Get_Reg_Type are documented as GET with a JSON body; the client sends POST, as existing integrations do. This
is one of the open questions for the first live sandbox run.

---

<!-- nav -->
- Previous: [Develop without a token](fake-server.md)
- [Documentation home](../README.md)
- Next: [Validate before sending](validate-locally.md)
