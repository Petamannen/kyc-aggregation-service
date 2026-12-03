# KYC Aggregation Service

A small ASP.NET Core API using EF Core and a persistent SQLite database.

## Run locally

Requires the .NET 10 SDK.

```sh
dotnet restore
dotnet test
dotnet run --project src/Kyc.Api -- --urls http://localhost:5000
```

Send GET /kyc-data/{ssn} using a supplied test identifier. The first successful request fetches personal, contact and KYC data and stores the aggregate in kyc.db. Later requests use SQLite, including after restart when run from the same directory. Delete the database to reset the local test cache.

## API behavior

- 200: aggregated customer data, with snake_case JSON properties.
- 404: personal details not found.
- 500: other upstream errors (including 400, exhausted 429, server errors and timeouts), malformed payloads or persistence failures, matching the specified public error contract.
- Missing contact or KYC records (404) are treated as optional; missing values are null.
- Preferred contact entries take precedence, otherwise the first entry is used. Address comes from personal details. Tax country is taken only from tax_country; invalid or missing annual income becomes null.
- A 429 is retried once, honoring Retry-After up to 60 seconds; longer waits fail rather than retry early.
- Concurrent initial requests can duplicate upstream calls; the database key prevents duplicate persisted customers.

The upstream URL and SQLite connection string are configurable in appsettings.json. GitHub Actions builds and runs mapper unit tests. No live customer API calls are made by unit tests.

This is a local coding exercise, not a production deployment. Do not expose it publicly with real customer data. Database files are excluded from Git. Production use would require authentication, authorization, retention policies, encryption, migrations and operational controls.
