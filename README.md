# Accounting

Layered accounting web application built on ASP.NET Core with an Aurelia single-page front end.

Status: on hold.

## Architecture

The solution is split by responsibility, with contracts kept separate from implementations so each layer depends on interfaces rather than concrete types:

```
Domain/                 entities — invoices, transactions, commodities, warehouses, companies, persons
DAL.App.EF/             Entity Framework Core data access
DAL.Base.EF/            reusable repository and unit of work base
Contracts.DAL.*/        data access interfaces
BLL.App/                business logic
BLL.Base/               reusable business logic base
Contracts.BLL.*/        business logic interfaces
PublicApi.v1/           versioned public API
PublicApi.v1.DTO/       versioned API data transfer objects
Identity/               authentication and authorisation
WebApp/                 MVC web layer and API host
```

Repositories and services are resolved through factories over a unit of work, and DTOs are mapped per layer, so the API contract can be versioned independently of the domain model.

The Aurelia client lives in `MC/WebClient/`, using `aurelia-fetch-client` against the public API, with Materialize for UI and `aurelia-validation` for form validation.

## Stack

ASP.NET Core 2.2 (`netcoreapp2.2`), .NET Standard 2.0 class libraries, Entity Framework Core, MySQL, JWT authentication, Aurelia CLI, Materialize

## Configuration

`MC/Accounting/WebApp/appsettings.json` ships with placeholder values. Supply your own before running:

```json
"JWT": { "Key": "<jwt-signing-key>" },
"ConnectionStrings": {
  "MySqlConnection": "server=<host>;database=<database>;user=<user>;password=<password>"
}
```

## Running

```
cd MC/Accounting
dotnet run --project WebApp
```

```
cd MC/WebClient
npm install
au run --watch
```
