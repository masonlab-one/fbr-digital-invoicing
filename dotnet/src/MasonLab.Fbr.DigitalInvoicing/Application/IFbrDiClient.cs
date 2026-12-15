using MasonLab.Fbr.DigitalInvoicing.SharedKernel;
using MasonLab.Fbr.DigitalInvoicing.Domain;
using MasonLab.Fbr.DigitalInvoicing.Application.Dtos;

namespace MasonLab.Fbr.DigitalInvoicing.Application;

/// <summary>Client for FBR Digital Invoicing. Register with <c>services.AddFbrDigitalInvoicing(...)</c>.</summary>
public interface IFbrDiClient
{
    /// <summary>Submits an invoice. On success the response carries the FBR invoice number to print with its QR code.</summary>
    Task<FbrResult<FbrInvoiceResponse>> PostInvoiceAsync(FbrInvoice invoice, CancellationToken cancellationToken = default);

    /// <summary>Asks FBR to validate without recording the invoice.</summary>
    Task<FbrResult<FbrInvoiceResponse>> ValidateInvoiceAsync(FbrInvoice invoice, CancellationToken cancellationToken = default);

    /// <summary>Lists provinces (reference API).</summary>
    Task<FbrResult<IReadOnlyList<FbrProvince>>> GetProvincesAsync(CancellationToken cancellationToken = default);
    /// <summary>Lists document types (reference API).</summary>
    Task<FbrResult<IReadOnlyList<FbrDocType>>> GetDocTypesAsync(CancellationToken cancellationToken = default);
    /// <summary>Lists PCT/HS codes with descriptions (reference API).</summary>
    Task<FbrResult<IReadOnlyList<FbrHsCode>>> GetHsCodesAsync(CancellationToken cancellationToken = default);
    /// <summary>Lists all SRO item codes (reference API).</summary>
    Task<FbrResult<IReadOnlyList<FbrSroItemCode>>> GetSroItemCodesAsync(CancellationToken cancellationToken = default);
    /// <summary>Lists transaction (sale) types (reference API).</summary>
    Task<FbrResult<IReadOnlyList<FbrTransactionType>>> GetTransactionTypesAsync(CancellationToken cancellationToken = default);
    /// <summary>Lists units of measure (reference API).</summary>
    Task<FbrResult<IReadOnlyList<FbrUom>>> GetUomsAsync(CancellationToken cancellationToken = default);
    /// <summary>Lists SROs and schedules that apply to a rate on a date for a supplier province.</summary>
    Task<FbrResult<IReadOnlyList<FbrSroSchedule>>> GetSroScheduleAsync(int rateId, DateOnly date, int originationSupplierProvince, CancellationToken cancellationToken = default);
    /// <summary>Lists rates for a transaction type on a date for a supplier province.</summary>
    Task<FbrResult<IReadOnlyList<FbrRate>>> GetSaleTypeRatesAsync(DateOnly date, int transactionTypeId, int originationSupplierProvince, CancellationToken cancellationToken = default);
    /// <summary>Lists the units of measure FBR allows for a PCT/HS code.</summary>
    Task<FbrResult<IReadOnlyList<FbrUom>>> GetHsUomsAsync(string hsCode, int annexureId, CancellationToken cancellationToken = default);
    /// <summary>Lists the items of an SRO on a date.</summary>
    Task<FbrResult<IReadOnlyList<FbrSroItemCode>>> GetSroItemsAsync(DateOnly date, int sroId, CancellationToken cancellationToken = default);

    /// <summary>STATL: is this NTN/CNIC active on the given date?</summary>
    Task<FbrResult<FbrTaxpayerStatus>> GetTaxpayerStatusAsync(string registrationNo, DateOnly date, CancellationToken cancellationToken = default);
    /// <summary>Looks up whether an NTN or CNIC is registered or unregistered.</summary>
    Task<FbrResult<FbrRegistrationType>> GetRegistrationTypeAsync(string registrationNo, CancellationToken cancellationToken = default);
}
