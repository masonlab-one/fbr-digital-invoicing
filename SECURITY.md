# Security policy

## Supported versions

Only the latest released version on nuget.org gets security fixes. Before 1.0.0, that is the latest preview.

## Reporting a vulnerability

Please **don't** open a public issue. Report it privately through GitHub's
[private vulnerability reporting](https://github.com/masonlab-one/fbr-digital-invoicing/security/advisories/new).

Include what you found, how to reproduce it, and which package and version it affects. We aim to reply within 5 working days and to agree a disclosure date with you.

## Scope

In scope: the packages in this repository (`MasonLab.Fbr.DigitalInvoicing`, `.Qr`, `.Testing`) and the conformance kit.

Out of scope: FBR's and PRAL's own systems. Report problems with `gw.fbr.gov.pk` to FBR/PRAL, not here.

## Handling secrets

The SDK never logs PRAL bearer tokens. `FbrResult.RawBody` holds FBR's response, which can contain buyer and seller details: treat it as personal data in your logs.
