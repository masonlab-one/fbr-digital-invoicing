# FBR Digital Invoicing SDK documentation

How the SDK works, from first install to every flow inside it. New here? Go to
[Getting started](getting-started.md). The project [README](https://github.com/masonlab-one/fbr-invoicing#readme)
has the short pitch and quick reference.

> **Unofficial.** Not affiliated with, endorsed by, or supported by FBR or PRAL. Behaviour described here follows the
> DI API specification v1.12 and has not yet been verified against the live FBR sandbox.

## Reading order

New to the package? Read [Getting started](getting-started.md) first. It walks the whole journey and links each
step to its flow page; every page ends with links to the previous and next page in this order.

| Step | Page | What it covers |
| --- | --- | --- |
| 1 | [Getting started](getting-started.md) | Start here: install to first end-to-end use, one step at a time, with links to each flow. |
| 2 | [Register the client](flows/register-client.md) | `AddFbrDigitalInvoicing`, options, tokens per seller, HTTP pipeline. |
| 3 | [Develop without a token](flows/fake-server.md) | `FakeFbrServer` for local development and tests. |
| 4 | [Read reference data](flows/reference-data.md) | Provinces, HS codes, rates, SROs, units, taxpayer status. |
| 5 | [Validate before sending](flows/validate-locally.md) | Every offline rule and the FBR error code it prevents. |
| 6 | [Post an invoice](flows/post-invoice.md) | From `FbrInvoice` to an FBR invoice number, step by step. |
| 7 | [Handle the result](flows/handle-result.md) | Each `FbrFailureKind`, and what your app should do, including unknown outcomes. |
| 8 | [Print the QR code](flows/print-qr.md) | `FbrQrCode`: version 2, error correction, SVG and PNG. |
| 9 | [Run the conformance kit](flows/conformance-kit.md) | The 28 sandbox scenarios and rule vectors every SDK must pass. |
| 10 | [Architecture](architecture.md) | The three packages, the conformance kit, and how they fit together. |
| 11 | [Release a version](flows/release.md) | How a tag on `main` becomes packages on nuget.org. |

How the package works, from first install to every flow inside it. New here? Go to
[Getting started](getting-started.md). The project [README](https://github.com/masonlab-one/fbr-invoicing#readme)
has the short pitch and quick reference.

- **DI:** FBR Digital Invoicing, the real-time invoice reporting API run by PRAL.
- **PRAL token:** the bearer token PRAL issues per seller NTN, separately for sandbox and production.
- **NTN / CNIC:** a 7 or 9 digit National Tax Number, or a 13 digit national identity number.
- **Scenario:** one of FBR's sandbox test cases, `SN001` to `SN028`. Sandbox invoices must name one.
- **Outcome unknown:** the request may or may not have been recorded by FBR (timeout or 5xx).
