# A valódi forráslisták importja és a tesztelés összefoglalása

**Felelős:** Kiss Barnabás · **Állapot:** elkészült; a teljes tesztcsomag SQL Serverrel együtt zöld

A 13. alkalom elvárása az átfogó tesztelés, a tesztesetek dokumentálása és a hibák javítása (ütemterv: C – teszt).
Ehhez jött az oktatótól kapott két valódi forráslista, amelyhez az importot igazítani kellett. Döntés: D-053.

## 1. A két lista

| | `261 lista_20260909 (1).XLSX` | `262 lista_20260909.XLSX` |
|---|---|---|
| Sorok a munkalapon | 2153 | 4325 |
| Tétel (eszköz + alszám) | 1089 | 2531 |
| Részösszeg- és végösszegsor | 1064 | 1794 |
| Alszámos tétel | 27 | 740 |
| Telephely (körzet) | 2610000000 | 2620000000 |

Oszlopok: *Eszköz, Alszám, Leltárszám, Eredeti eszköz, Adóhivatal, Aktiválás dátuma, Eszköz megnevezése, Besz.ért.,
Kum. ÉCS, K.sz.ért, Pénznem, Telephely, Gyártási szám, Mennyiség, Eredeti besz. érték, Er.eszk.növek.dát.*

## 2. Mit kellett változtatni az importon?

| Jelenség a listában | Korábban | Most |
|---|---|---|
| Más fejlécnevek | A kötelező oszlopok hiányoztak, az import el sem indult | *Eszköz*, *Alszám*, *Leltárszám*, *Eredeti eszköz*, *Besz.ért.*, *Telephely* automatikusan felismerve |
| Minden eszköz után részösszeg-sor ugyanazzal az eszközszámmal | Minden sor ütköző kódként hibás lett | Az összegsor kimarad, a számát az eredmény (`kihagyottOsszegsorok`) mutatja |
| Egy eszközszám több alszámmal | Ütközés | Külön eszköz `3027093-0001` SAP számmal, a 0-s alszám kiegészítőjeként |
| A leltárszám gyakran azonos a SAP számmal | Figyelmeztetés minden ilyen sorra | Csendben egyszer kerül be |
| Az „Eredeti eszköz” több tételnél ugyanaz | Mindkét sor hibás | Figyelmeztetés, a kód kimarad, a sor bekerül |
| Egy sor SAP száma egy másik sor „Eredeti eszköz” értéke | A SAP számú sor is hibás lett | Csak a lágy kód (leltári szám 2) esik ki |
| „-” és „?” a gyártási számban | Kódként próbált bekerülni | Nem kód |

A *Telephely* körzetként kerül be; a két körzetet előbb fel kell venni (`POST /api/leltarkorzetek`, D-056). Az
ismeretlen oszlopokat (*Pénznem*, *Kum. ÉCS* stb.) az eredmény felsorolja.

## 3. Eredmény

| Lépés | Új | Hibás | Figyelmeztetés |
|---|---|---|---|
| 261-es lista | 1089 | 0 | 909 (ismétlődő gyártási szám és régi eszközszám, 1 hiányzó főeszköz) |
| 262-es lista utána | 2526 | 5 | 862 |
| A 261-es lista újra | 0 (1089 változatlan) | 0 | 908 |

**Az 5 hibás sor valódi adathiba:** ugyanaz a leltárszám (pl. `017602`) a két listában két különböző SAP-eszközön
szerepel. Az import nem dönt helyettünk: a sor kimarad, a hiba a naplóba és a letölthető hibalistába kerül. Ezt az
oktatóval vagy a gazdasági osztállyal érdemes tisztázni.

Az import kézi oszlop-hozzárendelés nélkül, egy lépésben fut. 5 alszámos tételnél a főeszköz nincs a listában
(pl. `104850`, `3018836`); ezek figyelmeztetést kapnak, és kiegészítő-kapcsolat nélkül kerülnek be.

## 4. A tesztkészlet

A szerver tesztkészlete **293 teszt**. SQL Server nélkül 281 sikeres és 12 kihagyott (így fut a CI is), SQL Serverrel
mind a 293 sikeres.

