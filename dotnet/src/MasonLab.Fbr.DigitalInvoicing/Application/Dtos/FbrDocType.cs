using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>A document type from the doc type reference API.</summary>
/// <param name="DocTypeId">FBR document type ID.</param>
/// <param name="DocDescription">Document type name, e.g. "Sale Invoice".</param>
public sealed record FbrDocType(
    [property: JsonPropertyName("docTypeId")] int DocTypeId,
    [property: JsonPropertyName("docDescription")] string DocDescription);
