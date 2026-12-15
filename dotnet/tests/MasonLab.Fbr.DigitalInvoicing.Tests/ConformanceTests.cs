using MasonLab.Fbr.DigitalInvoicing.SharedKernel;
using MasonLab.Fbr.DigitalInvoicing.Domain;
using MasonLab.Fbr.DigitalInvoicing.Application;
using MasonLab.Fbr.DigitalInvoicing.Application.Validators;
using MasonLab.Fbr.DigitalInvoicing.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace MasonLab.Fbr.DigitalInvoicing.Tests;

public class ConformanceTests
{
    private static (IFbrDiClient Client, FakeFbrServer Fake) Create(FbrEnvironment env = FbrEnvironment.Sandbox, string token = "test-token")
    {
        var fake = new FakeFbrServer { AcceptedToken = "test-token", Environment = env };
        var services = new ServiceCollection();
        services.AddFbrDigitalInvoicing(o =>
        {
            o.Environment = env;
            o.BaseAddress = new Uri("https://fbr.fake/");
        }, staticToken: token).ConfigurePrimaryHttpMessageHandler(() => fake);
        return (services.BuildServiceProvider().GetRequiredService<IFbrDiClient>(), fake);
    }

    [Theory]
    [MemberData(nameof(Kit.ScenarioIds), MemberType = typeof(Kit))]
    public void Scenario_passes_local_validation(string id)
    {
        var issues = FbrInvoiceValidator.Validate(Kit.Scenario(id), FbrEnvironment.Sandbox);
        Assert.False(FbrInvoiceValidator.HasErrors(issues), string.Join("; ", issues.Select(i => $"{i.Rule} {i.Field}: {i.Message}")));
    }

    [Theory]
    [MemberData(nameof(Kit.ScenarioIds), MemberType = typeof(Kit))]
    public async Task Scenario_posts_to_fake_server(string id)
    {
        var (client, fake) = Create();
        var result = await client.PostInvoiceAsync(Kit.Scenario(id));
        Assert.True(result.Succeeded, result.Message);
        Assert.NotNull(result.Value!.InvoiceNumber);
        Assert.True(fake.Posted.ContainsKey(result.Value.InvoiceNumber!));
        Assert.EndsWith("_sb", fake.Requests.Single().RequestUri!.AbsolutePath);
    }

    [Theory]
    [MemberData(nameof(Kit.Vectors), "cases", MemberType = typeof(Kit))]
    public void Invalid_vector_is_caught(string caseId)
    {
        var (invoice, rule, fbrCode) = Kit.Vector("cases", caseId);
        var issue = FbrInvoiceValidator.Validate(invoice, FbrEnvironment.Sandbox).FirstOrDefault(i => i.Rule == rule);
        Assert.NotNull(issue);
        Assert.Equal(IssueSeverity.Error, issue.Severity);
        Assert.Equal(fbrCode, issue.FbrErrorCode);
    }

    [Theory]
    [MemberData(nameof(Kit.Vectors), "warnings", MemberType = typeof(Kit))]
    public void Warning_vector_is_reported(string caseId)
    {
        var (invoice, rule, fbrCode) = Kit.Vector("warnings", caseId);
        var issues = FbrInvoiceValidator.Validate(invoice, FbrEnvironment.Sandbox);
        var issue = Assert.Single(issues, i => i.Rule == rule);
        Assert.Equal(IssueSeverity.Warning, issue.Severity);
        Assert.Equal(fbrCode, issue.FbrErrorCode);
        Assert.False(FbrInvoiceValidator.HasErrors(issues));
    }

    [Fact]
    public async Task Invalid_invoice_is_not_sent()
    {
        var (client, fake) = Create();
        var (invoice, _, _) = Kit.Vector("cases", "bad-date-format");
        var result = await client.PostInvoiceAsync(invoice);
        Assert.Equal(FbrFailureKind.LocalValidation, result.Failure);
        Assert.Empty(fake.Requests);
    }

    [Fact]
    public async Task Wrong_token_is_unauthorized()
    {
        var (client, _) = Create(token: "wrong");
        var result = await client.PostInvoiceAsync(Kit.Scenario("SN001"));
        Assert.Equal(FbrFailureKind.Unauthorized, result.Failure);
    }

