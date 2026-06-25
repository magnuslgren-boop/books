$root = $PSScriptRoot

if (-not (Get-Command sqlpackage -ErrorAction SilentlyContinue)) {
    Write-Host "==> Installerar sqlpackage..." -ForegroundColor Cyan
    dotnet tool install -g microsoft.sqlpackage
    if ($LASTEXITCODE -ne 0) { Write-Error "Kunde inte installera sqlpackage"; exit 1 }
}

Write-Host "==> Bygger dacpac..." -ForegroundColor Cyan
dotnet build "$root\src\BookLibrary.Database" --nologo -v q
if ($LASTEXITCODE -ne 0) { Write-Error "Bygg misslyckades"; exit 1 }

Write-Host "==> Deployer databas..." -ForegroundColor Cyan
sqlpackage /Action:Publish `
  /SourceFile:"$root\src\BookLibrary.Database\bin\Debug\net9.0\BookLibrary.Database.dacpac" `
  /TargetServerName:"(localdb)\MSSQLLocalDB" `
  /TargetDatabaseName:"BookLibrary"
if ($LASTEXITCODE -ne 0) { Write-Error "Databasdeployment misslyckades"; exit 1 }

Write-Host "==> Startar backend..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "dotnet run --project '$root\src\BookLibrary.Api' --urls http://localhost:5080"

Write-Host "==> Startar frontend..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root\frontend'; npm install; npm run dev"

Write-Host ""
Write-Host "Klart! Apparna startar i separata fonster." -ForegroundColor Green
Write-Host "  Backend:  http://localhost:5080/swagger"
Write-Host "  Frontend: http://localhost:3000"
