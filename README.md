# Fault-Tolerant Event Processing System

A backend system built in C#/.NET that ingests, validates, and processes streaming event data with fault tolerance, structured error handling, and full observability.

## Architecture

```
EventProcessor.Core           → Domain models and interfaces
EventProcessor.Infrastructure → Validation, PostgreSQL persistence, retry logic, Serilog logging
EventProcessor.API            → REST API (ingest, processed, failed endpoints)
EventProcessor.Simulator      → Console app that sends valid + intentionally malformed events
```

## Features

- **Validation pipeline** — detects missing fields, invalid types, negative amounts, and future timestamps
- **Duplicate detection** — rejects events with already-processed IDs
- **Retry mechanism** — exponential backoff up to 3 attempts on processing failures
- **Error queue** — failed events stored with failure reason and retry count for analysis
- **Structured logging** — Serilog logs to console and rolling file (logs/)
- **REST API** — endpoints to ingest events and query processed/failed records
- **Swagger UI** — available at `/swagger` in development

## Getting Started

### Prerequisites
- .NET 8 SDK
- Docker + Docker Compose

### Run with Docker

```bash
docker-compose up --build
```

API will be available at `http://localhost:5000`
Swagger UI at `http://localhost:5000/swagger`

### Run locally

1. Start PostgreSQL:
```bash
docker-compose up postgres
```

2. Run the API:
```bash
cd src/EventProcessor.API
dotnet run
```

3. Run the simulator (in a separate terminal):
```bash
cd src/EventProcessor.Simulator
dotnet run
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/events/ingest` | Submit an event for processing |
| GET | `/api/events/processed` | Retrieve all successfully processed events |
| GET | `/api/events/failed` | Retrieve all failed events with reasons and retry counts |

## Example Event Payload

```json
{
  "eventId": "EVT-0001",
  "eventType": "transaction",
  "source": "service-a",
  "amount": 249.99,
  "timestamp": "2025-07-15T12:00:00Z",
  "payload": "optional metadata"
}
```

Valid `eventType` values: `transaction`, `sensor_reading`, `log_entry`

## Simulator

The simulator sends 20 events, intentionally injecting faults at specific intervals:
- Event 3: Missing EventId
- Event 6: Invalid EventType
- Event 9: Negative Amount
- Event 12: Missing Source
- Event 15: Duplicate of Event 1

All other events are valid and should appear in `/api/events/processed`.

## Tech Stack

- **C# / .NET 8** — API and processing logic
- **PostgreSQL** — persistent storage for processed and failed events
- **Dapper** — lightweight ORM for database access
- **Serilog** — structured logging to console and file
- **Docker** — containerized deployment
