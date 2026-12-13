using System.Globalization;
using System.Text;

namespace MasonLab.Fbr.DigitalInvoicing.Qr;

/// <summary>QR error correction level. Higher levels survive more damage but hold less text.</summary>
public enum QrErrorCorrection
{
    /// <summary>Recovers about 7% damage.</summary>
    Low,
    /// <summary>Recovers about 15% damage.</summary>
    Medium,
    /// <summary>Recovers about 25% damage.</summary>
    Quartile,
    /// <summary>Recovers about 30% damage.</summary>
    High,
}

/// <summary>
/// QR code fixed at version 2 (25 x 25 modules), as FBR DI requires on printed invoices,
/// encoding the FBR invoice number in byte mode. No dependencies; render it with <see cref="ToSvg"/>
/// or read <see cref="IsDark"/> to draw it in any PDF engine. Print it at 1 x 1 inch.
/// </summary>
public sealed class FbrQrCode
{
    /// <summary>QR version FBR requires.</summary>
    public const int Version = 2;
    /// <summary>Modules per side for version 2.</summary>
    public const int Size = 25;
    private const int TotalCodewords = 44;
    private static readonly int[] DataCodewordsByLevel = [34, 28, 22, 16]; // L, M, Q, H for version 2

    private readonly bool[,] _modules = new bool[Size, Size];
    private readonly bool[,] _isFunction = new bool[Size, Size];

    /// <summary>Error correction level used: the strongest that fits the text.</summary>
    public QrErrorCorrection ErrorCorrection { get; }
    /// <summary>Mask pattern chosen (0 to 7).</summary>
    public int Mask { get; private set; }
    /// <summary>The encoded text, normally the FBR invoice number.</summary>
    public string Text { get; }

    private FbrQrCode(string text, QrErrorCorrection ecl)
    {
        Text = text;
        ErrorCorrection = ecl;
    }

    /// <summary>Largest payload, in bytes, that fits version 2 at each level.</summary>
    public static int Capacity(QrErrorCorrection ecl) => DataCodewordsByLevel[(int)ecl] - 2;

    /// <summary>
    /// Encodes <paramref name="invoiceNumber"/>. With <paramref name="errorCorrection"/> null, picks the
    /// strongest level that still fits version 2. Throws if the text cannot fit version 2 at all.
    /// </summary>
    public static FbrQrCode Encode(string invoiceNumber, QrErrorCorrection? errorCorrection = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(invoiceNumber);
        var bytes = Encoding.UTF8.GetBytes(invoiceNumber);
        QrErrorCorrection ecl;
        if (errorCorrection is { } fixedLevel)
        {
            if (bytes.Length > Capacity(fixedLevel))
                throw new ArgumentException($"{bytes.Length} bytes do not fit QR version 2 at level {fixedLevel} (max {Capacity(fixedLevel)}).", nameof(invoiceNumber));
            ecl = fixedLevel;
        }
        else
        {
            var fit = new[] { QrErrorCorrection.High, QrErrorCorrection.Quartile, QrErrorCorrection.Medium, QrErrorCorrection.Low }
                .Where(l => bytes.Length <= Capacity(l)).Cast<QrErrorCorrection?>().FirstOrDefault()
                ?? throw new ArgumentException($"{bytes.Length} bytes do not fit QR version 2 (max {Capacity(QrErrorCorrection.Low)}).", nameof(invoiceNumber));
            ecl = fit;
        }

        var qr = new FbrQrCode(invoiceNumber, ecl);
        qr.Build(bytes);
        return qr;
    }

    /// <summary>True for a dark module. Coordinates exclude the quiet zone.</summary>
    public bool IsDark(int x, int y) => _modules[y, x];

