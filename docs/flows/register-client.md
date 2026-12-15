# Register the client

_Step 2 of 10 in the [reading order](../README.md#reading-order)._

`services.AddFbrDigitalInvoicing(configure, staticToken)` sets up a typed `HttpClient` for `IFbrDiClient` and returns
its `IHttpClientBuilder`.

## Example

A console app (the same calls work in ASP.NET Core) that registers the client three ways: against the fake server,
with one PRAL token, and with a token per seller.

```csharp
using MasonLab.Fbr.DigitalInvoicing.Application;
using MasonLab.Fbr.DigitalInvoicing.Domain;
using MasonLab.Fbr.DigitalInvoicing.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);
var mode = builder.Configuration["Fbr:Mode"] ?? "Fake";

switch (mode)
{
    case "Fake": // development and tests: no token, no network
        builder.Services.AddFbrDigitalInvoicing(o => o.BaseAddress = new Uri("https://fbr.fake/"), staticToken: "any")
            .ConfigurePrimaryHttpMessageHandler(() => new FakeFbrServer());
        break;

    case "Sandbox": // one seller, the PRAL sandbox token from configuration or a secret store
        builder.Services.AddFbrDigitalInvoicing(
            o =>
            {
                o.Environment = FbrEnvironment.Sandbox;
                o.Timeout = TimeSpan.FromSeconds(20);
            },
            staticToken: builder.Configuration["Fbr:Token"]);
        break;

    case "Production": // many sellers: register your provider first, it wins over staticToken
        builder.Services.AddSingleton<IFbrTokenProvider, SecretStoreTokenProvider>();
        builder.Services.AddFbrDigitalInvoicing(o => o.Environment = FbrEnvironment.Production);
        break;
}

using var host = builder.Build();
var fbr = host.Services.GetRequiredService<IFbrDiClient>();

var provinces = await fbr.GetProvincesAsync();
Console.WriteLine(provinces.Succeeded ? $"{provinces.Value!.Count} provinces" : provinces.Message);

// Looks up the PRAL token for each seller NTN, for example from Azure Key Vault or your database.
internal sealed class SecretStoreTokenProvider(Microsoft.Extensions.Configuration.IConfiguration configuration) : IFbrTokenProvider
{
    public ValueTask<string> GetTokenAsync(string? sellerNtnCnic, CancellationToken cancellationToken)
    {
        // Reference-data calls pass null: any valid token will do.
        var key = sellerNtnCnic is null ? "Fbr:Tokens:Default" : $"Fbr:Tokens:{sellerNtnCnic}";
        return ValueTask.FromResult(configuration[key] ?? throw new InvalidOperationException($"No PRAL token for {sellerNtnCnic}."));
    }
}
```

```text
7 provinces
```

Retries are safe on reference data only. To add them, put a resilience handler on the returned `IHttpClientBuilder`
and limit it to `GET`; never retry invoice posts (see [Handle the result](handle-result.md)).

## Flow

```mermaid
sequenceDiagram
    autonumber
    participant App as Composition code
    participant Ext as AddFbrDigitalInvoicing
    participant DI as Service collection

    App->>Ext: AddFbrDigitalInvoicing(o => o.Environment = Production, staticToken)
    Ext->>DI: Configure<FbrDiOptions>(configure) (or plain AddOptions)
    opt staticToken given
        Ext->>DI: TryAddSingleton<IFbrTokenProvider>(StaticFbrTokenProvider)
    end
    Ext->>DI: add the token handler
    Ext->>DI: AddHttpClient<IFbrDiClient, FbrDiClient>
    Note right of DI: BaseAddress from options,<br/>HttpClient.Timeout = infinite<br/>(the client applies its own per call)
    Ext->>DI: put the token handler on the client
    Ext-->>App: IHttpClientBuilder
```

## Options

| `FbrDiOptions` | Default | Meaning |
| --- | --- | --- |
| `Environment` | `Sandbox` | Chooses `_sb` invoice endpoints and the sandbox validation rules. |
| `BaseAddress` | `https://gw.fbr.gov.pk/` | The gateway. Point it at a fake for development. |
| `Timeout` | 30 seconds | Per call, applied with a linked cancellation token. |
| `ValidateBeforeSend` | `true` | Run the [offline validator](validate-locally.md) before posting or validating. |

## Tokens per seller

```mermaid
sequenceDiagram
    participant C as FbrDiClient
    participant H as Token handler
    participant P as IFbrTokenProvider (yours)
    participant FBR

    C->>C: request.Options["fbr.seller"] = invoice.SellerNtnCnic
    C->>H: SendAsync(request)
    H->>P: GetTokenAsync(seller NTN or null, ct)
    P-->>H: PRAL token for that seller
    H->>H: Authorization: Bearer <token>
    H->>FBR: request
```

- PRAL issues one token per seller NTN. A multi-tenant app registers its own `IFbrTokenProvider` (before or instead of
  `staticToken`) and looks the token up per seller, typically from a secret store.
- Invoice calls pass the seller. Reference-data calls pass `null`; return any valid token for those.
- Because `TryAddSingleton` is used, a provider you register first wins over `staticToken`.

## Resilience: what to add and what not to

```mermaid
flowchart TD
    Q{"Adding retries?"} -->|"to GET reference data"| OK["Safe: add a resilience handler<br/>to the returned IHttpClientBuilder,<br/>limited to GET"]
    Q -->|"to invoice POSTs"| NO["Unsafe: a retry after a timeout<br/>can record the invoice twice"]
    Q -->|".NET Aspire ServiceDefaults<br/>ConfigureHttpClientDefaults(AddStandardResilienceHandler)"| AS["Applies to every client, POSTs included.<br/>Remove or replace it on this client."]
```

---

<!-- nav -->
- Previous: [Getting started](../getting-started.md)
- [Documentation home](../README.md)
- Next: [Develop without a token](fake-server.md)
