# RentalStore — sports equipment rental

A sports equipment rental system built with **ASP.NET Core 8** following **Clean Architecture**.
It has three apps on top of one domain model:

- **Shop** (Blazor WebAssembly): customers browse equipment, fill a cart, pick the rental length and place an order
- **Admin panel** (Blazor Server): staff manage categories, equipment (with image upload) and rentals
- **REST API** (ASP.NET Core Web API + Swagger): used by the shop

Team project from university (4 people), later cleaned up and containerised.

![Shop: equipment list](docs/screenshots/shop-equipment.png)

## Quick start

Requires only [Docker](https://www.docker.com/products/docker-desktop/).

```bash
docker compose up --build
```

| App | URL |
|---|---|
| Shop (customer) | http://localhost:5300 |
| Admin panel | http://localhost:5100 |
| REST API (Swagger) | http://localhost:5200/swagger |

On first start the API creates the SQLite database and fills it with demo categories, equipment and two rentals.
The data lives in the `rentalstore-data` Docker volume. `docker compose down -v` resets it.

## Features

**Shop**
- Equipment catalogue with sorting and category filter
- Equipment details page
- Cart with quantities and number of rental days; the total is computed live (kept in `sessionStorage`)
- Order form with client-side validation (FluentValidation); placing an order reserves stock

**Admin panel**
- CRUD for categories and equipment, with image upload
- Searching, sorting and filtering equipment by quantity and price
- Rental list with search and paging; create, edit and delete rentals
- Toast notifications and form validation

**API**
- REST endpoints for equipment, categories and rentals (`/Equipment`, `/Category`, `/api/Rental`)
- Completing a rental (`POST /api/Rental/{id}/complete`) returns items to stock
- Global exception middleware mapping domain exceptions to HTTP status codes
- Logging with NLog

## Architecture

```mermaid
flowchart LR
    subgraph Clients
        Shop["Shop<br/>Blazor WebAssembly<br/>(browser)"]
        Admin["Admin panel<br/>Blazor Server"]
    end

    API["RentalStore.WebAPI<br/>ASP.NET Core REST API"]

    subgraph Core["Application core"]
        App["RentalStore.Application<br/>services · DTO mapping (AutoMapper)<br/>validation (FluentValidation)"]
        Domain["RentalStore.Domain<br/>entities · repository contracts<br/>domain exceptions"]
    end

    Infra["RentalStore.Infrastructure<br/>EF Core DbContext · repositories<br/>Unit of Work · data seeder"]
    DB[("SQLite")]
    Shared["RentalStore.SharedKernel<br/>DTOs shared with the client"]

    Shop -- "HTTP / JSON" --> API
    API --> App
    Admin -- "in-process" --> App
    App --> Domain
    Infra -- implements --> Domain
    Infra --> DB
    Shop -. uses .-> Shared
    App -. uses .-> Shared
```

The dependencies point inward: `Domain` depends on nothing, `Application` only knows the domain and its contracts
(`IRepository<T>`, `IRentalStoreUnitOfWork`), and `Infrastructure` implements them with Entity Framework Core.
The admin panel calls the application services directly (Blazor Server runs on the server). The WebAssembly shop
runs in the browser, so it goes through the REST API and shares only the DTOs from `SharedKernel`.

### Domain model

```mermaid
erDiagram
    CATEGORY ||--o{ EQUIPMENT : contains
    EQUIPMENT ||--o{ RENTAL_DETAIL : "rented in"
    RENTAL ||--|{ RENTAL_DETAIL : has

    CATEGORY {
        int CategoryId
        string CategoryName
        string Description
        string ImageUrl
    }
    EQUIPMENT {
        int EquipmentId
        string Name
        string Brand
        string Model
        decimal PricePerDay
        int QuantityInStock
        Condition Condition
        bool Availability
    }
    RENTAL {
        int RentalId
        datetime RentalDate
        datetime ReturnDate
        RentalStatus Status
        string CustomerEmail
        decimal Total
    }
    RENTAL_DETAIL {
        int EquipmentId
        int Count
    }
```

### Project layout

```
RentalStore.Domain/          entities, repository interfaces, domain exceptions
RentalStore.Application/     services, AutoMapper profile, FluentValidation validators
RentalStore.Infrastructure/  EF Core DbContext, repositories, Unit of Work, DataSeeder
RentalStore.SharedKernel/    DTOs used by the API and the WebAssembly client
RentalStore.WebAPI/          REST API, exception middleware, NLog
RentalStore.BlazorServer/    admin panel
RentalStore.BlazorClientv2/  customer shop (Blazor WebAssembly, served by nginx in Docker)
```

## Tech stack

C# · .NET 8 · ASP.NET Core Web API · Blazor Server · Blazor WebAssembly · Entity Framework Core · SQLite ·
AutoMapper · FluentValidation · Radzen Blazor · Blazored.Toast · NLog · Swagger · Docker · nginx

## Screenshots

| | |
|---|---|
| ![Shop home page](docs/screenshots/shop-home.png) | ![Cart](docs/screenshots/shop-cart.png) |
| Shop: home page | Shop: cart with rental length and total |
| ![Admin: equipment](docs/screenshots/admin-equipment.png) | ![Admin: rentals](docs/screenshots/admin-rentals.png) |
| Admin: managing equipment | Admin: rentals |
| ![Admin: categories](docs/screenshots/admin-categories.png) | ![Swagger](docs/screenshots/api-swagger.png) |
| Admin: categories | REST API in Swagger |

## Running without Docker

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and a trusted dev certificate
(`dotnet dev-certs https --trust`). Start each app in its own terminal:

```bash
dotnet run --project RentalStore.WebAPI          # https://localhost:7025/swagger
dotnet run --project RentalStore.BlazorServer    # https://localhost:7269
dotnet run --project RentalStore.BlazorClientv2  # https://localhost:7267
```

Locally both server apps use `%APPDATA%/RentalStore.db`. Override it with `ConnectionStrings__RentalStore`.

## Known limitations

- There is no authentication: the admin panel is open to anyone who can reach it.
- Images uploaded in the admin panel are stored in its `wwwroot` and are lost when the container is recreated.
- AutoMapper 13 has published advisories (NU1903). Newer versions changed licence, so replacing it with manual mapping
  is the planned fix.

## Authors

Karina Krotkiewicz, Karol Kita, Konrad Folwarski, Mariusz Dyrla
