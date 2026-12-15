# Print the QR code

_Step 8 of 11 in the [reading order](../README.md#reading-order)._

FBR requires the invoice number on the printed invoice with a QR code, version 2 (25 x 25 modules), about 1 x 1 inch.
`FbrQrCode` encodes it with no dependencies.

## Flow

```mermaid
flowchart TD
    N["FBR invoice number"] --> E["FbrQrCode.Encode(number, level?)"]
    E --> B["UTF-8 bytes, byte mode"]
    B --> L{"level given?"}
    L -->|yes| F{"fits version 2 at that level?"}
    F -->|no| X(["ArgumentException with the capacity"])
    F -->|yes| ENC
    L -->|no| P["strongest level that fits:<br/>High, then Quartile, Medium, Low"]
    P --> ENC["Reed-Solomon error correction,<br/>place modules, try 8 masks,<br/>keep the lowest penalty"]
    ENC --> Q(["FbrQrCode: Text, ErrorCorrection, Mask"])
    Q --> SVG["ToSvg('1in')"]
    Q --> PNG["ToPng(pixelsPerModule = 12)"]
    Q --> RAW["IsDark(x, y) for any PDF engine"]
```

## Choosing output

| Output | Use when |
| --- | --- |
| `ToSvg(sizeCss)` | HTML invoices and PDF engines that render SVG. Default size `1in`. |
| `ToPng(pixelsPerModule)` | Engines that take images only. 12 pixels per module gives a crisp code at 300 dpi for 1 inch. |
| `IsDark(x, y)` | Drawing squares directly (thermal printers, PDF libraries without SVG). `Size` is 25. |

Only the FBR invoice number is encoded, which is all that fits version 2 at a useful error-correction level.
`Capacity(level)` tells you how many bytes fit at each level.

---

<!-- nav -->
- Previous: [Handle the result](handle-result.md)
- [Documentation home](../README.md)
- Next: [Run the conformance kit](conformance-kit.md)
