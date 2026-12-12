using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MasonLab.Fbr.DigitalInvoicing.Models;
using MasonLab.Fbr.DigitalInvoicing.Validation;

namespace MasonLab.Fbr.DigitalInvoicing.Testing;

/// <summary>
/// In-process stand-in for FBR DI. Plug it in as the primary handler of the typed client
/// (<c>.ConfigurePrimaryHttpMessageHandler(() => fake)</c>) to develop and test without a PRAL token.
/// It mimics FBR's wire shapes; it does not reproduce every server-side rule.
/// </summary>
public sealed class FakeFbrServer(TimeProvider? timeProvider = null) : HttpMessageHandler
{
    private readonly TimeProvider _clock = timeProvider ?? TimeProvider.System;

    private readonly ConcurrentDictionary<string, FbrInvoice> _posted = new();
    private long _sequence = 1_700_000_000_000;

    /// <summary>Token that the fake accepts. Null accepts any non-empty bearer token.</summary>
    public string? AcceptedToken { get; init; }

    /// <summary>When true, every invoice runs through <see cref="FbrInvoiceValidator"/> and errors come back as FBR rejections.</summary>
    public bool Strict { get; init; } = true;

    /// <summary>Which endpoints the fake serves: sandbox (*_sb) or production.</summary>
    public FbrEnvironment Environment { get; init; } = FbrEnvironment.Sandbox;

    /// <summary>Registration numbers the fake treats as active, registered taxpayers.</summary>
    public ISet<string> RegisteredTaxpayers { get; } = new HashSet<string>();

    /// <summary>Make the next N calls fail with HTTP 503 (to exercise transient handling).</summary>
    public int FailNextCalls { get; set; }

    /// <summary>Invoices accepted by post, keyed by FBR invoice number. Use it to test reconciliation.</summary>
    public IReadOnlyDictionary<string, FbrInvoice> Posted => _posted;

    /// <summary>Every request received, in order.</summary>
    public IList<HttpRequestMessage> Requests { get; } = new List<HttpRequestMessage>();

    /// <summary>Request bodies, in the same order as <see cref="Requests"/> (empty string for GET).</summary>
    public IList<string> RequestBodies { get; } = new List<string>();

    /// <inheritdoc />
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var bodyText = request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
        lock (Requests) { Requests.Add(request); RequestBodies.Add(bodyText); }

        if (FailNextCalls > 0)
        {
            FailNextCalls--;
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { Content = new StringContent("") };
        }

