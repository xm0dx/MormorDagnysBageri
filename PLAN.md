# Plan för inlämning 3

Avalonia-app mot PostgreSQL (Neon) som fortsätter på databasen från inlämning 1,
Mormor Dagnys bageri. Siktar på G.

## Krav från uppgiften

- [x] Lista leverantörer
- [x] Lista råvaror med vilken leverantör som används
- [x] Lägga till ny leverantör
- [x] Lägga till ny råvara med leverantör
- [x] Uppdatera pris på en råvara
- [x] Uppdatera leverantör på en råvara
- [x] Ta bort leverantör, råvarans leverantör blir NULL
- [x] Repository-mönstret
- [x] Bara DTO:er i vyerna, inga entiteter
- [x] Clean code

## Steg

Utseendet (stilar, meny, startsida) är återanvänt från RunStore-övningen.

1. [x] Lösning med tre projekt: Core (entiteter, gränssnitt), Infrastructure (EF Core, repositories), Client (Avalonia)
2. [x] Entiteter: PostalCode, Supplier, Ingredient
3. [x] DbContext med fluent api, samma tabell- och kolumnnamn som i inlämning 1
4. [x] Generiskt repository
5. [x] Första migreringen och databasen mormordagnysdb på Neon
6. [x] Testdata i json som läses in vid start
7. [x] Vy: lista leverantörer
8. [x] Vy: lista råvaror med leverantör
9. [x] Formulär: ny leverantör
10. [x] Formulär: ny råvara
11. [x] Formulär: uppdatera råvara (pris och leverantör), ändras direkt i listan
12. [x] Ta bort leverantör, knapp på varje rad i listan
13. [x] README och städning

## Ändring mot inlämning 1

`ingredients.supplier_id` får vara NULL och har `ON DELETE SET NULL`,
annars går det inte att ta bort en leverantör som har råvaror.
Tabellerna för produkter, recept och inköp behövs inte i appen och tas med senare om tid finns.

## Repository

Det generiska repositoryt räcker för att lägga till, ändra och ta bort.
För listorna behövs include (orten på leverantören, leverantören på råvaran),
så de har ett eget repository som ärver det generiska och lägger till en listmetod.
