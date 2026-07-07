# School Integration API

.NET 8 service that ingests student data from external School Information
Systems and syncs it into an internal store.

Part 2 design doc: [`docs/payment-gateway-integration.md`](docs/payment-gateway-integration.md).

## Endpoint

`POST /student-imports` accepts a batch of students for a given school.

Behaviour:

- Upsert by `(SchoolId, ExternalId)`. Create if new, update if known.
- Duplicates inside the same batch are collapsed. Last occurrence wins.
- Bad records are logged and counted but do not stop the import. If any
  record fails the import ends as `CompletedWithErrors`.
- An `Import` audit row is written for every request (`Total`,
  `Successful`, `Failed`, `Status`, `ReceivedAt`).
- On completion a `StudentImportCompleted` event is published on an
  in-process channel. A hosted service consumes it and logs. Swapping
  the channel for a real broker later only requires a new
  `IEventPublisher` implementation.

## Layout

```
src/
  SchoolIntegration.Domain           entities, enums, domain event
  SchoolIntegration.Application      services and abstractions
  SchoolIntegration.Infrastructure   EF Core (SQLite), repos, event bus
  SchoolIntegration.Api              controllers, contracts, Program.cs
tests/
  SchoolIntegration.Tests            unit + integration tests
docs/
  payment-gateway-integration.md     part 2
```

Dependencies point inward: `Api -> Infrastructure -> Application -> Domain`.
Domain and Application have no framework references beyond
`Microsoft.Extensions.*` abstractions, so the core stays testable without
ASP.NET, EF Core or any specific message bus.

## Running

```
dotnet run --project src/SchoolIntegration.Api
```

Swagger is on `/swagger` in Development. `src/SchoolIntegration.Api/SchoolIntegration.Api.http`
has example requests.

Sample request:

```http
POST http://localhost:5175/student-imports
Content-Type: application/json

{
  "schoolId": "123",
  "students": [
    { "externalId": "S-1001", "firstName": "Ada",  "lastName": "Lovelace", "yearLevel": 10, "status": "Active" },
    { "externalId": "S-1002", "firstName": "Alan", "lastName": "Turing",   "yearLevel": 11, "status": "Active" }
  ]
}
```

Response:

```json
{
  "importId": "...",
  "total": 2,
  "success": 2,
  "failed": 0,
  "status": "Completed"
}
```

## Tests

```
dotnet test
```

Unit tests cover `StudentImportService` against in-memory fakes (create,
update, batch dedupe, continue on failure, event publication, empty and
missing school id).

Integration test boots the ASP.NET pipeline with `WebApplicationFactory`
and a SQLite `:memory:` connection so the real EF Core queries and the
real controller are exercised end to end.

## Notes on decisions

Plain application services, no MediatR or CQRS. The read model is the
write model, the flows are small, and adding a mediator here would be
ceremony without benefit.

SQLite instead of the EF Core InMemory provider. SQLite enforces unique
indexes, does real transactions and behaves like a real database. The
InMemory provider silently accepts things a real DB would reject.

`EnsureCreated` instead of migrations. Keeps the demo self-contained.
A real deployment would use `dotnet ef migrations` and run them at
startup or as a separate step.

In-process channel for events. The spec allowed anything from a queue to
an in-memory publisher. A `Channel<object>` gives a realistic producer/
consumer split and swaps out for a real broker behind the same
`IEventPublisher` interface.

Dedupe uses last-write-wins per `ExternalId`. Batches sometimes carry
corrections and the freshest record is more likely to be right.

Validation is deliberately narrow. Only records that would corrupt the
store are rejected (missing names, out of range year level). Everything
else is a soft failure and keeps the import going, which is what the
spec asked for.

## What I would add next

1. Async processing. Return `202 Accepted` with an import id, do the
   work on a background worker, expose `GET /student-imports/{id}` to
   poll status.
2. CSV upload adapter that parses into the same `StudentImportRequest`
   and calls the same service.
3. Real migrations instead of `EnsureCreated`.
4. Idempotency-Key header on the endpoint, stored with the `Import` row
   so retries from the SIS do not double-import.
5. Serilog with correlation ids per request.
6. Auth and per-school rate limiting.
