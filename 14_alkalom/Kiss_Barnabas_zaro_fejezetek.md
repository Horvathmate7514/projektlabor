# Kiss Barnabás fejezetei a végleges dokumentációhoz

Ez a fájl a végleges dokumentáció azon részeit gyűjti, amelyekért Kiss Barnabás (C – adat, import/export és minőség)
felel, és amelyek a v0.6 óta készültek. A 3.12–3.15. és a 4.10. alfejezet a `08_alkalom`, `10_alkalom`, `11_alkalom`,
`12_alkalom` és `13_alkalom` jegyzeteiből készült, az 5. fejezet részei a csoport közös összefoglalójába kerülnek.
A Word-változat: `Dokumentacio/Leltarkezelo_dokumentacio_Kiss_Barnabas_zaro_fejezetek.docx`.

## 3.12. Hely, felelős, eszköztípus és kiegészítők

A kiírás szerint a rendszernek a leltározás közben keletkező adatokat is kezelnie kell, nem csak a forrásadatokat.
Az adatmodell első változata óta megvannak a történeti táblák (`Elhelyezes`, `FelelosHozzarendeles`), ezért ehhez nem
kellett sémaváltozás, csak a kezelésük.

| Terület | Megoldás |
|---|---|
| Helyiségek | Felvétel, módosítás, inaktiválás; az épület és a szobaszám együtt egyedi; csak üres helyiség inaktiválható |
| Az eszköz helye | A helyiséggel rögzített beolvasás az eszköz helytörténetébe kerül; a sztornó visszaállítja az előző helyet; kézi áthelyezés is van |
| Felelős személy | Egy időben egy felelős; váltáskor a régi hozzárendelés lezárul, az új ugyanakkor nyílik |
| Eszköztípusok | Bővíthető fa; a név írásmódtól függetlenül egyedi, mert az import név alapján keres |
| Kiegészítők | A fő eszköz beolvasásakor a kiegészítők *feltételezetten* megvannak; a saját kód beolvasása vagy a tartozék kézi megerősítése *közvetlen* ellenőrzés |

A törzsadat nem törölhető, csak inaktiválható, és csak akkor, ha már semmi nem használja (D-043). A beolvasás és a
helytörténet egyetlen mentésben íródik, így nem válhatnak el egymástól (D-042, D-044).

## 3.13. Állapotok, történetiség és audit napló

| Elvárás | Megoldás |
|---|---|
| Selejtezett, elveszett, ellopott és egyéb állapot | Nyolc állapot, közülük négy „megszűnt”; váltás kötelező indoklással és ügyiratszámmal |
| Logikai törlés | Nincs törlő végpont; megszűnéskor az aktuális hely és felelős lezárul, a történet megmarad (D-045) |
| Korábbi állapot rekonstruálása | `GET /api/eszkozok/{id}/pillanat?idopont=` – az állapot, a hely és a felelős bármely időpontra (D-047) |
| Az adatok története | `GET /api/eszkozok/{id}/tortenet` – állapot-, hely-, felelőstörténet, leltáranként a mennyiség helyiségenként, adatmódosítások |
| Ki, mikor, mit módosított | Automatikus audit napló az adatrétegben: minden törzsadat-módosítás a régi és az új értékkel (D-046) |

Az audit naplót az adatréteg mentéskor állítja elő a változáskövetőből, ugyanabban a tranzakcióban, mint az adatot.
Így egy később elkészülő funkció sem maradhat ki belőle. Ami maga is eseménynapló (leolvasás, állapotváltozás, import),
arról nem készül külön sor, a jelszó-hash pedig soha nem kerül bele.

## 3.14. A valódi forráslisták importja

Az oktatótól kapott két SAP-eszközlista eltért a saját mintafájljainktól, ezért az importot hozzájuk igazítottuk (D-053).

| Jelenség | Megoldás |
|---|---|
| Más fejlécnevek (*Eszköz*, *Leltárszám*, *Telephely*…) | Automatikus felismerés, kézi oszlop-hozzárendelés nélkül |
| Minden eszköz után részösszeg-sor, a végén végösszeg | Az összegsor kimarad, a számát az eredmény mutatja |
| Egy eszközszámhoz több alszám | Külön eszköz `3027093-0001` SAP számmal, a főeszköz kiegészítőjeként |
| A régi eszközszám és a gyártási szám sok tételnél ugyanaz | Figyelmeztetés, a kód kimarad, a tétel bekerül |
| A telephely | Leltárkörzet; a körzetet előbb fel kell venni (D-056) |

Eredmény: a 261-es lista 1089 tétele hiba nélkül bekerül, a 262-es 2531 tételéből 2526. Az 5 kimaradó tétel valódi
adathiba: ugyanaz a leltárszám a két listában két különböző eszközön szerepel. Az import ezt nem javítja csendben, a
hiba a naplóba és a letölthető hibalistába kerül. Ugyanaz a fájl másodszor importálva semmit nem változtat.

## 3.15. Riportok és címkeív

**Eszközriport (D-054).** `GET /api/eszkozok/riport.xlsx` helyiség, felelős, típus, állapot vagy körzet szerint, az
eszközlista összes szűrőjével. Egy összesítő lap (tétel, darab, érték, összesen sor) és egy csoportosított eszközlista
(rögzített fejléc, autoszűrő, fekvő nyomtatás). A szűrés és a láthatóság közös a listával, így a riport ugyanazt
mutatja, mint a képernyő.

