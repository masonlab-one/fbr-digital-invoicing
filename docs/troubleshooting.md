# Troubleshooting and FAQ

_Step 10 of 10 in the [reading order](README.md#reading-order)._

Answers to the problems people hit first. Each links to the page with the full detail.

## A post fails with `LocalValidation` and nothing reaches FBR

The offline validator found errors before sending. `Issues` lists each one with its rule id and the FBR error code it
prevents. Fix the fields and post again. Every rule is listed in [Validate before sending](flows/validate-locally.md).

## Sandbox: "scenarioId is SN001 to SN028"

Every sandbox invoice must name the FBR test scenario it belongs to. Set `ScenarioId`. A sample invoice for each
scenario is in the repository's [kit/scenarios](https://github.com/masonlab-one/fbr-invoicing/tree/main/kit/scenarios)
folder. In production, leave `ScenarioId` out.

## `Unauthorized`

The PRAL token is wrong, expired, or for the other environment: a sandbox token does not work in production and the
other way round. Nothing was recorded. Fix the token and post again. With more than one seller, check that your
`IFbrTokenProvider` returns the token for the invoice's seller NTN. See
[Register the client](flows/register-client.md#tokens-per-seller).

## `Rejected` with an FBR error code

FBR received the invoice and refused it. `FbrErrorCodes.Describe(code)` gives readable text; `Value` holds the
per-item statuses. Fix the fields and post again. See [Handle the result](flows/handle-result.md).

## `Transient`: the outcome is unknown

The request timed out or the connection dropped, so FBR may or may not have recorded the invoice. Do not post again
automatically: the API has no idempotency key, so a second post can create a duplicate. Mark the invoice, check with
FBR, and post again only if it was not recorded. See
[Reconciling an unknown outcome](flows/handle-result.md#reconciling-an-unknown-outcome).

## I do not have a PRAL token yet

Use `FakeFbrServer` from `MasonLab.Fbr.DigitalInvoicing.Testing`. It answers every endpoint in-process, applies the
same validation, and returns invoice numbers in FBR's format. See [Develop without a token](flows/fake-server.md).

## The QR code does not scan

FBR fixes the code at version 2 (25 x 25 modules), printed about 1 inch (2.5 cm) square. Print it at that size or
larger, with a white margin around it; for PNG, 12 pixels per module gives a sharp code at 300 dpi. See [Print the QR code](flows/print-qr.md).

## Moving from sandbox to production

Set `Environment = Production`, use your production token, remove `ScenarioId`, and register an `IFbrTokenProvider` if
you have more than one seller.

---

<!-- nav -->
- Previous: [API reference](reference.md)
- [Documentation home](README.md)
