# Záróbemutató – Horváth Máté előadói szövege

Kb. 3 perc, 5 dia (`Prezentacio/Horvath_Mate_zaro_diak.pptx`), a csoport közös diasorába illeszthető az architektúra után.

## 1. Vékony kliens, okos szerver

Az architektúra két rétegű: WPF kliens és ASP.NET Core REST szerver, alatta SQL Server. A kliens csak megjelenít és hív; minden üzleti szabály – beolvasás minősítése, darabszám, jogosultság – a szerveren van, így két kliens nem dönthet eltérően. JSON-t használunk HTTPS-en, JWT tokennel; a szerepkört és a körzeteket a szerver minden kérésnél ellenőrzi. A hibák egységes Problem Details formában, magyar üzenettel jönnek.

## 2. Egy beolvasás útja

Amikor a leltározó beolvas egy kódot, a szerver normalizálja, megkeresi az aktív kódok között – egy eszköznek több kódja is lehet –, majd minősíti. Hat kimenet van: rendben, más körzet, ismételt, többlet, ismeretlen kód és nem aktív eszköz. A más körzet eszközét nem dobjuk el, rögzítjük, és mindkét körzet összesítésében látszik. A darabszámot nem tároljuk, hanem a leolvasásokból számoljuk, így egy hibás beolvasás sztornóval azonnal javítható.

## 3. Az eredménytől a jegyzőkönyvig

A leltár nyitásakor pillanatkép készül az elvárt állományról, így a forrásadat és az eredmény külön marad, és a korábbi leltárak nem változnak. Az összesítés tételenként és körzetenként mutatja a hiányt, a többletet és a más körzetből előkerült eszközt, két időszak pedig eszközönként összevethető. Az admin eszközt vehet fel és módosíthat; a kód sosem törlődik, csak inaktív lesz. A kiegészítő funkció szerveroldali része a leltárjegyzőkönyv: lezárt leltárról PDF, egyedi azonosítóval, aláírási helyekkel, és a generálás naplózódik.

## 4. Megbízható adatkezelés

Az előzetes ellenőrzés adja az érthető üzenetet, az adatbázis megszorítása a végső védelmet. Ha két leltárfelelős egyszerre szerkeszti ugyanazt az eszközt, optimista zárolás véd: a második 409-et kap, nem írja felül csendben a másikat. A szerveroldalon 276 automatikus teszt fut a valódi HTTP-csővezetéken, ebből 11 valódi SQL Serveren, ideiglenes adatbázissal, mert a memóriabeli adatbázis nem ellenőrzi az indexeket és a megszorításokat. A CI minden pushnál lefuttatja őket.

## 5. Problémák, megoldások, hozzájárulás

Három nehéz pontot emelnék ki: egy eszköznek több kódja is lehet, ezért a kódok külön táblában, normalizálva, egyedi indexszel vannak. A mennyiséges tételeknél a túlolvasást és a véletlen ismétlést a leolvasásokból számolt darabszám és a sztornó kezeli. A korábbi leltárak megőrzését a pillanatkép oldja meg. Az én részem a szerver és az üzleti logika volt a PoC-tól a jegyzőkönyvig; minden döntést a döntési naplóban indokoltunk. Továbbfejlesztés: valós idejű értesítés és egyetemi egyszeri bejelentkezés.

## Várható kérdések

- **Miért nem a kliens számolja a darabszámot?** Mert több leltározó dolgozik egyszerre; a szerver az egyetlen, aki minden leolvasást lát.
- **Mi történik, ha ketten egyszerre szerkesztenek?** A második 409-et kap (optimista zárolás, D-052), újratölt, és látja a másik módosítását.
- **Mi van, ha egy kód két eszközön szerepelne?** Nem lehet: az aktív kódokra egyedi index van; a régi kód inaktív lesz, nem törlődik.
- **Hogyan rekonstruálható egy korábbi állapot?** Hely, felelős, állapot érvényességi időszakkal; `GET /api/eszkozok/{id}/pillanat?idopont=`.
- **Miért PDF a jegyzőkönyv?** Aláírják és archiválják, nem szerkeszthető; csak lezárt leltárról készül (D-050).