        var token = request.Headers.Authorization?.Parameter;
        if (request.Headers.Authorization?.Scheme != "Bearer" || string.IsNullOrEmpty(token) || (AcceptedToken is not null && token != AcceptedToken))
            return new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = new StringContent("") };

        var path = request.RequestUri!.AbsolutePath.TrimStart('/');
        return path switch
        {
            "di_data/v1/di/postinvoicedata" or "di_data/v1/di/postinvoicedata_sb" => await InvoiceAsync(request, path, post: true, cancellationToken),
            "di_data/v1/di/validateinvoicedata" or "di_data/v1/di/validateinvoicedata_sb" => await InvoiceAsync(request, path, post: false, cancellationToken),
            "pdi/v1/provinces" => Json(SampleData.Provinces),
            "pdi/v1/uom" => Json(SampleData.Uoms),
            "pdi/v1/doctypecode" => Json(SampleData.DocTypes),
            "pdi/v1/itemdesccode" => Json(SampleData.HsCodes),
            "pdi/v1/transtypecode" => Json(SampleData.TransactionTypes),
            "pdi/v1/sroitemcode" or "pdi/v2/SROItem" => Json(Array.Empty<FbrSroItemCode>()),
            "pdi/v1/SroSchedule" => Json(Array.Empty<FbrSroSchedule>()),
            "pdi/v2/SaleTypeToRate" => Json(SampleData.Rates),
            "pdi/v2/HS_UOM" => Json(SampleData.Uoms.Take(1)),
            "dist/v1/statl" => await StatlAsync(request, cancellationToken),
            "dist/v1/Get_Reg_Type" => await RegTypeAsync(request, cancellationToken),
            _ => new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("") },
        };
    }

    private async Task<HttpResponseMessage> InvoiceAsync(HttpRequestMessage request, string path, bool post, CancellationToken ct)
    {
        var sandboxPath = path.EndsWith("_sb", StringComparison.Ordinal);
        if (sandboxPath != (Environment == FbrEnvironment.Sandbox))
            return new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = new StringContent("") };

        FbrInvoice? invoice;
        try { invoice = await request.Content!.ReadFromJsonAsync<FbrInvoice>(FbrDiClient.Json, ct); }
        catch (JsonException) { invoice = null; }
        if (invoice is null)
            return Json(Reject("0300", "Request body could not be read."), HttpStatusCode.BadRequest);

        if (Strict)
        {
            var errors = FbrInvoiceValidator.Validate(invoice, Environment).Where(i => i.Severity == IssueSeverity.Error).ToList();
            if (errors.Count > 0)
            {
                var first = errors[0];
                return Json(Reject(first.FbrErrorCode ?? "0071", first.Message));
            }
            if (invoice.InvoiceType == InvoiceTypes.DebitNote && !_posted.ContainsKey(invoice.InvoiceRefNo))
                return Json(Reject("0057", FbrErrorCodes.Describe("0057")!));
        }

        var number = $"{invoice.SellerNtnCnic}DI{Interlocked.Increment(ref _sequence)}";
        if (post) _posted[number] = invoice;

        return Json(new FbrInvoiceResponse
        {
            InvoiceNumber = post ? number : null,
            Dated = PakistanNow().ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
            ValidationResponse = new FbrValidationResponse
            {
                StatusCode = "00",
                Status = "Valid",
                InvoiceStatuses = invoice.Items.Select((_, i) => new FbrItemStatus
                {
                    ItemSNo = (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture),
                    StatusCode = "00",
                    Status = "Valid",
                    InvoiceNo = post ? $"{number}-{i + 1}" : null,
                }).ToList(),
            },
        });
    }

    private FbrInvoiceResponse Reject(string code, string message) => new()
    {
        Dated = PakistanNow().ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
        ValidationResponse = new FbrValidationResponse { StatusCode = "01", Status = "Invalid", ErrorCode = code, Error = message },
    };

    // FBR stamps responses in Pakistan time (UTC+5, no daylight saving).
    private DateTime PakistanNow() => _clock.GetUtcNow().UtcDateTime.AddHours(5);

    private async Task<HttpResponseMessage> StatlAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var body = await request.Content!.ReadFromJsonAsync<JsonElement>(ct);
        var regno = body.TryGetProperty("regno", out var r) ? r.GetString() ?? "" : "";
        var active = RegisteredTaxpayers.Contains(regno);
        return Json(new FbrTaxpayerStatus(active ? "01" : "02", active ? "Active" : "In-Active"));
    }

    private async Task<HttpResponseMessage> RegTypeAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var body = await request.Content!.ReadFromJsonAsync<JsonElement>(ct);
        var regno = body.TryGetProperty("Registration_No", out var r) ? r.GetString() ?? "" : "";
        var registered = RegisteredTaxpayers.Contains(regno);
        return Json(new FbrRegistrationType(registered ? "00" : "01", regno, registered ? "Registered" : "unregistered"));
    }

    private static HttpResponseMessage Json<T>(T value, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = JsonContent.Create(value, options: FbrDiClient.Json) };
}

/// <summary>Small illustrative reference data. IDs are placeholders, not FBR's real codes.</summary>
public static class SampleData
{
    /// <summary>Provinces, by FBR's province names.</summary>
    public static readonly IReadOnlyList<FbrProvince> Provinces =
    [
        new(1, "PUNJAB"), new(2, "SINDH"), new(3, "KHYBER PAKHTUNKHWA"), new(4, "BALOCHISTAN"),
        new(5, "CAPITAL TERRITORY"), new(6, "GILGIT BALTISTAN"), new(7, "AZAD JAMMU AND KASHMIR"),
    ];

    /// <summary>Units of measure.</summary>
    public static readonly IReadOnlyList<FbrUom> Uoms = [new(1, "Numbers, pieces, units"), new(2, "MT"), new(3, "KG"), new(4, "KWH")];
    /// <summary>Document types.</summary>
    public static readonly IReadOnlyList<FbrDocType> DocTypes = [new(4, "Sale Invoice"), new(9, "Debit Note")];
    /// <summary>PCT/HS codes.</summary>
    public static readonly IReadOnlyList<FbrHsCode> HsCodes = [new("0101.2100", "Pure-bred breeding horses"), new("7214.1010", "Steel bars")];
    /// <summary>Transaction (sale) types.</summary>
    public static readonly IReadOnlyList<FbrTransactionType> TransactionTypes = [new(18, "Goods at standard rate (default)")];
    /// <summary>Sale type rates.</summary>
    public static readonly IReadOnlyList<FbrRate> Rates = [new(413, "18%", 18m)];
}
