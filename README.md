# MechanicShop

A workshop management system designed to handle auto repair shop operations, including inventory control, work order processing, and real-time status tracking.

Built with .NET 10, Entity Framework Core, and Blazor WebAssembly.

## Architecture

This project is structured around Clean Architecture principles, ensuring separation of concerns and independent testability. 

Core patterns used:
- Domain-Driven Design (DDD): Domain entities encapsulate business invariants.
- CQRS: Implemented using MediatR to separate read and write operations.
- Result Pattern: Used across the Application layer for exceptionless flow control.
- Optimistic Concurrency: RowVersion implementation to prevent race conditions during inventory restocks.

## Tech Stack

- **Backend:** ASP.NET Core Web API (.NET 10)
- **Frontend:** Blazor WebAssembly
- **Data Access:** Entity Framework Core (SQL Server)
- **Caching:** HybridCache (Redis + In-Memory)
- **Real-time:** SignalR
- **Observability:** OpenTelemetry, Prometheus, Seq, Serilog

## Prerequisites

- .NET 10 SDK
- Docker Desktop

## Getting Started

You can run the entire infrastructure locally using Docker Compose.

1. Clone the repository:
```bash
git clone https://github.com/yourusername/MechanicShop.git
cd MechanicShop
```

2. Start the infrastructure (SQL Server, Redis, Seq, Prometheus):
```bash
docker-compose up -d
```

3. Run the API and Client projects, or use the provided solution file (`MechanicShop.slnx`).

### Default Ports
- API / Scalar Documentation: `https://localhost:5001/scalar`
- Blazor Client: `http://localhost:5200`
- Seq Logging Dashboard: `http://localhost:5341`

## Screenshots

<!-- Add your screenshots here. Example format: -->
<!-- ![Dashboard](/assets/dashboard.png) -->
<!-- ![Inventory](/assets/inventory.png) -->

## License

This project is licensed under the MIT License.