    [Fact]
    public async Task Server_error_reports_unknown_outcome_and_does_not_retry()
    {
        var (client, fake) = Create();
        fake.FailNextCalls = 1;
        var result = await client.PostInvoiceAsync(Kit.Scenario("SN001"));
        Assert.Equal(FbrFailureKind.Transient, result.Failure);
        Assert.True(result.OutcomeUnknown);
        Assert.Single(fake.Requests);
    }

    [Fact]
    public async Task Production_uses_production_endpoint_without_scenario()
    {
        var (client, fake) = Create(FbrEnvironment.Production);
        var invoice = Kit.Scenario("SN001") with { ScenarioId = null };
        var result = await client.PostInvoiceAsync(invoice);
        Assert.True(result.Succeeded, result.Message);
        Assert.Equal("/di_data/v1/di/postinvoicedata", fake.Requests.Single().RequestUri!.AbsolutePath);
        var body = fake.RequestBodies.Single();
        Assert.DoesNotContain("scenarioId", body);
    }

    [Fact]
    public async Task Debit_note_must_reference_a_posted_invoice()
    {
        var (client, _) = Create();
        var original = await client.PostInvoiceAsync(Kit.Scenario("SN001"));
        var note = Kit.Scenario("SN001") with { InvoiceType = InvoiceTypes.DebitNote, InvoiceRefNo = original.Value!.InvoiceNumber! };
        Assert.True((await client.PostInvoiceAsync(note)).Succeeded);

        var orphan = note with { InvoiceRefNo = "0000000DI1" };
        var rejected = await client.PostInvoiceAsync(orphan);
        Assert.Equal(FbrFailureKind.Rejected, rejected.Failure);
        Assert.Equal("0057", rejected.Value!.ValidationResponse!.ErrorCode);
    }

    [Fact]
    public async Task Fbr_rejection_with_http_200_is_surfaced()
    {
        // A fake that skips local validation lets an FBR-side rejection come back.
        var fake = new FakeFbrServer { AcceptedToken = "t" };
        var services = new ServiceCollection();
        services.AddFbrDigitalInvoicing(o => { o.BaseAddress = new Uri("https://fbr.fake/"); o.ValidateBeforeSend = false; }, "t")
            .ConfigurePrimaryHttpMessageHandler(() => fake);
        var client = services.BuildServiceProvider().GetRequiredService<IFbrDiClient>();
        var (invoice, _, _) = Kit.Vector("cases", "missing-rate");
        var result = await client.PostInvoiceAsync(invoice);
        Assert.Equal(FbrFailureKind.Rejected, result.Failure);
        Assert.Equal("0046", result.Value!.ValidationResponse!.ErrorCode);
        Assert.NotNull(FbrErrorCodes.Describe("0046"));
    }

    [Fact]
    public async Task Per_seller_tokens_are_requested_with_the_seller_ntn()
    {
        var tokens = new RecordingTokens();
        var fake = new FakeFbrServer();
        var services = new ServiceCollection();
        services.AddSingleton<IFbrTokenProvider>(tokens);
        services.AddFbrDigitalInvoicing(o => o.BaseAddress = new Uri("https://fbr.fake/")).ConfigurePrimaryHttpMessageHandler(() => fake);
        var client = services.BuildServiceProvider().GetRequiredService<IFbrDiClient>();
        await client.PostInvoiceAsync(Kit.Scenario("SN001"));
        await client.GetProvincesAsync();
        Assert.Equal(["8885801", null], tokens.Sellers);
    }

    [Fact]
    public async Task Reference_and_statl_calls_round_trip()
    {
        var (client, fake) = Create();
        fake.RegisteredTaxpayers.Add("0788762");
        Assert.NotEmpty((await client.GetProvincesAsync()).Value!);
        Assert.NotEmpty((await client.GetSaleTypeRatesAsync(new DateOnly(2024, 2, 24), 18, 1)).Value!);
        Assert.Contains("date=24-Feb-2024", fake.Requests.Last().RequestUri!.Query);
        Assert.True((await client.GetTaxpayerStatusAsync("0788762", new DateOnly(2025, 5, 18))).Value!.IsActive);
        Assert.Equal("Registered", (await client.GetRegistrationTypeAsync("0788762")).Value!.RegistrationType);
    }

    private sealed class RecordingTokens : IFbrTokenProvider
    {
        public List<string?> Sellers { get; } = [];
        public ValueTask<string> GetTokenAsync(string? seller, CancellationToken ct) { Sellers.Add(seller); return ValueTask.FromResult("x"); }
    }
}
