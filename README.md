# Mormor Dagnys bageri, inlämning 3

Avalonia-app som visar och ändrar bageriets leverantörer och råvaror.
Databasen ligger i PostgreSQL och bygger vidare på designen från inlämning 1.

## Projekt

- `Core` entiteter och gränssnitt
- `Infrastructure` EF Core, dbcontext och repositories
- `Client` Avalonia-appen, viewmodels och vyer

## Köra

Anslutningssträngen ligger i user-secrets i Client-projektet under namnet `pgsql`.

```
cd Client
dotnet run
```
