# Mobility Intel Engine

Back end of the Mobility Intel platform: a set of **C# / .NET Core 3.1** services that expose REST APIs to the web and mobile apps and run the background jobs that collect and calculate market data.

> This repository was imported from Azure DevOps with its **full commit history** (915 commits). Credentials that were committed originally have been redacted (`REDACTED`), so you must supply your own configuration to run it.

## What is in here

| Project (`src/`) | Purpose |
|---|---|
| `Api` | Main REST API used by the apps: users, brands, categories, products, specifications, editions, pricing, posts, comments, reactions, tags, topics, following, reports and more. Swagger UI included. |
| `AdminApi` | Separate API for administration and back-office operations. |
| `DataCollectorAgent` | Background service that collects and imports data. |
| `DataCalculatorAgent` | Background service that calculates daily / hourly / monthly aggregates. |
| `Service`, `Service.Contracts`, `Service.DataAccess`, `Service.Authentication` | Business logic, contracts, data access (Entity Framework Core) and JWT authentication. |
| `API.Models`, `Shared.Core`, `Shared.Core.IOC` | Shared models, utilities and dependency-injection setup. |
| `Tests/Calculator.Tests` | Tests for the calculation scenarios. |
| `Tools` | Seed generator and CSV seed data. |
| `Queries/` and root `*.sql` | Reporting and maintenance SQL (hourly / daily / monthly spec and brand reports, purge, schema helpers). |

## Tech stack

- C#, ASP.NET Core 3.x, Entity Framework Core, AutoMapper
- JWT authentication, Swagger / OpenAPI (Swashbuckle)
- Refit and Polly for typed, resilient HTTP clients
- NLog with AWS CloudWatch logging, AWS Elastic Beanstalk deployment settings, Docker files for the agents
- Twilio for SMS / verification, Selenium and ImageSharp in the tooling

## Running locally

1. Install the .NET Core 3.1 SDK and a database server.
2. Open `MIE.sln` in Visual Studio (or use `dotnet`).
3. Fill in `src/Api/appsettings.json` (and the same file in `AdminApi` and the agents): the database connection string, SMTP settings and Twilio settings are placeholders.
4. Run the `Api` project and open `/swagger`.

```bash
dotnet build MIE.sln
dotnet run --project src/Api
```

## Contributions

I am the author of roughly 415 of the 915 commits in this history; see `git log` for details.
