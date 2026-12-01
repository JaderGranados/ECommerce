# ECommerce

An e-commerce order management REST API built with ASP.NET Core and organized with Clean Architecture and Domain-Driven Design. It models the order lifecycle: creating an order, adding items, setting the shipping address, submitting, paying, and shipping it.

Domain events raised by the `Order` aggregate are stored in an outbox table and processed by a background service, with retry scheduling for failed messages. Persistence uses the EF Core in-memory provider, so the project runs without any external database.

## Tech Stack

- C# / .NET 10, ASP.NET Core (controllers)
- MediatR (CQRS commands and queries)
- FluentValidation
- Entity Framework Core (InMemory provider)
- OpenAPI and Swagger UI (Swashbuckle)
- xUnit for tests

## Project Structure

```text
ECommerce.slnx
src/
  ECommerce.Api/             Controllers, request contracts, exception handling, outbox background service
  ECommerce.Application/     Commands, queries, validators, MediatR behaviors, domain event dispatching
  ECommerce.Domain/          Order aggregate, value objects (Money, Address), domain events and exceptions
  ECommerce.Infrastructure/  EF Core DbContext, repositories, outbox persistence and processing
test/
  ECommerce.Domain.Tests/
  ECommerce.Application.Tests/
  ECommerce.Infrastructure.Tests/
  ECommerce.Architecture.Tests/   Layer dependency rules
```

## API Endpoints

Defined in `OrdersController`:

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/api/orders` | Create an order |
| GET | `/api/orders/{orderId}` | Get order details |
| POST | `/api/orders/{orderId}/items` | Add an item |
| PUT | `/api/orders/{orderId}/shipping-address` | Set the shipping address |
| POST | `/api/orders/{orderId}/submit` | Submit the order |
| POST | `/api/orders/{orderId}/pay` | Mark the order as paid |
| POST | `/api/orders/{orderId}/ship` | Mark the order as shipped |

Business rules live in the domain layer, for example an order cannot be submitted without items or a shipping address, and cannot be modified once it leaves the draft state.

## Getting Started

Requirements: the .NET 10 SDK.

```bash
dotnet restore
dotnet run --project src/ECommerce.Api
```

In the Development environment the app serves Swagger UI and the OpenAPI document. The default launch profile listens on `http://localhost:5049` (and `https://localhost:7166`). Sample requests are available in `src/ECommerce.Api/ECommerce.Api.http`.

Because the database is in-memory, data is lost when the app stops.

## Running Tests

```bash
dotnet test
```
