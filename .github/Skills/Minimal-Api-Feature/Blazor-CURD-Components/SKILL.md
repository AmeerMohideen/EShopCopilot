---
name: blazor-crud-components
description: Use when building or changing EShop.Web Blazor pages and components that load, create, update, delete, or submit product and order data through the API.
---

# Blazor CRUD components

## Application structure

- `EShop.Web` is a .NET 10 Blazor Interactive Server app. Page routes live under `Components/Pages`; shared navigation is in `Components/Layout/NavMenu.razor`.
- Register typed API clients in `EShop.Web/Program.cs`. Components should call injected clients such as `ProductApiClient` or `OrderApiClient`, not construct `HttpClient` or call backend URLs directly.
- Typed clients use Aspire service discovery with `https+http://apiservice`. Keep service URLs in the client registration, not in page markup.
- The web project owns its own API model types in `EShop.Web/Models`. Keep JSON property names and types aligned with the API contracts when changing payloads.

## Loading and mutations

- Load initial page data from `OnInitializedAsync`; show a loading state while the request is pending and an empty state when a successful request returns no data.
- Use `async Task` event handlers and await client calls. Disable refresh, submit, and mutation controls while their operation is in progress to prevent duplicate requests.
- After successful create, update, or delete operations, refresh the server-backed list or update local state from the authoritative response. Clear selected data when the selected record is deleted.
- Treat expected `404` responses as missing data when the typed client returns `null` or `false`. Let other HTTP failures remain visible; show a contextual message in the page and do not silently report success.
- Catch expected `HttpRequestException` failures at the component boundary for user feedback. Avoid broad catches that hide programming or serialization errors.
- Keep component state local unless it must survive navigation. In Interactive Server, do not store per-user cart or form state in a singleton service shared across circuits.

## Forms and validation

- Use `EditForm` with a dedicated draft/input model and `OnValidSubmit`; do not bind editable forms directly to API response models when the form has its own validation rules.
- Use `DataAnnotationsValidator`, a concise `ValidationSummary` where useful, and `ValidationMessage` next to fields. Match input control types to model types (`InputText`, `InputTextArea`, `InputNumber`).
- Define required, length, URL, email, and numeric range constraints on the form model. Client validation improves usability but does not replace API-side validation.
- Keep create and edit state separate. When editing, copy the selected record into an edit draft; submit the route/resource ID explicitly and provide a cancel path that discards the draft.
- Preserve user-entered form/cart state after failed requests. Reset it only after a successful response.

## Rendering and accessibility

- Use stable `@key` values for repeated product/order rows so Blazor preserves the correct component state when lists change.
- Give each input a visible `<label>` associated with a unique `id`; provide validation messages and accessible names for controls whose purpose is otherwise unclear.
- Use `role="alert"` for errors and `role="status"` for loading or success feedback. Use explicit `type="button"` for buttons that are not form submissions.
- Keep loading, error, empty, and populated UI states distinguishable. Use the same busy/error/status conventions found on `Products.razor` and `Orders.razor`.
- Keep page markup focused on page composition. Extract a reusable child component when a UI pattern is repeated or a page's markup/state becomes difficult to reason about; avoid adding abstractions for one-off trivial markup.

## Product and order behavior

- Product CRUD calls go through `ProductApiClient`; use its existing `null`/`false` behavior for expected missing IDs and `EnsureSuccessStatusCode` behavior for other failures.
- The `/orders` page keeps its cart in component state and submits product IDs and quantities through `OrderApiClient`. Treat the displayed cart total as an estimate; show the API's returned order total after checkout because the server is authoritative for prices and totals.
- Update navigation in `NavMenu.razor` when adding a user-facing page route.

## Verification

From the repository root, build the frontend and API together:

```powershell
dotnet build src/EShop.sln
```

Run `src/EShop.AppHost/EShop.AppHost.csproj` for an end-to-end check. Verify the relevant route renders, loading/error/empty states behave correctly, validation blocks invalid forms, and successful or failed mutations leave the UI in the expected state. API request smoke examples are maintained in `src/EShop.ApiService/EShop.ApiService.http`.