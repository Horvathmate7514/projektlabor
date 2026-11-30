# Eszközök felvitele, módosítása és összetett szűrés – szerveroldal

**Felelős:** Horváth Máté · **Állapot:** a szerveroldal és a tesztek elkészültek; a kliens űrlapja és az oszlopválasztás
(Bárkányi Máté), valamint a riport-exportok (Kiss Barnabás) külön készülnek

A 11. alkalom elvárása: a jogosult felhasználó új eszközt vehessen fel, a meglévők adatait módosíthassa, és
összetett keresésekkel, szűrésekkel dolgozhasson (kiírás 9. és 13. pont). Sémaváltozás és új migráció nem kellett.
Döntés: D-051 (javasolt).

## 1. Mi készült el?

| Elvárás (kiírás, 11. alkalom) | Megvalósítás |
|---|---|
| Új eszközök hozzáadása | `POST /api/eszkozok`: alapadatok és legalább egy kód; az eszköz aktív állapotban jön létre |
| Meglévő eszközök adatainak módosítása | `PUT /api/eszkozok/{id}`: alapadatok és kódlista; a kimaradt kód inaktív lesz, nem törlődik |
| Összetett keresések és szűrések | Új szűrők az eszközlistán: leltáridőszak, megszűnt/élő, kódtípus, értéksáv, beszerzési időszak |
| A megjelenítés fejlesztése | Szerveroldali rendezés hét mező szerint, növekvő vagy csökkenő irányban, lapozással |
| Követhetőség | A felvitelt és minden módosítást (régi és új érték) az audit napló rögzíti (D-046) |

## 2. Végpontok

| Metódus és útvonal | Jogosultság | Leírás |
|---|---|---|
| `POST /api/eszkozok` | admin, leltárfelelős | Felvitel; válasz 201, `Location` fejléc, az eszköz részletei |
| `PUT /api/eszkozok/{id}` | admin, leltárfelelős | Alapadatok és kódok módosítása; válasz az eszköz részletei |
| `GET /api/eszkozok?...` | bejelentkezett, látható körzetek | A korábbi szűrők mellett: `leltarIdoszakId`, `megszunt`, `kodTipusId`, `ertekTol`, `ertekIg`, `beszerzesTol`, `beszerzesIg`, `rendezes` (`megnevezes`, `korzet`, `tipus`, `allapot`, `ertek`, `beszerzes`, `id`), `csokkeno` |

A kérés törzse (`EszkozAdatok`):

```json
{
  "megnevezes": "Projektor",
  "leltarkorzetId": 1,
  "eszkozTipusId": 11,
  "elvartMennyiseg": 1,
  "mennyisegiEgyseg": "db",
  "ertek": 120000,
  "beszerzesDatuma": "2026-03-01",
  "megjegyzes": null,
  "kodok": [ { "kodTipusId": 1, "ertek": "SAP-9001" }, { "kodTipusId": 2, "ertek": "L-9001" } ]
}
```

Az állapot, a hely és a felelős **nem** ezen a végponton változik: ezeknek története van, ezért a 8. és a 10. alkalom
külön végpontjain módosulnak (indoklással, érvényességi időszakkal).

## 3. Ellenőrzések és hibák

| Eset | Válasz |
|---|---|
| Üres vagy 200 karakternél hosszabb megnevezés, 1-nél kisebb mennyiség, negatív érték | 400 |
| Nem létező vagy inaktív körzet, típus, kódtípus | 400 |
| Nincs kód, üres kód, ugyanaz a kód kétszer | 400 |
| A kód (kis- és nagybetűtől, szóköztől függetlenül) már egy másik eszköz aktív kódja | 409 |
| Ismeretlen rendezési mező | 400 |
| Nem létező eszköz módosítása | 404 |
| Leltározó vagy megtekintő próbál felvinni vagy módosítani | 403 |

## 4. Kódok kezelése módosításkor (D-051)

- A kódokat a kliens teljes listaként küldi. Ami a listában nincs, az **inaktív** lesz: a beolvasás már nem
  ismeri fel, de a régi leolvasások hivatkozása és a történet megmarad.
- Egy korábban inaktivált kód újra felvéve újraaktiválódik, nem keletkezik másik sor.
- Az aktív kódok egyediségét az adatbázis szűrt egyedi indexe is őrzi. Párhuzamos mentéskor az ütközés 409-et
  ad, nem 500-at (12. alkalom, hibakezelés).

## 5. Tesztek

`tests/Szerver.Tesztek/EszkozAdminTesztek.cs` (9 eset): felvitel és azonnali kereshetőség kóddal, hibás adat és
foglalt kód, jogosultság, módosítás a kódok inaktiválásával és naplózással, nem létező eszköz, összetett szűrés
és rendezés. A teljes csomag: 264 sikeres, 9 kihagyott (SQL Serveres) teszt.

## 6. Nyitott pontok

- Optimista zárolás a módosításnál: a 13. alkalomra elkészült (`verzio` mező, ütközéskor 409, D-052).
- Az oszlopválasztás a kliens dolga: a lista minden oszlopot visszaad.
