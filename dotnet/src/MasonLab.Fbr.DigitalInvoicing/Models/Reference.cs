using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Models;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>A province from the provinces reference API.</summary>
/// <param name="StateProvinceCode">FBR province code.</param>
/// <param name="StateProvinceDesc">Province name, used as-is on invoices.</param>
public sealed record FbrProvince(
    [property: JsonPropertyName("stateProvinceCode")] int StateProvinceCode,
    [property: JsonPropertyName("stateProvinceDesc")] string StateProvinceDesc);

/// <summary>A document type from the doc type reference API.</summary>
/// <param name="DocTypeId">FBR document type ID.</param>
/// <param name="DocDescription">Document type name, e.g. "Sale Invoice".</param>
public sealed record FbrDocType(
    [property: JsonPropertyName("docTypeId")] int DocTypeId,
    [property: JsonPropertyName("docDescription")] string DocDescription);

/// <summary>A PCT/HS code from the item description reference API.</summary>
/// <param name="HsCode">PCT/HS code, e.g. "0101.2100".</param>
/// <param name="Description">FBR's description of the code.</param>
public sealed record FbrHsCode(
    [property: JsonPropertyName("hS_CODE")] string HsCode,
    [property: JsonPropertyName("description")] string Description);

/// <summary>An SRO item from the SRO item reference APIs.</summary>
/// <param name="SroItemId">FBR SRO item ID.</param>
/// <param name="SroItemDesc">SRO item serial number or description.</param>
public sealed record FbrSroItemCode(
    [property: JsonPropertyName("srO_ITEM_ID")] int SroItemId,
    [property: JsonPropertyName("srO_ITEM_DESC")] string SroItemDesc);

/// <summary>A transaction (sale) type from the transaction type reference API.</summary>
/// <param name="TransactionTypeId">FBR transaction type ID, used to look up rates.</param>
/// <param name="TransactionDesc">Transaction type name, used as the invoice line's sale type.</param>
public sealed record FbrTransactionType(
    [property: JsonPropertyName("transactioN_TYPE_ID")] int TransactionTypeId,
    [property: JsonPropertyName("transactioN_DESC")] string TransactionDesc);

/// <summary>A unit of measure from the UoM reference APIs.</summary>
/// <param name="UomId">FBR unit of measure ID.</param>
/// <param name="Description">Unit name, used as-is on invoice lines.</param>
public sealed record FbrUom(
    [property: JsonPropertyName("uoM_ID")] int UomId,
    [property: JsonPropertyName("description")] string Description);

/// <summary>An SRO or schedule from the SRO schedule reference API.</summary>
/// <param name="SroId">FBR SRO ID, used to look up SRO items.</param>
/// <param name="SroDesc">SRO or schedule name, used as the invoice line's SRO schedule number.</param>
public sealed record FbrSroSchedule(
    [property: JsonPropertyName("srO_ID")] int SroId,
    [property: JsonPropertyName("srO_DESC")] string SroDesc);

/// <summary>A rate from the sale type to rate reference API.</summary>
/// <param name="RateId">FBR rate ID, used to look up SRO schedules.</param>
/// <param name="RateDesc">Rate as FBR words it, e.g. "18%". Use it as the invoice line's rate.</param>
/// <param name="RateValue">Numeric rate value.</param>
public sealed record FbrRate(
    [property: JsonPropertyName("ratE_ID")] int RateId,
    [property: JsonPropertyName("ratE_DESC")] string RateDesc,
    [property: JsonPropertyName("ratE_VALUE")] decimal RateValue);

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

/// <summary>Answer from the registration type API.</summary>
/// <param name="StatusCode">FBR status code for the lookup.</param>
/// <param name="RegistrationNo">The NTN or CNIC that was looked up.</param>
/// <param name="RegistrationType">"Registered" or "Unregistered".</param>
public sealed record FbrRegistrationType(
    [property: JsonPropertyName("statuscode")] string? StatusCode,
    [property: JsonPropertyName("REGISTRATION_NO")] string? RegistrationNo,
    [property: JsonPropertyName("REGISTRATION_TYPE")] string? RegistrationType);
