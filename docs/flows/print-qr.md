# Print the QR code

_Step 8 of 10 in the [reading order](../README.md#reading-order)._

FBR requires the invoice number on the printed invoice with a QR code, version 2 (25 x 25 modules), about 1 x 1 inch.
`FbrQrCode` encodes it with no dependencies.

## Example

The three outputs for one FBR invoice number: SVG for HTML and PDF, PNG for image-only engines, and module by module
for printers you draw on yourself.

```csharp
using System.Text;
using MasonLab.Fbr.DigitalInvoicing.Qr;

var invoiceNumber = "8885801DI1734250000123"; // from PostInvoiceAsync: result.Value!.InvoiceNumber
var qr = FbrQrCode.Encode(invoiceNumber);

// HTML or PDF from HTML: about one inch, as FBR asks.
string svg = qr.ToSvg("1in");
File.WriteAllText("fbr-qr.svg", svg);
var html = $"<div class=\"fbr\"><img alt=\"FBR invoice {invoiceNumber}\" src=\"data:image/svg+xml;base64,{Convert.ToBase64String(Encoding.UTF8.GetBytes(svg))}\"></div>";

// Image-only engines: 12 pixels per module is 300 px, crisp at 300 dpi for one inch.
File.WriteAllBytes("fbr-qr.png", qr.ToPng(pixelsPerModule: 12));

// Draw it yourself (thermal printer, PDF library without SVG): 25 x 25 modules, version 2.
var text = new StringBuilder();
for (var y = 0; y < FbrQrCode.Size; y++)
{
    for (var x = 0; x < FbrQrCode.Size; x++)
    {
        text.Append(qr.IsDark(x, y) ? "██" : "  ");
    }
    text.AppendLine();
}
Console.Write(text);

Console.WriteLine($"Version {FbrQrCode.Version}, {FbrQrCode.Size}x{FbrQrCode.Size}, capacity at Medium: {FbrQrCode.Capacity(QrErrorCorrection.Medium)} bytes");
Console.WriteLine(html.Length > 0);
```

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
- Next: [API reference](../reference.md)
