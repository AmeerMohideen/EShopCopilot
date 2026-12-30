# Copilot instructions

## Architecture

- The .NET 10 solution is `src/EShop.sln`. `EShop.AppHost` orchestrates `EShop.ApiService` (`apiservice`) and `EShop.Web` (`webfrontend`); the web project references and waits for the API.
- `EShop.ApiService/Program.cs` maps the `/api/products` minimal API group and registers `IProductService` as a singleton. `ProductService` implements the operations over a seeded `ConcurrentDictionary`; data is in memory and resets when the API restarts.
- `EShop.Web` is an Interactive Server Blazor app. The `/products` page calls the API through the typed `ProductApiClient`; it should not make product HTTP requests directly from the component.
- `EShop.ServiceDefaults` configures shared Aspire service discovery, HTTP resilience, health checks, and OpenTelemetry. The web client resolves the API via `https+http://apiservice`.

## Build and run

Run from the repository root:

```powershell
dotnet restore src/EShop.sln
dotnet build src/EShop.sln
dotnet run --project src/EShop.AppHost/EShop.AppHost.csproj
```

To run either service without Aspire:

```powershell
dotnet run --project src/EShop.ApiService/EShop.ApiService.csproj
dotnet run --project src/EShop.Web/EShop.Web.csproj
```

There are no test projects or dedicated lint command in the solution. API request examples for manual verification are in `src/EShop.ApiService/EShop.ApiService.http`.

## Codebase conventions

- Keep product route mappings in the API's `/api/products` group and product behavior in `IProductService` / `ProductService`. Follow the existing async `*Async` methods and map service outcomes to HTTP status codes in `Program.cs`.
- The API and web projects have separate `Product` model types. Keep their JSON property names and types aligned when changing the product contract.
- `ProductApiClient` owns product HTTP calls, uses `System.Net.Http.Json`, and treats 404 as `null` or `false` where absence is an expected result; other unsuccessful responses should remain visible through `EnsureSuccessStatusCode()`.
- The products page uses `EditForm` with data-annotated draft models, plus shared busy, status, and error state. Preserve these conventions for new product actions.
- Update `EShop.ApiService/EShop.ApiService.http` when changing the API contract. Its requests use the `ApiService_HostAddress` variable and demonstrate the product CRUD flow.
