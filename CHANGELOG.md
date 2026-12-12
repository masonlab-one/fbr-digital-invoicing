# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). From 1.0.0 on, a breaking change to the
public API (tracked in each package's `PublicAPI.*.txt`) needs a new major version.

## [Unreleased]

### Added
- Public API tracking with Microsoft.CodeAnalysis.PublicApiAnalyzers, and XML docs on every public member.
- Source Link, symbol packages (`.snupkg`), deterministic CI builds, package README and icon.
- SECURITY.md, this changelog, and a Contributor License Agreement (CLA.md).

### Changed
- `FbrAuthHandler` is now internal. It is wired up by `AddFbrDigitalInvoicing`, so no consumer code changes.
- `SampleData` collections in the Testing package are now `IReadOnlyList<T>` instead of mutable arrays.

## [0.1.0-preview] - 2026-12-13

### Added
- `MasonLab.Fbr.DigitalInvoicing`: client for FBR DI spec v1.12 (post, validate, reference APIs, STATL), local validator with 28 rules mapped to FBR error codes, and the 90 sales error codes.
- `MasonLab.Fbr.DigitalInvoicing.Qr`: dependency-free QR version 2 encoder with SVG and PNG output.
- `MasonLab.Fbr.DigitalInvoicing.Testing`: in-memory fake FBR server with strict mode.
- Conformance kit: scenarios SN001 to SN028 and invalid-invoice vectors (not yet verified live).

[Unreleased]: https://github.com/masonlab-one/fbr-digital-invoicing/compare/v0.1.0-preview...HEAD
[0.1.0-preview]: https://github.com/masonlab-one/fbr-digital-invoicing/releases/tag/v0.1.0-preview
