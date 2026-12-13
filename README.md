<p align="center"><img src="https://raw.githubusercontent.com/masonlab-one/fbr-digital-invoicing/main/assets/logo.png" alt="MasonLab" width="96"></p>

# FBR Digital Invoicing SDK

[![CI](https://github.com/masonlab-one/fbr-digital-invoicing/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/masonlab-one/fbr-digital-invoicing/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/MasonLab.Fbr.DigitalInvoicing?label=NuGet)](https://www.nuget.org/packages/MasonLab.Fbr.DigitalInvoicing)
[![NuGet downloads](https://img.shields.io/nuget/dt/MasonLab.Fbr.DigitalInvoicing?label=downloads)](https://www.nuget.org/packages/MasonLab.Fbr.DigitalInvoicing)
[![.NET](https://img.shields.io/badge/.NET-8.0%20%7C%2010.0%20%7C%2011.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT OR Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-blue)](https://github.com/masonlab-one/fbr-digital-invoicing#license)
[![FBR scenarios](https://img.shields.io/badge/FBR%20scenarios-28%2F28%20offline-brightgreen)](https://github.com/masonlab-one/fbr-digital-invoicing/blob/main/kit/README.md)

Free, open-source SDK for Pakistan's **FBR Digital Invoicing (DI)** API (spec v1.12), so any app can send invoices to FBR in real time without paying an integration vendor.

> **Unofficial.** Not affiliated with, endorsed by, or supported by FBR or PRAL.

Every sales-tax-registered business in Pakistan must report invoices to FBR in real time (SRO 709(I)/2025). This SDK handles the API, catches the mistakes FBR rejects most often *before* the network call, and ships a conformance kit covering all 28 FBR sandbox scenarios.

## Packages (.NET 8 and .NET 10)

| Package | What it does |
| --- | --- |
| `MasonLab.Fbr.DigitalInvoicing` | Typed client: post, validate, all reference-data APIs, STATL. Sandbox/production switch, per-seller tokens, offline validator, FBR error-code catalogue. |
| `MasonLab.Fbr.DigitalInvoicing.Qr` | Dependency-free QR code, version 2 (25 x 25) as FBR requires, as SVG or PNG. |
| `MasonLab.Fbr.DigitalInvoicing.Testing` | In-process fake FBR server for development and tests, no PRAL token needed. |

A TypeScript SDK on the same conformance kit is planned.

## Quick start

```csharp
services.AddFbrDigitalInvoicing(o => o.Environment = FbrEnvironment.Sandbox, staticToken: pralToken);

var result = await fbr.PostInvoiceAsync(invoice);
if (result.Succeeded)
{
    var number = result.Value!.InvoiceNumber!;           // print this on the invoice
    var qrSvg = FbrQrCode.Encode(number).ToSvg();        // and this, at 1 x 1 inch
}
else if (result.Failure == FbrFailureKind.LocalValidation)
{
    // nothing was sent; result.Issues says what to fix, with the FBR error code each rule prevents
}
else if (result.OutcomeUnknown)
{
    // 5xx or timeout: FBR may or may not have recorded it. Reconcile before resending.
}
```

### Multi-tenant apps

PRAL issues one token per seller NTN. Register your own `IFbrTokenProvider`; the client asks it for the token of the invoice's seller on every call.

### Why the client never retries invoice posts

FBR's API has no idempotency key. If a post times out after FBR recorded it, an automatic retry creates a duplicate invoice. The client reports `OutcomeUnknown` instead, so your app can reconcile first. Retrying reference-data GETs is safe; add your own resilience handler to the returned `IHttpClientBuilder` if you want it.

### Using it inside a MasonLab template project

The template's `ServiceDefaults` adds the standard resilience handler to **every** HttpClient, and that handler retries POST. For FBR that means duplicate invoices. Replace it on this client the same way the template does for Polar:

```csharp
services.AddFbrDigitalInvoicing(...).UseProviderResilience(o => { /* bounds */ }); // retries GETs only
```

The adapter lives in `Infrastructure/TaxReporting/Fbr/`, submits from a durable Wolverine message after the invoice commits (ADR-0006), registers the fake server as a provider stand-in (ADR-0049), and prints `FbrQrCode.ToPng()` through OnePdf's `Image(bytes)`.

### Development without a token

```csharp
var fake = new FakeFbrServer();
services.AddFbrDigitalInvoicing(o => o.BaseAddress = new("https://fbr.fake/"), "any")
        .ConfigurePrimaryHttpMessageHandler(() => fake);
```

Strict mode (the default) applies the same validator and answers with FBR-shaped rejections and error codes.

## Conformance kit

`kit/` is language-neutral JSON: one invoice per sandbox scenario (SN001 to SN028) and test vectors for every validator rule. Each SDK runs it in CI. The scenario data has **not yet been verified against the live FBR sandbox** (`verifiedLive: false`); a live run needs a PRAL sandbox token.

## Status

`0.1.0-preview`. Not yet verified against the live FBR sandbox. Open questions the live run will settle are tracked in `kit/README.md`.

## License

Dual-licensed under [MIT](https://github.com/masonlab-one/fbr-digital-invoicing/blob/main/LICENSE-MIT) or [Apache-2.0](https://github.com/masonlab-one/fbr-digital-invoicing/blob/main/LICENSE-APACHE), at your option. Contributions require signing the CLA (see CONTRIBUTING.md).
