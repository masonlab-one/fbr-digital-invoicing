using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>An SRO or schedule from the SRO schedule reference API.</summary>
/// <param name="SroId">FBR SRO ID, used to look up SRO items.</param>
/// <param name="SroDesc">SRO or schedule name, used as the invoice line's SRO schedule number.</param>
public sealed record FbrSroSchedule(
    [property: JsonPropertyName("srO_ID")] int SroId,
    [property: JsonPropertyName("srO_DESC")] string SroDesc);
