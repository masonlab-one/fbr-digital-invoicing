using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>A PCT/HS code from the item description reference API.</summary>
/// <param name="HsCode">PCT/HS code, e.g. "0101.2100".</param>
/// <param name="Description">FBR's description of the code.</param>
public sealed record FbrHsCode(
    [property: JsonPropertyName("hS_CODE")] string HsCode,
    [property: JsonPropertyName("description")] string Description);
