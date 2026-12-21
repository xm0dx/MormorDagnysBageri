# Mormor Dagnys bageri, inlämning 3

Avalonia-app som visar och ändrar bageriets leverantörer och råvaror.
Databasen ligger i PostgreSQL (Neon) och bygger vidare på designen från inlämning 1,
samma tabeller och kolumnnamn.

## Vad appen kan

- Lista leverantörer med adress och ort
- Lista råvaror med pris per kg och vilken leverantör som används
- Lägga till ny leverantör (postnummer skapas om det saknas)
- Lägga till ny råvara och välja leverantör i en lista
- Ändra pris och leverantör på en råvara direkt i listan
- Ta bort en leverantör, råvarorna blir kvar utan leverantör

## Projekt

- `Core` entiteter och gränssnitt för repositories
- `Infrastructure` EF Core, dbcontext med fluent api, repositories, migrering och testdata
- `Client` Avalonia-appen med viewmodels, vyer och dto:er

Vyerna visar bara dto:er, aldrig entiteter. Databasen nås genom ett generiskt
repository och ett specifikt repository per entitet.

## Köra

Anslutningssträngen ligger i user-secrets i Client-projektet under namnet `pgsql`.

```
cd Client
dotnet user-secrets set "ConnectionStrings:pgsql" "<anslutningssträng>"
dotnet run
```

Vid start körs migreringen och testdata läses in från json-filerna i
`Infrastructure/Data/TestData` om tabellerna är tomma.

## Migreringar

Körs från Client-mappen:

```
dotnet ef migrations add <Namn> -p ../Infrastructure -s .
dotnet ef database update -p ../Infrastructure -s .
```
