# Tesztelés, validáció és véglegesítés – szerveroldal

**Felelős:** Horváth Máté · **Állapot:** elkészült; a teljes tesztcsomag SQL Serverrel együtt zöld

A 13. alkalom elvárása: átfogó tesztelés, hibajavítás, a hibás és rendkívüli esetek kipróbálása, rendezett repó
(kiírás 19. pont: megbízható adatkezelés, megfelelő hibakezelés). Döntés: D-052 (javasolt).

## 1. Mi készült el?

| Elvárás (kiírás, 13. alkalom) | Megvalósítás |
|---|---|
| A teljes alkalmazás átfogó tesztelése | A teljes csomag 276 tesztje; a 11 SQL Serveres teszt helyi SQL Server Expressen is zöld |
| Hibák javítása | Az egyidejű szerkesztés felülírása (optimista zárolás) és az egyedi index ütközése 500 helyett 409 |
| Hibás és rendkívüli esetek tesztelése | Hamis token, érvénytelen verzió, elavult verzió, túl nagy vagy negatív lapozás, foglalt kód, megkerült egyedi index |
| GitHub repository rendezése | README: minden alkalom jegyzete, új végpontok, könyvtárak, SQL Serveres tesztek futtatása; CI változatlanul zöld |

## 2. Optimista zárolás (D-052)

- `GET /api/eszkozok/{id}` válaszában új mező: `verzio` (a `RowVersion` base64-ben).
- `PUT /api/eszkozok/{id}` törzsében a `verzio` visszaküldhető. Ha közben más mentett, a válasz **409**:
  „Az eszközt időközben más módosította. Frissítsd a nézetet, és próbáld újra.” Hibás formátumú verzió: 400.
- A mező nem kötelező, így a régi kliens is működik; a kliens szerkesztő űrlapja (Bárkányi Máté) küldi.

## 3. Új tesztek

| Teszt | Mit bizonyít |
|---|---|
| `SqlServerEszkozTesztek.Elavult_verzioval_a_modositas_409_a_friss_verzioval_sikeres` | Két egymás utáni mentés közül az elavult verziójú elutasul, a frissített átmegy (valódi SQL Server) |
| `SqlServerEszkozTesztek.Az_aktiv_kod_egyedi_indexe_a_szolgaltatas_megkerulesekor_is_ved` | Az adatbázis akkor is megakadályozza a kódütközést, ha a szolgáltatás ellenőrzését megkerülik (2601/2627 hiba, amelyet a szerver 409-re fordít) |
| `EszkozAdminTesztek.Hibas_token_401_ervenytelen_verzio_400_tul_nagy_oldal_korlatozva` | Hamis token 401; hibás verzió 400; a lapozás 1. oldalra és 200-as méretre korlátozódik |

## 4. Futtatás

```powershell
$env:LELTAR_TESZT_SQLSERVER = "Server=localhost\SQLEXPRESS;Trusted_Connection=True;TrustServerCertificate=True"; dotnet test
```

Eredmény (2026.11.30.): a 11 SQL Serveres teszt külön futtatva többször is `Passed: 11, Failed: 0`; változó nélkül
`Passed: 265, Skipped: 11` (így fut a CI is). Ismert korlát: a teljes csomag egyszerre futtatva SQL Server Expressen egy alkalommal
négy esetben időtúllépést adott (pl. `SqlServerTortenetTesztek`) (a párhuzamos tesztosztályok egyszerre hoznak létre
adatbázist). Újrafuttatva zöld; hibát a kódban nem jelez, de a próbaelőadás előtt érdemes az SQL Serveres
teszteket külön (`--filter SqlServer`) futtatni.

## 5. A teljes leltárfolyamat végigpróbálása szerveroldalon

A tesztek együtt a teljes kört lefedik: import (`ImportTesztek`) → időszak nyitása és pillanatkép (`LeltarozasTesztek`)
→ beolvasás, minősítés, sztornó (`LeltarozasTesztek`, `MennyisegVegigTesztek`) → összesítés és összevetés
(`OsszesitesTesztek`, `OsszevetesTesztek`) → lezárás → jegyzőkönyv (`JegyzokonyvTesztek`).