| Terület | Tesztosztályok | Fő esetek |
|---|---|---|
| Adatmodell | `AdatmodellTesztek` | Séma, szűrt indexek, CHECK, törlési szabályok, a migráció naprakészsége |
| Hitelesítés, lista | `ApiTesztek`, `EszkozlistaSzuresTesztek`, `EszkozAdminTesztek` | Token, szerepkörök, láthatóság, szűrés, lapozás, eszköz felvitele és módosítása |
| Import | `ImportTesztek`, `ImportVegpontTesztek`, `ForrasListaTesztek` | Fejléc, kódok, értékek, ismételt import, végpontok, **a két valódi lista** |
| Leltározás | `LeltarozasTesztek`, `MennyisegVegigTesztek` | Időszak, beolvasás, minősítés, sztornó, mennyiségek Exceltől az összesítésig |
| Összesítés | `OsszesitesTesztek`, `UtolagosFelvetelTesztek`, `OsszevetesTesztek` | Darabszám, tételállapot, körzetösszesítő, két időszak összevetése, Excel-export |
| Hely, felelős, típus | `TorzsadatKezelesTesztek`, `EszkozHozzarendelesTesztek`, `HelyKovetesTesztek`, `KiegeszitoTesztek` | Törzsadatok és körzetek, helytörténet a beolvasásból, kiegészítők ellenőrzése |
| Állapot, történet | `AllapotTortenetTesztek` | Állapotváltás, történet, korábbi időpont, audit napló |
| Riport, PDF | `EszkozRiportTesztek`, `CimkeTesztek`, `JegyzokonyvTesztek` | Eszközriport, címkeív, leltárjegyzőkönyv |
| Valódi SQL Server | `SqlServer*Tesztek` (12) | Ellenőrző szkript, független számítás, darabszám, történet, optimista zárolás, a két valódi lista importja |

**Érzékenység:** a tételállapot szabályát szándékosan elrontva 7 teszt bukott el (7. alkalom); a kódátnézés két hibát
talált, mindkettő javítva, teszttel rögzítve (D-041).

## 5. Az ellenőrző SQL-szkript

`db/ellenorzes.sql` három része, a teljes adatbázisra:

1. **15 megszorítás-próba:** szándékosan hibás beszúrások, amelyeket az adatbázisnak el kell utasítania.
2. **Független összesítés:** a darabszám és a tételállapot tisztán SQL-ben, körzetenként; az SQL Serveres teszt
   összeveti az összesítő végponttal.
3. **18 következetességi pont**, az új hármat ezen az alkalmon vettem fel: minden eszköznek pontosan egy aktív SAP
   száma van; egy eszköz egyszerre legfeljebb egy fő eszköz kiegészítője; helyiség vonalkódja nem egyezik eszközkóddal.

A szkript a demóadatokon és a két valódi lista importja után is mind a 33 ponton megfelel.

## 6. Futtatás

```powershell
$env:LELTAR_TESZT_SQLSERVER = "Server=localhost;Trusted_Connection=True;TrustServerCertificate=True"; dotnet test
```

A valódi listák kézi kipróbálása a futó szerveren: a két körzet felvétele után (kliens: *Törzsadatok* → *Leltárkörzetek* → *Új törzsadat*, kód `2610000000`, illetve
`2620000000`; vagy `POST /api/leltarkorzetek`) a kliens *Import* oldalán a fájl kiválasztása, próbafuttatás, majd
importálás.

## 7. Nyitott pontok

- **Az 5 ütköző leltárszám** tisztázása az adatgazdával.
- **Kliens:** a riport képernyője (Bárkányi Máté); a körzetkezelés (*Törzsadatok* oldal) és a címkeív oldala a
  bemutatóhoz elkészült.
- **A kliensnek nincs automatikus tesztje** a szerver tesztkészletéhez hasonló mélységben; Bárkányi Máté ellenőrző
  programja (`src/Kliens/Ellenorzes`) az API-hívásokat vizsgálja.
