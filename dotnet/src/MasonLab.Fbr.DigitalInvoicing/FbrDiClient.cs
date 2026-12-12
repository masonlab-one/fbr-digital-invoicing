using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MasonLab.Fbr.DigitalInvoicing.Http;
using MasonLab.Fbr.DigitalInvoicing.Models;
using MasonLab.Fbr.DigitalInvoicing.Validation;
using Microsoft.Extensions.Options;

namespace MasonLab.Fbr.DigitalInvoicing;

/// <summary>Client for FBR Digital Invoicing. Register with <c>services.AddFbrDigitalInvoicing(...)</c>.</summary>
public interface IFbrDiClient
{
    /// <summary>Submits an invoice. On success the response carries the FBR invoice number to print with its QR code.</summary>
    Task<FbrResult<FbrInvoiceResponse>> PostInvoiceAsync(FbrInvoice invoice, CancellationToken cancellationToken = default);

    /// <summary>Asks FBR to validate without recording the invoice.</summary>
    Task<FbrResult<FbrInvoiceResponse>> ValidateInvoiceAsync(FbrInvoice invoice, CancellationToken cancellationToken = default);

    Task<FbrResult<IReadOnlyList<FbrProvince>>> GetProvincesAsync(CancellationToken cancellationToken = default);
    Task<FbrResult<IReadOnlyList<FbrDocType>>> GetDocTypesAsync(CancellationToken cancellationToken = default);
    Task<FbrResult<IReadOnlyList<FbrHsCode>>> GetHsCodesAsync(CancellationToken cancellationToken = default);
    Task<FbrResult<IReadOnlyList<FbrSroItemCode>>> GetSroItemCodesAsync(CancellationToken cancellationToken = default);
    Task<FbrResult<IReadOnlyList<FbrTransactionType>>> GetTransactionTypesAsync(CancellationToken cancellationToken = default);
    Task<FbrResult<IReadOnlyList<FbrUom>>> GetUomsAsync(CancellationToken cancellationToken = default);
    Task<FbrResult<IReadOnlyList<FbrSroSchedule>>> GetSroScheduleAsync(int rateId, DateOnly date, int originationSupplierProvince, CancellationToken cancellationToken = default);
    Task<FbrResult<IReadOnlyList<FbrRate>>> GetSaleTypeRatesAsync(DateOnly date, int transactionTypeId, int originationSupplierProvince, CancellationToken cancellationToken = default);
    Task<FbrResult<IReadOnlyList<FbrUom>>> GetHsUomsAsync(string hsCode, int annexureId, CancellationToken cancellationToken = default);
    Task<FbrResult<IReadOnlyList<FbrSroItemCode>>> GetSroItemsAsync(DateOnly date, int sroId, CancellationToken cancellationToken = default);

    /// <summary>STATL: is this NTN/CNIC active on the given date?</summary>
    Task<FbrResult<FbrTaxpayerStatus>> GetTaxpayerStatusAsync(string registrationNo, DateOnly date, CancellationToken cancellationToken = default);
    Task<FbrResult<FbrRegistrationType>> GetRegistrationTypeAsync(string registrationNo, CancellationToken cancellationToken = default);
}

public sealed class FbrDiClient(HttpClient http, IOptions<FbrDiOptions> options) : IFbrDiClient
{
    internal static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    private readonly FbrDiOptions _o = options.Value;

    public Task<FbrResult<FbrInvoiceResponse>> PostInvoiceAsync(FbrInvoice invoice, CancellationToken cancellationToken = default) =>
        SendInvoiceAsync(FbrEndpoints.PostInvoice(_o.Environment), invoice, cancellationToken);

    public Task<FbrResult<FbrInvoiceResponse>> ValidateInvoiceAsync(FbrInvoice invoice, CancellationToken cancellationToken = default) =>
        SendInvoiceAsync(FbrEndpoints.ValidateInvoice(_o.Environment), invoice, cancellationToken);

    private async Task<FbrResult<FbrInvoiceResponse>> SendInvoiceAsync(string path, FbrInvoice invoice, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        if (_o.ValidateBeforeSend)
        {
            var issues = FbrInvoiceValidator.Validate(invoice, _o.Environment);
            if (FbrInvoiceValidator.HasErrors(issues))
                return new() { Failure = FbrFailureKind.LocalValidation, Issues = issues, Message = "Invoice failed local validation; nothing was sent to FBR." };
        }

        using var req = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(invoice, options: Json) };
        req.Options.Set(FbrAuthHandler.SellerKey, invoice.SellerNtnCnic);
        var result = await SendAsync<FbrInvoiceResponse>(req, ct).ConfigureAwait(false);

