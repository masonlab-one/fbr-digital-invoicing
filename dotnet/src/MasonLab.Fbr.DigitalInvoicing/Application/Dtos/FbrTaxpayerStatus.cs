using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>STATL answer. Note FBR's field name really is "status code", with a space.</summary>
/// <param name="StatusCode">FBR status code for the lookup.</param>
/// <param name="Status">Registration status, e.g. "Active" or "In-Active".</param>
public sealed record FbrTaxpayerStatus(
    [property: JsonPropertyName("status code")] string? StatusCode,
    [property: JsonPropertyName("status")] string? Status)
{
    /// <summary>True when FBR reports the registration as active on the date asked.</summary>
    [JsonIgnore] public bool IsActive => string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase);
}
