# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). From 1.0.0 on, a breaking change to the
public API (tracked in each package's `PublicAPI.*.txt`) needs a new major version.

## [Unreleased]

### Added
- .NET 11 target (`net11.0`) in all three packages. Tests now run on .NET 10 and 11.

### Removed
- **Breaking:** .NET 8 is no longer a target, since its support ended on 10 November 2026. The package now targets .NET 10 and 11. `Microsoft.Extensions.Http` and `Microsoft.Extensions.Options` floors move from 8.0 to 10.0.16.

### Changed
- **Breaking:** `MasonLab.Fbr.DigitalInvoicing` types moved into layer namespaces. Replace the old `using` lines:
  - `MasonLab.Fbr.DigitalInvoicing.SharedKernel`: `FbrResult<T>`, `FbrFailureKind`, `ValidationIssue`, `IssueSeverity`.
  - `MasonLab.Fbr.DigitalInvoicing.Domain`: `FbrInvoice`, `FbrInvoiceItem`, `InvoiceTypes`, `BuyerRegistrationTypes`, `FbrSaleTypes`, `FbrErrorCodes`, `FbrEnvironment`.
  - `MasonLab.Fbr.DigitalInvoicing.Application`: `IFbrDiClient`, `IFbrTokenProvider`; reference and response records in `.Application.Dtos`; `FbrInvoiceValidator` in `.Application.Validators`.
  - `MasonLab.Fbr.DigitalInvoicing.Infrastructure`: `FbrDiClient`, `FbrDiOptions`, `StaticFbrTokenProvider`.
  - `AddFbrDigitalInvoicing` stays in `Microsoft.Extensions.DependencyInjection`.
- One type per file across all packages, checked by tests.

## [0.1.0-preview] - 2026-12-13

First preview. Verified offline against the conformance kit only; not yet run against the live FBR sandbox.

### Added
- `MasonLab.Fbr.DigitalInvoicing`: client for FBR DI spec v1.12 (post, validate, reference APIs, STATL), local validator with 28 rules mapped to FBR error codes, and the 90 sales error codes.
- `MasonLab.Fbr.DigitalInvoicing.Qr`: dependency-free QR version 2 encoder with SVG and PNG output.
- `MasonLab.Fbr.DigitalInvoicing.Testing`: in-memory fake FBR server with strict mode.
- Conformance kit: scenarios SN001 to SN028 and invalid-invoice vectors.
- Public API tracking (PublicApiAnalyzers) and XML docs on every public member.
- Source Link, symbol packages (`.snupkg`), deterministic CI builds, package README and icon.
- SECURITY.md, CLA.md and this changelog.

[Unreleased]: https://github.com/masonlab-one/fbr-digital-invoicing/compare/v0.1.0-preview...HEAD
[0.1.0-preview]: https://github.com/masonlab-one/fbr-digital-invoicing/releases/tag/v0.1.0-preview
