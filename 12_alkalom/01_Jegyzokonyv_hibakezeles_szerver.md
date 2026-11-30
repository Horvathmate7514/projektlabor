# Leltárjegyzőkönyv és hibakezelés – szerveroldal

**Felelős:** Horváth Máté · **Állapot:** a jegyzőkönyv és a tesztje elkészült; a címkeív (Kiss Barnabás) és a kamerás
beolvasás (Bárkányi Máté) külön készül

A 12. alkalom elvárása: a vállalt kiegészítő funkció elkészül, és javul a hibakezelés (kiírás 17. és 19. pont).
A kiegészítő funkció B részének szerveroldali jegyzőkönyve az én részem (`03_alkalom/01_Kiegeszito_funkcio_javaslat.md`).
Döntés: D-050 (javasolt).

## 1. Leltárjegyzőkönyv

`GET /api/leltaridoszakok/{id}/jegyzokonyv.pdf`, jogosultság: admin, leltárfelelős.

| A javaslat szerint | Megvalósítás |
|---|---|
| Csak lezárt időszakról készül | Nyitott vagy tervezett időszakra 409 |
| Fejléc: időszak, résztvevők | Megnevezés, kezdet és vég, lezárás időpontja; a nem sztornózott leolvasások rögzítői |
| Összesítő | Körzetenként: elvárt, rendben, hiányzik, többlet, más körzetben, ide került, összesen sor |
| Eltéréslisták | Az összesítés eltérő tételei (D-036 szerinti állapottal és mennyiségi eltéréssel) |
| Aláírási helyek | Leltárfelelős, leltározó, szervezeti egység vezetője |
| Egyedi azonosító, generálási idő | `LJ-{időszak}-{időpont}-{véletlen}`; a fejlécben és minden oldal láblécében |
| A generálás naplózódik | Audit napló sor: `LeltarJegyzokonyv` / `GENERALAS`, az azonosítóval és az eltérések számával |

A PDF-et a QuestPDF könyvtár állítja elő (Community licenc, a szolgáltatás beállítja). Az adatokat ugyanaz a
számítás adja, mint a képernyőt és az Excel-exportot, így a három nem térhet el egymástól.

## 2. Hibakezelés

- Párhuzamos mentésnél az egyedi index ütközése (SQL Server 2601/2627) 409 és érthető magyar üzenet, nem 500.
- Az eddigi szabályok megmaradnak: üzleti hibák `UzletiHiba` → `ProblemDetails` (400/403/404/409), egyidejű
  módosítás 409, minden más 500 részletek nélkül (`UseExceptionHandler`).

## 3. Tesztek

`tests/Szerver.Tesztek/JegyzokonyvTesztek.cs`: nyitott időszakra 409, lezártra érvényes PDF (`%PDF` fejléc),
naplósor, leltározónak 403, nem létező időszakra 404.
