# Bokbibliotek

Bibliotekssystem: bläddra/sök böcker, låna och lämna tillbaka, se lånehistorik, topplista och rekommendationer.

## Projektstruktur

```
src/
  BookLibrary.Common/           IBusinessContext, IAuditableEntity
  BookLibrary.DataAccess/       EF Core-entiteter, DbContext, middlewares, repositories
  BookLibrary.Domain/           Affärslogik (BookCatalogService, LoanService)
  BookLibrary.Domain.Contracts/ DTO:er som exponeras av API:et
  BookLibrary.Api/              ASP.NET Core Web API
  BookLibrary.Database/         SQL-databasprojekt (dacpac)
frontend/                       Next.js-app (App Router, TypeScript)
```

## Förutsättningar

- .NET 9 SDK
- SQL Server LocalDB (`MSSQLLocalDB`-instansen, följer med Visual Studio/SQL Server Express LocalDB)
- `sqlpackage` som dotnet-verktyg: `dotnet tool install -g microsoft.sqlpackage`
- Node.js 20 LTS (eller senare) och npm

## Starta applikationen
Öppna powershell och kör start.ps1
Webben hittas på http://localhost:3000

