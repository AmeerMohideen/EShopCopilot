# EShop Copilot

EShop Copilot is a sample e-commerce application built with .NET 10 and .NET Aspire. It demonstrates a distributed web application with a Blazor frontend, an ASP.NET Core API, and Aspire service orchestration.

## Features

- Product CRUD operations through a REST API
- Blazor Server frontend for viewing and managing products
- In-memory product storage
- OpenAPI documentation in development
- Health checks and Aspire dashboard integration
- HTTP integration test scripts

## Architecture

The solution contains four projects:

| Project | Description |
| --- | --- |
| `EShop.AppHost` | Aspire app host that orchestrates the API and web frontend |
| `EShop.ApiService` | ASP.NET Core minimal API for product operations |
| `EShop.Web` | Blazor Server web frontend |
| `EShop.ServiceDefaults` | Shared Aspire configuration, health checks, service discovery, and resilience defaults |

```text
Browser
  |
  v
EShop.Web (Blazor)
  |
  | HTTPS/HTTP service discovery
  v
EShop.ApiService (Minimal API)
  |
  v
In-memory product store
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [.NET Aspire workload or tooling](https://learn.microsoft.com/dotnet/aspire/fundamentals/setup-tooling)
- Visual Studio 2022, Visual Studio Code, or another compatible IDE

Verify the SDK installation:

```powershell
dotnet --version
```

## Getting Started

From the repository root, run the Aspire app host:

```powershell
dotnet run --project src/EShop.AppHost/EShop.AppHost.csproj
```

The Aspire dashboard opens and provides links to the web frontend and API. To start the complete solution in Visual Studio, open `src/EShop.sln`, set `EShop.AppHost` as the startup project, and run.

## API

The product API is available under `/api/products`.

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/products` | Get all products |
| `GET` | `/api/products/{id}` | Get a product by ID |
| `POST` | `/api/products` | Create a product |
| `DELETE` | `/api/products/{id}` | Delete a product |

Example create request:

```http
POST /api/products
Content-Type: application/json

{
  "name": "Mechanical Keyboard",
  "description": "Compact mechanical keyboard",
  "price": 89.99,
  "imageUrl": "https://example.com/keyboard.jpg"
}
```

Integration requests are available in `src/EShop.ApiService/EShop.ApiService.http`.

## Product Model

| Property | Type | Description |
| --- | --- | --- |
| `Id` | `int` | Unique product identifier |
| `Name` | `string` | Product name |
| `Description` | `string` | Product description |
| `Price` | `decimal` | Product price |
| `ImageUrl` | `string` | Product image URL |

## Development

Restore dependencies and build the solution:

```powershell
dotnet restore src/EShop.sln
dotnet build src/EShop.sln
```

Run the API separately:

```powershell
dotnet run --project src/EShop.ApiService/EShop.ApiService.csproj
```

Run the web frontend separately:

```powershell
dotnet run --project src/EShop.Web/EShop.Web.csproj
```

When the API runs separately, use the launch profile URL or the URL reported by `dotnet run`.

## Project Structure

```text
EShopCopilot/
├── src/
│   ├── EShop.AppHost/
│   ├── EShop.ApiService/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── EShop.ApiService.http
│   ├── EShop.ServiceDefaults/
│   ├── EShop.Web/
│   │   ├── Components/
│   │   ├── Models/
│   │   └── Services/
│   └── EShop.sln
└── README.md
```

## Data Persistence

The product service uses a `ConcurrentDictionary` and stores data in memory. Products are seeded with sample data at startup and reset whenever the API process restarts.