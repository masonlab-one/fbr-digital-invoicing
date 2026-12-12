using MasonLab.Fbr.DigitalInvoicing.Qr;

namespace MasonLab.Fbr.DigitalInvoicing.Tests;

// Decoding is verified out of band with OpenCV (see CONTRIBUTING.md); these tests pin the structure.
public class QrTests
{
    [Theory]
    [InlineData("8885801DI1700000000001", QrErrorCorrection.Medium)]
    [InlineData("3710505701479DI17000000000", QrErrorCorrection.Medium)]
    [InlineData("1234567890123DI1234567890123456", QrErrorCorrection.Low)]
    [InlineData("A", QrErrorCorrection.High)]
    public void Picks_strongest_level_that_fits_version_2(string text, QrErrorCorrection expected) =>
        Assert.Equal(expected, FbrQrCode.Encode(text).ErrorCorrection);

    [Fact]
    public void Too_long_for_version_2_throws() =>
        Assert.Throws<ArgumentException>(() => FbrQrCode.Encode(new string('9', 33)));

    [Fact]
    public void Finder_patterns_and_dark_module_are_in_place()
    {
        var q = FbrQrCode.Encode("8885801DI1700000000001");
        foreach (var (ox, oy) in new[] { (0, 0), (18, 0), (0, 18) })
        {
            Assert.True(q.IsDark(ox, oy));
            Assert.True(q.IsDark(ox + 3, oy + 3));
            Assert.False(q.IsDark(ox + 1, oy + 1));
        }
        Assert.True(q.IsDark(8, 17));
        Assert.True(q.IsDark(18, 18));
    }

    [Fact]
    public void Svg_is_one_inch_by_default()
    {
        var svg = FbrQrCode.Encode("8885801DI1700000000001").ToSvg();
        Assert.StartsWith("<svg", svg);
        Assert.Contains("width=\"1in\"", svg);
    }
}

public class QrPngTests
{
    [Fact]
    public void Png_has_signature_and_expected_size()
    {
        var png = FbrQrCode.Encode("8885801DI1700000000001").ToPng(pixelsPerModule: 10);
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, png[..4]);
        var width = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4));
        Assert.Equal((25 + 8) * 10, width);
    }
}
