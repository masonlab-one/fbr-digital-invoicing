using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Models;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

public sealed record FbrProvince(
    [property: JsonPropertyName("stateProvinceCode")] int StateProvinceCode,
    [property: JsonPropertyName("stateProvinceDesc")] string StateProvinceDesc);

public sealed record FbrDocType(
    [property: JsonPropertyName("docTypeId")] int DocTypeId,
    [property: JsonPropertyName("docDescription")] string DocDescription);

public sealed record FbrHsCode(
    [property: JsonPropertyName("hS_CODE")] string HsCode,
    [property: JsonPropertyName("description")] string Description);

public sealed record FbrSroItemCode(
    [property: JsonPropertyName("srO_ITEM_ID")] int SroItemId,
    [property: JsonPropertyName("srO_ITEM_DESC")] string SroItemDesc);

public sealed record FbrTransactionType(
    [property: JsonPropertyName("transactioN_TYPE_ID")] int TransactionTypeId,
    [property: JsonPropertyName("transactioN_DESC")] string TransactionDesc);

public sealed record FbrUom(
    [property: JsonPropertyName("uoM_ID")] int UomId,
    [property: JsonPropertyName("description")] string Description);

public sealed record FbrSroSchedule(
    [property: JsonPropertyName("srO_ID")] int SroId,
    [property: JsonPropertyName("srO_DESC")] string SroDesc);

public sealed record FbrRate(
    [property: JsonPropertyName("ratE_ID")] int RateId,
    [property: JsonPropertyName("ratE_DESC")] string RateDesc,
    [property: JsonPropertyName("ratE_VALUE")] decimal RateValue);

/// <summary>STATL answer. Note FBR's field name really is "status code", with a space.</summary>
public sealed record FbrTaxpayerStatus(
    [property: JsonPropertyName("status code")] string? StatusCode,
    [property: JsonPropertyName("status")] string? Status)
{
    /// <summary>True when FBR reports the registration as active on the date asked.</summary>
    [JsonIgnore] public bool IsActive => string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase);
}

public sealed record FbrRegistrationType(
    [property: JsonPropertyName("statuscode")] string? StatusCode,
    [property: JsonPropertyName("REGISTRATION_NO")] string? RegistrationNo,
    [property: JsonPropertyName("REGISTRATION_TYPE")] string? RegistrationType);
