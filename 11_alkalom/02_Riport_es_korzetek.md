# Excel riportok és leltárkörzet-kezelés

**Felelős:** Kiss Barnabás · **Állapot:** a szerveroldal és a tesztek elkészültek; a kliens gombja és űrlapja Bárkányi Mátéé

A 11. alkalom elvárásai közül az Excel riportok tartoznak hozzám (ütemterv: C – export). A kiírás 14. pontja
helyiségenkénti, felelős személyenkénti, típus és állapot szerinti listákat kér, „üzemszerűen használható” formában.
A leltár eltéréseinek exportja (hiányzó, többlet, más körzet) a 9. alkalom óta megvan (`tetelek.xlsx`, Horváth Máté).
Döntések: D-054, D-056 (javasolt).

## 1. Eszközriport

`GET /api/eszkozok/riport.xlsx?csoport=…` – bármely bejelentkezett felhasználó, a saját láthatósága szerint.

| Paraméter | Érték |
|---|---|
| `csoport` | `Helyiseg` (alapértelmezett), `Felelos`, `Tipus`, `Allapot`, `Korzet` |
| a többi | Az eszközlista összes szűrője: `kereses`, `leltarkorzetId`, `eszkozTipusId`, `eszkozAllapotId`, `helyisegId`, `felelosId`, `leltarIdoszakId`, `megszunt`, `kodTipusId`, `ertekTol/Ig`, `beszerzesTol/Ig` |

A munkafüzet két lapja:

| Lap | Tartalom |
|---|---|
| **Összesítés** | Csoportonként a tételek száma, a darabszám és az érték összege; *Összesen* sor képlettel |
| **Eszközök** | Csoport, azonosító, megnevezés, SAP szám, leltári szám, típus, körzet, állapot, helyiség, felelős, mennyiség, egység, érték, beszerzés; a csoportok első sora kiemelve |

Mindkét lap fejlécében a riport címe, a szűrés szöveges leírása, az eszközök száma és a készítés ideje áll. A fejléc
rögzített, az eszközlista autoszűrős, fekvő tájolással egy oldal szélességre nyomtatható. A kódok szövegként kerülnek
be, így a vezető nullák (pl. `024540`) megmaradnak. A csoport nélküli eszközök (nincs helye, felelőse vagy típusa)
„(nincs megadva)” néven a végére kerülnek. Állapot szerint az állapotok szokásos sorrendje érvényes, a többi csoport
magyar ábécérendben.

A szűrés és a láthatóság közös az eszközlistával (`EszkozSzolgaltatas.SzurtAsync`), így a riport mindig ugyanazt
mutatja, mint a képernyő. Egy riportban legfeljebb 50 000 eszköz lehet, különben 400 és „szűkítsd a szűrést”.

## 2. Leltárkörzetek kezelése (D-056)

A valódi forráslisták *Telephely* oszlopa körzetként kerül be, a körzetet tehát fel kell tudni venni. Eddig csak SQL-lel
lehetett.

| Metódus és útvonal | Leírás |
|---|---|
| `GET /api/leltarkorzetek/kezeles` | Minden körzet (az inaktívak is), az élő eszközök számával |
| `POST /api/leltarkorzetek` `{ "kod": "2610000000", "nev": "261-es telephely" }` | Új körzet |
| `PUT /api/leltarkorzetek/{id}` | Módosítás, inaktiválás |

A kód és a név írásmódtól függetlenül egyedi, és egyik sem egyezhet egy másik körzet kódjával vagy nevével, mert az
import mindkettő alapján keres. Inaktiválni csak akkor lehet, ha a körzetben nincs élő eszköz. Jogosultság: admin,
leltárfelelős. A meglévő `GET /api/leltarkorzetek` lista változatlan.

## 3. Tesztek

| Tesztosztály | Teszt | Mit ellenőriz |
|---|---|---|
| `EszkozRiportTesztek` | 6 | Helyiség szerinti riport összesítővel és listával; mind az öt csoportosítás; szűrés, láthatóság, hibás csoport 400, bejelentkezés nélkül 401 |
| `TorzsadatKezelesTesztek` | +2 | Körzet felvétele a telephely kódjával, ütközés kódra és névre, hiányos és túl hosszú kód; inaktiválás csak eszközök nélkül; leltározónak 403 |

## 4. Nyitott pontok

- **Kliens:** a riport letöltése az eszközlista szűrőivel és a körzetkezelő űrlap (Bárkányi Máté).
- **Oszlopválasztás:** a riport minden oszlopot tartalmaz; a kiírás szerinti oszlopválasztás a képernyőn megvan, az
  exportnál a leltárfelelős Excelben rejtheti el az oszlopokat.
