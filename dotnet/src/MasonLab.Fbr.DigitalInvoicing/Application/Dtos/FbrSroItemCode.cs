using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>An SRO item from the SRO item reference APIs.</summary>
/// <param name="SroItemId">FBR SRO item ID.</param>
/// <param name="SroItemDesc">SRO item serial number or description.</param>
public sealed record FbrSroItemCode(
    [property: JsonPropertyName("srO_ITEM_ID")] int SroItemId,
    [property: JsonPropertyName("srO_ITEM_DESC")] string SroItemDesc);
