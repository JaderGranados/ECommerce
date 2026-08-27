# ECommerce

ECommerce is a .NET-based e-commerce order management API built with a clean architecture approach. The solution focuses on the order lifecycle: creating an order, adding items, setting the shipping address, submitting, paying, and shipping the order.

## Overview

The project is organized into four main application layers:

- API layer: ASP.NET Core controllers, OpenAPI, Swagger, and endpoint exposure
- Application layer: CQRS commands/queries, validation, MediatR, domain event dispatching
- Domain layer: order aggregate, value objects, domain rules, and business events
- Infrastructure layer: EF Core persistence, repository implementations, and outbox processing

This structure keeps business rules in the domain, orchestration and validation in the application layer, and infrastructure concerns separated from the core logic.

## Tech Stack

- ASP.NET Core
- .NET 10
- MediatR
- FluentValidation
- EF Core InMemory
- Swagger / OpenAPI
- Clean Architecture / Domain-Driven Design patterns

## Solution Structure

```text
ECommerce/
├── src/
│   ├── ECommerce.Api/
│   │   ├── Controllers/
│   │   ├── Background/
│   │   └── Infrastructure/
│   ├── ECommerce.Application/
│   │   ├── Common/
│   │   ├── Events/
│   │   └── Orders/
│   ├── ECommerce.Domain/
│   │   ├── Common/
│   │   └── Orders/
│   └── ECommerce.Infrastructure/
│       ├── Persistence/
│       └── ...
├── test/
│   ├── ECommerce.Application.Tests/
│   ├── ECommerce.Architecture.Tests/
│   ├── ECommerce.Domain.Tests/
│   └── ECommerce.Infrastructure.Tests/
├── ECommerce.slnx
├── README.md
└── ...
```

## Business Domain

The domain model centers on the `Order` aggregate. Orders can move through lifecycle states including draft, pending payment, paid, shipped, delivered, cancelled, and more. Some core rules are enforced at the domain level, such as:

- An order cannot be modified once it is no longer in draft status
- A draft order cannot be submitted without items or a shipping address
- A pending payment order cannot be paid twice
- A paid order can be shipped
- Shipping address changes are restricted once the order leaves the draft state

## API Features

The API exposes endpoints for managing orders:

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | /api/orders | Create a new order |
| GET | /api/orders/{orderId} | Get order details |
| POST | /api/orders/{orderId}/submit | Submit an order for payment |
| POST | /api/orders/{orderId}/pay | Mark an order as paid |
| POST | /api/orders/{orderId}/ship | Mark an order as shipped |
| PUT | /api/orders/{orderId}/shipping-address | Update the shipping address |
| POST | /api/orders/{orderId}/items | Add an item to the order |

## Project Configuration

The API registers the application and infrastructure layers at startup:

- `AddApplication()` registers MediatR, validators, and pipeline behaviors
- `AddInfrastructure()` registers the in-memory EF Core database, unit of work, order repository, and outbox processor
- `OutboxBackgroundService` runs in the background to process outbox events

## Running the Project

### Restore dependencies

```bash
dotnet restore
```

### Run the API

```bash
dotnet run --project src/ECommerce.Api
```

When running in development, the app exposes Swagger/OpenAPI for testing the endpoints.

### Run tests

```bash
dotnet test
```

## Testing

The solution includes architecture, domain, application, and infrastructure tests to validate:

- domain logic
- application behavior
- repository or infrastructure integration
- architectural constraints across layers

## Notes

This repository is a good example of a modular, testable backend built around domain-driven design principles and CQRS with MediatR. It is especially useful as a base for extending order workflow logic, payment integrations, persistence strategies, and event-driven processing.
