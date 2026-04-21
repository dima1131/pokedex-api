# Pokedex API

A REST API that serves Pokémon information, with a twist: a second endpoint returns the Pokédex description translated into Yoda-speak or Shakespearean English.

## How to run

### Prerequisites

Either **.NET 10 SDK** or **Docker** — nothing else required.

### Run locally

```bash
dotnet run --project src/Pokedex.Api
# API is available at http://localhost:5000
```

### Run with Docker

```bash
docker build -t pokedex .
docker run -p 5000:8080 pokedex
```

### Run tests

```bash
dotnet test
```

## Endpoints

### Basic Pokémon information

```
GET /pokemon/{name}
```

```bash
curl http://localhost:5000/pokemon/mewtwo
```

```json
{
  "name": "mewtwo",
  "description": "It was created by a scientist after years of horrific gene splicing and DNA engineering experiments.",
  "habitat": "rare",
  "isLegendary": true
}
```

### Translated Pokémon description

```
GET /pokemon/translated/{name}
```

Translation rules:
- **Yoda** — if the Pokémon's habitat is `cave` or it is legendary
- **Shakespeare** — for all other Pokémon
- **Fallback** — if the translation API is unavailable (rate limit, timeout, or any error), the standard description is returned without failing

```bash
curl http://localhost:5000/pokemon/translated/mewtwo
# → Yoda translation (legendary)

curl http://localhost:5000/pokemon/translated/diglett
# → Yoda translation (cave habitat)

curl http://localhost:5000/pokemon/translated/pikachu
# → Shakespeare translation
```

## Architecture

```
HTTP Request
     │
     ▼
PokemonEndpoints          (src/Pokedex.Api)
     │
     ▼
PokemonService            (src/Pokedex.Core)
     │
     ├──► IPokemonSource  ──► PokeApiClient        (src/Pokedex.Infrastructure)
     │                        calls pokemon-species/{name}
     │
     └──► ITranslator     ──► FunTranslationsClient (src/Pokedex.Infrastructure)
                              POST translate/{yoda|shakespeare}.json
```

**Three projects, not one** — not because the task demands it, but to demonstrate that the translation rule (`TranslationPolicy`) and the fallback logic (`PokemonService`) are pure domain/application concerns, completely decoupled from HTTP client details. Swapping `PokeApiClient` for a DB-backed implementation requires zero changes to `PokemonService`. This made the tests straightforward to write without any mocking framework.

## Design decisions

| Decision | Choice | Rationale |
|---|---|---|
| Framework | .NET 10 Minimal API | Two endpoints — no justification for MediatR or full MVC |
| HTTP clients | `IHttpClientFactory` typed clients | Idiomatic .NET, testable via `HttpMessageHandler` replacement |
| Resilience | `try/catch` + timeout + explicit fallback | Sufficient here; see production notes for Polly |
| JSON naming | `camelCase` (default STJ) | More conventional than the `snake_case` shown in the spec |
| `habitat: null` | Treated as Shakespeare | Neither `cave` nor legendary — documented edge case |
| Logging | Built-in `ILogger` | No external dependency needed at this scale |
| FunTranslations URL | Configurable via `appsettings.json` | The PDF references a community mirror (`funtranslations.mercxry.me`) not the official domain; keeping it as a config value makes it easy to swap |

## Production considerations

Things I'd add or change before shipping this to production:

### Caching

Pokémon data is immutable — a Pokémon's species entry will never change. Every call to `/pokemon/{name}` currently hits PokéAPI unnecessarily.

In production: `IMemoryCache` with a long TTL (hours/days) for local single-instance, or Redis for distributed deployments. Translated descriptions could also be cached since the same input text always yields the same output.

### Resilience

The FunTranslations client already falls back silently on any failure. In production I'd add:

- **Retry with exponential backoff and jitter** via `Polly.AddStandardResilienceHandler()` — handles transient network errors without hammering a rate-limited API
- **Circuit breaker** — after N consecutive 429s, open the circuit for a configurable window and skip translation calls entirely
- **Per-request timeouts** — currently the `HttpClient.Timeout` is set to 3 s on FunTranslations; Polly's `TimeoutPolicy` gives finer control

### Observability

- **Structured logging** with a correlation ID per request (via `ILogger` + a middleware that sets `Activity.Current.TraceId`)
- **Metrics** — request duration histograms per endpoint, translation success/fallback counters, exposed via OpenTelemetry + Prometheus
- **Distributed tracing** — `AddOpenTelemetry()` with `HttpClient` instrumentation; helpful for pinpointing which external API is the bottleneck

### Security

- **HTTPS only** — redirect or reject HTTP in production
- **Rate limiting** — protect own endpoints with `RateLimiter` middleware to prevent abuse
- **Input sanitisation** — Pokémon names passed to external URLs should be validated (lowercase, alphanumeric + hyphen only) before being used in path segments
- **Security headers** — `Content-Security-Policy`, `X-Content-Type-Options` via middleware

### API versioning

Route the endpoints under `/v1/pokemon/...` from day one to preserve the ability to introduce breaking changes later.

### Health probes

Separate `/healthz/live` (process is alive) and `/healthz/ready` (dependencies reachable) probes for Kubernetes or any load balancer.

### CI/CD

A GitHub Actions workflow would run `dotnet test` on every PR and build + push the Docker image to a registry on merge to `main`.

## What I would do differently in production

- **MediatR/CQRS**: unnecessary for two thin endpoints; would add indirection without value at this scale
- **Polly**: deliberately omitted from code (it would be the right choice in a real service); noted above
- **Authentication**: the spec doesn't require it, but any public API at TrueLayer would sit behind an auth layer
- **API versioning prefix**: omitted to keep the example URLs matching the spec exactly
