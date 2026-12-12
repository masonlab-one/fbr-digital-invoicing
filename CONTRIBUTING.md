# Contributing

Thanks for helping. A few rules keep this SDK trustworthy:

1. **Every behaviour change is backed by the kit.** Add or update a scenario or vector in `kit/` first, then the code. All SDKs must pass the same kit.
2. **Cite FBR.** When a rule comes from the FBR spec, a sandbox response, or an SRO, say which in the PR.
3. **No real data.** Never commit real NTNs, CNICs, tokens or customer invoices.
4. **CLA.** Before your first PR is merged you'll be asked to sign a Contributor License Agreement. It lets the project keep its licensing options open while your contribution stays credited to you.

## Build and test

```sh
cd dotnet
dotnet test
```

The QR encoder's output is also checked by decoding it with an independent reader (OpenCV) before releases.
