# E-Commerce

A REST API for an online store: manage categories and products, keep a per-user cart, and turn that cart into an order with stock checks and an email confirmation.

## Features

**Catalog**
- Categories: create, update, list and get by id, with a unique-name check
- Products: create, update, toggle active, get by id, and list with a search over name and description
- Only active products are returned by the product listing

**Cart**
- Add an item to the signed-in member's cart, with a stock check against the requested quantity
- Update the quantity of an item, list cart items, and get a single item by id

**Orders**
- Create an order from the member's cart in one transaction: validate stock, build order items with unit price and subtotal, sum the total, decrement stock and clear the cart
- List orders, get an order by id, and get the orders of the signed-in user
- Update an order's status
- Send an HTML order confirmation email after the order is committed

**Accounts and access**
- ASP.NET Core Identity with email confirmation, confirmation email resend and registration
- JWT access tokens with a refresh token and a revoke endpoint
- Permission-based authorization through a custom policy provider and a `HasPermission` attribute, plus member role checks on cart and order creation

**Platform**
- API versioning with the `x-api-version` header
- FluentValidation validators on the request contracts
- `Result` / `Result<T>` outcomes mapped to ProblemDetails responses
- OpenAPI document with the Scalar UI

## Tech Stack

- .NET 10, ASP.NET Core Web API
- Entity Framework Core 10 with SQL Server (code-first, migrations in the repository)
- ASP.NET Core Identity for users and roles
- JWT bearer authentication
- FluentValidation for request validation, Mapster for object mapping
- MailKit for SMTP email
- Asp.Versioning for API versioning
- OpenAPI with the Scalar UI

## Architecture

The project is a layered monolith with an explicit repository layer. Controllers call services, services apply the business rules and delegate data access to repositories, and the repositories own the EF Core `ApplicationDbContext`. Outcomes travel as `Result` / `Result<T>` values, with error definitions in `Errors/` mapped to ProblemDetails responses. Requests and responses are records in `Contracts/` with FluentValidation validators, and Mapster configurations convert between entities and contracts. Order creation is the one place where the service opens a database transaction, because stock, order items, the order total and the cart all change together.

```
Controllers/         API endpoints
Services/            Business logic, order transaction, email sending
Repository/          Repository interfaces and implementations over EF Core
Entities/            Category, Product, CartItem, Order, OrderItem, User
Contracts/           Request/response records and validators
Persistence/         DbContext and entity configurations
Migrations/          EF Core migrations, including Identity seeding
Authentication/      JWT provider and options, permission policy provider, handler, attribute
Errors/              Error definitions
Settings/            Mail settings
Templates/           HTML email templates
```

## Getting Started

Prerequisites: the .NET 10 SDK, a SQL Server instance, and the EF Core CLI tool (`dotnet tool install --global dotnet-ef`).

1. Set the connection string in `appsettings.json` (see Configuration below).
2. Apply the migrations, which also create the Identity tables and seed the default roles: `dotnet ef database update`.
3. Run the API with `dotnet run`. The HTTP profile listens on `http://localhost:5277`, the HTTPS profile on `https://localhost:7098`.
4. In Development the OpenAPI document is served at `/openapi/v1.json` and the Scalar UI at `/scalar/v1`.

## Configuration

| Key | What to set |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | SQL Server connection string for the application database |
| `Jwt:Key` | Signing key for access tokens, long enough for HMAC-SHA256 |
| `Jwt:Issuer` / `Jwt:Audience` | Token issuer and audience, which the client must validate against |
| `Jwt:ExpiryMinutes` | Access token lifetime in minutes |
| `MailSettings:Mail` / `MailSettings:DisplayName` | Sender address and display name |
| `MailSettings:Password` | SMTP password or app password |
| `MailSettings:Host` / `MailSettings:Port` | SMTP host and port |

The JWT key and the mail password are empty in the committed `appsettings.json`. Supply them through user secrets or environment variables. The mail sender is a personal mailbox in the committed file, so point `MailSettings:Mail` at your own address.

## API Overview

| Group | Endpoints |
| --- | --- |
| Authentication | Login, refresh token, revoke refresh token, register, confirm email, resend confirmation email |
| Categories | `GET /Categories`, `GET /Categories/{id}`, `POST /Categories`, `PUT /Categories/{id}` |
| Products | `GET /Products?search=`, `GET /Products/{id}`, `POST /Products`, `PUT /Products/{id}`, `PUT /Products/{id}/toggle_status` |
| Cart | `GET /CartItem`, `GET /CartItem/{id}`, `POST /CartItem`, `PUT /CartItem/{id}` |
| Orders | `GET /Order`, `GET /Order/{id}`, `GET /Order/UserId`, `POST /Order` (checkout from the cart), `PUT /Order/{id}` (status) |

Cart and order creation require a signed-in member; product and category writes require the matching permissions.

## Notes

No payment gateway is integrated: an order is created with a pending status and its status is changed through the API. There is no storefront in this repository, and the API is meant to be consumed by a separate client.
