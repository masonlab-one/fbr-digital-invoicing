# Contributing

Thanks for helping. A few rules keep this SDK trustworthy:

1. **Every behaviour change is backed by the kit.** Add or update a scenario or vector in `kit/` first, then the code. All SDKs must pass the same kit.
2. **Cite FBR.** When a rule comes from the FBR spec, a sandbox response, or an SRO, say which in the PR.
3. **No real data.** Never commit real NTNs, CNICs, tokens or customer invoices.
4. **CLA.** Before your first PR is merged, the CLA Assistant bot asks you to sign the [Contributor License Agreement](CLA.md) with one click. You keep your copyright and stay credited; the CLA lets the project keep its licensing options open.
5. **Public API.** The public surface is tracked in each package's `PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt`. A build fails if you add, change or remove a public member without updating them (run `dotnet format analyzers --diagnostics RS0016` to add new entries). Removing or changing a shipped entry is a breaking change.
6. **Changelog.** Add a line under `[Unreleased]` in `CHANGELOG.md`.

## Reporting security issues

See [SECURITY.md](SECURITY.md). Please don't open a public issue.

## Build and test

```sh
cd dotnet
dotnet test
```

The QR encoder's output is also checked by decoding it with an independent reader (OpenCV) before releases.

## Releasing (maintainers)

The full release flow, with the checks each step runs, is in [RELEASING.md](https://github.com/masonlab-one/fbr-invoicing/blob/main/RELEASING.md).

1. Move every line from each `PublicAPI.Unshipped.txt` into the matching `PublicAPI.Shipped.txt` (keep the `#nullable enable` header in both).
2. Rename `[Unreleased]` in `CHANGELOG.md` to the new version and date, and add a fresh `[Unreleased]` section.
3. Merge to `main`, then push a tag `vX.Y.Z` on `main`. The `release` workflow tests, packs and publishes to nuget.org after the `nuget` environment approval.