**Címkeív (kiegészítő funkció B, D-055).** `POST /api/cimkek/eszkozok` kijelölt eszközökre vagy egy helyiség összes élő
eszközére, `POST /api/cimkek/helyisegek` helyiségcímkére. A PDF A4-es etikettívre készül, mm-ben megadható
elrendezéssel (alapérték 3 × 8), Code 128 vonalkóddal vagy QR-kóddal. Ha egy eszköznek nincs nyomtatható kódja,
új belső vonalkódot kap; a helyiség hiányzó vonalkódja is pótlódik. Minden kinyomtatott címke bekerül az audit naplóba.
A leltárjegyzőkönyv (Horváth Máté) és a címkeív ugyanazt a PDF-könyvtárat (QuestPDF) használja.

## 4.10. Tesztelés és ellenőrzés (frissítés)

A szerver tesztkészlete 293 automatikus teszt. SQL Server nélkül 281 sikeres és 12 kihagyott, így fut a CI minden
feltöltésnél; valódi SQL Serverrel mind a 293 sikeres.

| Terület | Fő esetek |
|---|---|
| Adatmodell | Séma, szűrt indexek, CHECK, törlési szabályok, a migráció naprakészsége |
| Import | Fejlécfelismerés, kódok, értékek, ismételt import, végpontok, a két valódi lista |
| Leltározás és összesítés | Beolvasás, minősítés, sztornó, darabszám, tételállapot, összevetés, exportok |
| Hely, felelős, típus | Törzsadatok és körzetek, helytörténet, kiegészítők ellenőrzése |
| Állapot és történet | Állapotváltás, történet, korábbi időpont, audit napló |
| Riport és PDF | Eszközriport, címkeív, leltárjegyzőkönyv |
| Valódi SQL Server | 12 teszt ideiglenes adatbázison: ellenőrző szkript, független számítás, a valódi listák importja |

**Független ellenőrzés.** A `db/ellenorzes.sql` 15 szándékosan hibás beszúrással próbálja ki a megszorításokat,
tisztán SQL-ben, a szerver kódjától függetlenül számolja a darabszámot és a tételállapotot, és 18 ponton vizsgálja az
adatok következetességét. A demóadatokon és a valódi listák importja után is mind a 33 pont megfelel.

**Érzékenység és hibák.** A tételállapot szabályát szándékosan elrontva 7 teszt bukott el, tehát a tesztek érzékelik a
hibát. A kódátnézés két hibát talált az összesítésben; mindkettő javítva, teszttel rögzítve (D-041).

**Teljesítmény.** 20 240 elvárt tétel és 30 000 leolvasás mellett az összesítés 0,2–0,6 s, egy beolvasás 0,02 s,
egy 20 000 soros import próbafuttatása 3 s, végrehajtása 11 s.

## 5.x. Kiss Barnabás egyéni hozzájárulása

| Alkalom | Elkészült rész | Kapcsolódó döntések |
|---|---|---|
| 2–3. | Adatmodell-vázlat, adatmodell v1 (ER), Excel-leképezés terve, fejlesztési ütemterv | D-001–D-003, D-008, D-010–D-013 |
| 4. | Első migráció, determinisztikus demóadatok, megszorítás-ellenőrző szkript, CI | D-022–D-024, D-026 |
| 5–6. | Excel-import: próbafuttatás, ismételt import, napló, végpontok; mintafájlok | D-031–D-035 |
| 7. | Demóadatok az eltérésekkel, független SQL-ellenőrzés, szöveges mennyiség, SQL Serveres tesztek, kódátnézés és a két hiba javítása | D-038–D-041 |
| 8. | Helyiségek, helytörténet a beolvasásból, felelős, eszköztípusok, kiegészítők | D-042–D-044 |
| 10. | Állapotváltás, történet, korábbi időpont, automatikus audit napló | D-045–D-047 |
| 11. | Eszközriport Excelben, leltárkörzetek kezelése | D-054, D-056 |
| 12. | Címkeív (kiegészítő funkció B) | D-055 |
| 13. | A valódi forráslisták importja, tesztelés összefoglalása, ellenőrző szkript bővítése | D-053 |

## 5.y. Felmerült problémák és megoldásuk (adat és minőség)

| Probléma | Megoldás |
|---|---|
| A demóleltárban nem volt eltérés, a funkciók nem voltak bemutathatók | Célzott demóesetek minden tételállapotra és minősítésre, determinisztikus szkriptben |
| A memóriabeli tesztadatbázis nem ellenőrzi az SQL Server szabályait | Csak SQL Serverrel futó tesztek ideiglenes adatbázissal, utána törléssel |
| A szerver saját tesztjei a saját logikáját ismétlik | Tisztán SQL-ben írt, független számítás, összevetve a végponttal |
| A valódi lista részösszeg-sorai és alszámai | Összegsor-felismerés, alszámból SAP szám és kiegészítő-kapcsolat |
| Valódi adathiba a forrásban | Nem javítjuk csendben: a sor kimarad, napló és letölthető hibalista |
| Egy új funkció kihagyhatja a naplózást | Az audit naplót az adatréteg írja, nem a szolgáltatások |

## 5.z. Továbbfejlesztési lehetőségek (adat és minőség)

- Mentett importsablonok és ütemezett import közvetlenül a SAP-ból.
- „Hiányzó címke” jelölés a leltározó képernyőn, és címkenyomtatás közvetlenül címkenyomtatóra.
- A napló archiválása több év adata után.
- Automatikus felülettesztek a kliensre.
