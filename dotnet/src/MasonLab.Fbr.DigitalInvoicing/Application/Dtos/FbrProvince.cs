using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>A province from the provinces reference API.</summary>
/// <param name="StateProvinceCode">FBR province code.</param>
/// <param name="StateProvinceDesc">Province name, used as-is on invoices.</param>
public sealed record FbrProvince(
    [property: JsonPropertyName("stateProvinceCode")] int StateProvinceCode,
    [property: JsonPropertyName("stateProvinceDesc")] string StateProvinceDesc);