        // FBR can answer HTTP 200 with status "01": surface that as a rejection.
        if (result.Succeeded && result.Value is { IsValid: false } v)
        {
            return result with
            {
                Failure = FbrFailureKind.Rejected,
                Message = v.ValidationResponse?.Error ?? "FBR marked the invoice invalid.",
            };
        }
        return result;
    }

    public Task<FbrResult<IReadOnlyList<FbrProvince>>> GetProvincesAsync(CancellationToken cancellationToken = default) => GetListAsync<FbrProvince>(FbrEndpoints.Provinces, cancellationToken);
    public Task<FbrResult<IReadOnlyList<FbrDocType>>> GetDocTypesAsync(CancellationToken cancellationToken = default) => GetListAsync<FbrDocType>(FbrEndpoints.DocTypes, cancellationToken);
    public Task<FbrResult<IReadOnlyList<FbrHsCode>>> GetHsCodesAsync(CancellationToken cancellationToken = default) => GetListAsync<FbrHsCode>(FbrEndpoints.HsCodes, cancellationToken);
    public Task<FbrResult<IReadOnlyList<FbrSroItemCode>>> GetSroItemCodesAsync(CancellationToken cancellationToken = default) => GetListAsync<FbrSroItemCode>(FbrEndpoints.SroItemCodes, cancellationToken);
    public Task<FbrResult<IReadOnlyList<FbrTransactionType>>> GetTransactionTypesAsync(CancellationToken cancellationToken = default) => GetListAsync<FbrTransactionType>(FbrEndpoints.TransactionTypes, cancellationToken);
    public Task<FbrResult<IReadOnlyList<FbrUom>>> GetUomsAsync(CancellationToken cancellationToken = default) => GetListAsync<FbrUom>(FbrEndpoints.Uoms, cancellationToken);

    public Task<FbrResult<IReadOnlyList<FbrSroSchedule>>> GetSroScheduleAsync(int rateId, DateOnly date, int originationSupplierProvince, CancellationToken cancellationToken = default) =>
        GetListAsync<FbrSroSchedule>($"{FbrEndpoints.SroSchedule}?rate_id={rateId}&date={FbrDate(date)}&origination_supplier_csv={originationSupplierProvince}", cancellationToken);

    public Task<FbrResult<IReadOnlyList<FbrRate>>> GetSaleTypeRatesAsync(DateOnly date, int transactionTypeId, int originationSupplierProvince, CancellationToken cancellationToken = default) =>
        GetListAsync<FbrRate>($"{FbrEndpoints.SaleTypeToRate}?date={FbrDate(date)}&transTypeId={transactionTypeId}&originationSupplier={originationSupplierProvince}", cancellationToken);

    public Task<FbrResult<IReadOnlyList<FbrUom>>> GetHsUomsAsync(string hsCode, int annexureId, CancellationToken cancellationToken = default) =>
        GetListAsync<FbrUom>($"{FbrEndpoints.HsUom}?hs_code={Uri.EscapeDataString(hsCode)}&annexure_id={annexureId}", cancellationToken);

    public Task<FbrResult<IReadOnlyList<FbrSroItemCode>>> GetSroItemsAsync(DateOnly date, int sroId, CancellationToken cancellationToken = default) =>
        GetListAsync<FbrSroItemCode>($"{FbrEndpoints.SroItem}?date={date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}&sro_id={sroId}", cancellationToken);

    public async Task<FbrResult<FbrTaxpayerStatus>> GetTaxpayerStatusAsync(string registrationNo, DateOnly date, CancellationToken cancellationToken = default)
    {
        // The v1.12 spec labels STATL as GET but documents a JSON body; existing integrations POST it.
        using var req = new HttpRequestMessage(HttpMethod.Post, FbrEndpoints.Statl)
        {
            Content = JsonContent.Create(new { regno = registrationNo, date = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) }, options: Json),
        };
        return await SendAsync<FbrTaxpayerStatus>(req, cancellationToken).ConfigureAwait(false);
    }

    public async Task<FbrResult<FbrRegistrationType>> GetRegistrationTypeAsync(string registrationNo, CancellationToken cancellationToken = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, FbrEndpoints.RegistrationType)
        {
            Content = JsonContent.Create(new Dictionary<string, string> { ["Registration_No"] = registrationNo }, options: Json),
        };
        return await SendAsync<FbrRegistrationType>(req, cancellationToken).ConfigureAwait(false);
    }

    // SroSchedule and SaleTypeToRate take dd-MMM-yyyy (e.g. 24-Feb-2024); SROItem takes yyyy-MM-dd. (Spec v1.12 examples.)
    private static string FbrDate(DateOnly d) => d.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

    private async Task<FbrResult<IReadOnlyList<T>>> GetListAsync<T>(string path, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, path);
        var r = await SendAsync<List<T>>(req, ct).ConfigureAwait(false);
        return new() { Value = r.Value, Failure = r.Failure, HttpStatus = r.HttpStatus, RawBody = r.RawBody, Message = r.Message };
    }

    private async Task<FbrResult<T>> SendAsync<T>(HttpRequestMessage req, CancellationToken ct)
    {
        HttpResponseMessage res;
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(_o.Timeout);
            res = await http.SendAsync(req, timeout.Token).ConfigureAwait(false);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            return new() { Failure = FbrFailureKind.Transient, Message = e.Message };
        }

        using (res)
        {
            var body = await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            if (res.StatusCode == HttpStatusCode.Unauthorized)
                return new() { Failure = FbrFailureKind.Unauthorized, HttpStatus = res.StatusCode, RawBody = body, Message = "FBR rejected the token (401)." };
            if ((int)res.StatusCode >= 500 || res.StatusCode == HttpStatusCode.RequestTimeout)
                return new() { Failure = FbrFailureKind.Transient, HttpStatus = res.StatusCode, RawBody = body, Message = $"FBR returned {(int)res.StatusCode}." };

            T? value;
            try { value = JsonSerializer.Deserialize<T>(body, Json); }
            catch (JsonException e)
            {
                return new() { Failure = FbrFailureKind.Unexpected, HttpStatus = res.StatusCode, RawBody = body, Message = $"Unreadable FBR response: {e.Message}" };
            }

            // FBR returns 200 with a body for both valid and invalid invoices; other 4xx are unexpected.
            if (!res.IsSuccessStatusCode && value is not FbrInvoiceResponse)
                return new() { Failure = FbrFailureKind.Unexpected, HttpStatus = res.StatusCode, RawBody = body, Message = $"FBR returned {(int)res.StatusCode}." };

            return new() { Value = value, HttpStatus = res.StatusCode, RawBody = body };
        }
    }
}
