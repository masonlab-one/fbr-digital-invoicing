using System.Text.Json.Serialization;

namespace MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

// Field names mirror FBR's reference APIs exactly, including their unusual casing.

/// <summary>A transaction (sale) type from the transaction type reference API.</summary>
/// <param name="TransactionTypeId">FBR transaction type ID, used to look up rates.</param>
/// <param name="TransactionDesc">Transaction type name, used as the invoice line's sale type.</param>
public sealed record FbrTransactionType(
    [property: JsonPropertyName("transactioN_TYPE_ID")] int TransactionTypeId,
    [property: JsonPropertyName("transactioN_DESC")] string TransactionDesc);
