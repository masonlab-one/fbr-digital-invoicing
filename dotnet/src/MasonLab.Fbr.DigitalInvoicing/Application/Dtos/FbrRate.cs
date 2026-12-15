using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>A rate from the sale type to rate reference API.</summary>
/// <param name="RateId">FBR rate ID, used to look up SRO schedules.</param>
/// <param name="RateDesc">Rate as FBR words it, e.g. "18%". Use it as the invoice line's rate.</param>
/// <param name="RateValue">Numeric rate value.</param>
public sealed record FbrRate(
    [property: JsonPropertyName("ratE_ID")] int RateId,
    [property: JsonPropertyName("ratE_DESC")] string RateDesc,
    [property: JsonPropertyName("ratE_VALUE")] decimal RateValue);
