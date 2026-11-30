# Horváth Máté fejezetei a végleges dokumentációhoz

Ez a fájl a végleges dokumentáció azon részeit gyűjti, amelyekért Horváth Máté (B – szerver és üzleti logika)
felel, és amelyek a v0.6 óta készültek. A 3.8–3.11. és a 4.9. alfejezet a `07_alkalom`, `09_alkalom`, `11_alkalom`,
`12_alkalom` és `13_alkalom` szerveroldali jegyzeteiből készült. A Word-változat:
`Leltarkezelo_dokumentacio_Horvath_Mate_zaro_fejezetek.docx`.

## 2.4.3. Hibakezelés (frissítés)

A szerver minden hibát egységes `application/problem+json` (RFC 7807) válaszként ad vissza, magyar nyelvű
`detail` mezővel; a kliens ezt jeleníti meg. A hibák három forrásból jönnek:

| Forrás | Állapotkód | Példa |
|---|---|---|
| Üzleti szabály (`UzletiHiba`) | 400, 403, 404, 409 | Hiányzó indoklás, más körzet eszköze, nem létező eszköz, foglalt kód |
| Egyidejű módosítás (`DbUpdateConcurrencyException`) | 409 | Két leltárfelelős egyszerre menti ugyanazt az eszközt (D-052) |
| Egyedi index ütközése (SQL Server 2601/2627) | 409 | Párhuzamos mentés ugyanazzal a kóddal, amelyet a szolgáltatás előzetes ellenőrzése még nem láthatott |
| Minden egyéb kivétel | 500 | Részletek nélkül; a naplóban a teljes hiba |

Az előzetes ellenőrzés (szolgáltatás) adja az érthető üzenetet, az adatbázis megszorítása (egyedi index,
`RowVersion`, CHECK) a végső védelmet. A kettő együtt garantálja, hogy hibás adat párhuzamos kérések esetén se
kerüljön be, és a felhasználó ilyenkor is értelmes üzenetet kapjon, ne szerverhibát (kiírás 19. pont: megbízható
adatkezelés, megfelelő hibakezelés).

## 5.x. Horváth Máté egyéni hozzájárulása

**Szerep:** B – szerver és üzleti logika. Modulgazda: hitelesítés és jogosultság, beolvasás-minősítés és
mennyiségkezelés, leltár-összehasonlítás (logika), CI és README; társfelelős az állapotok, a történetiség és az audit
moduljában.

| Alkalom | Elkészült szerveroldali rész | Döntések |
|---|---|---|
| 4. | Megoldásstruktúra, JWT hitelesítés, eszközlista végpont lapozással, README, CI alap | – |
| 5–6. | Törzsadat-végpontok, eszközlista szűrése, láthatóság szerepkör szerint; leltáridőszak, beolvasás, minősítés, sztornó, körzetjogosultság | D-004, D-009, D-027–D-030 |
| 7. | Darabszám-összesítés, tételállapotok, más körzet jelzése, körzetösszesítő, utólagos bővítés | D-036, D-037 |
| 9. | Időszakok összevetése, tétellista Excel-export, megszűnt eszköz jelölése | D-048, D-049 |
| 11. | Eszköz felvitele és módosítása, összetett szűrés és rendezés | D-051 |
| 12. | Leltárjegyzőkönyv PDF-ben (kiegészítő funkció B szerveroldala), hibakezelés | D-050 |
| 13. | Optimista zárolás, hibás esetek tesztjei, futtatás valódi SQL Serveren, repó rendezése | D-052 |

A dokumentációban: 2.1 (architektúra), 2.4 (kommunikáció, hibakezelés), 2.5 (hitelesítés, jogosultságok),
2.6 (leltározási folyamat), 3.2–3.3 (szerver PoC, eszközök, repó), 3.6 és 3.8–3.11 (szerveroldali funkciók),
4.9 (a szerveroldal tesztelése).

## 5.y. Felmerült problémák és megoldásuk (szerveroldal)

| Probléma | Megoldás |
|---|---|
| Ugyanaz az eszköz több kóddal, véletlenszerűen az egyik van a címkén | Kódtípusok külön táblában, normalizált (nagybetűs, szóköz nélküli) érték, aktív kódokra szűrt egyedi index |
| Mennyiséges tételek: túlolvasás, dupla olvasás, véletlen ismétlés | A darabszám a leolvasásokból számolódik (D-036); sztornóval javítható, a minősítés jelzi a többletet és az ismétlést |
| Más körzet érvényes eszköze | A leolvasás nem vész el: `MAS_KORZET` minősítéssel rögzül, az összesítésben mindkét körzetnél megjelenik |
| A korábbi leltárak eredménye nem változhat | Nyitáskor pillanatkép (D-030), lezárás után nincs írás; az összevetés lekérdezéskor számol (D-048) |
| Két felhasználó egyszerre szerkeszt | Optimista zárolás `RowVersion`-nel, ütközéskor 409 (D-052) |
| A memóriabeli tesztadatbázis nem ellenőrzi az SQL Server szabályait | Külön, csak SQL Serverrel futó tesztek ideiglenes adatbázissal, migrációkkal és demóadatokkal |

## 5.z. Továbbfejlesztési lehetőségek (szerveroldal)

- Lezáráskor eltárolt eredménytábla, ha az összevetés nagy adatmennyiségnél lassú lenne (D-048, 1. változat).
- A jegyzőkönyv elektronikus aláírása és a generált PDF archiválása az adatbázisban.
- Valós idejű értesítés (SignalR) a párhuzamosan leltározó felhasználóknak a többletről és a más körzetes leolvasásról.
- Egyszeri bejelentkezés az egyetemi címtárral (az `AuthSzolgaltatas` cserélhető).
