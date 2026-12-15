# Register the client

_Step 2 of 11 in the [reading order](../README.md#reading-order)._

`services.AddFbrDigitalInvoicing(configure, staticToken)` sets up a typed `HttpClient` for `IFbrDiClient` and returns
its `IHttpClientBuilder`.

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
    Ext->>DI: TryAddTransient<FbrAuthHandler>
    Ext->>DI: AddHttpClient<IFbrDiClient, FbrDiClient>
    Note right of DI: BaseAddress from options,<br/>HttpClient.Timeout = infinite<br/>(the client applies its own per call)
    Ext->>DI: AddHttpMessageHandler<FbrAuthHandler>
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
    participant H as FbrAuthHandler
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
