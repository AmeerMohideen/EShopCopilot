---
name: minimal-api-feature
description: Use when adding or changing backend endpoints, request/response contracts, service logic, or dependency injection in EShop.ApiService, which is an ASP.NET Core minimal API.
---

# Minimal API feature development

## Project shape

- `EShop.ApiService/Program.cs` configures the API, registers services, and maps route groups such as `/api/products` and `/api/orders`.
- Keep HTTP concerns in endpoint handlers: bind the request, call a service, and translate the result into an HTTP response.
- Put product and order behavior behind interfaces in `EShop.ApiService/Services`; keep API contracts and response models in `EShop.ApiService/Models`.
- The Blazor frontend has its own model types and calls the API through typed clients in `EShop.Web/Services`. When changing a JSON contract, update the matching web model/client and API request examples too.

## Endpoint and service conventions

- Group related routes with `app.MapGroup("/api/<resource>").WithTags("<Resource>")`; use route constraints for typed IDs.
- Keep endpoint handlers thin. Put multi-step business rules, cross-resource checks, and calculated values in the service layer rather than duplicating them in route handlers.
- Register each service interface and implementation in `EShop.ApiService/Program.cs`. Existing product and order services are singletons; singleton state must be safe for concurrent requests.
- Use explicit result types for expected service outcomes so endpoints can map validation failures, missing resources, and successes to appropriate status codes. Do not silently return defaults or turn failures into success-shaped responses.
- Use normal REST response semantics: `200 OK` for successful reads, `201 Created` for creation, `204 No Content` for successful update/delete without a response body, `400 Bad Request` for invalid input, and `404 Not Found` for missing resources. Include a `Location` on `201` only when it points to a usable resource route.
- Keep development OpenAPI and shared health/service-default wiring intact when changing startup configuration.

## Request validation and business data

- Treat every API request as untrusted, even when the Blazor form has client-side validation. Validate required text, lengths, numeric ranges, non-empty collections, and referenced product IDs on the server.
- Keep the API authoritative for prices, totals, IDs, timestamps, and status. For orders, accept product IDs and quantities, look up current products, calculate totals on the server, and store product name/price snapshots with the order.
- Validate all order lines before storing an order; reject the whole request if any item is invalid or references a missing product.
- Do not accept client-supplied totals or prices as trusted values. Guard decimal calculations against invalid prices and overflow.
- Avoid logging personal customer data or request bodies containing it. Do not add payment data or expose stored order details through unauthenticated list/read endpoints without an explicit access-control design.

## In-memory state and async work

- Current product and order stores use `ConcurrentDictionary` and are registered as singletons. Use thread-safe operations for shared state, and use `Interlocked` for process-local numeric ID generation.
- This storage is demonstration-only: data resets when the API process restarts. Do not describe it as durable persistence; introduce a persistence abstraction/database deliberately if durability becomes a requirement.
- Keep asynchronous service methods asynchronous when they perform I/O or call asynchronous dependencies, and pass `CancellationToken` through I/O boundaries. Do not use `Task.Run` or add `Task.CompletedTask` solely to make synchronous work appear asynchronous.

## Errors and API contracts

- Preserve the configured `AddProblemDetails` and `UseExceptionHandler` pipeline. Handle expected validation/not-found conditions explicitly; do not catch broad exceptions or suppress unexpected failures.
- Keep API and web JSON property names and types aligned. Use `System.Net.Http.Json` from the web typed client, treat expected `404` responses as `null`/`false` where appropriate, and ensure other unsuccessful responses remain visible.
- Update `src/EShop.ApiService/EShop.ApiService.http` when adding or changing routes. Include a successful request and representative invalid/missing-resource requests.

## Verification

From the repository root, build the full solution:

```powershell
dotnet build src/EShop.sln
```

Run the API request examples in `src/EShop.ApiService/EShop.ApiService.http` against the API, or run the application through `src/EShop.AppHost/EShop.AppHost.csproj` to verify service discovery. For order changes, verify server-calculated totals, invalid quantities, empty orders, and missing product IDs. If an automated test project is added, cover these service rules there as well as keeping the HTTP smoke requests current.