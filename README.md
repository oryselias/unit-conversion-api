# Unit Conversion API

A REST API for converting values between units of length, weight, and temperature. Built with ASP.NET Core and a small domain layer that keeps conversion logic separate from HTTP concerns.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

Verify your installation:

```bash
dotnet --version
```

## Run the API

From the repository root:

```bash
dotnet run --project src/UnitConversion.Api
```

In Development, Swagger UI is available at `http://localhost:5080/swagger`.

## Sample requests

Convert 12 meters to feet:

```bash
curl "http://localhost:5080/api/v1/conversions?from=m&to=ft&value=12"
```

List supported categories:

```bash
curl "http://localhost:5080/api/v1/categories"
```

List length units:

```bash
curl "http://localhost:5080/api/v1/units?category=length"
```

## Run tests

```bash
dotnet test
```

Build with warnings treated as errors (same as CI):

```bash
dotnet build -warnaserror
dotnet test --no-build
```

## Design decisions

**Layered architecture.** `UnitConversion.Core` holds domain types, the unit registry, and conversion logic. `UnitConversion.Api` is a thin HTTP layer with controllers and DTOs.

**Base-unit conversion formula.** Each unit defines a factor and offset relative to a category base unit (meter, kilogram, kelvin). Converting A→B goes through the base: `base = value × factor + offset`, then `result = (base − offset) / factor`. Temperature offsets live in the unit definitions so the same formula works for affine scales.

**In-memory registry.** Units are seeded in `InMemoryUnitRegistry` at startup. This keeps the assessment scope small; a production system might load definitions from a database or config file.

**Controllers over Minimal APIs.** Controllers give explicit routing, action methods, and straightforward integration testing with `WebApplicationFactory`.

**ProblemDetails for client errors.** Invalid units, cross-category conversions, and bad input return HTTP 400 with RFC 7807 problem details.

**Trade-offs.** No authentication, rate limiting, or persistence — appropriate for a focused conversion service. Adding new units requires a code change today; externalizing the registry would improve operability at the cost of complexity.
