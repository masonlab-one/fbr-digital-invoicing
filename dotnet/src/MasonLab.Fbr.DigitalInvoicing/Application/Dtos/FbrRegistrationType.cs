using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>Answer from the registration type API.</summary>
/// <param name="StatusCode">FBR status code for the lookup.</param>
/// <param name="RegistrationNo">The NTN or CNIC that was looked up.</param>
/// <param name="RegistrationType">"Registered" or "Unregistered".</param>
public sealed record FbrRegistrationType(
    [property: JsonPropertyName("statuscode")] string? StatusCode,
    [property: JsonPropertyName("REGISTRATION_NO")] string? RegistrationNo,
    [property: JsonPropertyName("REGISTRATION_TYPE")] string? RegistrationType);
