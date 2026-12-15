using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>A unit of measure from the UoM reference APIs.</summary>
/// <param name="UomId">FBR unit of measure ID.</param>
/// <param name="Description">Unit name, used as-is on invoice lines.</param>
public sealed record FbrUom(
    [property: JsonPropertyName("uoM_ID")] int UomId,
    [property: JsonPropertyName("description")] string Description);
