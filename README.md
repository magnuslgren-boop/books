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

## 1. Skapa och deploya databasen

```bash
cd src/BookLibrary.Database
dotnet build
sqlpackage /Action:Publish ^
  /SourceFile:"bin\Debug\net9.0\BookLibrary.Database.dacpac" ^
  /TargetServerName:"(localdb)\MSSQLLocalDB" ^
  /TargetDatabaseName:"BookLibrary"
```

Detta skapar databasen `BookLibrary` på LocalDB, skapar alla tabeller och kör post-deploy-skriptet som seedar genrer, exempelböcker och exemplar (StockItems).

Anslutningssträngen i `src/BookLibrary.Api/appsettings.json` pekar redan mot `(localdb)\MSSQLLocalDB` / databasen `BookLibrary`.

## 2. Starta backend

```bash
dotnet run --project src/BookLibrary.Api --urls http://localhost:5080
```

API:et nås på `http://localhost:5080`. Swagger UI finns på `http://localhost:5080/swagger` i utvecklingsläge.

Alla anrop (förutom `OPTIONS`-preflights) kräver headern `UserName` satt till en e-postadress – middleware skapar användaren automatiskt om den inte redan finns.

## 3. Starta frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend nås på `http://localhost:3000`. Den förväntar sig API:et på `http://localhost:5080` (kan ändras via miljövariabeln `NEXT_PUBLIC_API_BASE_URL`).

## Flöde

1. Öppna `http://localhost:3000` – du landar på inloggningssidan om ingen e-post är sparad.
2. Ange en e-postadress (sparas i `localStorage` och skickas som `UserName`-header på alla API-anrop).
3. Bläddra/sök böcker, låna, se dina lån, lämna tillbaka, kolla topplistan.

## Kända begränsningar / antaganden

- Lånetid är satt till 21 dagar (`LoanRepository.LoanPeriodDays`).
- `details`, `borrow` och `return` under `/books/{id}/...` använder olika typer av externa id:n: `borrow`/`details`/`related` tar bokens `ExternalId`, medan `return` tar den specifika kopians (`StockItem`) `ExternalId` – det är så frontend vet exakt vilket lån som ska avslutas.
- Vid hög samtidighet kan en låneförfrågan få ett konfliktfel (409) även om andra exemplar av samma bok är lediga, eftersom den första lediga kopian som hittas kan väljas av flera samtidiga förfrågningar innan någon hunnit spara. Det är RowVersion-baserad optimistisk concurrency som gör sitt jobb (databasen säger till), men ger ingen automatisk omförsök mot en annan ledig kopia.