    /// <summary>SVG with a 4-module quiet zone, scaled to <paramref name="sizeCss"/> (default 1 inch).</summary>
    public string ToSvg(string sizeCss = "1in")
    {
        const int quiet = 4;
        var dim = Size + quiet * 2;
        var sb = new StringBuilder();
        sb.Append(CultureInfo.InvariantCulture, $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {dim} {dim}\" width=\"{sizeCss}\" height=\"{sizeCss}\" shape-rendering=\"crispEdges\">");
        sb.Append("<rect width=\"100%\" height=\"100%\" fill=\"#fff\"/><path fill=\"#000\" d=\"");
        for (var y = 0; y < Size; y++)
            for (var x = 0; x < Size; x++)
                if (_modules[y, x]) sb.Append(CultureInfo.InvariantCulture, $"M{x + quiet},{y + quiet}h1v1h-1z");
        sb.Append("\"/></svg>");
        return sb.ToString();
    }

    /// <summary>
    /// Grayscale PNG with a 4-module quiet zone, <paramref name="pixelsPerModule"/> pixels per module.
    /// For PDF engines that take image bytes (QuestPDF, OnePdf, iText and similar); print it at 1 x 1 inch.
    /// </summary>
    public byte[] ToPng(int pixelsPerModule = 12)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pixelsPerModule, 1);
        const int quiet = 4;
        var dim = (Size + quiet * 2) * pixelsPerModule;

        var raw = new byte[dim * (dim + 1)];
        for (var py = 0; py < dim; py++)
        {
            var rowStart = py * (dim + 1);
            raw[rowStart] = 0; // filter: none
            var my = py / pixelsPerModule - quiet;
            for (var px = 0; px < dim; px++)
            {
                var mx = px / pixelsPerModule - quiet;
                var dark = mx is >= 0 and < Size && my is >= 0 and < Size && _modules[my, mx];
                raw[rowStart + 1 + px] = dark ? (byte)0 : (byte)255;
            }
        }

        using var idat = new MemoryStream();
        using (var z = new System.IO.Compression.ZLibStream(idat, System.IO.Compression.CompressionLevel.Optimal, leaveOpen: true))
            z.Write(raw);

        using var png = new MemoryStream();
        png.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        var ihdr = new byte[13];
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(ihdr, dim);
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(ihdr.AsSpan(4), dim);
        ihdr[8] = 8; // bit depth
        ihdr[9] = 0; // grayscale
        WriteChunk(png, "IHDR", ihdr);
        WriteChunk(png, "IDAT", idat.ToArray());
        WriteChunk(png, "IEND", []);
        return png.ToArray();
    }

    private static void WriteChunk(Stream s, string type, byte[] data)
    {
        Span<byte> len = stackalloc byte[4];
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(len, data.Length);
        s.Write(len);
        var typeBytes = Encoding.ASCII.GetBytes(type);
        s.Write(typeBytes);
        s.Write(data);
        var crc = Crc32(Crc32(0xFFFFFFFFu, typeBytes), data) ^ 0xFFFFFFFFu;
        Span<byte> crcBytes = stackalloc byte[4];
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(crcBytes, crc);
        s.Write(crcBytes);
    }

    private static uint Crc32(uint crc, byte[] data)
    {
        foreach (var b in data)
        {
            crc ^= b;
            for (var k = 0; k < 8; k++) crc = (crc & 1) != 0 ? 0xEDB88320u ^ (crc >> 1) : crc >> 1;
        }
        return crc;
    }

    // ---- construction -------------------------------------------------------------------

    private void Build(byte[] data)
    {
        DrawFunctionPatterns();
        var codewords = AddErrorCorrection(EncodeData(data));
        DrawCodewords(codewords);

        var bestPenalty = int.MaxValue;
        var best = 0;
        for (var m = 0; m < 8; m++)
        {
            ApplyMask(m);
            DrawFormatBits(m);
            var p = Penalty();
            if (p < bestPenalty) { bestPenalty = p; best = m; }
            ApplyMask(m); // undo (XOR)
        }
        Mask = best;
        ApplyMask(best);
        DrawFormatBits(best);
    }

    private byte[] EncodeData(byte[] data)
    {
        var capacityBits = DataCodewordsByLevel[(int)ErrorCorrection] * 8;
        var bits = new List<bool>(capacityBits);
        void Append(int value, int count) { for (var i = count - 1; i >= 0; i--) bits.Add(((value >> i) & 1) != 0); }

        Append(0b0100, 4);           // byte mode
        Append(data.Length, 8);      // character count (versions 1-9)
        foreach (var b in data) Append(b, 8);
        Append(0, Math.Min(4, capacityBits - bits.Count)); // terminator
        Append(0, (8 - bits.Count % 8) % 8);
        var pad = 0xEC;
        while (bits.Count < capacityBits)
        {
            Append(pad, 8);
            pad ^= 0xEC ^ 0x11;
        }

        var result = new byte[bits.Count / 8];
        for (var i = 0; i < bits.Count; i++) if (bits[i]) result[i >> 3] |= (byte)(1 << (7 - (i & 7)));
        return result;
    }

    private static byte[] AddErrorCorrection(byte[] data)
    {
        var ecLen = TotalCodewords - data.Length;
        var divisor = ReedSolomonDivisor(ecLen);
        var rem = new byte[ecLen];
        foreach (var b in data)
        {
            var factor = (byte)(b ^ rem[0]);
            Array.Copy(rem, 1, rem, 0, ecLen - 1);
            rem[ecLen - 1] = 0;
            for (var i = 0; i < ecLen; i++) rem[i] ^= GfMultiply(divisor[i], factor);
        }
        return [.. data, .. rem];
    }

    private static byte[] ReedSolomonDivisor(int degree)
    {
        var result = new byte[degree];
        result[degree - 1] = 1;
        byte root = 1;
        for (var i = 0; i < degree; i++)
        {
            for (var j = 0; j < degree; j++)
            {
                result[j] = GfMultiply(result[j], root);
                if (j + 1 < degree) result[j] ^= result[j + 1];
            }
            root = GfMultiply(root, 0x02);
        }
        return result;
    }

    private static byte GfMultiply(byte x, byte y)
    {
        var z = 0;
        for (var i = 7; i >= 0; i--)
        {
            z = (z << 1) ^ ((z >> 7) * 0x11D);
            z ^= ((y >> i) & 1) * x;
        }
        return (byte)z;
    }

    private void SetFunction(int x, int y, bool dark) { _modules[y, x] = dark; _isFunction[y, x] = true; }

    private void DrawFunctionPatterns()
    {
        for (var i = 0; i < Size; i++)
        {
            SetFunction(6, i, i % 2 == 0);
            SetFunction(i, 6, i % 2 == 0);
        }
        DrawFinder(3, 3);
        DrawFinder(Size - 4, 3);
        DrawFinder(3, Size - 4);
        for (var dy = -2; dy <= 2; dy++)
            for (var dx = -2; dx <= 2; dx++)
                SetFunction(18 + dx, 18 + dy, Math.Max(Math.Abs(dx), Math.Abs(dy)) != 1);
        DrawFormatBits(0); // reserve format areas
    }

    private void DrawFinder(int cx, int cy)
    {
        for (var dy = -4; dy <= 4; dy++)
            for (var dx = -4; dx <= 4; dx++)
            {
                int x = cx + dx, y = cy + dy;
                if (x is < 0 or >= Size || y is < 0 or >= Size) continue;
                var d = Math.Max(Math.Abs(dx), Math.Abs(dy));
                SetFunction(x, y, d != 2 && d != 4);
            }
    }

    private void DrawFormatBits(int mask)
    {
        var eclBits = ErrorCorrection switch
        {
            QrErrorCorrection.Low => 1,
            QrErrorCorrection.Medium => 0,
            QrErrorCorrection.Quartile => 3,
            _ => 2,
        };
        var data = eclBits << 3 | mask;
        var rem = data;
        for (var i = 0; i < 10; i++) rem = (rem << 1) ^ ((rem >> 9) * 0x537);
        var bits = (data << 10 | rem) ^ 0x5412;
        bool Bit(int i) => ((bits >> i) & 1) != 0;

        for (var i = 0; i <= 5; i++) SetFunction(8, i, Bit(i));
        SetFunction(8, 7, Bit(6));
        SetFunction(8, 8, Bit(7));
        SetFunction(7, 8, Bit(8));
        for (var i = 9; i < 15; i++) SetFunction(14 - i, 8, Bit(i));

        for (var i = 0; i < 8; i++) SetFunction(Size - 1 - i, 8, Bit(i));
        for (var i = 8; i < 15; i++) SetFunction(8, Size - 15 + i, Bit(i));
        SetFunction(8, Size - 8, true); // dark module
    }

    private void DrawCodewords(byte[] data)
    {
        var i = 0;
        var totalBits = data.Length * 8;
        // Column pairs from the right edge, skipping the vertical timing column (x = 6).
        var columns = Enumerable.Range(0, (Size - 1) / 2).Select(k => Size - 1 - 2 * k).Select(c => c <= 6 ? c - 1 : c);
        foreach (var right in columns)
        {
            for (var vert = 0; vert < Size; vert++)
                for (var j = 0; j < 2; j++)
                {
                    var x = right - j;
                    var upward = ((right + 1) & 2) == 0;
                    var y = upward ? Size - 1 - vert : vert;
                    if (_isFunction[y, x]) continue;
                    if (i < totalBits) _modules[y, x] = ((data[i >> 3] >> (7 - (i & 7))) & 1) != 0;
                    i++; // remaining (remainder) bits stay light
                }
        }
    }

    private void ApplyMask(int mask)
    {
        for (var y = 0; y < Size; y++)
            for (var x = 0; x < Size; x++)
            {
                if (_isFunction[y, x]) continue;
                var invert = mask switch
                {
                    0 => (x + y) % 2 == 0,
                    1 => y % 2 == 0,
                    2 => x % 3 == 0,
                    3 => (x + y) % 3 == 0,
                    4 => (x / 3 + y / 2) % 2 == 0,
                    5 => x * y % 2 + x * y % 3 == 0,
                    6 => (x * y % 2 + x * y % 3) % 2 == 0,
                    _ => ((x + y) % 2 + x * y % 3) % 2 == 0,
                };
                if (invert) _modules[y, x] = !_modules[y, x];
            }
    }

    private int Penalty()
    {
        var result = 0;
        for (var pass = 0; pass < 2; pass++)
            for (var a = 0; a < Size; a++)
            {
                var runColor = false; var run = 0;
                var line = new bool[Size];
                for (var b = 0; b < Size; b++)
                {
                    var c = pass == 0 ? _modules[a, b] : _modules[b, a];
                    line[b] = c;
                    if (b > 0 && c == runColor) { run++; if (run == 5) result += 3; else if (run > 5) result++; }
                    else { runColor = c; run = 1; }
                }
                // finder-like 1:1:3:1:1 with 4 light modules on either side
                for (var b = 0; b + 10 < Size + 4; b++)
                {
                    if (Matches(line, b, [true, false, true, true, true, false, true, false, false, false, false]) ||
                        Matches(line, b - 4, [false, false, false, false, true, false, true, true, true, false, true]))
                        result += 40;
                }
            }

        for (var y = 0; y < Size - 1; y++)
            for (var x = 0; x < Size - 1; x++)
            {
                var c = _modules[y, x];
                if (c == _modules[y, x + 1] && c == _modules[y + 1, x] && c == _modules[y + 1, x + 1]) result += 3;
            }

        var dark = 0;
        foreach (var m in _modules) if (m) dark++;
        var total = Size * Size;
        var k = (Math.Abs(dark * 20 - total * 10) + total - 1) / total - 1;
        result += Math.Max(0, k) * 10;
        return result;
    }

    private static bool Matches(bool[] line, int start, bool[] pattern)
    {
        for (var i = 0; i < pattern.Length; i++)
        {
            var p = start + i;
            var v = p >= 0 && p < line.Length && line[p]; // outside = light
            if (v != pattern[i]) return false;
        }
        return true;
    }
}
